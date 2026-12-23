# The search takes 30 to 64 MB for each NPC

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done on 2026-12-19 (13.28, `TASK-131`): a `Search` is 2.5 MB, with tables of 32768 places and `Search.Full`. It is still one for each NPC, because each NPC has its own tree of what it has seen.
>
> Looked at again on 2026-12-23: over, and the search itself goes out with `TASK-156` (13.4). The table of the ways is one for a level and can be read by many NPCs (`StepTable`, 13.60).

## What stands

`Guide` makes its own `Search` (`Scripts/Core/Mind/Guide.cs`, line 99), so there is one for each NPC. What one `new Search` takes, measured on the desk:

| No. | Level | Leaves of the tree | One `Search` |
| --- | --- | --- | --- |
| 1 | `Level_1` | 153300 | 30.6 MB |
| 2 | `Level_2` | 344925 | 63.5 MB |
| 3 | `Level_3` | 321930 | 59.5 MB |

Where it goes (`Search.cs`, lines 86 to 121):

| No. | Tables | Size | For `Level_2` |
| --- | --- | --- | --- |
| 1 | 6 tables with one place for each leaf and each of the 8 ways of facing | 21 bytes a place | 57.9 MB |
| 2 | 3 tables with one place for each leaf (added in `4a7fcb3`) | 12 bytes a leaf | 4.1 MB |
| 3 | The steps that are kept, `KEPT_ROOM` 262144 | 16 bytes a step | 4.2 MB |

A search to Home asks `Steps` for 788 to 1160 leaves, and keeps 5990 to 14440 steps: 6 in 100 of the room of row 3. When that room is full (line 371) the answer is not kept and nothing says so.

The tree, the joins and the ways are 0.2 MB together.

## Why it is a problem

Four NPCs on `Level_2` are 254 MB of tables, on a phone. And 99 in 100 of the places are never used in a search.

## A way to put it right

1. One `Search` for the scene and not for each NPC. `LeafWorld` makes it and gives it to every `Guide`. The searches are made one after the other in the frame, so they do not meet. `Doors`, `Seed` and the rule of what is let are given at each call, as now. Test first: two guides with one search give the same ways as two guides with two.
2. `KEPT_ROOM` becomes 32768 (over two times 14440), and `public int KeptFull` counts the answers that were not kept. `CellWalkEdge` writes one line in the log when it is over 0. Test first, with a room of 8: the way is the same and `KeptFull` is over 0.
3. Measure again with the test of part 7 of the evidence. The aim: under 70 MB for the scene with any number of NPCs.
4. Only if 64 MB for the scene is still too much: make the 6 tables of row 1 smaller, with a place only for the states that a search has touched.

## Near tasks

None is open for this.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 7.
