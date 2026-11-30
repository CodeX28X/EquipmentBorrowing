# Test plan

Authority: Lab 4 handout/use case suite, Lab 5 API reference, Lab 6 handout and companion suite. Scope: UC01–09,12–16; BR01–19; API01–16; 22 automated objectives and two manual checks.

Automated: xUnit WebApplicationFactory real ASP.NET Core pipeline; Npgsql independent snapshots; EF migrations; local database guard exact `equipment_borrowing_lab6_test`; no parallelization; reset before each case; IDs resolved by API. D=2026-11-10 Manila (fixed TimeProvider 04:00 UTC). Manual database `equipment_borrowing_lab6_acceptance`, D=2026-11-30 observed. S1 Ada ST-100 eligible, S2 Ben ST-200 restricted, S3 Cara ST-300 eligible, S4 Dani ST-400 eligible. E1 Camera, E2 Laptop, E3 Projector, E4 Tablet, E5 Microphone, E6 Tripod, E7 Speaker; codes EQ-001–007. Active S1/E1 D−9 due D−1; returned S1/E3 D−8 due D+2 returned D−2; S3/E4,E5 D−7 due D+2 active. Counts 4/7/3 active/1 returned.

Fault test: AFTER INSERT trigger scoped to fixture student; sequence marker nontransactional proves second insert reached; compare fresh row snapshots and remove fault objects. E07 client doubles distinguish no response, real safe 500 and lost successful acknowledgement; no automatic retry. E08 fresh connections plus supervised real process restarts.

Acceptance: actual desktop/API processes, PostgreSQL lock held and released manually, outage, recovery, external registration, OpenAPI comparison and source inspection. Pass only observed required assertions; disclose deviations. Original regression suite runs separately with its existing isolated databases. No credentials committed.
