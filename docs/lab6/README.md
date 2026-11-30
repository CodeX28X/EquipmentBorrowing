# Lab 6 reproduction

From repository root in PowerShell, configure User-scoped `EQUIPMENTBORROWING_CONNECTION_STRING` privately with local PostgreSQL credentials and database creation privileges. Never print or commit it. Existing original suite also needs `EQUIPMENTBORROWING_TEST_CONNECTION_STRING` and `EQUIPMENTBORROWING_A06_CONNECTION_STRING` pointing to dedicated local test DBs.

```powershell
. .\scripts\lab6\Use-Lab6TestDatabase.ps1
dotnet build --nologo
dotnet test .\tests\EquipmentBorrowing.Lab6.Tests --no-build
dotnet test .\tests\EquipmentBorrowing.Tests --no-build
```

Automated fixture resets only the exact guarded Lab 6 test database. Manual: dot-source Use-Lab6AcceptanceDatabase.ps1, verify database name, apply `dotnet ef database update --project src/EquipmentBorrowing.Infrastructure --startup-project src/EquipmentBorrowing.Api`; run scripts/lab6/reset.sql only in acceptance database. Do not reset after evidence capture. Run `dotnet run --project src/EquipmentBorrowing.Api --no-build --no-launch-profile --urls http://localhost:5080` in configured terminal. Run desktop independently with `dotnet run --project src/EquipmentBorrowing.Desktop --no-build`. See ManualAcceptance.md for observations and TestPlan.md for fixtures.

Baseline `lab5-submitted` (0f5dcad); final reference `lab6-submitted` to be created after final review. Pair members submit individually with both names and IDs privately. See Traceability.md, TestExecution.md, DefectLog.md, EvidenceIndex.md.

Results: 26 new + 90 original tests passed; MA6-02 passed; MA6-01 failed explicit loading feedback criterion, core behavior passed. No coverage percentage claimed.
