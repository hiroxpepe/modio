# The runs on the PC of 2026-12-19, group 1

Nine runs of the NPC on the PC, 3 for each level, with the mind by seed and all the helps of `CellWalkEdge`, `UnseenTint` and `PanelAudit` on `/Human`. The first with the long jumps of `docs/modio_spec.md` 13.31. The runs of `Level_3` and `Level_2` were made with `afd333e`, those of `Level_1` with `d13c05e`; the code of the search and of the walk is the same in the two.

## The runs

| No. | Level | Run | File | Code of modio | Records | Bytes | First 12 of the SHA-256 | End | Seconds (the line of the result) | Seconds (sum of the log) | Falls | Boxes in order (loops out) | Long jumps |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 1 | `modio_move_20261219_100417.log` | `d13c05e` | 1483 | 399789 | `ba1b62938932` | clear | 20.9 | 15.7 | 0 | 3>10>14>17>20 | 4 |
| 2 | `Level_1` | 2 | `modio_move_20261219_100448.log` | `d13c05e` | 3838 | 1048567 | `1ef15e55882c` | clear | 42.1 | 37.5 | 0 | 3>6>9>13>16>17>20 | 1 |
| 3 | `Level_1` | 3 | `modio_move_20261219_100541.log` | `d13c05e` | 1636 | 443853 | `e5acb8f4f5ae` | clear | 22.0 | 17.4 | 0 | 3>8>14>17>20 | 1 |
| 4 | `Level_2` | 1 | `modio_move_20261219_094749.log` | `afd333e` | 1765 | 476940 | `adc99f6dce62` | clear | 23.3 | 18.7 | 0 | 3>8>14>13>17>20 | 0 |
| 5 | `Level_2` | 2 | `modio_move_20261219_094823.log` | `afd333e` | 4126 | 1124585 | `8b89c2326b45` | clear | 47.6 | 43.1 | 0 | 3>6>11>10>13>17>20 | 3 |
| 6 | `Level_2` | 3 | `modio_move_20261219_094922.log` | `afd333e` | 3940 | 1071429 | `3e9356b75c14` | clear | 44.4 | 39.9 | 0 | 3>8>14>13>17>20 | 3 |
| 7 | `Level_3` | 1 | `modio_move_20261219_094506.log` | `afd333e` | 4066 | 1103047 | `e92f575ca0d0` | clear | 48.5 | 43.7 | 0 | 3>6>9>11>12>15>21 | 4 |
| 8 | `Level_3` | 2 | `modio_move_20261219_094605.log` | `afd333e` | 1737 | 474080 | `3a796674e93d` | clear | 25.4 | 20.8 | 0 | 3>6>9>11>12>15>21 | 3 |
| 9 | `Level_3` | 3 | `modio_move_20261219_094641.log` | `afd333e` | 2140 | 586389 | `d1aa55582d6e` | clear | 28.9 | 24.4 | 0 | 3>1>6>9>11>12>15>21 | 5 |

## The measures of the aim

The aim of that day. It was changed on 2026-12-23: the aim of now, and these logs read by it, are in `docs/modio_spec.md` 13.61.3 and 13.61.4.

| No. | Measure | Aim | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- | --- |
| 1 | How much the order is the same, mean of the 3 pairs | 0.75 or less | 0.55 | 0.71 | 0.92 |
| 2 | Pairs with the same order | 0 | 0 | 1 | 1 |
| 3 | Home and falls | 3 of 3, and 0 | 3 of 3, and 0 | 3 of 3, and 0 | 3 of 3, and 0 |
| 4 | Mean seconds over the quickest | 1.3 or less | 1.50 | 1.81 | 1.42 |

## How the numbers are made

+ A file here is the log of the moves of one run, as the PC made it (`docs/npc_log_spec.md`). No byte is changed. It was sent from the PC with its SHA-256, and the number was the same here.
+ The boxes are named by their place: the line `boxes` of a log gives every box of the level, and they are put in order by z, then x, then y, and numbered from 1.
+ A box is stood on when the body is on the ground, its feet are within 0.15 m of the top of the box, and it is within 0.2 m of the box at the sides. A box that comes a second time takes away all that is after its first time (loops out).
+ How much two runs are the same: the longest order that is in the two of them, over the longer of the two. The floor of the start and the floor of Home are in every run.
+ The rate of the seconds is the mean of the 3 runs over the quickest of the 3, by the sum of the log.
+ A long jump is a time when reason `W27` starts.
+ The seed of the mind comes from the clock and is not in the log, so a run is not made again; only what it did is kept.
+ The jumps of `Steps` that do not get to the landing (row 5 of the aim) are a count of the desk tests, not of these runs.
