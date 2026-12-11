using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.Modules.Common.Types.Api;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModelExtensions", Version = "1.0")]

namespace Intent.Modelers.Types.Api
{
    public static class OperationModelStereotypeExtensions
    {
        public static DefaultImplementation GetDefaultImplementation(this OperationModel model)
        {
            var stereotype = model.GetStereotype(DefaultImplementation.DefinitionId);
            return stereotype != null ? new DefaultImplementation(stereotype) : null;
        }


        public static bool HasDefaultImplementation(this OperationModel model)
        {
            return model.HasStereotype(DefaultImplementation.DefinitionId);
        }

        public static bool TryGetDefaultImplementation(this OperationModel model, out DefaultImplementation stereotype)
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