using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiAssociationModel", Version = "1.0")]

namespace Intent.Modelers.Types.Api
{
    [IntentManaged(Mode.Fully, Signature = Mode.Fully)]
    public class ImplementsModel : IMetadataModel
    {
        public const string SpecializationType = "Implements";
        public const string SpecializationTypeId = "cb45ae41-3f38-49f9-a7ed-b451cf287a90";
        protected readonly IAssociation _association;
        protected ImplementsSourceEndModel _sourceEnd;
        protected ImplementsTargetEndModel _targetEnd;

        public ImplementsModel(IAssociation association, string requiredType = SpecializationType)
        {
            if (!requiredType.Equals(association.SpecializationType, StringComparison.InvariantCultureIgnoreCase))
            {
                throw new Exception($"Cannot create a '{GetType().Name}' from association with specialization type '{association.SpecializationType}'. Must be of type '{SpecializationType}'");
            }
            _association = association;
        }

        public static ImplementsModel CreateFromEnd(IAssociationEnd associationEnd)
        {
            var association = new ImplementsModel(associationEnd.Association);
            return association;
        }

        public string Id => _association.Id;

        public ImplementsSourceEndModel SourceEnd => _sourceEnd ??= new ImplementsSourceEndModel(_association.SourceEnd, this);

        public ImplementsTargetEndModel TargetEnd => _targetEnd ??= new ImplementsTargetEndModel(_association.TargetEnd, this);

        public IAssociation InternalAssociation => _association;

        public override string ToString()
        {
            return _association.ToString();
        }

        public bool Equals(ImplementsModel other)
        {
            return Equals(_association, other?._association);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((ImplementsModel)obj);
        }

        public override int GetHashCode()
        {
            return (_association != null ? _association.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public class ImplementsSourceEndModel : ImplementsEndModel
    {
        public const string SpecializationTypeId = "2a5be755-2ff1-4e30-a3c8-3e52f144cd47";
        public const string SpecializationType = "Implements Source End";

        public ImplementsSourceEndModel(IAssociationEnd associationEnd, ImplementsModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class ImplementsTargetEndModel : ImplementsEndModel
    {
        public const string SpecializationTypeId = "f005f06e-2374-4a0f-9ebb-3cfdb22d7f6d";
        public const string SpecializationType = "Implements Target End";

        public ImplementsTargetEndModel(IAssociationEnd associationEnd, ImplementsModel association) : base(associationEnd, association)
        {
        }
    }

    [IntentManaged(Mode.Fully)]
    public class ImplementsEndModel : ITypeReference, IMetadataModel, IHasName, IHasStereotypes, IElementWrapper
    {
        protected readonly IAssociationEnd _associationEnd;
        private readonly ImplementsModel _association;

        public ImplementsEndModel(IAssociationEnd associationEnd, ImplementsModel association)
        {
            _associationEnd = associationEnd;
            _association = association;
        }

        public static ImplementsEndModel Create(IAssociationEnd associationEnd)
        {
            var association = new ImplementsModel(associationEnd.Association);
            return association.TargetEnd.Id == associationEnd.Id ? (ImplementsEndModel)association.TargetEnd : association.SourceEnd;
        }

        public string Id => _associationEnd.Id;
        public string SpecializationType => _associationEnd.SpecializationType;
        public string SpecializationTypeId => _associationEnd.SpecializationTypeId;
        public string Name => _associationEnd.Name;
        public ImplementsModel Association => _association;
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

        public ImplementsEndModel OtherEnd()
        {
            return this.Equals(_association.SourceEnd) ? (ImplementsEndModel)_association.TargetEnd : (ImplementsEndModel)_association.SourceEnd;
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

        public bool Equals(ImplementsEndModel other)
        {
            return Equals(_associationEnd, other._associationEnd);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((ImplementsEndModel)obj);
        }

        public override int GetHashCode()
        {
            return (_associationEnd != null ? _associationEnd.GetHashCode() : 0);
        }
    }

    [IntentManaged(Mode.Fully)]
    public static class ImplementsEndModelExtensions
    {
        public static bool IsImplementsEndModel(this ICanBeReferencedType type)
        {
            return IsImplementsTargetEndModel(type) || IsImplementsSourceEndModel(type);
        }

        public static ImplementsEndModel AsImplementsEndModel(this ICanBeReferencedType type)
        {
            return (ImplementsEndModel)type.AsImplementsTargetEndModel() ?? (ImplementsEndModel)type.AsImplementsSourceEndModel();
        }

        public static bool IsImplementsTargetEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == ImplementsTargetEndModel.SpecializationTypeId;
        }

        public static ImplementsTargetEndModel AsImplementsTargetEndModel(this ICanBeReferencedType type)
        {
            return type.IsImplementsTargetEndModel() ? new ImplementsModel(((IAssociationEnd)type).Association).TargetEnd : null;
        }

        public static bool IsImplementsSourceEndModel(this ICanBeReferencedType type)
        {
            return type != null && type is IAssociationEnd associationEnd && associationEnd.SpecializationTypeId == ImplementsSourceEndModel.SpecializationTypeId;
        }

        public static ImplementsSourceEndModel AsImplementsSourceEndModel(this ICanBeReferencedType type)
        {
            return type.IsImplementsSourceEndModel() ? new ImplementsModel(((IAssociationEnd)type).Association).SourceEnd : null;
        }
    }
}