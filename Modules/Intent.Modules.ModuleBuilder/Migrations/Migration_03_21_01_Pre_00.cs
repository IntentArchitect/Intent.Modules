using Intent.Persistence.V2;
using Intent.Plugins;
using Intent.RoslynWeaver.Attributes;

[assembly: DefaultIntentManaged(Mode.Merge)]
[assembly: IntentTemplate("Intent.ModuleBuilder.Templates.Migrations.OnVersionMigration", Version = "1.0")]

namespace Intent.Modules.ModuleBuilder.Migrations
{
    /// <summary>
    /// Re-runs the 3.21.0-pre.0 Anchor Points conversion. In 3.21.0 that migration failed on every client, so an
    /// application that took 3.21.0 anyway still has its Anchor Points under the original id and will not run it
    /// again. The conversion only acts on that original id, so applications it already converted are untouched.
    /// </summary>
    public class Migration_03_21_01_Pre_00 : IModuleMigration
    {
        private readonly IPersistenceLoader _persistenceLoader;

        public Migration_03_21_01_Pre_00(IPersistenceLoader persistenceLoader)
        {
            _persistenceLoader = persistenceLoader;
        }

        [IntentFully]
        public string ModuleId => "Intent.ModuleBuilder";
        [IntentFully]
        public string ModuleVersion => "3.21.1-pre.0";

        public void Up()
        {
            Migration_03_21_00_Pre_00.ConvertAnchorPoints(_persistenceLoader.LoadCurrentApplication());
        }

        public void Down()
        {
        }
    }
}
