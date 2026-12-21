# IS875digitizer (Pure C# / .NET 8)

Machine-readable, spot-check-verified **IS 875 (Part 3):2015 (incl. Amendment 2)** engineering lookup tables (`data/is875_part3_2015.json`) and native **C# (.NET 8)** interpolation library (`src-dotnet/IS875.Core`) for the OptiStruct SEOS ecosystem.

## Included Datasets (`data/is875_part3_2015.json`)
- **Table 1 (`k1`)** — Risk coefficient (`general_50yr`, `temporary_5yr`, `low_hazard_25yr`, `important_100yr`)
- **Table 2 (`k2`)** — Terrain & height factor (Categories 1–4, 10 m–500 m, clamped at endpoints)
- **Cl. 6.3.4 (`k4`)** — Cyclonic region importance factor (`1.30`, `1.15`, `1.00`)
- **Table 4 (`Ka`)** — Area averaging factor (`10 → 1.0`, `25 → 0.9`, `100 → 0.8`)
- **Cl. 7.3.2 (`Cpi`)** — Internal pressure coefficients (`±0.2`, `±0.5`, `±0.7`)
- **Table 5 (`Cpe` Walls)** — Rectangular clad building wall external pressure coefficients (`0°`, `90°`, faces A/B/C/D)
- **Table 6 (`Cpe` Pitched Roofs)** — Duopitch roof external pressure coefficients (all `h/w` bands, `0°`–`60°`, faces EF/GH/EG/FH)

## Native C# (.NET 8) Library (`src-dotnet/IS875.sln`)
`IS875.Core` consumes `data/is875_part3_2015.json` directly as a single source of truth so C# desktop applications and CSI plugins (`etabs-plugin`, `etabsloadssisgner`, `foundationplugin`, `PebOptimiser`, `ETABS-mcp`) can evaluate IS 875 (Part 3):2015 `k1`, `k2`, `k4`, `Ka`, `Cpi`, wall `Cpe` (Table 5), pitched roof `Cpe` (Table 6), and `DesignWindPressure` (with the `0.7 * pz` Cl. 7.2 floor) natively.

## Build & Verification
```powershell
dotnet test src-dotnet/IS875.sln -c Release --nologo
```
