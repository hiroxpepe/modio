# The runs on the PC of 2026-12-19, group 2

Nine runs of the NPC on the PC, 3 for each level, made the same way as group 1 and with the same code of the search and of the walk (`5b9ab6c`; only records were changed after `d13c05e`). They were made to see the measures of the aim a second time. One more run of `Level_3` was started and lost when the tool and Unity came apart; it is not here.

## The runs

| No. | Level | Run | File | Code of modio | Records | Bytes | First 12 of the SHA-256 | End | Seconds (the line of the result) | Seconds (sum of the log) | Falls | Boxes in order (loops out) | Long jumps |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 1 | `modio_move_20261219_123002.log` | `5b9ab6c` | 4533 | 1240343 | `26446603d84c` | clear | 49.2 | 44.1 | 0 | 3>6>9>13>16>17>20 | 1 |
| 2 | `Level_1` | 2 | `modio_move_20261219_123102.log` | `5b9ab6c` | 1561 | 423984 | `26c9f8ff8b3e` | clear | 20.5 | 16.0 | 0 | 3>8>10>13>16>17>20 | 3 |
| 3 | `Level_1` | 3 | `modio_move_20261219_123134.log` | `5b9ab6c` | 1413 | 382144 | `c2598b2d743d` | clear | 19.1 | 14.6 | 0 | 3>10>14>13>17>20 | 4 |
| 4 | `Level_2` | 1 | `modio_move_20261219_123241.log` | `5b9ab6c` | 3395 | 925061 | `35bd39c714e5` | clear | 38.2 | 33.7 | 0 | 3>6>12>13>17>20 | 2 |
| 5 | `Level_2` | 2 | `modio_move_20261219_123331.log` | `5b9ab6c` | 2641 | 716793 | `02447658d256` | clear | 32.2 | 27.7 | 0 | 3>8>14>13>17>20 | 0 |
| 6 | `Level_2` | 3 | `modio_move_20261219_123415.log` | `5b9ab6c` | 1816 | 487278 | `2dd1361901a7` | clear | 24.3 | 19.9 | 0 | 3>8>12>13>17>20 | 0 |
| 7 | `Level_3` | 1 | `modio_move_20261219_123519.log` | `5b9ab6c` | 3947 | 1074536 | `d557d338c30e` | clear | 49.0 | 44.5 | 0 | 3>6>9>11>12>15>21 | 6 |
| 8 | `Level_3` | 2 | `modio_move_20261219_123714.log` | `5b9ab6c` | 1924 | 525123 | `7164c8ec841e` | clear | 27.7 | 23.1 | 0 | 3>6>7>9>11>15>21 | 4 |
| 9 | `Level_3` | 3 | `modio_move_20261219_123753.log` | `5b9ab6c` | 4125 | 1119345 | `fbf63e6cd6f3` | clear | 49.8 | 45.2 | 0 | 3>6>9>11>12>15>21 | 3 |

## The measures of the aim

The aim of that day. It was changed on 2026-12-23: the aim of now, and these logs read by it, are in `docs/modio_spec.md` 13.61.3 and 13.61.4.

| No. | Measure | Aim | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- | --- |
| 1 | How much the order is the same, mean of the 3 pairs | 0.75 or less | 0.67 | 0.78 | 0.90 |
| 2 | Pairs with the same order | 0 | 0 | 0 | 1 |
| 3 | Home and falls | 3 of 3, and 0 | 3 of 3, and 0 | 3 of 3, and 0 | 3 of 3, and 0 |
| 4 | Mean seconds over the quickest | 1.3 or less | 1.71 | 1.36 | 1.63 |

## How the numbers are made

+ A file here is the log of the moves of one run, as the PC made it (`docs/npc_log_spec.md`). No byte is changed. It was sent from the PC with its SHA-256, and the number was the same here.
+ The boxes are named by their place: the line `boxes` of a log gives every box of the level, and they are put in order by z, then x, then y, and numbered from 1.
+ A box is stood on when the body is on the ground, its feet are within 0.15 m of the top of the box, and it is within 0.2 m of the box at the sides. A box that comes a second time takes away all that is after its first time (loops out).
+ How much two runs are the same: the longest order that is in the two of them, over the longer of the two. The floor of the start and the floor of Home are in every run.
+ The rate of the seconds is the mean of the 3 runs over the quickest of the 3, by the sum of the log.
+ A long jump is a time when reason `W27` starts.
+ The seed of the mind comes from the clock and is not in the log, so a run is not made again; only what it did is kept.
+ The tool that gives these numbers from the files here is `Tools~/Measure` (`dotnet run --project Tools~/Measure/Modio.Measure.csproj -- --level Level_1 <log> <log> <log> --level Level_2 ...`). Its report has the order of the boxes, the seconds, the jumps, and the measures of each level.
+ The jumps of `Steps` that do not get to the landing (row 5 of the aim) are a count of the desk tests, not of these runs.
