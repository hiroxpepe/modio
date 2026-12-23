# The tests of zero garbage fail by chance, and the cause is the background collector

> A point to make better, found on 2026-12-19 at commit `384d04c`.
> Nothing in the code was changed. The master decides.
>
> Done on 2026-12-19 (`3834f6c`): the line is in the project file, and 20 full runs in 20 passed.
>
> Looked at again on 2026-12-23: over. The full run (1172 tests) passes.

## What stands

54 tests say that a call makes no garbage. They read `GC.GetAllocatedBytesForCurrentThread` 142 times in 60 files. Full runs of `Tests~/CoreTests` on 2026-12-19:

| No. | Runs | With | Runs with a fail |
| --- | --- | --- | --- |
| 1 | 20 | Nothing changed | 14 |
| 2 | 12 | `TieredCompilation` false in the project file | 5 |
| 3 | 20 | `ConcurrentGarbageCollection` false in the project file | 0 |
| 4 | 30 | One of the tests by itself (`Find_AfterTheStart_MakesNoGarbage`) | 0 |

+ In the 15 readings that failed in row 1, the count of collections did not change between the two readings, and the thread was the same.
+ The same test gives the same number: `Find_AfterTheStart_MakesNoGarbage` read 8072 bytes all 6 times.
+ With a wait of 0.03 s before the first reading, 10 runs had no fail.

So the tests fail only when the background collector is on. This fits a background collection that ends between the two readings and moves the number of the thread. What starts that collection was not measured.

`HANDOFF.md` (row 3) has said from 2026-12-13: "its cause is not known".

## Why it is a problem

+ 14 runs in 20 are red for no fault, so a red run is not news.
+ The rule of zero garbage is the first rule of this code, and its tests were the ones that were not sure.

## A way to put it right

1. In `Tests~/CoreTests/CoreTests.csproj`, in the first `PropertyGroup`, add the one line `<ConcurrentGarbageCollection>false</ConcurrentGarbageCollection>`. No test is changed.
2. Run the full tests 20 times. The aim: 0 runs with a fail (it was so on 2026-12-19).
3. In `HANDOFF.md`, row 3: take out "its cause is not known" and write the cause and the line.
4. This is for the desk only. The check of zero garbage in Unity is `TASK-031` and does not change.

## Near tasks

`TASK-031` and `TASK-078`.

## How it was measured

The numbers and the commands are in `evidence_2026-12-19.md`, parts 1 to 4.
