# The old cell code is still in the package, with its tests

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done on 2026-12-22 (`TASK-114`): the 11 files and 28 files of tests are taken out, on the word of the master, before the judge of 13.10. The table of the tests is in `docs/done/TASKLIST.md`.
>
> Looked at again on 2026-12-23: over. None of the 11 files is in `Scripts/Core`.

## What stands

The way of the NPC is made by the leaf tree (`Scripts/Core/World`, `Route`, `Mind`). `Runtime/CellWalkEdge.cs` makes a `LeafWorld` and no old class. The old code stays:

| No. | File of `Scripts/Core` | Lines | Used by code that runs in the game |
| --- | --- | --- | --- |
| 1 | `CellGuide.cs` | 978 | No |
| 2 | `CellMap.cs` | 502 | No (`PanelAudit.cs` names it in a note only) |
| 3 | `CellSearch.cs` | 464 | No |
| 4 | `CellWay.cs` | 404 | No |
| 5 | `CellEye.cs` | 232 | No |
| 6 | `SeenCells.cs` | 173 | No |
| 7 | `FeetLook.cs`, `Edge.cs`, `ICellGoal.cs`, `ICellScore.cs`, `SeenBox.cs` | 188 | No. Only the old classes and their tests use them |

+ That is 2941 lines of 11 files. 34 of the 131 test files use the old classes.
+ The open tasks `TASK-103` and `TASK-104` still give steps that change `CellMap` and `CellWay`.

## Why it is a problem

+ A reader takes `CellGuide` (the greatest file) for the guide of the game.
+ Work may go into code that is to be ended, as the steps of `TASK-103` say.

## A way to put it right

`TASK-114` is written in detail and done, in 4 pushes, the tests green after each:

1. Write in `TASK-113` the table of 13.10 from the run of 2026-12-17 (see `records_2_audit_todo.md`), so that the judge of D7 is on paper.
2. Take out the test files of the old classes. Before that, name for each what the new tests hold in its place, in one table in `TASK-114`; a thing held by no new test gets a new test first.
3. Take out the 11 files of the table. Put right the note in `PanelAudit.cs` line 41.
4. Take the old names out of `docs/modio_spec.md` (chapters 11 and 12 get one line at the top: "ended on the day, see chapter 13"), and close `TASK-103` and `TASK-104` with the mark `[xx]` or write them again for `Ways`.

## Near tasks

`TASK-113`, `TASK-114`, `TASK-103`, `TASK-104` and `TASK-122`.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 12.
