# The base of the cell version (2026-12-15)

These are the numbers of the walk of the NPC and of the panels as they stand with the cells of 1 m, read on the PC on 2026-12-15 with the instrument of chapter 12 of `docs/modio_spec.md`. They are kept so that the change of the cells (chapter 13) can be held against them. Nothing in this file is a rule.

Looked at again on 2026-12-23: the code of these numbers (the cells of 1 m) is taken out (`TASK-114`). The numbers are kept as the base of 13.10. With the code of 13.60, `Level_1` took 24.4, 22.0 and 34.2 s (2026-12-22, 3 of 3 cleared); the other rows and levels were not read with it.

## 1. How the numbers were read

| No. | Item | Note |
| --- | --- | --- |
| 1 | Code | `modio` at `4081ee1` (the instrument is `Runtime/PanelAudit.cs`; the pure parts are `BoxSteps` and `PanelCover`). |
| 2 | Scenes | `Level_1`, `Level_2`, `Level_3` of `stemic`, each opened and not saved. |
| 3 | Reading of the boxes and the panels | One run in each level with `CellWalkEdge`, `UnseenTint` and `PanelAudit` on the Human. The line of the last reading of the run is used (about 18 to 45 seconds after the start). |
| 4 | Base of the runs | Three runs in each level with `CellWalkEdge` only (12.5 of the spec). The result is the line `[Modio Run]`; a route is the list of the `Jump` and `Climb` steps of the run. |
| 5 | Not steady | The runs are not steady. Only three were taken in each level, so the clear rate is a sign and not a measure. |

## 2. The steps of the boxes (12.2)

The allowed gap is `0.05`. There are 132 faces in each level (22 boxes, 6 faces).

| No. | Level | On a multiple of 1 | On a multiple of 0.5 | On a multiple of 0.25 | Off | The biggest gap to a multiple of 0.25 |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 48 | 34 | 50 | 0 | 0.003 |
| 2 | `Level_2` | 47 | 37 | 48 | 0 | 0.031 |
| 3 | `Level_3` | 45 | 35 | 52 | 0 | 0.022 |

About two faces in three are not on a multiple of 1, so a cell of 1 m is cut by a face in most places. No face is off: every face is within `0.05` of a multiple of `0.25`.

## 3. The cover of the panels (12.3 and 12.4)

| No. | Reading | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | Floor panels drawn | 333 | 348 | 195 |
| 2 | Part of a floor panel that is out of its box top, mean | 0.107 | 0.118 | 0.117 |
| 3 | The same, the biggest | 0.612 | 0.750 | 0.612 |
| 4 | The longest that a floor panel goes out over a box top | 0.451 | 0.451 | 0.451 |
| 5 | Side panels drawn | 26 | 26 | 14 |
| 6 | Part of a side panel that is out of its face (the longest out) | 0 (0) | 0 (0) | 0 (0) |
| 7 | Box tops with a panel; part of the top that is covered, mean (least) | 21; 0.701 (0.489) | 21; 0.707 (0.489) | 17; 0.553 (0.064) |
| 8 | Box tops with no panel | 1 | 1 | 5 |
| 9 | Box sides with a panel; part of the side that is covered, mean (least) | 23; 0.652 (0.180) | 25; 0.625 (0.180) | 13; 0.603 (0.279) |
| 10 | Box sides with no panel | 65 | 63 | 75 |
| 11 | Panels that belong to no box | 0 | 0 | 0 |

What this says: the side panels stand on the real faces (nothing goes out), but a panel covers only part of a face because it is made for one cell. The floor panels go out over a box top by up to `0.45` and cover only about 70 in 100 of a top on average.

## 4. The frames

| No. | Level | Mean time of a frame in the walk (seconds) | Note |
| --- | --- | --- | --- |
| 1 | `Level_1` | 0.011 | The first reading of each run holds the load of the scene (the biggest frame `3.2` to `3.6` seconds); it is not the walk. |
| 2 | `Level_2` | 0.010 | |
| 3 | `Level_3` | 0.012 | |

## 5. The runs (12.5)

| No. | Level | Run | Result | Seconds | Steps of the route (`Climb` and `Jump`) |
| --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 1 | clear | 21.6 | Climb 1, Jump 1 |
| 2 | `Level_1` | 2 | clear | 31.7 | Climb 1, Jump 3 |
| 3 | `Level_1` | 3 | clear | 22.9 | Jump 1 |
| 4 | `Level_2` | 1 | clear | 28.1 | Jump 4 |
| 5 | `Level_2` | 2 | fell | 14.5 | Jump 2 |
| 6 | `Level_2` | 3 | clear | 26.5 | Climb 1, Jump 4 |
| 7 | `Level_3` | 1 | clear | 33.6 | Jump 4 |
| 8 | `Level_3` | 2 | clear | 35.6 | Climb 1, Jump 4 |
| 9 | `Level_3` | 3 | clear | 35.7 | Jump 4 |

| No. | Level | Runs | Clears | Mean seconds of the clears | Different routes |
| --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 3 | 3 | 25.4 | 3 |
| 2 | `Level_2` | 3 | 2 | 27.3 | 3 |
| 3 | `Level_3` | 3 | 3 | 35.0 | 3 |
