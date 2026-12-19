# The way ends and the near tops, on the desk, 2026-12-19

The measure that the master asked for after he saw the orange panels (`docs/modio_spec.md` 13.37). It is kept so that the same measure can be made again after the change of 13.38, and the two can be put side by side.

## What is here

| No. | File | What is in it |
| --- | --- | --- |
| 1 | `reach_plans.log` | 304 lines, one for each time the guide planned a way on the desk |
| 2 | `reach_plans_want.log` | The same 304 plans made again after the tool was put in the project (the first parts of each line are the same as in file 1), with `want` and `near_up` at the end of each line (13.38.7) |
| 3 | `scratch_reach_test.md` | The trial test that made the file, as it was run (now `ReachMeasureTests` in the project) |

## The code and how it was run

+ The code of modio: `0ae58cf` (the repository at the time; the search and the walk are those of `afd333e`).
+ The three desk levels (`DeskLevel` 1, 2 and 3), 12 seeds for each (`run * 2654435761`), the entry `run % 4`, seeing only, 90 seconds at most for a run; every run came to Home.
+ A line is made when the end place of the way that the guide holds changes while the body is on the ground.

## The line

`L<level> run <seed number> home <1 when Home is seen> t <seconds> leaves <leaves in the way> end_far <metres from the body to the end of the way, across and ahead> boxes_on_way <boxes whose top the way stands on> near_boxes <near boxes> near_used <near boxes that the way stands on>`

A near box: not a floor of 8 m or more; its middle within 5 m of the body across and ahead; its top from 3 m under to 1.5 m over the feet of the body, and not the same height. This range is of the measure and not of the code.

## The result

| No. | Level | Stage | Plans | End distance, middle one | End 8 m or more away | Near boxes used |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | Before Home is seen | 79 | 1.9 m | 22 percent | 0 of 222 |
| 2 | `Level_1` | After Home is seen | 16 | 18.5 m | 81 percent | 3 of 20 |
| 3 | `Level_2` | Before Home is seen | 74 | 1.8 m | 23 percent | 5 of 204 |
| 4 | `Level_2` | After Home is seen | 24 | 16.4 m | 67 percent | 7 of 65 |
| 5 | `Level_3` | Before Home is seen | 96 | 1.5 m | 13 percent | 7 of 245 |
| 6 | `Level_3` | After Home is seen | 15 | 19.5 m | 93 percent | 1 of 24 |
