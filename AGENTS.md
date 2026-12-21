# `IS875digitizer` — Permanent Engineering & Development Standards (Pure C# / .NET 8)

Read [`docs/engineering/PROJECT_CONTEXT.md`](docs/engineering/PROJECT_CONTEXT.md), [`docs/engineering/VERIFICATION_MATRIX.md`](docs/engineering/VERIFICATION_MATRIX.md), and [`docs/engineering/ROADMAP.md`](docs/engineering/ROADMAP.md) before adding code or digitized datasets.

## 1. Repository Role & Architecture
- **Role:** Pure **C# (.NET 8)** library (`src-dotnet/IS875.Core`) and versioned machine-readable JSON dataset (`data/is875_part3_2015.json`) providing verified IS 875 (Parts 1–5) engineering tables and interpolation routines across the OptiStruct SEOS ecosystem.
- **Solution:** `src-dotnet/IS875.sln` (`IS875.Core`, `IS875.Tests`).

## 2. Mandatory Digitization Accuracy & Traceability Rules
- **No Invented Code Values:** Every digitized table, curve breakpoint, or interpolation rule MUST cite the exact IS 875 Part, edition year, amendment number, clause/table/figure number, and units.
- **Dual-Verification Requirement:** Digitized values MUST include an independent xUnit spot-check test suite (`IS875.Tests`) verifying exact anchor points, monotonic interpolation behavior, boundary clamping, and dimensional units before consumption by downstream C# applications and plugins.
- **Schema Consistency:** Keep `data/is875_part3_2015.json` versioned with explicit metadata (`standard`, `edition`, `amendment`, `clause`, `units`, `verification_status`) as the single source of truth.
- **Copyright / Proprietary Rules:** Never commit copyrighted full BIS PDF standards; commit only structured engineering lookup tables, interpolation logic, and test fixtures with clause citations.

## 3. Mandatory Build & Test Gate
```powershell
dotnet test src-dotnet/IS875.sln -c Release --nologo
```
- Default branch: `main`. Never claim a table is verified without passing xUnit spot-checks recorded in `docs/engineering/VERIFICATION_MATRIX.md`.
