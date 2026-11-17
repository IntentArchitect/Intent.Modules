using System.Collections.Generic;
using System.Linq;
using Intent.Engine;
using Intent.Metadata.Models;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiMetadataProviderExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    public static class ApiMetadataProviderExtensions
    {
        public static IList<AppEventModel> GetAppEventModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(AppEventModel.SpecializationTypeId)
                .Select(x => new AppEventModel(x))
                .ToList();
        }

        public static IList<BackgroundProcessModel> GetBackgroundProcessModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(BackgroundProcessModel.SpecializationTypeId)
                .Select(x => new BackgroundProcessModel(x))
                .ToList();
        }
        public static IList<BehaviourModel> GetBehaviourModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(BehaviourModel.SpecializationTypeId)
                .Select(x => new BehaviourModel(x))
                .ToList();
        }

        public static IList<ComponentModel> GetComponentModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(ComponentModel.SpecializationTypeId)
                .Select(x => new ComponentModel(x))
                .ToList();
        }

        public static IList<ContractModel> GetContractModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(ContractModel.SpecializationTypeId)
                .Select(x => new ContractModel(x))
                .ToList();
        }

        public static IList<DiagramModel> GetDiagramModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(DiagramModel.SpecializationTypeId)
                .Select(x => new DiagramModel(x))
                .ToList();
        }

        public static IList<DialogModel> GetDialogModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(DialogModel.SpecializationTypeId)
                .Select(x => new DialogModel(x))
                .ToList();
        }

        public static IList<LayoutModel> GetLayoutModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(LayoutModel.SpecializationTypeId)
                .Select(x => new LayoutModel(x))
                .ToList();
        }

        public static IList<PageModel> GetPageModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(PageModel.SpecializationTypeId)
                .Select(x => new PageModel(x))
                .ToList();
        }

        public static IList<ProxyModel> GetProxyModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(ProxyModel.SpecializationTypeId)
                .Select(x => new ProxyModel(x))
                .ToList();
        }

        public static IList<RegionModel> GetRegionModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(RegionModel.SpecializationTypeId)
                .Select(x => new RegionModel(x))
                .ToList();
        }

        public static IList<StoreModel> GetStoreModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(StoreModel.SpecializationTypeId)
                .Select(x => new StoreModel(x))
                .ToList();
        }

        public static IList<UIServiceModel> GetUIServiceModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(UIServiceModel.SpecializationTypeId)
                .Select(x => new UIServiceModel(x))
                .ToList();
        }

        public static IList<UtilityModel> GetUtilityModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(UtilityModel.SpecializationTypeId)
                .Select(x => new UtilityModel(x))
                .ToList();
        }

        public static IList<ViewModelModel> GetViewModelModels(this IDesigner designer)
        {
            return designer.GetElementsOfType(ViewModelModel.SpecializationTypeId)
                .Select(x => new ViewModelModel(x))
                .ToList();
        }

    }
}