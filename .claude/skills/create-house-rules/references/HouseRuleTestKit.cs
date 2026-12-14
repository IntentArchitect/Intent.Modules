// HouseRuleTestKit.cs: copy into the house module's test project unchanged, then set the namespace to the test project's.
// It runs the drift engine the way the Software Factory does (the stock packs and extensions, then the house module's), over
// a model written as JSON and code written as strings, so a test is a model, the code and what it expects.
//
// The model JSON is the engine's fixture format:
// { "designers": { "<designer name>": {
//     "packages": [{ "id": "...", "name": "...", "type": "<package type>", "stereotypes": { ... },
//                    "elements": [{ "id": "...", "type": "<element type>", "name": "...", "typeRef": { "type": "string" },
//                                   "stereotypes": { "<name>": { "<property>": "<value>" } }, "children": [ ... ] }] }],
//     "associations": [{ "id": "...", "type": "<association type>", "source": { "element": "<id>" }, "target": { "element": "<id>" } }] } },
//   "references": { "<designer name>": { "packages": [ ... ] } } }
// - typeRef: { "type": "<Intent primitive>" } or { "element": "<id>" }, with "collection", "nullable" and "arguments".
// - A stereotype property is text; { "ref": "<id>" } is an element lookup; an array of objects is a list of rows
//   (Drift Scope's Entries); an array of { "ref" } is several lookups.
// - "generalization": "<id>" on an element links it to its base. An association end may have "name", "multiplicity"
//   ("1", "0..1", "*", "1..*") and "navigable".
// - Every run needs the Codebase Structure designer with a Drift Scope, as in Scope(...) below.
//
// It needs, in the test project: NSubstitute, and the engine's Core and Stacks DLLs (copied, as the run needs them) with the
// parsers the code's languages need (Microsoft.CodeAnalysis* for C#, Antlr4.Runtime.Standard for Java,
// Microsoft.AspNetCore.Razor.Language for Razor), from the installed engine's lib folder.

using System.Text.Json;
using System.Text.Json.Nodes;
using Intent.Metadata.Models;
using Intent.Modules.Common.DriftEngine;
using Intent.Modules.Common.DriftEngine.Extensions;
using Intent.Modules.Common.DriftEngine.Packs;
using Intent.Modules.Common.DriftEngine.Stacks;
using NSubstitute;

namespace HouseRules.Tests;

/// <summary>Runs the engine over a fixture model and code, as the Software Factory runs it.</summary>
internal static class HouseRuleRun
{
    /// <summary>The stock packs the Software Factory gives every run.</summary>
    private static readonly string[] StockPacks = ["intent.domain", "intent.services", "intent.ui"];

