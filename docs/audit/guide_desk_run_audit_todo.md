# No desk test walks the guide from the start to Home

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done in part on 2026-12-19: the group `Long` is there (`GuideLevelTests.cs`) with the walk of every jump. The walk of the guide to Home is not yet in it.

## What stands

On 2026-12-19 the master had 11 slow tests (26 cases) taken out of `GuideMindTests.cs`, `GuideSeekTests.cs` and `GuideTests.cs`. They walked the guide over the desk levels, 10 to 67 s for a run. `GuideFastTests.cs` came in their place.

| No. | What the 11 held | Held now by |
| --- | --- | --- |
| 1 | There is a way from the start to Home on each level | `Find_OnEachDeskLevel_GivesAWayFromTheStartToHome` |
| 2 | Each jump of that way lands | `Walk_EachJumpOfTheWayToHome_LandsOnTheLeafItWasMadeFor` |
| 3 | The guide makes no garbage, ends at Home, gives the target, marks what is seen | 5 tests on small worlds |
| 4 | The guide gets to Home with only what it has seen, step after step | Nothing on the desk. The run on the PC only |
| 5 | The same for every edge way and every habit | Nothing on the desk |

## Why it is a problem

Rows 4 and 5 are the reason the guide is there. A change that makes the guide stop with no way, as in `TASK-100`, is seen only on the PC, where a run is 20 to 35 s by hand and is not made at every push.

## A way to put it right

The word of the master stands: no slow test in the run that is made every time.

1. Add `Tests~/CoreTests/GuideLevelTests.cs` with `[Category("Long")]`: `Next_OnEachDeskLevel_ReachesHome(1..3)`, and one case for each of the 3 edge ways and the 3 habits on `Level_2`. Each case ends as failed after 60 s.
2. The run of every time leaves them out: `dotnet test --filter "TestCategory!=Long"`. Write the two commands in `HANDOFF.md`.
3. They are run before a push that changes a file of `Scripts/Core/Route` or `Scripts/Core/Mind`: `dotnet test --filter "TestCategory=Long"`.
4. After step 2 of `plan_time_audit_todo.md`, measure them. Under 2 s each, they go back into the run of every time.

## Near tasks

`TASK-089`, `TASK-100` and `TASK-128`.

## How it was measured

A reading of the tests that were taken out (`git show 986c09c`) against `GuideFastTests.cs`. The walk of every jump is in `evidence_2026-12-19.md`, part 5.
