using System.Linq;
using Intent.Metadata.Models;

namespace Intent.Modelers.UI.Api
{
    /// <summary>
    /// Typed accessors for the mappings on Call Service Operation Action's target end.
    /// Module Builder doesn't generate mapping accessors for an association end, so they're written
    /// by hand, with the same names and mapping type ids Intent.Modelers.UI 1.x had.
    /// </summary>
    public static class CallServiceOperationActionMappingExtensions
    {
        /// <summary>The "Map Invocation" mapping's type id.</summary>
        public const string MapInvocationMappingTypeId = "e4a4111b-cf13-4efe-8a5d-fea9457ac8ad";

        /// <summary>The "Map Response" mapping's type id.</summary>
        public const string MapResponseMappingTypeId = "e60890c6-7ce7-47be-a0da-dff82b8adc02";

        /// <summary>The mapping from the calling Component Operation to the service request, if any.</summary>
        public static IElementToElementMapping GetMapInvocationMapping(this CallServiceOperationActionTargetEndModel model)
        {
            return model.InternalAssociationEnd.Mappings.SingleOrDefault(x => x.TypeId == MapInvocationMappingTypeId);
        }

        /// <summary>The mapping from the service response to the component's properties, if any.</summary>
        public static IElementToElementMapping GetMapResponseMapping(this CallServiceOperationActionTargetEndModel model)
        {
            return model.InternalAssociationEnd.Mappings.SingleOrDefault(x => x.TypeId == MapResponseMappingTypeId);
        }
    }
}
