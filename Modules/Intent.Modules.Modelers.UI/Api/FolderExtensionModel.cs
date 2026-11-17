using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementExtensionModel", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    [IntentManaged(Mode.Fully, Signature = Mode.Fully)]
    public class FolderExtensionModel : FolderModel
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public FolderExtensionModel(IElement element) : base(element)
        {
        }

        public IList<ComponentModel> Components => _element.ChildElements
            .GetElementsOfType(ComponentModel.SpecializationTypeId)
            .Select(x => new ComponentModel(x))
            .ToList();

        public IList<StoreModel> Stores => _element.ChildElements
            .GetElementsOfType(StoreModel.SpecializationTypeId)
            .Select(x => new StoreModel(x))
            .ToList();

        public IList<UIServiceModel> UIServices => _element.ChildElements
            .GetElementsOfType(UIServiceModel.SpecializationTypeId)
            .Select(x => new UIServiceModel(x))
            .ToList();

        public IList<UtilityModel> Utilities => _element.ChildElements
            .GetElementsOfType(UtilityModel.SpecializationTypeId)
            .Select(x => new UtilityModel(x))
            .ToList();

        public IList<ProxyModel> Proxies => _element.ChildElements
            .GetElementsOfType(ProxyModel.SpecializationTypeId)
            .Select(x => new ProxyModel(x))
            .ToList();

        public IList<ContractModel> Contracts => _element.ChildElements
            .GetElementsOfType(ContractModel.SpecializationTypeId)
            .Select(x => new ContractModel(x))
            .ToList();

        public IList<EnumModel> Enums => _element.ChildElements
            .GetElementsOfType(EnumModel.SpecializationTypeId)
            .Select(x => new EnumModel(x))
            .ToList();

        public IList<LayoutModel> Layouts => _element.ChildElements
            .GetElementsOfType(LayoutModel.SpecializationTypeId)
            .Select(x => new LayoutModel(x))
            .ToList();

        public IList<PageModel> Pages => _element.ChildElements
            .GetElementsOfType(PageModel.SpecializationTypeId)
            .Select(x => new PageModel(x))
            .ToList();

        public IList<DialogModel> Dialogs => _element.ChildElements
            .GetElementsOfType(DialogModel.SpecializationTypeId)
            .Select(x => new DialogModel(x))
            .ToList();

        public IList<DiagramModel> Diagrams => _element.ChildElements
            .GetElementsOfType(DiagramModel.SpecializationTypeId)
            .Select(x => new DiagramModel(x))
            .ToList();

        public IList<BehaviourModel> Behaviours => _element.ChildElements
            .GetElementsOfType(BehaviourModel.SpecializationTypeId)
            .Select(x => new BehaviourModel(x))
            .ToList();

        public IList<AppEventModel> AppEvents => _element.ChildElements
            .GetElementsOfType(AppEventModel.SpecializationTypeId)
            .Select(x => new AppEventModel(x))
            .ToList();

        public IList<BackgroundProcessModel> BackgroundProcesses => _element.ChildElements
            .GetElementsOfType(BackgroundProcessModel.SpecializationTypeId)
            .Select(x => new BackgroundProcessModel(x))
            .ToList();

        public IList<ViewModelModel> ViewModels => _element.ChildElements
            .GetElementsOfType(ViewModelModel.SpecializationTypeId)
            .Select(x => new ViewModelModel(x))
            .ToList();

        public IList<TypeDefinitionModel> TypeDefinitions => _element.ChildElements
            .GetElementsOfType(TypeDefinitionModel.SpecializationTypeId)
            .Select(x => new TypeDefinitionModel(x))
            .ToList();

    }
}