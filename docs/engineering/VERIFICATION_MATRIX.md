# Engineering Verification Matrix — `IS875digitizer`

**Last Verified:** 2026-12-21 (`codex/engineering-baseline`, 7/7 xUnit `.NET 8` spot-check tests PASS)

| ID | Table / Clause | Authoritative Source | Implementation | Independent Benchmark & Expected | Tolerance | Status |
|---|---|---|---|---|---|---|
| D875-01 | `k1`, `k2`, `k4`, `Ka` & `DesignWindPressure` (`0.7*pz` floor) | IS 875 (Part 3):2015 (Amd 2) Tables 1, 2, 4, Cl. 6.3.4, 7.2 | `data/is875_part3_2015.json`, `src-dotnet/IS875.Core/Is875Part3.cs` | Table 1/2 anchors, monotonic height profiles across Categories 1–4, IITK-GSDMA Ex. 4 `Ka(51.76 m²) = 0.8643`, `0.7*pz` floor at `Kd=0.9, Ka=0.8, Kc=0.9` | `1e-4` | **PASS (CI Verified)** (`src-dotnet/IS875.Tests/IS875.Tests.cs`) |
| D875-02 | Rectangular clad building wall `Cpe` | IS 875 (Part 3):2015 Table 5 (Cl. 7.3.3.1) | `data/is875_part3_2015.json`, `Is875Part3.GetWallCpe()` | Exact anchor checks for `h/w=0.4, l/w=2.0 (0°)` and `h/w=1.0, l/w=2.5 (90°)` | Exact | **PASS (CI Verified)** (`src-dotnet/IS875.Tests/IS875.Tests.cs`) |
| D875-03 | Pitched / duopitch roof `Cpe` interpolation | IS 875 (Part 3):2015 Table 6 (Cl. 7.3.3.2) | `data/is875_part3_2015.json`, `Is875Part3.GetPitchedRoofCpe()` | Exact 5° & 10° anchors and 7.5° midpoint interpolation (`EF=-1.05, GH=-0.4, FH=-0.5`) + `h/w >= 6` rejection | `1e-6` | **PASS (CI Verified)** (`src-dotnet/IS875.Tests/IS875.Tests.cs`) |