    /// <summary>
    /// The engine's result for <paramref name="model"/> (fixture JSON) and <paramref name="files"/> (each path, relative to
    /// the output folder with <c>/</c>, to its content), with the stock extensions and then <paramref name="house"/>.
    /// </summary>
    public static RunResult Run(string model, IReadOnlyDictionary<string, string> files, params IDriftExtension[] house)
    {
        var folder = Directory.CreateTempSubdirectory("house-rules-").FullName;
        try
        {
            foreach (var (path, content) in files)
            {
                var target = Path.Combine(folder, path);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.WriteAllText(target, content);
            }

            return Over(folder, model, house);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>The same over a folder that holds the code already, such as the deployable's real output folder, read only.</summary>
    public static RunResult Over(string folder, string model, params IDriftExtension[] house)
    {
        var designers = FixtureModel.Build(JsonText.Parse(model), out var references);
        var packs = StockPacks.Select(x => Pack.Stock(x)!).ToList();
        return DriftEngine.Run(new DriftInput(designers, folder, packs, [.. StockExtensions.All, .. house]) { References = references });
    }

    /// <summary>
    /// A Codebase Structure designer section with the Drift Scope's In globs and, optionally, the Drift Check's opt-in rules
    /// (<c>optin/unmodelled.type</c>), to put into a model's <c>designers</c>.
    /// </summary>
    public static string Scope(string[] globs, params string[] optInRules)
    {
        var entries = string.Join(", ", globs.Select(x => $$"""{ "Glob": "{{x}}", "Scope": "In" }"""));
        var rules = string.Join(", ", optInRules.Select(x => $$"""{ "Rule": "{{x}}" }"""));
        var check = optInRules.Length == 0 ? "" : $$""", "Drift Check": { "Opt-in Rules": [ {{rules}} ] }""";
        return $$"""
            "Codebase Structure": { "packages": [{ "id": "root", "name": "Root", "type": "Root Folder",
              "stereotypes": { "Drift Scope": { "Entries": [ {{entries}} ] }{{check}} } }] }
            """;
    }
}

/// <summary>Reads JSON with comments and trailing commas allowed.</summary>
internal static class JsonText
{
    private static readonly JsonDocumentOptions DocumentOptions = new() { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true };

    public static JsonNode Parse(string text) => JsonNode.Parse(text, documentOptions: DocumentOptions) ?? throw new JsonException("The document is the literal null.");

    public static string? Text(this JsonNode? node, string property) =>
        node is JsonObject obj && obj[property] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    public static IEnumerable<JsonNode> Items(this JsonNode? node, string property) =>
        node is JsonObject obj && obj[property] is JsonArray array ? array.OfType<JsonNode>() : [];

    public static IEnumerable<string> Texts(this JsonNode? node, string property) =>
        node.Items(property).OfType<JsonValue>().Select(x => x.TryGetValue<string>(out var text) ? text : null).OfType<string>();
}

/// <summary>Turns fixture JSON into Intent's model objects, the interfaces the Software Factory gives the engine.</summary>
internal sealed class FixtureModel
{
    private readonly Dictionary<string, IElement> _elements = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IElement> _typeDefinitions = new(StringComparer.Ordinal);
    private readonly List<(ITypeReference Reference, JsonNode Data)> _typeRefs = [];
    private readonly Dictionary<string, IAssociationEnd> _targetEnds = new(StringComparer.Ordinal);
    private readonly List<JsonNode> _generalizations = [];
    private readonly List<(IAssociationEnd End, ITypeReference Reference, string Element, string From)> _ends = [];
    private readonly List<(IStereotypeProperty<IElement> Property, string Id)> _lookups = [];
    private readonly List<(IStereotypeProperty<IElement[]> Property, IReadOnlyList<string> Ids)> _multiLookups = [];

    public static IReadOnlyDictionary<string, IReadOnlyList<IPackage>> Build(JsonNode model, out IReadOnlyDictionary<string, IReadOnlyList<IPackage>> references)
    {
        var fixture = new FixtureModel();
        var designers = new Dictionary<string, IReadOnlyList<IPackage>>(StringComparer.Ordinal);
        foreach (var (name, designer) in model["designers"]?.AsObject() ?? [])
        {
            designers[name] = designer.Items("packages").Select(fixture.Package).ToList();
        }

        var referenced = new Dictionary<string, IReadOnlyList<IPackage>>(StringComparer.Ordinal);
        foreach (var (name, designer) in model["references"]?.AsObject() ?? [])
        {
            referenced[name] = designer.Items("packages").Select(fixture.Package).ToList();
        }

        references = referenced;

        // Associations link elements anywhere in the model, so they're built once every element exists.
        var sections = (model["designers"]?.AsObject() ?? []).Concat(model["references"]?.AsObject() ?? []);
        foreach (var association in sections.SelectMany(x => x.Value!.Items("associations")).Concat(fixture._generalizations).ToList())
        {
            fixture.Association(association);
        }

        foreach (var (reference, data) in fixture._typeRefs.ToList())
        {
            var target = data.Text("element") is { } id ? fixture._elements.GetValueOrDefault(id) : fixture.TypeDefinition(data.Text("type")!);
            reference.Element.Returns(target);
        }

        foreach (var (end, reference, element, from) in fixture._ends)
        {
            var target = fixture._elements.GetValueOrDefault(element) ?? fixture._targetEnds.GetValueOrDefault(element);
            var package = fixture._elements.GetValueOrDefault(from)?.Package;
            reference.Element.Returns(target);
            end.Package.Returns(package);
        }

        foreach (var (property, id) in fixture._lookups)
        {
            property.Value.Returns(fixture._elements.GetValueOrDefault(id) ?? fixture._targetEnds.GetValueOrDefault(id));
        }

        foreach (var (property, ids) in fixture._multiLookups)
        {
            property.Value.Returns(ids.Select(x => fixture._elements.GetValueOrDefault(x)).OfType<IElement>().ToArray());
        }

        // A target end is an element too, so an association may start from it.
        foreach (var (id, element) in fixture._elements.Select(x => (x.Key, x.Value)).Concat(fixture._targetEnds.Select(x => (x.Key, (IElement)x.Value))))
        {
            var associated = fixture._ends.Where(x => x.From == id).Select(x => x.End).ToList();
            element.AssociatedElements.Returns(associated);
        }

        return designers;
    }

    private void Association(JsonNode data)
    {
        // A substitute is never created inside another's Returns(), so every one is built first.
        var association = Substitute.For<IAssociation>();
        var source = Substitute.For<IAssociationEnd>();
        var target = Substitute.For<IAssociationEnd>();
        var id = data.Text("id")!;
        association.Id.Returns(id);
        association.SpecializationType.Returns(data.Text("type"));
        association.SourceEnd.Returns(source);
        association.TargetEnd.Returns(target);
        // Intent gives a target end its association's id.
        End(source, $"{id}:source", data["source"]!, data["target"]!, association, target, false);
        End(target, id, data["target"]!, data["source"]!, association, source, true);
        _targetEnds[id] = target;
    }

    private void End(IAssociationEnd end, string id, JsonNode data, JsonNode other, IAssociation association, IAssociationEnd otherEnd, bool isTarget)
    {
        var stereotypes = Stereotypes(data);
        var reference = Substitute.For<ITypeReference>();
        var multiplicity = data.Text("multiplicity") ?? "1";
        reference.IsCollection.Returns(multiplicity is "*" or "1..*");
        reference.IsNullable.Returns(multiplicity is "*" or "0..1");
        reference.GenericTypeParameters.Returns([]);
        end.Id.Returns(id);
        end.Name.Returns(data.Text("name") ?? "");
        end.SpecializationType.Returns(isTarget ? "Association Target End" : "Association Source End");
        end.Stereotypes.Returns(stereotypes);
        end.TypeReference.Returns(reference);
        end.ChildElements.Returns([]);
        end.ParentElement.Returns((IElement?)null);
        end.Association.Returns(association);
        end.IsNavigable.Returns(data["navigable"]?.GetValue<bool>() ?? isTarget);
        end.OtherEnd().Returns(otherEnd);
        end.IsTargetEnd().Returns(isTarget);
        end.IsSourceEnd().Returns(!isTarget);
        _ends.Add((end, reference, data.Text("element")!, other.Text("element")!));
    }

    private IPackage Package(JsonNode data)
    {
        var package = Substitute.For<IPackage>();
        var stereotypes = Stereotypes(data);
        var elements = data.Items("elements").Select(x => Element(x, null, package)).ToList();
        package.Id.Returns(data.Text("id"));
        package.Name.Returns(data.Text("name"));
        package.SpecializationType.Returns(data.Text("type") ?? "Package");
        package.Stereotypes.Returns(stereotypes);
        package.ChildElements.Returns(elements);
        return package;
    }

    private IElement Element(JsonNode data, IElement? parent, IPackage package)
    {
        var element = Substitute.For<IElement>();
        var id = data.Text("id")!;
        _elements[id] = element;
        if (data.Text("generalization") is { } generalization)
        {
            _generalizations.Add(new JsonObject
            {
                ["id"] = $"{id}:generalization",
                ["type"] = "Generalization",
                ["source"] = new JsonObject { ["element"] = id, ["navigable"] = false },
                ["target"] = new JsonObject { ["element"] = generalization }
            });
        }

        var stereotypes = Stereotypes(data);
        var typeReference = data["typeRef"] is { } typeRef ? TypeReference(typeRef) : null;
        var children = data.Items("children").Select(x => Element(x, element, package)).ToList();
        var genericTypes = data.Texts("genericTypes").Select(GenericType).ToList();
        element.GenericTypes.Returns(genericTypes);
        element.Id.Returns(id);
        element.Name.Returns(data.Text("name"));
        element.SpecializationType.Returns(data.Text("type"));
        element.Comment.Returns(data.Text("comment"));
        element.Value.Returns(data["value"]?.ToString());
        element.IsAbstract.Returns(data["abstract"]?.GetValue<bool>() ?? false);
        element.IsStatic.Returns(data["static"]?.GetValue<bool>() ?? false);
        element.ParentElement.Returns(parent);
        element.Package.Returns(package);
        element.Stereotypes.Returns(stereotypes);
        element.TypeReference.Returns(typeReference);
        element.ChildElements.Returns(children);
        return element;
    }

    private static IGenericType GenericType(string name)
    {
        var type = Substitute.For<IGenericType>();
        type.Name.Returns(name);
        return type;
    }

    private ITypeReference TypeReference(JsonNode data)
    {
        var reference = Substitute.For<ITypeReference>();
        var arguments = data.Items("arguments").Select(TypeReference).ToList();
        reference.IsNullable.Returns(data["nullable"]?.GetValue<bool>() ?? false);
        reference.IsCollection.Returns(data["collection"]?.GetValue<bool>() ?? false);
        reference.GenericTypeParameters.Returns(arguments);
        _typeRefs.Add((reference, data));
        return reference;
    }

    /// <summary>An Intent primitive (<c>guid</c>, <c>string</c>) is a Type-Definition element of that name.</summary>
    private IElement TypeDefinition(string name)
    {
        if (!_typeDefinitions.TryGetValue(name, out var definition))
        {
            definition = Substitute.For<IElement>();
            definition.Id.Returns($"type-definition:{name}");
            definition.Name.Returns(name);
            definition.SpecializationType.Returns("Type-Definition");
            definition.ChildElements.Returns([]);
            _typeDefinitions[name] = definition;
        }

        return definition;
    }

    private IReadOnlyList<IStereotype> Stereotypes(JsonNode data) =>
        (data["stereotypes"]?.AsObject() ?? []).Select(x => Stereotype(x.Key, x.Value?.AsObject() ?? [])).ToList();

    private IStereotype Stereotype(string name, JsonObject properties)
    {
        var values = properties.Select(x => Property(x.Key, x.Value)).ToList();
        var stereotype = Substitute.For<IStereotype>();
        stereotype.Name.Returns(name);
        stereotype.Properties.Returns(values);
        return stereotype;
    }

    private IStereotypeProperty Property(string key, JsonNode? value)
    {
        if (value is JsonArray refs && refs.Count > 0 && refs.All(x => x is JsonObject { Count: 1 } item && item.Text("ref") is not null))
        {
            var ids = refs.Select(x => x!.AsObject().Text("ref")!).ToList();
            var elements = Substitute.For<IStereotypeProperty<IElement[]>>();
            elements.Key.Returns(key);
            ((IStereotypeProperty)elements).Value.Returns(string.Join(",", ids));
            _multiLookups.Add((elements, ids));
            return elements;
        }

        if (value is JsonArray rows && rows.All(x => x is JsonObject))
        {
            var items = rows.Select(x => Stereotype(key, x!.AsObject())).ToArray();
            var list = Substitute.For<IStereotypeProperty<IStereotype[]>>();
            list.Key.Returns(key);
            list.Value.Returns(items);
            return list;
        }

        if (value is JsonObject lookup && lookup.Text("ref") is { } referenced)
        {
            var element = Substitute.For<IStereotypeProperty<IElement>>();
            element.Key.Returns(key);
            ((IStereotypeProperty)element).Value.Returns(referenced);
            _lookups.Add((element, referenced));
            return element;
        }

        var property = Substitute.For<IStereotypeProperty>();
        property.Key.Returns(key);
        property.Value.Returns(value switch
        {
            null => null,
            JsonArray lines => string.Join('\n', lines.Select(x => x!.ToString())),
            JsonValue scalar => scalar.ToString(),
            _ => value.ToJsonString()
        });
        return property;
    }
}
