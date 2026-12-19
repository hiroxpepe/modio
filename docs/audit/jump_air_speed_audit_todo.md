# The search checks a jump at a speed that the body does not have in the air

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done on 2026-12-19 (13.26, `TASK-129`): `Push.cs` and the two flights. 274 of 23857 went to 74 of 20387. The run on the PC is still to do.

## What stands

The body gets its speed by pushes. The desk body (`Tests~/CoreTests/DeskHuman.cs`) has the rule: one push adds `PUSH` 1.8 m/s, and a run is pushed while the speed is under `RUN_LIMIT` 3.25 m/s. In the air nothing takes the speed down.

The log of `Level_2` on the PC (ask `20261219-022527-3db9`) agrees with the rule:

| No. | Case | Frames | Speed before | Speed in the air |
| --- | --- | --- | --- | --- |
| 1 | A jump from rest | 261 to 262, then 292 to 293 | 0 | 1.800, then 3.600 |
| 2 | A jump from a run | 479 to 480 | 3.247 | 5.047 |
| 3 | A jump from a run | 666 to 667 | 3.247 | 5.047 |
| 4 | A jump from a run | 837 to 839 | 3.247 | 5.047 |

`Ways.flightClear` (`Scripts/Core/Route/Ways.cs`) checks the flight at one speed: `LandSpeed`, or `LOW_SPEED` 3.3 m/s when that is less. The numbers 1.8, 3.25 and the rule of the push are in no file of `Scripts/`.

This puts right a line of `docs/review_2026-12-19.md`: the push is not only at the start of a jump, and its rule is in the desk body.

## Why it is a problem

+ The flight that is checked and the flight that is made are not the same. At 5.047 m/s the body is 0.5 m further on after 0.3 s than at 3.3 m/s, so it meets a wall or an edge at another height.
+ A jump from rest is in the air at 1.8 m/s for the first 0.3 s. The fault of `Level_3` that was put right in `4a7fcb3` was of this kind.
+ The rule of the body is in the test project, so the code of the search cannot use it.

## A way to put it right

1. Make `Scripts/Core/Route/Push.cs` with `PUSH` 1.8, `RUN_LIMIT` 3.25 and `Push.AirSpeed(speed)`: the speed after the pushes that come while it is under the limit. `DeskHuman` takes the two numbers from it.
2. In `Ways.flightClear`, check the flight two times: at `Push.AirSpeed(LOW_SPEED - 0.1)` (5.0 m/s, the most) and at `LOW_SPEED` (the least), each with the hold that `JumpFlight.HoldFor` gives. The jump is kept only when the two are clear.
3. Tests first, in `WaysJumpTests.cs`: a wall that the flight at 3.3 m/s goes over and the flight at 5.0 m/s meets gives no jump; `Push.AirSpeed` gives 3.6 for 0, 5.047 for 3.247 and 3.3 for 3.3.
4. Measure with the walk of every jump (part 5 of the evidence): 274 of 23857 fail now. The aim after this step: a smaller number, and it is written down.
5. On the PC: 3 runs of `Level_3` with the log, and the speed in the air of each jump is read from the frames `W23`.

## Near tasks

`TASK-127` and `TASK-128`. Row 12 of 13.25 names this as the next spec.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 6, and `DeskHuman.cs` lines 41 to 47 and 227 to 233.
