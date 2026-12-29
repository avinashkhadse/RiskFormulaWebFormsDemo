# RiskFormulaWebFormsDemo

A legacy ASP.NET WebForms (.NET Framework 4.7.2) application for calculating adjusted Decimal and American odds using a percentage risk formula.

## Actual Pages & Formula
- `OddsCalculator.aspx` / `OddsCalculator.aspx.cs` (`VaryOddsWithRiskFormula.OddsCalculator1`) and `OddsCalculatorOld.aspx`:
  - **Inputs**: Either Decimal odds (`txtDecimal`) or American odds (`txtAmerican`), a percentage (`txtPercent`), and direction (`+` or `-` via `rblDirection`).
  - **Formula (`ApplyPercentage`)**: Converts American odds to Decimal (`AmericanToDecimal`) if needed, applies `factor = 1 ± (|perc| / 100.0)` to `1 + (100 / ((100 / (price - 1)) * factor))` (clamped to a minimum of `1.01`), and outputs both updated Decimal and American (`DecimalToAmerican`) odds.
- `Default.aspx`, `About.aspx`, `Contact.aspx`

## Tech Stack
- .NET Framework 4.7.2
- ASP.NET WebForms (`packages.config`)

## How to Use
1. Restore NuGet packages (`nuget.exe restore VaryOddsWithRiskFormula.sln`, or open in Visual Studio with NuGet Package Restore enabled).
2. Build with MSBuild or Visual Studio (required to copy `bin\roslyn\csc.exe` for WebForms runtime).

## When Not to Use
- Legacy WebForms reference only; not intended for new cross-platform .NET 8+ deployments. Verify NuGet restore and IIS Express runtime locally before running.

## Sanitized Demo Notice
`packages/`, `bin/`, and `obj/` were excluded from this repository.
