# The route simulator

Makes the choices of the NPC again and again, by the code of the game, with no Unity and no body. The spec is `docs/route_sim_spec.md`. Each move is taken as done, so it says where the NPC chooses to go, and never how the body gets there: no fall and no seconds. The aim of `docs/modio_spec.md` 13.61.3 is read on the PC only.

```bash
dotnet run -c Release --project Tools~/Simulator/Modio.Simulator.csproj -- --level Level_1 a.log --runs 300
dotnet run -c Release --project Tools~/Simulator/Modio.Simulator.csproj -- --level Level_1 a.log --seed 3559662493
dotnet run -c Release --project Tools~/Simulator/Modio.Simulator.csproj -- --check a.log b.log c.log
```

+ The log is one of the PC (`docs/npc_log_spec.md`): the boxes, the first place on the ground and Home are taken from it. A log with no Home needs `--home <across>,<up>,<ahead>`.
+ `--seed` writes one run, move by move. `--carry` takes one mind through all the runs.
+ `--off rows,forward,room,early,doors,straight` takes one or more rules of the pick off, in the tool only (`docs/route_sim_spec.md` 11.2).
+ `--check` gives the log to the guide of the game, frame by frame, and says whether every pick is the same. It needs a log that has the seed and the mind in its marks (from 2026-12-23 on).
+ The tests are `RouteRunTests`, `RouteLevelTests` and `LogCheckTests` in `Tests~/CoreTests`.
