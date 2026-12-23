# One task has no check line, and half of the task list is over

> A point to make better, found on 2026-12-10 at commit `bd65bfb`.
> Nothing in the repository was changed. The master decides.
>
> Looked at again on 2026-12-23: over for the length. The tasks that are over are in `docs/done/TASKLIST.md`, and 33 are open. `TASK-020` is still near 500 lines.

## What stands

The first line of `TASKLIST.md` says: "Work items still open for this
repository."

| No. | Kind of task | Tasks | Lines under them |
| --- | --- | --- | --- |
| 1 | Done (`[x]`) | 26 | 1,008 |
| 2 | Dropped (`[xx]`) | 2 | 27 |
| 3 | Open | 12 | 1,001 |

The file has 2,117 lines (100,837 bytes).

Two more points:

| No. | Point | Detail |
| --- | --- | --- |
| 1 | `TASK-025` has a detail part and no check line | Its head says "retired, split 2026-09-20". The list at the top goes from `TASK-024` to `TASK-026`. The form has a mark for a dropped task, `[xx]`, and this task does not have it |
| 2 | One open task is half of the open lines | `TASK-020` has 499 lines. The other 11 open tasks have 502 in all |

## Why it is a problem

+ A tool that counts tasks from the check lines does not see
  `TASK-025`. A person who reads the detail part does.
+ `TASK-020` is too long to be one task of 8 hours or less.

## A way to put it right

1. Give `TASK-025` a check line with the mark `[xx]`, in its place in
   the list.
2. For `TASK-020`, the master says if it is one task or a plan of
   more than one.
3. The done and dropped tasks can come out of the file; their text
   stays in `git`. The open tasks name 14 of them, so those 14 stay.
   The file is small enough to be read in one go, so this is not
   pressing.

## Near tasks

None is open for this.

## How it was measured

A small Node program read `TASKLIST.md`, joined each check line to its
detail part, and counted the lines.
