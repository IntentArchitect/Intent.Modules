using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiAssociationModel", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    [IntentManaged(Mode.Fully, Signature = Mode.Fully)]
    public class SubscribesModel : IMetadataModel
    {
        public const string SpecializationType = "Subscribes";
        public const string SpecializationTypeId = "5934beb3-a9e5-4140-8ffb-9318551bc3a2";
        protected readonly IAssociation _association;
        protected SubscribesSourceEndModel _sourceEnd;
        protected SubscribesTargetEndModel _targetEnd;

        public SubscribesModel(IAssociation association, string requiredType = SpecializationType)
        {
            if (!requiredType.Equals(association.SpecializationType, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception($"Cannot create a '{GetType().Name}' from association with specialization type '{association.SpecializationType}'. Must be of type '{SpecializationType}'");
            }
            _association = association;
        }

        public static SubscribesModel CreateFromEnd(IAssociationEnd associationEnd)
        {
            var association = new SubscribesModel(associationEnd.Association);
            return association;
        }

        public string Id => _association.Id;

        public SubscribesSourceEndModel SourceEnd => _sourceEnd ??= new SubscribesSourceEndModel(_association.SourceEnd, this);

        public SubscribesTargetEndModel TargetEnd => _targetEnd ??= new SubscribesTargetEndModel(_association.TargetEnd, this);

        public IAssociation InternalAssociation => _association;

        public override string ToString()
        {
            return _association.ToString();
        }

        public bool Equals(SubscribesModel other)
        {
            return Equals(_association, other?._association);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((SubscribesModel)obj);
        }

        public override int GetHashCode()
        {
            return (_association != null ? _association.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public class SubscribesSourceEndModel : SubscribesEndModel
    {
        public const string SpecializationTypeId = "30d7c469-eab2-4413-83c4-f904087ee719";
        public const string SpecializationType = "Subscribes Source End";

        public SubscribesSourceEndModel(IAssociationEnd associationEnd, SubscribesModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class SubscribesTargetEndModel : SubscribesEndModel
    {
        public const string SpecializationTypeId = "86c29c1f-802c-4877-8386-4d0ffadf2e95";
        public const string SpecializationType = "Subscribes Target End";

        public SubscribesTargetEndModel(IAssociationEnd associationEnd, SubscribesModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class SubscribesEndModel : ITypeReference, IMetadataModel, IHasName, IHasStereotypes, IElementWrapper
    {
        protected readonly IAssociationEnd _associationEnd;
        private readonly SubscribesModel _association;

        public SubscribesEndModel(IAssociationEnd associationEnd, SubscribesModel association)
        {
            _associationEnd = associationEnd;
            _association = association;
        }

        public static SubscribesEndModel Create(IAssociationEnd associationEnd)
        {
            var association = new SubscribesModel(associationEnd.Association);
            return association.TargetEnd.Id == associationEnd.Id ? (SubscribesEndModel)association.TargetEnd : association.SourceEnd;
        }

        public string Id => _associationEnd.Id;
        public string SpecializationType => _associationEnd.SpecializationType;
        public string SpecializationTypeId => _associationEnd.SpecializationTypeId;
        public string Name => _associationEnd.Name;
        public SubscribesModel Association => _association;
        public IElement InternalElement => _associationEnd;
        public IAssociationEnd InternalAssociationEnd => _associationEnd;
        public IAssociation InternalAssociation => _association.InternalAssociation;
        public bool IsNavigable => _associationEnd.IsNavigable;
        public bool IsNullable => _associationEnd.TypeReference.IsNullable;
        public bool IsCollection => _associationEnd.TypeReference.IsCollection;
        public ICanBeReferencedType Element => _associationEnd.TypeReference.Element;
        public IEnumerable<ITypeReference> GenericTypeParameters => _associationEnd.TypeReference.GenericTypeParameters;
        public ITypeReference TypeReference => this;
        public IPackage Package => Element?.Package;
        public string Comment => _associationEnd.Comment;
        public IEnumerable<IStereotype> Stereotypes => _associationEnd.Stereotypes;

        public SubscribesEndModel OtherEnd()
        {
            return this.Equals(_association.SourceEnd) ? (SubscribesEndModel)_association.TargetEnd : (SubscribesEndModel)_association.SourceEnd;
        }

        public bool IsTargetEnd()
        {
            return _associationEnd.IsTargetEnd();
        }

        public bool IsSourceEnd()
        {
            return _associationEnd.IsSourceEnd();
        }

        public override string ToString()
        {
            return _associationEnd.ToString();
        }

        public bool Equals(SubscribesEndModel other)
        {
            return Equals(_associationEnd, other._associationEnd);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((SubscribesEndModel)obj);
        }

        public override int GetHashCode()
        {
            return (_associationEnd != null ? _associationEnd.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public static class SubscribesEndModelExtensions
    {
        public static bool IsSubscribesEndModel(this ICanBeReferencedType type)
        {
            return IsSubscribesTargetEndModel(type) || IsSubscribesSourceEndModel(type);
        }

        public static SubscribesEndModel AsSubscribesEndModel(this ICanBeReferencedType type)
        {
            return (SubscribesEndModel)type.AsSubscribesTargetEndModel() ?? (SubscribesEndModel)type.AsSubscribesSourceEndModel();
        }

        public static bool IsSubscribesTargetEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == SubscribesTargetEndModel.SpecializationTypeId;
        }

        public static SubscribesTargetEndModel AsSubscribesTargetEndModel(this ICanBeReferencedType type)
        {
            return type.IsSubscribesTargetEndModel() ? new SubscribesModel(((IAssociationEnd)type).Association).TargetEnd : null;
        }

        public static bool IsSubscribesSourceEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == SubscribesSourceEndModel.SpecializationTypeId;
        }

        public static SubscribesSourceEndModel AsSubscribesSourceEndModel(this ICanBeReferencedType type)
        {
            return type.IsSubscribesSourceEndModel() ? new SubscribesModel(((IAssociationEnd)type).Association).SourceEnd : null;
        }
    }
}