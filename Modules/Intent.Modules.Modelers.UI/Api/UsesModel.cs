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
    public class UsesModel : IMetadataModel
    {
        public const string SpecializationType = "Uses";
        public const string SpecializationTypeId = "1011d2dc-9257-420e-a4a2-420fb828260f";
        protected readonly IAssociation _association;
        protected UsesSourceEndModel _sourceEnd;
        protected UsesTargetEndModel _targetEnd;

        public UsesModel(IAssociation association, string requiredType = SpecializationType)
        {
            if (!requiredType.Equals(association.SpecializationType, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception($"Cannot create a '{GetType().Name}' from association with specialization type '{association.SpecializationType}'. Must be of type '{SpecializationType}'");
            }
            _association = association;
        }

        public static UsesModel CreateFromEnd(IAssociationEnd associationEnd)
        {
            var association = new UsesModel(associationEnd.Association);
            return association;
        }

        public string Id => _association.Id;

        public UsesSourceEndModel SourceEnd => _sourceEnd ??= new UsesSourceEndModel(_association.SourceEnd, this);

        public UsesTargetEndModel TargetEnd => _targetEnd ??= new UsesTargetEndModel(_association.TargetEnd, this);

        public IAssociation InternalAssociation => _association;

        public override string ToString()
        {
            return _association.ToString();
        }

        public bool Equals(UsesModel other)
        {
            return Equals(_association, other?._association);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((UsesModel)obj);
        }

        public override int GetHashCode()
        {
            return (_association != null ? _association.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public class UsesSourceEndModel : UsesEndModel
    {
        public const string SpecializationTypeId = "c0a7e7c1-b366-4945-88fc-32c3a69ae6f7";
        public const string SpecializationType = "Uses Source End";

        public UsesSourceEndModel(IAssociationEnd associationEnd, UsesModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class UsesTargetEndModel : UsesEndModel, IInvokableModel
    {
        public const string SpecializationTypeId = "2771ef77-36e8-47ea-9012-301604f499f3";
        public const string SpecializationType = "Uses Target End";

        public UsesTargetEndModel(IAssociationEnd associationEnd, UsesModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class UsesEndModel : ITypeReference, IMetadataModel, IHasName, IHasStereotypes, IElementWrapper
    {
        protected readonly IAssociationEnd _associationEnd;
        private readonly UsesModel _association;

        public UsesEndModel(IAssociationEnd associationEnd, UsesModel association)
        {
            _associationEnd = associationEnd;
            _association = association;
        }

        public static UsesEndModel Create(IAssociationEnd associationEnd)
        {
            var association = new UsesModel(associationEnd.Association);
            return association.TargetEnd.Id == associationEnd.Id ? (UsesEndModel)association.TargetEnd : association.SourceEnd;
        }

        public string Id => _associationEnd.Id;
        public string SpecializationType => _associationEnd.SpecializationType;
        public string SpecializationTypeId => _associationEnd.SpecializationTypeId;
        public string Name => _associationEnd.Name;
        public UsesModel Association => _association;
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

        public UsesEndModel OtherEnd()
        {
            return this.Equals(_association.SourceEnd) ? (UsesEndModel)_association.TargetEnd : (UsesEndModel)_association.SourceEnd;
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

        public bool Equals(UsesEndModel other)
        {
            return Equals(_associationEnd, other._associationEnd);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((UsesEndModel)obj);
        }

        public override int GetHashCode()
        {
            return (_associationEnd != null ? _associationEnd.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public static class UsesEndModelExtensions
    {
        public static bool IsUsesEndModel(this ICanBeReferencedType type)
        {
            return IsUsesTargetEndModel(type) || IsUsesSourceEndModel(type);
        }

        public static UsesEndModel AsUsesEndModel(this ICanBeReferencedType type)
        {
            return (UsesEndModel)type.AsUsesTargetEndModel() ?? (UsesEndModel)type.AsUsesSourceEndModel();
        }

        public static bool IsUsesTargetEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == UsesTargetEndModel.SpecializationTypeId;
        }

        public static UsesTargetEndModel AsUsesTargetEndModel(this ICanBeReferencedType type)
        {
            return type.IsUsesTargetEndModel() ? new UsesModel(((IAssociationEnd)type).Association).TargetEnd : null;
        }

        public static bool IsUsesSourceEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == UsesSourceEndModel.SpecializationTypeId;
        }

        public static UsesSourceEndModel AsUsesSourceEndModel(this ICanBeReferencedType type)
        {
            return type.IsUsesSourceEndModel() ? new UsesModel(((IAssociationEnd)type).Association).SourceEnd : null;
        }
    }
}