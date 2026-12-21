# Project Context — `IS875digitizer`

**Repository:** `https://github.com/mdvaleed7/IS875digitizer`  
**Default Branch:** `codex/engineering-baseline` (`44aa713`, initialized empty baseline)  
**Purpose:** Future single source of truth for digitized, clause-traceable Indian Standard IS 875 (Parts 1–5) engineering tables and curves (dead load unit weights, occupancy live loads, wind `k1`/`k2`/`k3`/`Ka`/`Cpe`/`Cpi`/`Cf`/`Cfs` tables and figures, and load combination factors) published as machine-readable JSON/CSV datasets with automated spot-check validation suites for consumption across OptiStruct SEOS (`etabs-plugin`, `peb-gable-optimiser`, `continuous-beam-analyzer`, `OptiStruct.SEOS`).

## Current Baseline Status
- **Source Files:** 0 implemented digitization scripts or datasets.
- **Tests / CI:** None yet (will be required before merging the first digitized dataset).
- **Existing Partial Implementations Elsewhere in Portfolio:**
  - `etabs-plugin/src/EtabsWindAutomation/Is875CodeTables.cs` (IS 875 Part 3:2015 Tables 1–4, 33, Annex C, Figs. 4, 10–11).
  - `etabsloadssisgner/DeadLoadAssistant.cs` & `Is875LiveLoad.cs` (IS 875 Part 1 & Part 2 Table 1).
