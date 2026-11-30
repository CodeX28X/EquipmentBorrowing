# Test execution — 2026-11-30

Observed: functional 14/14, edge 12/12, combined 26/26, original 90/90; exit 0 for combined and original. 116 distinct executable cases passed. E02 and E07 expand to three cases each. No skipped or failed automated cases reported in final runs.

| TC6 | Actual method(s) | Expected | Observed | Status | Defect/correction/retest | Evidence |
|---|---|---|---|---|---|---|
| U01 | `FunctionalTests.TC6_U01_Catalog` | Catalog identities, names, availability and empty list | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U02 | `FunctionalTests.TC6_U02_Available` | Available IDs and empty filtered list | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U03 | `FunctionalTests.TC6_U03_SingleBorrowing` | 201, Location, dates, active row and availability | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U04 | `FunctionalTests.TC6_U04_ActiveBorrowings` | Three active rows, returned excluded | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U05 | `FunctionalTests.TC6_U05_ReturnHistory` | Return same identity; repeat 409 unchanged | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U06 | `FunctionalTests.TC6_U06_AtomicCheckout` | Two distinct persisted rows, both unavailable | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U07 | `FunctionalTests.TC6_U07_StudentHistory` | Active/returned history, empty and missing | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U08 | `FunctionalTests.TC6_U08_EquipmentHistory` | Equipment history, empty and missing | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U09 | `FunctionalTests.TC6_U09_SearchAndOrdering` | Case-insensitive search, filters, both sorts/directions, tie-break | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U12 | `FunctionalTests.TC6_U12_RegisterStudent` | Generated student ID, default eligibility, persisted fields | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U13 | `FunctionalTests.TC6_U13_UpdateStudent` | Search/edit stable ID and history | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U14 | `FunctionalTests.TC6_U14_Eligibility` | Restrict, reject issue, allow return, restore and issue | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U15 | `FunctionalTests.TC6_U15_RegisterEquipment` | Generated equipment ID, available, duplicate rejected | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| U16 | `FunctionalTests.TC6_U16_UpdateEquipment` | Descriptive edit stable identity and availability | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E01 | `EdgeCaseTests.TC6_E01_NormalizedUniqueness` | Normalized duplicate create/update and direct DB rejection | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E02 | `EdgeCaseTests.TC6_E02_LimitBoundaries` | Three independent limit boundaries | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E03 | `EdgeCaseTests.TC6_E03_ProtocolErrors` | Invalid payloads, dates, missing references, route/method, conflicts; unchanged state | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E04 | `EdgeCaseTests.TC6_E04_PostgreSqlRollback` | Second insert fault reached; safe 500; identical state | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E05 | `EdgeCaseTests.TC6_E05_StaleAndConflictingState` | Stale availability, duplicate active and FK rejection | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E06 | `EdgeCaseTests.TC6_E06_OptionalAndProtectedFields` | Optional null, required/protected fields, duplicate updates | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E07 | `EdgeCaseTests.TC6_E07a_Unreachable`; `EdgeCaseTests.TC6_E07b_ReachableFailure`; `EdgeCaseTests.TC6_E07c_LostAcknowledgement` | Transport no response, real safe 500, lost acknowledgement; one call and DB readback | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |
| E08 | `EdgeCaseTests.TC6_E08_FreshConnections` | Fresh reads after create/checkout/return; actual restart separately | Assertions satisfied in combined run | Passed | Infrastructure corrections D01/D02; combined retest passed | automated/lab6-regression.trx; regression-tests.log |

| Manual ID | Method | Expected | Observed | Status | Defect / retest | Evidence |
|---|---|---|---|---|---|---|
| MA6-01 | Supervised lock, outage, retry, restart | Responsive, loading, understandable error, no unintended writes | Responsive and disabled controls; stale error message while pending; ST-901 count 0; recovered without desktop restart | Failed (loading feedback criterion; other observed checks passed) | D04 unresolved; no source fix or retest | manual/08,09,10,10a,14 PNGs |
| MA6-02 | Independent API, external POST, desktop refresh, SQL and source inspection | Independent operation, consistent contract, persisted change | 201 ST-900 ID 6; UI and DB agree; 16 operations; semantic comparison exit 0; direct reference Application only | Passed | D03 corrected; manual checks repeated | manual/01–06 PNGs; http/openapi-comparison.log; external-student-created.json |

E08 external restart: borrowing 5, student 6, equipment 2; first restart active and unavailable; return then second restart Returned, actual 2026-11-30 and available; independent SQL agrees. Evidence manual/07,10,11,13 and http/final-restart-borrowing.json, final-restart-equipment.json.

Scope caveats: E07a/c controlled transport doubles do not reproduce physical commit-protocol interruption; E07b forwards through real HTTP pipeline and PostgreSQL. Static published OpenAPI equality does not independently prove every schema matches runtime. U02 empty condition is created by setting all equipment unavailable; not a business operation. Manual ST-500 added before ST-900; fixture not pristine thereafter. ST-901 absence verified, not a complete before/after database snapshot for MA6-01. All 11 compiler and analyzer warnings were corrected. The final non-incremental build succeeded with zero warnings and zero errors. No claim of exhaustive assertion coverage or instructor grade.

## Final post-cleanup verification — November 30, 2026

- Build: all eight projects succeeded.
- Compiler and analyzer warnings: 0.
- Compilation errors: 0.
- Build exit code: 0.
- Original regression: 90/90 passed.
- Lab 6 regression: 26/26 passed.
- Combined result: 116/116 passed.
- Failed or skipped tests: 0.
- Original suite duration: 4.2735 seconds.
- Lab 6 suite duration: 17.6821 seconds.

Evidence:
- evidence/automated/final-build.log
- evidence/automated/final-solution-regression.log
