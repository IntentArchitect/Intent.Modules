### Version 4.2.0

- Improvement: `Enum` has moved from the old flat filled rectangle to the red accent card used by the Domain and User Interface designers, with its literals as compact rows. Red is the colour an `Enum` wore in the tree for years, and it is now the whole "type definition" family's hue. The card now ships with the module that owns the type, so an `Enum` looks the same on a Domain diagram, a Services diagram and anywhere else it is drawn. `Intent.Modelers.Domain` 3.14.0 and later no longer declare a visual for it.
- Improvement: The tree icons for `Enum` and its literals now match the icons drawn on the card.

### Version 4.1.4

- Fixed: The duplicate operation check ignored collections, value-type nullability and generic type arguments, so valid overloads such as `Create(ids: int[*])` and `Create(id: int)` were reported as duplicates.

### Version 4.1.3

- Improvement: Updated to use latest module builder and ensured that minimum client version matches that required for SDK.

### Version 4.1.2

- Fixed: Errors in `Display Text Function` scripts for Operations and Constructors.

### Version 4.1.1

- Improvement: Added Documentation topic regarding `Type Definitions`.

### Version 4.1.0

- Improvement: Updated icons.

### Version 4.0.0

- Improvement: Now contains general element types such as Attribute, Constructor, Operation and Parameter.

### Version 3.4.1

- Improvement: `GetFolderPath` no longer has a generic parameter type constraint on `IHasFolder` and will internally check to see if the model can be cast.

### Version 3.4.0

- Improvement: Updated Module from .NET Core 3.5 to .NET 8.

### Version 3.3.9

- Updated dependencies and supported client versions to prevent warnings when used with Intent Architect 4.x.

### Version 3.3.7

- New: Added similar extension methods (to the `string` one) to conveniently and safely verify other types.

### Version 3.3.6

- New: Added extension method to conveniently and safely verify whether a given Element is a `string` or TypeReference has a `string` reference.