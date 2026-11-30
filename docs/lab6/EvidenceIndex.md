# Evidence index

Paths relative to docs/lab6. Actual local evidence must remain in repository; this package does not replace it.

| File | Purpose |
|---|---|
| evidence/manual/01-independent-api.png | independent api |
| evidence/manual/02-equipment-catalog.png | equipment catalog |
| evidence/manual/03-student-eligibility.png | student eligibility |
| evidence/manual/04-active-borrowings.png | active borrowings |
| evidence/manual/05-external-api-synchronization.png | external api synchronization |
| evidence/manual/06-postgresql-external-student.png | postgresql external student |
| evidence/manual/07-before-api-restart.png | before api restart |
| evidence/manual/08-api-unavailable-responsive-desktop.png | api unavailable responsive desktop |
| evidence/manual/09-uncertain-mutation-warning.png | uncertain mutation warning |
| evidence/manual/10-desktop-recovered.png | desktop recovered |
| evidence/manual/10a-no-unintended-records.png |  no unintended records |
| evidence/manual/11-returned-borrowing-after-restart.png | returned borrowing after restart |
| evidence/manual/13-final-persistence-verification.png | final persistence verification |
| evidence/manual/14-delayed-response-loading.png | delayed response loading |

Automated: `lab6-functional.trx`, `functional-tests.log`, `lab6-edgecases.trx`, `edgecase-tests.log`, `lab6-regression.trx`, `regression-tests.log`, `lab6-original-regression.trx`, `original-regression.log` in evidence/automated.

HTTP: baseline-students/equipment/borrowings.json, external-student-created.json, before-restart-borrowing.json, after-restart-borrowing.json, returned-after-restart.json, final-restart-borrowing.json, final-restart-equipment.json, openapi.live.json, openapi.baseline.json, openapi-comparison.log, openapi-operations.csv. Verify files exist locally; no invented evidence. PostgreSQL manual screenshots document independent reads. Screenshot 14 is partial evidence, not proof of explicit loading.

## Final verification evidence

| Evidence | Observed result |
|---|---|
| evidence/automated/final-build.log | Eight projects built; zero warnings; zero errors |
| evidence/automated/final-solution-regression.log | All 116 automated tests passed |
