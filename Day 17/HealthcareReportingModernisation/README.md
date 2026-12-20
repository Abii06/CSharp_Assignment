# Set 3 – Healthcare Reporting Modernisation

A .NET 10 / C# 14 learning project demonstrating four modern language features in a readable reporting module, a file-based CSV summary app, conversion to a project-based app, an AI-refactoring review, and a feature adoption record.

> Educational sample only. The CSV contains synthetic reporting data and is not suitable for clinical decisions or production healthcare processing.

## Contents

- `ReportingModule/` – refactored reporting code demonstrating four C# 14 features.
- `FileBasedApp/` – standalone C# file-based app and synthetic CSV input.
- `ConvertedFileApp/` – project-based equivalent of the file-based app.
- `Documentation/AI_REFACTORING_REVIEW.md` – accept/reject decisions for proposed AI refactoring changes.
- `Documentation/FEATURE_ADOPTION.md` – adopted and intentionally omitted feature table.

## Requirements

- .NET 10 SDK (10.0.100 or later).
- C# 14 compiler support.
- A terminal such as PowerShell.

Check the SDK:

```powershell
dotnet --version
```

## Task 1 – Reporting module and four C# 14 features

Open `ReportingModule/HealthcareReporting.csproj` in Visual Studio, or build it from the terminal:

```powershell
dotnet build .\ReportingModule\HealthcareReporting.csproj
```

Features demonstrated:

1. **Field keyword** – validates property values without an explicitly declared backing field.
2. **Extension members** – adds report-specific query members to `IEnumerable<ReportRecord>`.
3. **Collection expressions** – simplifies creation of arrays and lists.
4. **Partial constructors** – separates the constructor declaration and implementation across partial class files.

The justifications are in `Documentation/FEATURE_ADOPTION.md`.

## Task 2 – Run the file-based CSV app

Open a terminal in the `FileBasedApp` folder:

```powershell
cd .\FileBasedApp
dotnet run --file HealthcareCsvSummary.cs -- healthcare-reports.csv
```

Expected summary for the supplied synthetic CSV:

```text
HEALTHCARE REPORT SUMMARY
-------------------------
Total records: 5
Critical records: 2
Average wait (minutes): 19.0

Records by department:
- Cardiology: 1
- Emergency: 3
- Neurology: 1
```

### Limitations

- The example supports the supplied fixed header and a single-line CSV record format.
- It is not a complete RFC 4180 CSV implementation; quoted fields spanning multiple lines are not supported.
- It loads all records into memory, so it is not designed for very large files.
- Validation is limited to required columns, date parsing, and non-negative wait minutes.
- It does not connect to an EHR, validate clinical coding, enforce access control, or provide audit trails.
- It uses synthetic record codes only; never place real patient data in this sample.

## Task 3 – Convert the file-based app to a project

From the `FileBasedApp` folder, run:

```powershell
dotnet project convert HealthcareCsvSummary.cs --output ..\ConvertedFromFileApp
```

This creates a project-based app in the `ConvertedFromFileApp` output folder, including a `.csproj` and a copy of the source file. The original file remains in `FileBasedApp`.

Run the converted app:

```powershell
dotnet run --project ..\ConvertedFromFileApp\HealthcareCsvSummary.csproj -- healthcare-reports.csv
```

If your SDK's conversion command places the project under a different directory, use the generated `.csproj` path shown by the command. The included `ConvertedFileApp/` folder is a ready-to-open equivalent project for inspection and comparison.

## Task 4 – AI-generated refactoring review

Read `Documentation/AI_REFACTORING_REVIEW.md`. It records each suggested change, whether it was accepted or rejected, and the reason.

## Task 5 – Feature adoption documentation

Read `Documentation/FEATURE_ADOPTION.md` for the adopted-feature table and the features intentionally not adopted.

## Suggested verification

Run these commands from the project root:

```powershell
dotnet build .\ReportingModule\HealthcareReporting.csproj
dotnet build .\ConvertedFileApp\HealthcareCsvSummary.csproj
```

Then run the file-based app as shown above and compare its output with the expected summary.

## Project safety note

This is a teaching prototype. Real healthcare reporting requires approved data sources, privacy and security controls, access logging, clinical validation, robust CSV parsing, error handling, and appropriate governance.
