# Three parts of the jump spec are done on the desk and not yet seen on the PC

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.

This takes the place of `runtime_edges_audit_todo.md` of 2026-12-11. Its ground has changed: Unity can now be run by an ask, so a run on the PC is a check that can be made.

## What stands

| No. | Spec | Task | Made on the desk | Seen on the PC |
| --- | --- | --- | --- | --- |
| 1 | 13.23, the room after a landing | `TASK-126` | Yes | No |
| 2 | 13.24, the cap of the speed | `TASK-127` | Yes | No |
| 3 | 13.25, jumps from the landing | `TASK-128` | Yes (`986c09c`, `4a7fcb3`) | No |

+ The PC is at `986c09c`. The fix `4a7fcb3` is not on it.
+ `Runtime/` is now 12 files and 1741 lines (it was 4 files and 77 lines). No desk test builds them; a build with stand-in types says only that they are without error.
+ The last runs of the levels on the PC were before 13.25.

## Why it is a problem

Three changes of the same code, one on the other, were not seen in the game. If a run now fails, it is not clear which of the three is the cause.

## A way to put it right

When the master is at the PC, in this order, and nothing new is made before it is done:

1. The pull ask (run, Yes): `git fetch origin` and `git reset --hard origin/master` in the folder of `modio`.
2. The build group (no Yes): open the editor, read the files again, compile, read the errors of the console. The aim: 0 errors.
3. `Level_3` 3 times and `Level_2` 1 time with the log (no Yes), then the log of each by a run ask.
4. Read for each run: clear or not, the seconds, the falls, and for each jump the distance of the landing from its target, the margin and the room.
5. The aims: `Level_3` clears 3 of 3 (the base is 3); no fall; no step that failed; the mean seconds not over 38.5 (the base 35.0 and 10 in 100). The distance of each landing from its target is written down and set against the desk (mean 0.24 m, most 0.59 m).
6. Write the table in `TASK-126`, `TASK-127` and `TASK-128`. A row that is off its aim gets its own task with the numbers.

## Near tasks

`TASK-126`, `TASK-127`, `TASK-128` and `TASK-113` (rows 6 to 8 of 13.10 come out of the same runs).

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 11.
