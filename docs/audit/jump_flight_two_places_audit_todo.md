# The flight of a jump is worked out in two places that do not use the same rule

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done in part on 2026-12-19 (13.26, `TASK-129`): the long test is in `GuideLevelTests.cs` and is red with 74 of 20387. One number for `JUMP_RUN` and the rule of the margin were tried and not taken; the numbers are in 13.26.

## What stands

| No. | Place | What it works out | With |
| --- | --- | --- | --- |
| 1 | `Ways.flightClear` (line 523) | The height of the feet at each 0.0625 m of the way | `JumpFlight.AirTime`, `HoldFor`, `HeightAt` |
| 2 | `Ways.LandSpeed` (line 174) | The speed at the landing | `JumpFlight.AirTime` with the full hold |
| 3 | `Walk.jump` (lines 449 and 463) | When to let go of `b` and of the run | `JumpFlight.TimeLeft`, frame by frame, from the real speed |

Two numbers with one name are not the same: `Ways.JUMP_RUN` is 0.2 m (`Ways.cs`, line 94) and `Walk.JUMP_RUN` is 0.15 m (`Walk.cs`, line 57). The search takes the jump to start 0.2 m from the place to stand at; `Walk` starts it at 0.15 m when the speed is 3 m/s or more, and at 0.25 m if not.

Every jump that `Steps` gives on the three desk levels was walked on the desk body, from rest:

| No. | Level | Jumps | Done | The walk failed | Fell off the level |
| --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 3756 | 3695 | 51 | 10 |
| 2 | `Level_2` | 8973 | 8895 | 66 | 12 |
| 3 | `Level_3` | 11128 | 10993 | 125 | 10 |

+ 274 of 23857 jumps that the search may take do not get to their landing: 1 in 87.
+ Of the 23583 that were done, 10339 came down more than 0.25 m from the target (44 in 100). The mean is 0.24 m and the most is 0.59 m.
+ `MARGIN_WANT` is 0.75 m, and a landing with a margin of 0.5 m has a cost and is still given. A landing 0.59 m off with a margin of 0.5 m may be off the edge.

On 2026-12-19 the two did not agree for one jump of `Level_3`, from (-4.25, 12.75) to (-3.75, 15.75): the search took the full hold and `Walk` let go early. It was put right in `4a7fcb3` by a second rule in `flightClear` for a speed under `LOW_SPEED`.

## Why it is a problem

The fix made the two agree for one case, by hand. No test says that they agree for all the jumps that `Steps` gives, and 274 do not. The next change of `Walk.jump` may make them different again, and the fault is seen only as a fall on the PC.

## A way to put it right

1. One number: take `JUMP_RUN` out of `Walk` and `Ways` and put `JumpFlight.RUN_UP` in their place, with the value that `Walk` uses (0.15).
2. Add `JumpFlight.Plan(float length, float rise, float speed, out float hold, out float air_time)`: the hold and the time in the air of the jump that `Walk` makes. `Ways.flightClear` and `Ways.LandSpeed` call it and keep no rule of their own.
3. Add the test `Walk_EveryJumpOfSteps_GetsToItsLanding` in `GuideLevelTests.cs` (the group `Long`): every jump that `Steps` gives on the three desk levels is walked on the desk body. It is red now with 274. The aim: 0 of 23857.
4. Give no jump whose margin is under the most that a landing is off. Now that is 0.59 m, so a landing with a margin under 0.6 m is not given; the number is measured again after step 2.
5. Keep `Walk_EachJumpOfTheWayToHome_LandsOnTheLeafItWasMadeFor` as it is.

## Near tasks

`TASK-128`. The point `jump_air_speed_audit_todo.md` is done first, because it changes the speed.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 5, and a reading of `Ways.cs`, `Walk.cs` and `JumpFlight.cs`.
