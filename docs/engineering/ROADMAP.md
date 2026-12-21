# Implementation Roadmap — `IS875digitizer`

## Phase 1 (Current Baseline)
- Establish permanent `AGENTS.md`, `PROJECT_CONTEXT.md`, `VERIFICATION_MATRIX.md`, and `ROADMAP.md`.

## Phase 2 — Schema & IS 875 Part 3:2015 Wind Dataset
1. Define versioned JSON schema (`schemas/is875_table.schema.json`) carrying `standard`, `part`, `edition`, `amendment`, `clause_or_table`, `units`, `interpolation_rule`, `clamp_rule`, and `spot_checks`.
2. Export and cross-verify existing IS 875 Part 3:2015 tables (`k1`, `k2`, `Ka`, `Cfs`, `Cf`) against `etabs-plugin/src/EtabsWindAutomation/Is875CodeTables.cs` and authoritative BIS tables.
3. Add IS 875 Part 3:2015 Table 5 / Table 6 external pressure coefficients (`Cpe`) for rectangular walls and gable/mono-slope roofs (removing placeholder `Cpe` values currently flagged in `peb-gable-optimiser`).
4. Add Python + GitHub Actions CI verifying every table anchor point, monotonicity, and boundary clamping.

## Phase 3 — IS 875 Parts 1 & 2 Datasets & Multi-Language Export
1. Consolidate IS 875 Part 1 unit weights (`DeadLoadAssistant.cs`) and Part 2 Table 1 live loads (`Is875LiveLoad.cs`) into shared JSON datasets.
2. Publish versioned release artifacts consumable by C# (`OptiStruct.SEOS`, `etabs-plugin`), Python (`peb-gable-optimiser`), and TypeScript (`continuous-beam-analyzer`).
