# C# 14 Feature Adoption Table

| Feature | Adopted? | Location | Justification |
|---|---|---|---|
| `field` keyword | Yes | `ReportingModule/ReportRecord.cs` | Validates `Department` and `Severity` directly in property setters without declaring explicit backing fields. |
| Extension members | Yes | `ReportingModule/ReportRecordExtensions.cs` | Adds `CriticalCount` and `ForDepartment` reporting operations to `IEnumerable<ReportRecord>` using C# 14 extension blocks. |
| Collection expressions | Yes | `ReportingModule/ReportCollections.cs`, `ReportRepository.cs` | Simplifies array and list creation where the target type is known. |
| Partial constructors | Yes, for demonstration | `ReportService.cs`, `ReportService.Constructor.cs` | Splits the constructor declaration and implementation across partial type files. It is retained to demonstrate the requested language feature, though a conventional constructor is simpler for a small service. |
| Partial events | No | Not used | Partial constructors already satisfy the fourth feature option. Adding partial events would add no value to this reporting scenario. |

## Intentionally not adopted

- No unnecessary conversion of every collection operation to collection expressions.
- No broad extension-member API that hides business logic.
- No use of direct patient identifiers in sample data.
- No silent handling of malformed CSV records.
- No third-party CSV library in the small demonstration. A production importer should use a fully featured CSV parser and explicit schema validation.
- No claims that the prototype is suitable for production clinical reporting.

## Compatibility

The project targets .NET 10 and explicitly sets `LangVersion` to `14.0`. The `field` keyword, extension blocks, and partial constructors require a C# 14 compiler. Use a .NET 10 SDK (10.0.100 or later) and a compatible IDE/compiler.
