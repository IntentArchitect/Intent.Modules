using Intent.Modules.Common.VisualStudio;

namespace Intent.Modules.ModuleBuilder
{
    public static class IntentNugetPackages
    {
        // Keep these in step with the packages the designer modules' API assemblies reference (for example
        // Intent.Modules.Modelers.Domain), otherwise a freshly scaffolded module fails to restore with NU1605.
        // Intent.Modules.Common 3.11.x depends on Intent.SoftwareFactory.SDK 3.14.0-pre.0 and Intent.Persistence.SDK 1.0.3;
        // SDK 3.14.0 needs Intent Architect 5.0.0 or later.
        public static NugetPackageInfo IntentSdk = new("Intent.SoftwareFactory.SDK", "3.14.0");
        public static NugetPackageInfo IntentPersistenceSdk = new("Intent.Persistence.SDK", "1.0.3");

        public static NugetPackageInfo IntentPackager = new NugetPackageInfo("Intent.Packager", "3.6.2")
            .SpecifyAssetsBehaviour(new[] { "all" }, new[] { "runtime", "build", "native", "contentfiles", "analyzers", "buildtransitive" });

        public static NugetPackageInfo IntentModulesCommon = new("Intent.Modules.Common", "3.11.11");
        public static NugetPackageInfo IntentModulesCommonTypes = new("Intent.Modules.Common.Types", "4.2.0");
    }
}
