# One search of a way takes 0.36 to 0.68 s, and it is made inside one frame

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done on 2026-12-19 (13.28, `TASK-131`): the steps are kept from search to search and the guide thinks over frames. The longest call went from 2.9 to 6.1 s to 0.04 to 0.11 s. The field `S` of the log is not made; what is left is `TASK-132`.
>
> Looked at again on 2026-12-23: over. The steps are kept no more but made once at the start (0.51 s for `Level_1` on the PC, 13.60), and the body does not stop to think. The longest frame while it moves is 0.084 s (`TASK-132`).

## What stands

The second search from the start to Home on the desk, so that the code is warm:

| No. | Level | Time | Calls of `Steps` |
| --- | --- | --- | --- |
| 1 | `Level_1` | 0.362 s | 788 |
| 2 | `Level_2` | 0.580 s | 1046 |
| 3 | `Level_3` | 0.683 s | 1160 |

+ The guide calls the search inside `Next`, which is one frame: `Guide.cs` lines 253 and 292, `Tops.cs` lines 73 and 76, `Edges.cs` lines 176 and 221.
+ The aim of the frame time is 0.020 s or less (13.10, row 9).
+ `Search` keeps the answer of `Steps` for a leaf only inside one search. The next search asks all again.
+ The log of `Level_2` has 5 frames over 0.1 s (14, 124, 260, 398 and 569), and 4 of them are 0.3333 s. That log is of the code before 13.25, which was quicker. If these frames are searches is not known: the log does not hold the time of a search.

+ Not checked: the time in Unity on the PC or on a phone. The numbers here are of the desk.

## Why it is a problem

The body stops for a part of a second every time the guide makes a new way. On a phone it is longer. The mean frame time does not show it, because it is the mean.

## A way to put it right

In this order, and each step is judged by its number before the next:

1. Measure first. Add the field `S` to `MoveRecord`: the time that the searches of the frame took, in parts of 0.001 s. Run `Level_3` one time on the PC and read the greatest `S`.
2. Keep the answers of `Steps` from search to search. `Tree` gets the count `Learned`, one more for each `Learn` that changed a leaf. `Search` empties what it kept only when the count has changed. What is kept is the answer of `Ways.Steps` before `feel`, because `feel` changes the costs by `Doors` and `Seed`, which are not the same from search to search. Tests first: `Find_TheSecondTimeWithNoLearn_CallsStepsNoMore` and `Find_AfterALearn_CallsStepsAgain`, with `Ways.Calls`.
3. If the greatest `S` is still over 20 ms: cut the search. `Search.Go(int most)` looks at 200 leaves at most and says if it is done; the guide keeps the body at rest till it is.

## Near tasks

`TASK-124` (step 4, the frame time with the log off) and `TASK-125`.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, parts 8 and 9.
