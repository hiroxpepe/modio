# Five parts are over the limit of 400 lines

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Looked at again on 2026-12-23: the parts are greater (`Ways` 889, `Tree` 757, `Guide` 655, `Search` 578, `Walk` 480), but the master turned the cut down on 2026-12-18 (`TASK-121`, closed), so there is no work here.

## What stands

On 2026-12-17 the master agreed to the limit: one part is 400 lines or less (`TASK-121`, to do later). 13.13 has the limit of 360 lines for the guide.

| No. | File | Lines on 2026-12-17 | Lines now | Over |
| --- | --- | --- | --- | --- |
| 1 | `Scripts/Core/Route/Ways.cs` | 373 | 658 | 258 |
| 2 | `Scripts/Core/World/Tree.cs` | 542 | 577 | 177 |
| 3 | `Scripts/Core/Route/Search.cs` | 366 | 478 | 78 |
| 4 | `Scripts/Core/Route/Walk.cs` | 402 | 473 | 73 |
| 5 | `Scripts/Core/Mind/Guide.cs` | 353 | 439 | 79 over 360 |

`TASK-121` names only `Tree` and `Walk`, and says that `Ways` and `Search` are under the limit. No test of `Tests~/ConventionTests` reads the lines of a file.

## Why it is a problem

Each spec from 13.22 to 13.25 put its code into the same four files. `Ways` has grown by 285 lines in two days. The limit is in a task that is for later, so nothing stops the next spec.

## A way to put it right

1. Write the rule in 13.13: a file of `Scripts/Core/World`, `Route` or `Mind` is 400 lines or less.
2. Add the test `Parts_OfTheLeafWorld_HaveAtMost400Lines` to `Tests~/ConventionTests`, with a list of the 5 files that are let off till `TASK-121` is done. The list gets shorter with each cut and is then taken out.
3. Cut, tests first, the public form the same, one push for each:
   + `Ways` into `Ways` (runs, climbs, drops, the costs) and `Jumps` (`jumps`, `jumpsIn`, `tryJump`, `flightClear`, `marginTo`, `edgeAlong`, `floorAlong`): about 330 lines each.
   + `Search` into `Search` and `Kept` (the steps that are kept): about 80 lines out.
   + `Tree` into `Tree` and `Floors` (`Floor`, `isOnTops`, the table of answers).
   + `Walk` into `Walk` and `JumpWalk` (the method `jump`).
   + `Guide`: the parts of the log (`Fill`) go to `Note`.
4. Do the cut of `Ways` before more code is put into it.

## Near tasks

`TASK-121`.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 12, and the text of `TASK-121`.
