# Defect and correction log

| ID | Affected scope | Expected vs observed / layer | Correction | Retest / evidence |
|---|---|---|---|---|
| D01 | All TC6 / setup | Local host incorrectly rejected by PowerShell parser | Explicit .NET setter/getter and host aliases; preserve local guard | Configuration succeeded; 26/26 regression |
| D02 | All TC6 / build | MSB3277 EF Core/Relational 10.0.4 vs 10.0.12 | Align Core, Design, Relational to 10.0.12 in Infrastructure | Build no dependency conflicts; 26 new + 90 original passed |
| D03 | MA6-02, E08 / configuration | API initially returned development records, not fixture | Stop API; dot-source dedicated acceptance config; verify name and seed; restart | Correct fixture, external registration and restart evidence 01–13 |
| D04 (DEF-L6-004) | MA6-01, BR18–19 / desktop UI | Pending request disables controls but retains stale error text instead of clear loading message | Deferred; no production change | Responsive interaction and successful completion observed; explicit feedback remains unresolved; manual/14-delayed-response-loading.png |
| D05 | E08 manual / request preparation | Initial POST borrowing returned 400; original payload unavailable | Resolve IDs separately, cast ints, inspect JSON | 201 borrowing 5, fresh DB and two restarts; http/before-restart-borrowing.json, manual/07,13 |

D01/D02 changes included in c63d3e5. D03/D05 are environment/request issues, not confirmed application defects. D04 is unresolved; no fabricated correction. Interactive standalone else error occurred after successful comparison; no application defect. No additional source edits made in documentation phase.

## Final quality corrections

| Issue | Root cause | Correction | Retest result | Status |
|---|---|---|---|---|
| MSB3026, MSB3027, MSB3021 | Running desktop process locked compiled DLLs | Stop desktop and API before rebuilding | Fresh build succeeded | Resolved |
| xUnit2031 (9 warnings) | Filtering before Assert.Single | Use predicate overload | All 116 tests passed | Resolved |
| xUnit2004 (1 warning) | Boolean equality assertion | Use Assert.True | All 116 tests passed | Resolved |
| CS9107 (1 warning) | Redundant output helper capture | Share protected output helper | All 116 tests passed | Resolved |

Final build: zero warnings and zero errors.

Evidence: evidence/automated/final-build.log and
evidence/automated/final-solution-regression.log.

DEF-L6-004 remains unresolved and is disclosed in the
manual acceptance report. No production behavior was
changed during warning cleanup.
