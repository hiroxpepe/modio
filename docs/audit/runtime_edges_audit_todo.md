# The four runtime edge files have no test

> A point to make better, found on 2026-12-11 at commit `a2ff99c`.
> Nothing in the repository was changed. The master decides.
>
> Looked at again on 2026-12-23: still true. The four files have no test and no scene uses them. `Runtime` has 13 files now. A test reads the form of each (`BuildConventionTests`, 13.55); a wrong type is seen only in Unity.

## What stands

The tests of `Tests~/CoreTests` run 490 of 497 lines of the files of
`Scripts/` that they build in (98.6 in every 100). The part that no test
reaches is small:

| No. | Part | Files | Lines of code |
| --- | --- | --- | --- |
| 1 | `Runtime/BroadPhaseEdge.cs` | 1 | 28 |
| 2 | `Runtime/RayEdge.cs` | 1 | 17 |
| 3 | `Runtime/SightEdge.cs` | 1 | 18 |
| 4 | `Runtime/HeadingEdge.cs` | 1 | 14 |
| 5 | Interfaces and one enum in `Scripts/Core` | 6 | 44 |

The 4 files of `Runtime/` each use `UnityEngine`, so they are in no
test project. The 6 files of row 5 hold no step the program takes, so
there is nothing in them for a test to run.

A line of code is a line that is not blank and not a comment.

## Why it is a problem

The 4 files of `Runtime/` are the edge where the plain code of `Core`
meets the force and ray code of Unity (rays, sight, heading). A fault there is not
seen by any test.

## A way to put it right

The master says which:

1. Leave it. The files are 77 lines that only join to Unity, and a run
   in Unity is the check.
2. Check them in a Unity run, and write down in `TASKLIST.md` that this
   is the check.

Not checked: how the files act in Unity. Unity is not on this work
place.

## Near tasks

An open task in `TASKLIST.md` is about how often `BroadPhaseEdge` and
`BroadPhaseLogic` run. It is about speed, and not about a test.

## How it was measured

The tests of `Tests~/CoreTests` were run once with a line counter
(`coverlet`) on a copy outside the repository. The counter was added to
the copy only. The 204 tests passed.
