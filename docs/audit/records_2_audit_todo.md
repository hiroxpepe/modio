# The handoff and the task list do not say what the code is now

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done on 2026-12-19: steps 1 to 6. Steps 7 and 8 are open.
>
> Looked at again on 2026-12-23: over. The papers were set against the code and the runs on the PC again, and `TASKLIST.md` has a state of this day under each open task but `TASK-020`, `TASK-040` and `TASK-041`, which have not moved.

This takes the place of `record_counts_audit_todo.md` and `tasklist_audit_todo.md` of 2026-12-10. The two points were not put right, and they are greater now.

## What stands

| No. | Place | It says | The fact on 2026-12-19 |
| --- | --- | --- | --- |
| 1 | `HANDOFF.md`, row 3 | 802 tests in `Tests~/CoreTests` | 1020 (1017 pass, 3 set off) |
| 2 | `HANDOFF.md`, row 3 | 106 in `Tests~/ConventionTests` | 110 |
| 3 | `HANDOFF.md`, row 13 | The PC is at `78d77f1` | The PC is at `986c09c`; the remote is at `384d04c` |
| 4 | `HANDOFF.md`, line 7 | State on 2026-12-17 | 13.22 to 13.25 were made after it |
| 5 | `TASKLIST.md` | 4552 lines, 427139 bytes | It was 2117 lines on 2026-12-10 |
| 6 | `TASKLIST.md` | 74 done, 10 dropped, 42 open | |
| 7 | `TASK-118`, `TASK-119` | Open | Their work is done and was seen on the PC on 2026-12-17 |
| 8 | `TASK-113` | Open, no table of 13.10 | The switch is done; the numbers of 2026-12-17 are in `TASK-119` |
| 9 | `TASK-120` | Open | 3 lines, no spec, not started |
| 10 | `TASK-103` | Open | Its steps change the old cell code |
| 11 | `TASK-025` | No check line | The same as on 2026-12-10 |
| 12 | `TASK-020` | 498 lines | The same as on 2026-12-10 |

## Why it is a problem

The next chat reads these two files first. It takes 802 for the number, the PC for `78d77f1`, and 42 tasks for open when some are done.

## A way to put it right

One push of the two files, with no code:

1. `HANDOFF.md`: row 3 gets no number, only "all pass on 2026-12-19, but for the garbage tests that fail by chance"; row 13 gets the commit of the PC; line 7 gets the day; a new row names 13.22 to 13.25 and what is still to do on the PC.
2. `TASK-118` and `TASK-119`: the mark `[x]`.
3. `TASK-113`: write the table of the 9 rows of 13.10 with the numbers of 2026-12-17 (rows 1 to 5 and 9 are read; rows 6 to 8 need 3 runs of each level). It stays open for rows 6 to 8.
4. `TASK-103`: the mark `[xx]`, with the line "the climb of the leaf tree is in `Ways`".
5. `TASK-120`: stays open; add the line "no spec yet".
6. `TASK-025`: add the check line with `[xx]` between `TASK-024` and `TASK-026`.
7. `TASK-020`: the master says if it is one task or a plan.
8. Move the 84 done and dropped tasks to `docs/tasklist_done.md`, the check line and the detail part of each together. `tools/validate_tasklist.js` (lines 63 to 76) gives an error for a check line with no detail part and for a detail part with no check line, so the two go together. It does not see `TASK-025`, because its heading has more words after the number.

## Near tasks

Those of the table.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 10.
