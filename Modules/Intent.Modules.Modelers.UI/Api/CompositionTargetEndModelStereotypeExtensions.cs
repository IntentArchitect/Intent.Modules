using System;
using System.Collections.Generic;
using System.Linq;
using Intent.Metadata.Models;
using Intent.Modules.Common;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Api.ApiElementModelExtensions", Version = "1.0")]

namespace Intent.Modelers.UI.Api
{
    public static class CompositionTargetEndModelStereotypeExtensions
    {
        public static Entry GetEntry(this CompositionTargetEndModel model)
        {
            var stereotype = model.GetStereotype(Entry.DefinitionId);
            return stereotype != null ? new Entry(stereotype) : null;
        }


        public static bool HasEntry(this CompositionTargetEndModel model)
        {
            return model.HasStereotype(Entry.DefinitionId);
        }

        public static bool TryGetEntry(this CompositionTargetEndModel model, out Entry stereotype)
        {
            if (!HasEntry(model))
            {
                stereotype = null;
                return false;
            }

            stereotype = new Entry(model.GetStereotype(Entry.DefinitionId));
            return true;
        }

        public class Entry
        {
            private IStereotype _stereotype;
            public const string DefinitionId = "b6744aa9-3f33-4083-9ee5-6d145b5b4237";

            public Entry(IStereotype stereotype)
            {
                _stereotype = stereotype;
            }

            public string Name => _stereotype.Name;

            public string Label()
            {
                return _stereotype.GetProperty<string>("Label");
            }

            public string Icon()
            {
                return _stereotype.GetProperty<string>("Icon");
            }

            public string Shortcut()
            {
                return _stereotype.GetProperty<string>("Shortcut");
            }

            public string Key()
            {
                return _stereotype.GetProperty<string>("Key");
            }

        }

    }
}