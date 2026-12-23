# The tools of the measures

C# tools for the measures of the NPC (`docs/modio_spec.md` 13.61). The folder ends in `~`, so Unity does not read it. The code is under the convention tests (`ConventionScan.TARGET_DIRS` has `Tools~`) and has its own tests (`Tests~/CoreTests/MeasureRunTests.cs`, `MeasureReachTests.cs`).

## The runs on the PC

The tool reads the move logs of the game (`docs/npc_log_spec.md`) and writes the report of each level:

```bash
dotnet run --project Tools~/Measure/Modio.Measure.csproj -- --level Level_1 a.log b.log c.log --level Level_2 d.log e.log f.log
```

+ For each run: the seconds (the sum of the log), the boxes stood on in order with the loops out, the long jumps and their speeds, the other jumps, the least height, and the seconds for the first reasons.
+ For each level: how much the runs are the same (the mean of the pairs, each pair, and the pairs with the same order), and the mean seconds over the quickest.
+ For each run too: the seconds at rest with no button, the longest frame, the leaves and the seconds of the table of the ways, and whether Home was in sight from the place where it was found (`docs/modio_spec.md` 13.60.5). A log from before 13.60 has no such line, and the tool says `table none` and `home not found`.
+ For each run too: how far the body went back at the most in the first 25 seconds; and for each level, how many runs went back more than 1 m (13.40).
+ For each level too: how much each pair of the runs is different by the panels that they went over, and the middle one of them (the number of the aim), and how many pairs are 0.75 or more, which are different ways (`docs/modio_spec.md` 13.61).
+ For each run too: the row of 13.4.5 that each move was picked from, in order (`docs/npc_log_spec.md` 4). In a log from before 2026-12-23 the numbers are the old wishes.
+ Not made yet: the count of the climbs, and the stretches of `G12` (`HANDOFF.md`, Next work).
+ A file that is not a log of moves makes the tool stop with an error.
+ The files of the runs of 2026-12-19 are in `Measures~/2026-12-19_1/` and `Measures~/2026-12-19_2/`; the tool gives the numbers of their README files.
