using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModel", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    [IntentManaged(Mode.Fully, Signature = Mode.Fully)]
    public class DialogModel : IMetadataModel, IHasStereotypes, IHasName, IElementWrapper, IUIElementModel, IRegionHostModel, IPlaceableModel, IServiceCallerModel, IDependentModel, IImplementableModel, IEventParticipantModel, IHasFolder
    {
        public const string SpecializationType = "Dialog";
        public const string SpecializationTypeId = "bc977ede-0660-4fa1-ae56-bac572b2808a";
        protected readonly IElement _element;

        [IntentManaged(Mode.Fully)]
        public DialogModel(IElement element, string requiredType = SpecializationTypeId)
        {
            if (!requiredType.Equals(element.SpecializationType, StringComparison.InvariantCultureIgnoreCase) && !requiredType.Equals(element.SpecializationTypeId, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception($"Cannot create a '{GetType().Name}' from element with specialization type '{element.SpecializationType}'. Must be of type '{SpecializationType}'");
            }
            _element = element;
            Folder = _element.ParentElement?.SpecializationTypeId == FolderModel.SpecializationTypeId ? new FolderModel(_element.ParentElement) : null;
        }

        public string Id => _element.Id;

        public string Name => _element.Name;

        public string Comment => _element.Comment;

        public IEnumerable<IStereotype> Stereotypes => _element.Stereotypes;

        public FolderModel Folder { get; }

        public IElement InternalElement => _element;

        public IList<RegionModel> Regions => _element.ChildElements
            .GetElementsOfType(RegionModel.SpecializationTypeId)
            .Select(x => new RegionModel(x))
            .ToList();

        public IList<PropertyModel> Properties => _element.ChildElements
            .GetElementsOfType(PropertyModel.SpecializationTypeId)
            .Select(x => new PropertyModel(x))
            .ToList();

        public IList<EventEmitterModel> EventEmitters => _element.ChildElements
            .GetElementsOfType(EventEmitterModel.SpecializationTypeId)
            .Select(x => new EventEmitterModel(x))
            .ToList();

        public IList<ComponentOperationModel> Operations => _element.ChildElements
            .GetElementsOfType(ComponentOperationModel.SpecializationTypeId)
            .Select(x => new ComponentOperationModel(x))
            .ToList();

        public IList<ContractModel> Contracts => _element.ChildElements
            .GetElementsOfType(ContractModel.SpecializationTypeId)
            .Select(x => new ContractModel(x))
            .ToList();

        public override string ToString()
        {
            return _element.ToString();
        }

        public bool Equals(DialogModel other)
        {
            return Equals(_element, other?._element);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((DialogModel)obj);
        }

        public override int GetHashCode()
        {
            return (_element != null ? _element.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public static class DialogModelExtensions
    {

        public static bool IsDialogModel(this ICanBeReferencedType type)
        {
            return type != null && type is IElement element && element.SpecializationTypeId == DialogModel.SpecializationTypeId;
        }

        public static DialogModel AsDialogModel(this ICanBeReferencedType type)
        {
            return type.IsDialogModel() ? new DialogModel((IElement)type) : null;
        }
    }
}