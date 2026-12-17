# ODC Common Utilities

Reusable JSON and common utility functions for OutSystems Developer Cloud (ODC), implemented with C# and the OutSystems External Libraries SDK.

## Projects
- `ODCCommonUtilities.External`: ODC external library implementation.
- `ODCCommonUtilities.Tests`: unit tests for the engine and public methods.

## JSON path convention
Navigation and transformation actions use RFC 6901 JSON Pointer, not JSONPath.
Examples:
- `/customer/name`
- `/orders/0/id`
- `/a~1b` addresses a property named `a/b`.

The empty pointer addresses the root document for `GetJSONProperty` and `SetJSONProperty`. Removing the root is not supported.

## Merge policy
`MergeJSON` recursively merges objects. The second document takes precedence for conflicting scalar values and replaces arrays.

## Build
Install the .NET 10 SDK, then run:
```powershell
dotnet restore
dotnet build -c Release
dotnet test -c Release
```

## ODC packaging
Follow the current OutSystems External Libraries SDK documentation. Publish the external project and ZIP the contents of its publish directory at the ZIP root. Upload the ZIP to ODC Portal, create/publish the external library, test it in a consumer app, and release it.

## Important release checklist
- Confirm the SDK package version supported by your tenant.
- Test on the ODC external logic runtime.
- Review payload and execution limits.
- Decide and document duplicate JSON property handling.
- Add authorization/business validation in the consuming application; this library does not provide application authorization.
- Review license obligations for all dependencies.
- Keep source code in version control.
