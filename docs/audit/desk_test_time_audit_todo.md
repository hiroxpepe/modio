# The new desk tests of the guide do not keep the rule of 100 ms

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.

## What stands

Row 11 of 13.25 says: each new test is under 100 ms, with data made by the test. `Tests~/CoreTests/GuideFastTests.cs` (made on 2026-12-19) has:

| No. | Test | Cases | Time of one case |
| --- | --- | --- | --- |
| 1 | `Find_OnEachDeskLevel_GivesAWayFromTheStartToHome` | 3 | 0.4 to 0.7 s |
| 2 | `Find_OnEachDeskLevel_CallsStepsAtMostOnceForEachFloorLeaf` | 3 | 0.6 to 1.0 s |
| 3 | `Walk_EachJumpOfTheWayToHome_LandsOnTheLeafItWasMadeFor` | 3 | 0.3 to 0.65 s |
| 4 | `Next_WhenTheBodyTurnsToLook_TheNoteHoldsWhatIsUnseenAndTheEdges` | 1 | 0.57 s |

They use the levels of the desk, not data made by the test. The 9 cases of rows 1 to 3 make the same tree and the same search of each level three times. The full run is 12 s.

## Why it is a problem

The rule is in the spec and the tests that came with it do not keep it, with no word of why. The next writer does not know if the rule stands.

## A way to put it right

1. In `GuideFastTests`, make the tree, the search and the way of each level one time, in a method with `[OneTimeSetUp]`, and let the 9 cases read them: 3 searches in the place of 9.
2. After step 2 of `plan_time_audit_todo.md`, measure again.
3. Write the true rule in row 11 of 13.25: "under 100 ms, but for the tests of `GuideFastTests` on the desk levels, which are under 1 s each and 3 s together".
4. Add to `Tests~/ConventionTests` no rule for this: the time of a test is not sure on a slow machine.

## Near tasks

`TASK-128`.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 8.
