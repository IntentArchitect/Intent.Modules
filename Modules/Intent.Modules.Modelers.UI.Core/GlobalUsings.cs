// Module Builder writes the trait interfaces it implements (IComponentModel, IUIElementModel) and
// Common Types models by short name, without a using for their namespaces. Common Types is aliased
// per type rather than imported so only the types actually needed are brought in.
global using Intent.Modules.Modelers.UI.Api;
global using ConstructorModel = Intent.Modules.Common.Types.Api.ConstructorModel;
