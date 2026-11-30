# Requirements traceability

Mappings follow the instructor companion template pp. 21–25. Passed means the named executable tests passed, not exhaustive proof of every rule. Evidence A = `evidence/automated/lab6-regression.trx` and `regression-tests.log`; individual test names locate results. See TestExecution.md for scope limitations.

| UC | BR | API | TC6 | Actual tests | Result | Evidence |
|---|---|---|---|---|---|---|
| UC-01 | 05–07,10,19 | 01 | U01,E07 | `FunctionalTests.TC6_U01_Catalog`; `EdgeCaseTests.TC6_E07a_Unreachable`; `EdgeCaseTests.TC6_E07b_ReachableFailure`; `EdgeCaseTests.TC6_E07c_LostAcknowledgement` | Passed (executed assertions) | A |
| UC-02 | 10,19 | 01 | U02 | `FunctionalTests.TC6_U02_Available` | Passed (executed assertions) | A |
| UC-03 | 08–11,14–16,19 | 10,13 | U03,E02,E03,E05,E07,E08 | `FunctionalTests.TC6_U03_SingleBorrowing`; `EdgeCaseTests.TC6_E02_LimitBoundaries`; `EdgeCaseTests.TC6_E03_ProtocolErrors`; `EdgeCaseTests.TC6_E05_StaleAndConflictingState`; `EdgeCaseTests.TC6_E07a_Unreachable`; `EdgeCaseTests.TC6_E07b_ReachableFailure`; `EdgeCaseTests.TC6_E07c_LostAcknowledgement`; `EdgeCaseTests.TC6_E08_FreshConnections` | Passed (executed assertions) | A |
| UC-04 | 14,19 | 14 | U04,U09 | `FunctionalTests.TC6_U04_ActiveBorrowings`; `FunctionalTests.TC6_U09_SearchAndOrdering` | Passed (executed assertions) | A |
| UC-05 | 10,13–14,19 | 12,13 | U05,U14,E08 | `FunctionalTests.TC6_U05_ReturnHistory`; `FunctionalTests.TC6_U14_Eligibility`; `EdgeCaseTests.TC6_E08_FreshConnections` | Passed (executed assertions) | A |
| UC-06 | 08–12,14–16,19 | 11 | U06,E02,E03,E04,E05,E07 | `FunctionalTests.TC6_U06_AtomicCheckout`; `EdgeCaseTests.TC6_E02_LimitBoundaries`; `EdgeCaseTests.TC6_E03_ProtocolErrors`; `EdgeCaseTests.TC6_E04_PostgreSqlRollback`; `EdgeCaseTests.TC6_E05_StaleAndConflictingState`; `EdgeCaseTests.TC6_E07a_Unreachable`; `EdgeCaseTests.TC6_E07b_ReachableFailure`; `EdgeCaseTests.TC6_E07c_LostAcknowledgement` | Passed (executed assertions) | A |
| UC-07 | 14,19 | 03,15 | U07 | `FunctionalTests.TC6_U07_StudentHistory` | Passed (executed assertions) | A |
| UC-08 | 14,19 | 07,16 | U08,U16 | `FunctionalTests.TC6_U08_EquipmentHistory`; `FunctionalTests.TC6_U16_UpdateEquipment` | Passed (executed assertions) | A |
| UC-09 | 17,19 | 14 | U09,E03 | `FunctionalTests.TC6_U09_SearchAndOrdering`; `EdgeCaseTests.TC6_E03_ProtocolErrors` | Passed (executed assertions) | A |
| UC-12 | 01–02,16,19 | 03,04 | U12,E01,E08 | `FunctionalTests.TC6_U12_RegisterStudent`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness`; `EdgeCaseTests.TC6_E08_FreshConnections` | Passed (executed assertions) | A |
| UC-13 | 01–03,14,16,19 | 02,03,05,15 | U13,E01,E06 | `FunctionalTests.TC6_U13_UpdateStudent`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness`; `EdgeCaseTests.TC6_E06_OptionalAndProtectedFields` | Passed (executed assertions) | A |
| UC-14 | 04,08,13–14,19 | 06,10,12 | U14 | `FunctionalTests.TC6_U14_Eligibility` | Passed (executed assertions) | A |
| UC-15 | 05–06,10,16,19 | 07,08 | U15,E01,E08 | `FunctionalTests.TC6_U15_RegisterEquipment`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness`; `EdgeCaseTests.TC6_E08_FreshConnections` | Passed (executed assertions) | A |
| UC-16 | 05–07,10,14,16,19 | 07,09,16 | U16,E01,E06 | `FunctionalTests.TC6_U16_UpdateEquipment`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness`; `EdgeCaseTests.TC6_E06_OptionalAndProtectedFields` | Passed (executed assertions) | A |

## API coverage check

