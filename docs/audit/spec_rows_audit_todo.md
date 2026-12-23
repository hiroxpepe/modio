# Three rows of the test table of 13.25 are not held by a test

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done on 2026-12-19 for row 8: `Steps_FromALeafOfLevel3WithMoreJumpsThanTheMost_GivesSixtyFourAndTheyAreTheCheapest`. A world made by the test did not give 64 jumps (24 at the most), so the test uses a leaf of `Level_3`. `Ways.Calls` is as it was.
>
> Changed again on 2026-12-23: row 8 is ended. No jump is left out any more, so there is no 64 of least cost (13.25 rule 9), and the test goes out with `TASK-156`.
>
> Looked at again on 2026-12-23: row 9 can not be a test, since no test walks a body (11.6). The rest is as it was.

## What stands

The table "the tests" of 13.25 has 11 rows. They were set against `Tests~/CoreTests/WaysJumpTests.cs` (19 tests) and `GuideFastTests.cs`:

| No. | Row of 13.25 | It says | What the tests do |
| --- | --- | --- | --- |
| 1 | 8 | A world with more than 64 jumps from one leaf gives 64, the cheapest | `MostJumps_IsSixtyFour` reads the number 64 only. `Steps_WithRoomForTwoJumps_GivesTheTwoOfLeastCost` uses a room of 2. No test makes more than 64 |
| 2 | 9 | The levels, every edge way, the habit | No test: it needs a body that moves. Seen on the PC only |
| 3 | 11 | Each new test is under 100 ms | Not checked |

Rows 1 to 7 and 10 each have a test, by its name. The lines inside those tests were not read against the rows.

Two more points of the same kind:

| No. | Point | Detail |
| --- | --- | --- |
| 1 | `Ways.Calls` | A count in the code of the game (`Ways.cs`) that only one test reads. It goes up at every call and is never put back to 0 |
| 2 | The numbers of 13.22 to 13.25 against the code | 13 numbers were set against the code and are the same. One is not: `JUMP_RUN` is 0.2 m in `Ways.cs` and 0.15 m in `Walk.cs` |

## Why it is a problem

A row of a spec with no test is a rule that may be broken with a green run. Row 8 is the rule that keeps `Steps` inside its tables.

## A way to put it right

1. Add `Steps_InAWorldWithMoreThanSixtyFourJumps_GivesTheSixtyFourOfLeastCost` to `WaysJumpTests.cs`: a start leaf with a ring of single tops round it at 2 to 4 m, more than 64; the test counts 64 jumps and checks that no jump that was left out costs less than one that was kept.
2. `Ways.Calls`: keep it, and put it back to 0 in a new `Ways.Count()` that the test calls; or make the count a part of the log (`plan_time_audit_todo.md`, step 1), where the game uses it.
3. Row 9 of 13.25 stays with the runs on the PC.

## Near tasks

`TASK-128`.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 13.
