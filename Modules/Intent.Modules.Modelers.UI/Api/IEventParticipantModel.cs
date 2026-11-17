using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiTraitModel", Version = "1.0")]

namespace Intent.Modules.Modelers.UI.Api
{
    /// <summary>
    /// An element that can publish or subscribe to an App Event (a Layout, Page, Dialog, Component, Store, View Model, UI Service, Utility, Behaviour, or a framework module's equivalent).
    /// </summary>
    public interface IEventParticipantModel : IElementWrapper, IMetadataModel
    {
    }
}