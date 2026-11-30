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
    public class LayoutExtensionModel : LayoutModel
    {
        [IntentManaged(Mode.Fully, Body = Mode.Ignore)]
        public LayoutExtensionModel(IElement element) : base(element)
        {
        }

        public LayoutHeaderModel Header => _element.ChildElements
            .GetElementsOfType(LayoutHeaderModel.SpecializationTypeId)
            .Select(x => new LayoutHeaderModel(x))
            .SingleOrDefault();

        public LayoutSiderModel Sider => _element.ChildElements
            .GetElementsOfType(LayoutSiderModel.SpecializationTypeId)
            .Select(x => new LayoutSiderModel(x))
            .SingleOrDefault();

        public LayoutBodyModel Body => _element.ChildElements
            .GetElementsOfType(LayoutBodyModel.SpecializationTypeId)
            .Select(x => new LayoutBodyModel(x))
            .SingleOrDefault();

        public LayoutFooterModel Footer => _element.ChildElements
            .GetElementsOfType(LayoutFooterModel.SpecializationTypeId)
            .Select(x => new LayoutFooterModel(x))
            .SingleOrDefault();

        public LayoutProfileMenuModel ProfileMenu => _element.ChildElements
            .GetElementsOfType(LayoutProfileMenuModel.SpecializationTypeId)
            .Select(x => new LayoutProfileMenuModel(x))
            .SingleOrDefault();

        public IList<PropertyModel> Properties => _element.ChildElements
            .GetElementsOfType(PropertyModel.SpecializationTypeId)
            .Select(x => new PropertyModel(x))
            .ToList();

    }
}