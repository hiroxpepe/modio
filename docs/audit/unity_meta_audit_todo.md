# The package holds no `.meta` file at all

> A point to make better, found on 2026-12-10 at commit `bd65bfb`.
> Nothing in the repository was changed. The master decides.
>
> Looked at again on 2026-12-23: see `unity_meta_2_audit_todo.md`, which took the place of this one.

## What stands

This repository is a Unity package (`package.json`,
`com.meowtoon.modio`). Unity keeps a `.meta` file beside every file
and folder of a package, and the `.meta` file holds the id by which a
scene knows a script.

| No. | Fact | Number |
| --- | --- | --- |
| 1 | `.meta` files in `git` | 0 |
| 2 | C# files under `Scripts/` and `Runtime/` | 39 |
| 3 | `germio`, for comparison | 72 `.meta` files in `git` |

`Runtime/` holds the four thin Unity parts (`SightEdge`, `HeadingEdge`,
`BroadPhaseEdge`, `RayEdge`). `HANDOFF.md` says that none has been run
in a real Unity. They are the scripts that a scene will point to.

## Why it is a problem

The day a game takes the package (`TASK-015`, the join to `stemic`),
Unity makes all the `.meta` files on that PC, with new ids. If they
are not put in `git` from that PC, the next machine makes its own, and
a scene that points to a script by id breaks. `germio` has three open
tasks for this kind of fault in the games (`TASK-064`, `TASK-097`,
`TASK-098`).

## A way to put it right

Make it one step of `TASK-015`, and of the first real check of the
thin parts (`TASK-026` to `TASK-030`): the master opens the package in
Unity on his PC one time, and puts the `.meta` files that Unity made
into a commit.

By the rule of the family the agent does not make or commit a `.meta`
file (opinio, `docs/webio_bridge.md`, part 18.6, row 4).

## Near tasks

`TASK-015`, and `TASK-026` to `TASK-030`. None of them names the
`.meta` files.

## How it was measured

`git ls-files` for files that end in `.meta`.
