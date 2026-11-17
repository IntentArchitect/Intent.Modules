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
    public static class ProxyOperationModelStereotypeExtensions
    {
        public static HTTPRequest GetHTTPRequest(this ProxyOperationModel model)
        {
            var stereotype = model.GetStereotype(HTTPRequest.DefinitionId);
            return stereotype != null ? new HTTPRequest(stereotype) : null;
        }


        public static bool HasHTTPRequest(this ProxyOperationModel model)
        {
            return model.HasStereotype(HTTPRequest.DefinitionId);
        }

        public static bool TryGetHTTPRequest(this ProxyOperationModel model, out HTTPRequest stereotype)
        {
            if (!HasHTTPRequest(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new HTTPRequest(model.GetStereotype(HTTPRequest.DefinitionId));
            return true;
        }

        public class HTTPRequest
        {
            private IStereotype _stereotype;
            public const string DefinitionId = "9d5dfc90-2c1f-429c-8327-781b5d4cebac";

            public HTTPRequest(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

            public VerbOptions Verb()
            {
                return new VerbOptions(_stereotype.GetProperty<string>("Verb"));
            }

            public string Route()
            {
                return _stereotype.GetProperty<string>("Route");
            }

            public class VerbOptions
            {
                public readonly string Value;

                public VerbOptions(string value)
                {
                    Value = value;
                }

                public VerbOptionsEnum AsEnum()
                {
                    switch (Value)
                    {
                        case "GET":
                            return VerbOptionsEnum.GET;
                        case "POST":
                            return VerbOptionsEnum.POST;
                        case "PUT":
                            return VerbOptionsEnum.PUT;
                        case "PATCH":
                            return VerbOptionsEnum.PATCH;
                        case "DELETE":
                            return VerbOptionsEnum.DELETE;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                public bool IsGET()
                {
                    return Value == "GET";
                }
                public bool IsPOST()
                {
                    return Value == "POST";
                }
                public bool IsPUT()
                {
                    return Value == "PUT";
                }
                public bool IsPATCH()
                {
                    return Value == "PATCH";
                }
                public bool IsDELETE()
                {
                    return Value == "DELETE";
                }
            }

            public enum VerbOptionsEnum
            {
                GET,
                POST,
                PUT,
                PATCH,
                DELETE
            }
        }

    }
}