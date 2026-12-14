using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModelExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    public static class StoreModelStereotypeExtensions
    {
        public static Persisted GetPersisted(this StoreModel model)
        {
            var stereotype = model.GetStereotype(Persisted.DefinitionId);
            return stereotype != null ? new Persisted(stereotype) : null;
        }


        public static bool HasPersisted(this StoreModel model)
        {
            return model.HasStereotype(Persisted.DefinitionId);
        }

        public static bool TryGetPersisted(this StoreModel model, out Persisted stereotype)
        {
            if (!HasPersisted(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new Persisted(model.GetStereotype(Persisted.DefinitionId));
            return true;
        }

        public class Persisted
        {
            private IStereotype _stereotype;
            public const string DefinitionId = "183213fa-e9e5-4575-b57d-57b1efad6090";

            public Persisted(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

        }

    }
}