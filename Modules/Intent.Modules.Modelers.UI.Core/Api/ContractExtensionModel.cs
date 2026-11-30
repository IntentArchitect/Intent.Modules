using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modelers.UI.Api;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementExtensionModel", Version = "1.0")]

namespace Intent.Modelers.UI.Core.Api
{
    [IntentManaged(Mode.Fully, Signature = Mode.Fully)]
    public class ContractExtensionModel : ContractModel
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public ContractExtensionModel(IElement element) : base(element)
        {
        }

        public IList<ConstructorModel> Constructors => _element.ChildElements
            .GetElementsOfType(ConstructorModel.SpecializationTypeId)
            .Select(x => new ConstructorModel(x))
            .ToList();

    }
}