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
    public static class ProxyModelStereotypeExtensions
    {
        public static BaseURL GetBaseURL(this ProxyModel model)
        {
            var stereotype = model.GetStereotype(BaseURL.DefinitionId);
            return stereotype != null ? new BaseURL(stereotype) : null;
        }


        public static bool HasBaseURL(this ProxyModel model)
        {
            return model.HasStereotype(BaseURL.DefinitionId);
        }

        public static bool TryGetBaseURL(this ProxyModel model, out BaseURL stereotype)
        {
            if (!HasBaseURL(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new BaseURL(model.GetStereotype(BaseURL.DefinitionId));
            return true;
        }

        public class BaseURL
        {
            private IStereotype _stereotype;
            public const string DefinitionId = "1ff0f030-5e5f-4e7e-ac09-66e2de668f40";

            public BaseURL(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

            public string Url()
            {
                return _stereotype.GetProperty<string>("Url");
            }

        }

    }
}