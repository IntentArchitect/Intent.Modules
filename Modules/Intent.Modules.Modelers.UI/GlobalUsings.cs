// Module Builder generates the trait interfaces (IUIElementModel, IServiceCallerModel, ...) into
// Intent.Modules.Modelers.UI.Api while the element models live in Intent.Modelers.UI.Api, and it
// doesn't add a using for either namespace, or for Common Types (ParameterModel, EnumModel), to the
// models it generates. These global usings let the generated models compile without hand edits.
global using Intent.Modules.Common.Types.Api;
global using Intent.Modules.Modelers.UI.Api;
