# The tools of the measures

C# tools for the measures of the NPC (`docs/modio_spec.md` 13.31.5 and 13.38.6). The folder ends in `~`, so Unity does not read it. The code is under the convention tests (`ConventionScan.TARGET_DIRS` has `Tools~`) and has its own tests (`Tests~/CoreTests/MeasureRunTests.cs`, `MeasureReachTests.cs`).

## The runs on the PC

The tool reads the move logs of the game (`docs/npc_log_spec.md`) and writes the report of each level:

```bash
dotnet run --project Tools~/Measure/Modio.Measure.csproj -- --level Level_1 a.log b.log c.log --level Level_2 d.log e.log f.log
```

+ For each run: the seconds (the sum of the log), the boxes stood on in order with the loops out, the long jumps and their speeds, the other jumps, the least height, and the seconds for the first reasons.
+ For each level: how much the runs are the same (the mean of the pairs, each pair, and the pairs with the same order), and the mean seconds over the quickest.
+ The files of the runs of 2026-12-19 are in `Measures~/2026-12-19_1/` and `Measures~/2026-12-19_2/`; the tool gives the numbers of their README files.

## The ends of the ways on the desk

The test `ReachMeasureTests` (`[Explicit]`, so it is not in the run of every time) plans ways on the three desk levels with the 12 seeds, and writes one line for each new way (`Reach.Line`):

```bash
dotnet test Tests~/CoreTests/CoreTests.csproj --no-restore -nologo --filter "Name~Reach_Plans" --logger "console;verbosity=detailed"
```

The lines kept before the change of 13.38 are in `Measures~/2026-12-19_3/reach_plans.log`.