| API | Template scenarios | Actual tests exercising contract or related flow | Result | Evidence |
|---|---|---|---|---|
| API-01 | U01,U02 | `FunctionalTests.TC6_U01_Catalog`; `FunctionalTests.TC6_U02_Available` | Passed (executed assertions) | A |
| API-02 | U13 | `FunctionalTests.TC6_U13_UpdateStudent` | Passed (executed assertions) | A |
| API-03 | U07,U12,U13 | `FunctionalTests.TC6_U07_StudentHistory`; `FunctionalTests.TC6_U12_RegisterStudent`; `FunctionalTests.TC6_U13_UpdateStudent` | Passed (executed assertions) | A |
| API-04 | U12,E01 | `FunctionalTests.TC6_U12_RegisterStudent`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness` | Passed (executed assertions) | A |
| API-05 | U13,E01,E06 | `FunctionalTests.TC6_U13_UpdateStudent`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness`; `EdgeCaseTests.TC6_E06_OptionalAndProtectedFields` | Passed (executed assertions) | A |
| API-06 | U14 | `FunctionalTests.TC6_U14_Eligibility` | Passed (executed assertions) | A |
| API-07 | U08,U15,U16 | `FunctionalTests.TC6_U08_EquipmentHistory`; `FunctionalTests.TC6_U15_RegisterEquipment`; `FunctionalTests.TC6_U16_UpdateEquipment` | Passed (executed assertions) | A |
| API-08 | U15,E01 | `FunctionalTests.TC6_U15_RegisterEquipment`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness` | Passed (executed assertions) | A |
| API-09 | U16,E01,E06 | `FunctionalTests.TC6_U16_UpdateEquipment`; `EdgeCaseTests.TC6_E01_NormalizedUniqueness`; `EdgeCaseTests.TC6_E06_OptionalAndProtectedFields` | Passed (executed assertions) | A |
| API-10 | U03,U14,E02,E03,E05,E07,E08 | `FunctionalTests.TC6_U03_SingleBorrowing`; `FunctionalTests.TC6_U14_Eligibility`; `EdgeCaseTests.TC6_E02_LimitBoundaries`; `EdgeCaseTests.TC6_E03_ProtocolErrors`; `EdgeCaseTests.TC6_E05_StaleAndConflictingState`; `EdgeCaseTests.TC6_E07a_Unreachable`; `EdgeCaseTests.TC6_E07b_ReachableFailure`; `EdgeCaseTests.TC6_E07c_LostAcknowledgement`; `EdgeCaseTests.TC6_E08_FreshConnections` | Passed (executed assertions) | A |
| API-11 | U06,E02,E03,E04,E05,E07 | `FunctionalTests.TC6_U06_AtomicCheckout`; `EdgeCaseTests.TC6_E02_LimitBoundaries`; `EdgeCaseTests.TC6_E03_ProtocolErrors`; `EdgeCaseTests.TC6_E04_PostgreSqlRollback`; `EdgeCaseTests.TC6_E05_StaleAndConflictingState`; `EdgeCaseTests.TC6_E07a_Unreachable`; `EdgeCaseTests.TC6_E07b_ReachableFailure`; `EdgeCaseTests.TC6_E07c_LostAcknowledgement` | Passed (executed assertions) | A |
| API-12 | U05,U14,E08 | `FunctionalTests.TC6_U05_ReturnHistory`; `FunctionalTests.TC6_U14_Eligibility`; `EdgeCaseTests.TC6_E08_FreshConnections` | Passed (executed assertions) | A |
| API-13 | U03,U05,E08 | `FunctionalTests.TC6_U03_SingleBorrowing`; `FunctionalTests.TC6_U05_ReturnHistory`; `EdgeCaseTests.TC6_E08_FreshConnections` | Passed (executed assertions) | A |
| API-14 | U04,U09,E03 | `FunctionalTests.TC6_U04_ActiveBorrowings`; `FunctionalTests.TC6_U09_SearchAndOrdering`; `EdgeCaseTests.TC6_E03_ProtocolErrors` | Passed (executed assertions) | A |
| API-15 | U07,U13 | `FunctionalTests.TC6_U07_StudentHistory`; `FunctionalTests.TC6_U13_UpdateStudent` | Passed (executed assertions) | A |
| API-16 | U08,U16 | `FunctionalTests.TC6_U08_EquipmentHistory`; `FunctionalTests.TC6_U16_UpdateEquipment` | Passed (executed assertions) | A |

Scenario mappings may include indirect related flows, not necessarily a direct request to every endpoint in each named test. All 16 operations published; live contract matches Lab 5. MA6-01 Failed (loading-feedback exception); MA6-02 Passed. E08 supervised restart evidence: screenshots 07, 10, 11, 13 and HTTP before/after/final restart JSON.
