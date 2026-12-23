# The meta files are on the PC and not in `git`

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Looked at again on 2026-12-23: still true. No `.meta` file is in `git`. Only the master makes and commits them, on the PC.

This takes the place of `unity_meta_audit_todo.md` of 2026-12-10. The fault that it said would come has come.

## What stands

| No. | Fact | 2026-12-10 | 2026-12-19 |
| --- | --- | --- | --- |
| 1 | `.meta` files in `git` | 0 | 0 |
| 2 | C# files under `Scripts/` and `Runtime/` | 39 | 112 |
| 3 | `.meta` files in the folder of `modio` on the PC, not in `git` | Not known | 141 |

Row 3 is from `git status -sb` in the answer of the pull ask `20261219-030603-3cf5`: 141 lines with `??`, every one a `.meta` file.

Unity gives a script its id in its `.meta` file, and a scene points to a script by that id. Not checked: which scenes of `stemic` point to parts of `modio`; that repository was not read.

## Why it is a problem

The ids are only on one PC. A second machine, or a new copy of the folder on the same PC, makes new ids, and every scene that points to a part of `modio` is broken. A `git clean` on the PC does the same.

## A way to put it right

By the rule of the family the agent does not make or commit a `.meta` file, so the master does it one time on the PC, in the folder of `modio`:

1. `git add -- "*.meta"`
2. `git status -sb`, to see that only `.meta` files are added (141).
3. `git commit -m "chore: Add the meta files that the editor made for the parts"` (60 letters).
4. `git push origin master`.

Then the agent takes the commit with `git pull`, and from that day a push ask that adds a C# file is followed by this same step for its one new `.meta` file. Write that line in `HANDOFF.md`.

Not checked: if `tools/*.js.meta` (6 of the 141) are needed. They do no damage in `git`.

## Near tasks

`TASK-015`.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, part 11.
