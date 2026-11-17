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
    public class PublishesModel : IMetadataModel
    {
        public const string SpecializationType = "Publishes";
        public const string SpecializationTypeId = "c8afd24d-773e-4a0f-ab4c-0ef1cf403b21";
        protected readonly IAssociation _association;
        protected PublishesSourceEndModel _sourceEnd;
        protected PublishesTargetEndModel _targetEnd;

        public PublishesModel(IAssociation association, string requiredType = SpecializationType)
        {
            if (!requiredType.Equals(association.SpecializationType, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception($"Cannot create a '{GetType().Name}' from association with specialization type '{association.SpecializationType}'. Must be of type '{SpecializationType}'");
            }
            _association = association;
        }

        public static PublishesModel CreateFromEnd(IAssociationEnd associationEnd)
        {
            var association = new PublishesModel(associationEnd.Association);
            return association;
        }

        public string Id => _association.Id;

        public PublishesSourceEndModel SourceEnd => _sourceEnd ??= new PublishesSourceEndModel(_association.SourceEnd, this);

        public PublishesTargetEndModel TargetEnd => _targetEnd ??= new PublishesTargetEndModel(_association.TargetEnd, this);

        public IAssociation InternalAssociation => _association;

        public override string ToString()
        {
            return _association.ToString();
        }

        public bool Equals(PublishesModel other)
        {
            return Equals(_association, other?._association);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((PublishesModel)obj);
        }

        public override int GetHashCode()
        {
            return (_association != null ? _association.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public class PublishesSourceEndModel : PublishesEndModel
    {
        public const string SpecializationTypeId = "c1486810-7f1d-45fd-819a-610868ad0e54";
        public const string SpecializationType = "Publishes Source End";

        public PublishesSourceEndModel(IAssociationEnd associationEnd, PublishesModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class PublishesTargetEndModel : PublishesEndModel
    {
        public const string SpecializationTypeId = "f5b14a90-a358-42a8-b063-1398bcfafb0d";
        public const string SpecializationType = "Publishes Target End";

        public PublishesTargetEndModel(IAssociationEnd associationEnd, PublishesModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class PublishesEndModel : ITypeReference, IMetadataModel, IHasName, IHasStereotypes, IElementWrapper
    {
        protected readonly IAssociationEnd _associationEnd;
        private readonly PublishesModel _association;

        public PublishesEndModel(IAssociationEnd associationEnd, PublishesModel association)
        {
            _associationEnd = associationEnd;
            _association = association;
        }

        public static PublishesEndModel Create(IAssociationEnd associationEnd)
        {
            var association = new PublishesModel(associationEnd.Association);
            return association.TargetEnd.Id == associationEnd.Id ? (PublishesEndModel)association.TargetEnd : association.SourceEnd;
        }

        public string Id => _associationEnd.Id;
        public string SpecializationType => _associationEnd.SpecializationType;
        public string SpecializationTypeId => _associationEnd.SpecializationTypeId;
        public string Name => _associationEnd.Name;
        public PublishesModel Association => _association;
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

        public PublishesEndModel OtherEnd()
        {
            return this.Equals(_association.SourceEnd) ? (PublishesEndModel)_association.TargetEnd : (PublishesEndModel)_association.SourceEnd;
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

        public bool Equals(PublishesEndModel other)
        {
            return Equals(_associationEnd, other._associationEnd);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((PublishesEndModel)obj);
        }

        public override int GetHashCode()
        {
            return (_associationEnd != null ? _associationEnd.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public static class PublishesEndModelExtensions
    {
        public static bool IsPublishesEndModel(this ICanBeReferencedType type)
        {
            return IsPublishesTargetEndModel(type) || IsPublishesSourceEndModel(type);
        }

        public static PublishesEndModel AsPublishesEndModel(this ICanBeReferencedType type)
        {
            return (PublishesEndModel)type.AsPublishesTargetEndModel() ?? (PublishesEndModel)type.AsPublishesSourceEndModel();
        }

        public static bool IsPublishesTargetEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == PublishesTargetEndModel.SpecializationTypeId;
        }

        public static PublishesTargetEndModel AsPublishesTargetEndModel(this ICanBeReferencedType type)
        {
            return type.IsPublishesTargetEndModel() ? new PublishesModel(((IAssociationEnd)type).Association).TargetEnd : null;
        }

        public static bool IsPublishesSourceEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == PublishesSourceEndModel.SpecializationTypeId;
        }

        public static PublishesSourceEndModel AsPublishesSourceEndModel(this ICanBeReferencedType type)
        {
            return type.IsPublishesSourceEndModel() ? new PublishesModel(((IAssociationEnd)type).Association).SourceEnd : null;
        }
    }
}