using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;

namespace Intent.Modelers.UI.Api
{
    /// <summary>
    /// Accessors for the Implementation and Secured stereotypes.
    /// <para>
    /// Both stereotypes target element types through a trait filter (<c>[Implementable]</c> and
    /// <c>[UI Element]</c>), so Module Builder generates no typed accessors for them. These are
    /// hand-written on <see cref="IHasStereotypes"/> so they work on any element, including element
    /// types added to the User Interface designer by framework modules.
    /// </para>
    /// </summary>
    public static class UIStereotypeExtensions
    {
        public static Implementation GetImplementation(this IHasStereotypes model)
        {
            var stereotype = model.GetStereotype(Implementation.DefinitionId);
            return stereotype != null ? new Implementation(stereotype) : null;
        }

        public static bool HasImplementation(this IHasStereotypes model)
        {
            return model.HasStereotype(Implementation.DefinitionId);
        }

        public static bool TryGetImplementation(this IHasStereotypes model, out Implementation stereotype)
        {
            if (!HasImplementation(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new Implementation(model.GetStereotype(Implementation.DefinitionId));
            return true;
        }

        public static Secured GetSecured(this IHasStereotypes model)
        {
            var stereotype = model.GetStereotype(Secured.DefinitionId);
            return stereotype != null ? new Secured(stereotype) : null;
        }

        public static bool HasSecured(this IHasStereotypes model)
        {
            return model.HasStereotype(Secured.DefinitionId);
        }

        public static bool TryGetSecured(this IHasStereotypes model, out Secured stereotype)
        {
            if (!HasSecured(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new Secured(model.GetStereotype(Secured.DefinitionId));
            return true;
        }

        public class Implementation
        {
            private readonly IStereotype _stereotype;
            public const string DefinitionId = "58b1c8dc-df2f-4bea-b640-9f84f09f6179";

            public Implementation(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

            /// <summary>
            /// The element's file, when it doesn't follow the framework module's naming convention.
            /// </summary>
            public string Path()
            {
                return _stereotype.GetProperty<string>("Path");
            }

            /// <summary>
            /// Extra files the element owns, besides its main file.
            /// </summary>
            public OwnedFile[] OwnedFiles()
            {
                return (_stereotype.GetProperty<IStereotype[]>("Owned Files") ?? new IStereotype[0])
                    .Select(x => new OwnedFile(x))
                    .ToArray();
            }
        }

        public class OwnedFile
        {
            private readonly IStereotype _stereotype;
            public const string DefinitionId = "d09f1b16-11fa-46eb-ae49-03c868f76336";

            public OwnedFile(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Path()
            {
                return _stereotype.GetProperty<string>("Path");
            }
        }

        public class Secured
        {
            private readonly IStereotype _stereotype;
            public const string DefinitionId = "012f5173-6419-4006-a9a8-ab5c20b8a42e";

            public Secured(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

            public string Roles()
            {
                return _stereotype.GetProperty<string>("Roles");
            }

            public string Policy()
            {
                return _stereotype.GetProperty<string>("Policy");
            }
        }
    }
}
