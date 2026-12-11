using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modelers.Domain.Api;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModelExtensions", Version = "1.0")]

namespace Intent.Modelers.Types.Api
{
    public static class AttributeModelStereotypeExtensions
    {
        public static DefaultImplementation GetDefaultImplementation(this AttributeModel model)
        {
            var stereotype = model.GetStereotype(DefaultImplementation.DefinitionId);
            return stereotype != null ? new DefaultImplementation(stereotype) : null;
        }


        public static bool HasDefaultImplementation(this AttributeModel model)
        {
            return model.HasStereotype(DefaultImplementation.DefinitionId);
        }

        public static bool TryGetDefaultImplementation(this AttributeModel model, out DefaultImplementation stereotype)
        {
            if (!HasDefaultImplementation(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new DefaultImplementation(model.GetStereotype(DefaultImplementation.DefinitionId));
            return true;
        }

        public class DefaultImplementation
        {
            private IStereotype _stereotype;
            public const string DefinitionId = "a1f925c2-b961-4e41-9cc9-d9b369fc77a6";

            public DefaultImplementation(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

        }

    }
}