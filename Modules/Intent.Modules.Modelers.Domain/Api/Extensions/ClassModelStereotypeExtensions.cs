using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModelExtensions", Version = "1.0")]

namespace Intent.Modelers.Domain.Api
{
    public static class ClassModelStereotypeExtensions
    {
        public static DiagramDisplay GetDiagramDisplay(this ClassModel model)
        {
            var stereotype = model.GetStereotype(DiagramDisplay.DefinitionId);
            return stereotype != null ? new DiagramDisplay(stereotype) : null;
        }


        public static bool HasDiagramDisplay(this ClassModel model)
        {
            return model.HasStereotype(DiagramDisplay.DefinitionId);
        }

        public static bool TryGetDiagramDisplay(this ClassModel model, out DiagramDisplay stereotype)
        {
            if (!HasDiagramDisplay(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new DiagramDisplay(model.GetStereotype(DiagramDisplay.DefinitionId));
            return true;
        }

        public class DiagramDisplay
        {
            private IStereotype _stereotype;
            public const string DefinitionId = "4d6ef6b8-e84a-4ad9-ac76-4a149f3132bd";

            public DiagramDisplay(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

            public ModeOptions Mode()
            {
                return new ModeOptions(_stereotype.GetProperty<string>("Mode"));
            }

            public string HiddenMembers()
            {
                return _stereotype.GetProperty<string>("Hidden Members");
            }

            public class ModeOptions
            {
                public readonly string Value;

                public ModeOptions(string value)
                {
                    Value = value;
                }

                public ModeOptionsEnum AsEnum()
                {
                    switch (Value)
                    {
                        case "All":
                            return ModeOptionsEnum.All;
                        case "Connectable":
                            return ModeOptionsEnum.Connectable;
                        case "Connected":
                            return ModeOptionsEnum.Connected;
                        case "None":
                            return ModeOptionsEnum.None;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                public bool IsAll()
                {
                    return Value == "All";
                }
                public bool IsConnectable()
                {
                    return Value == "Connectable";
                }
                public bool IsConnected()
                {
                    return Value == "Connected";
                }
                public bool IsNone()
                {
                    return Value == "None";
                }
            }

            public enum ModeOptionsEnum
            {
                All,
                Connectable,
                Connected,
                None
            }
        }

    }
}