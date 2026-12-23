# CHANGELOG

## 2026-12-23

+ The papers are set against the code and the runs on the PC again. `docs/modio_spec.md` has "What holds now" at its top.
+ `TASK-067`, `TASK-122` and `TASK-155` are over. `TASK-125` and `TASK-136` are given up.
+ The spec of where the NPC goes is written again (`docs/modio_spec.md` 13.4, `docs/route_points_spec.md`): no way of least cost any more; it goes where it can go, and looks again. The numbers got with a copy of the body are taken out.
+ The code of that rule is made (`TASK-156` steps 1 to 5): `NextMove` picks one place that can be gone to in one move, with the tickets of the mind (Fear, Fatigue), and picks again there. `Search`, `Cost`, the ways of Edge and Goal, and every number of cost are gone. The table of the steps has every jump. The guide reads the mind by `IRouteMind` only. It is not seen on the PC yet.
+ The aim for different routes is by the panels: the middle one of the pairs of 3 runs is 75 percent or more different (13.61). `Tools~/Measure` reads it from the move logs, and writes the middle one and the row of each pick.
+ The route simulator (`Tools~/Simulator`, `docs/route_sim_spec.md`, `TASK-157`): the choices of the NPC made again and again with the code of the game and no body, a report, and a check of a log of the PC. The order of the choice is one part now (`RouteChoice`), which the guide calls too.
+ The move log has the seed and the mind at the start in its line of marks.
+ The route simulator says why a top is not in a pick, which floors two runs share, and what comes of it with a rule of the pick off (`--off`, `docs/route_sim_spec.md` 11). The pick of the game is not changed.

## 2026-12-22

+ One world for all, and the ways of every leaf made once when the level starts (`StepTable`, `TASK-155`, 13.60). The body does not stop to think any more: 0.1 s at the most in a run, and it was 11.1 s in the mean.
+ Home is found only when its middle is in sight, with no box in the way (13.60).
+ The near blocks are in the way of the NPC, and `Climb` makes every climb (`TASK-154`, 13.57 and 13.58). A climb is done as soon as the body is over the block (13.59).
+ The tests that moved a copy of the body are taken out (11.6), and the C# of every folder is checked with no engine (13.55).
+ The old cell code (11 files of `Scripts/Core`) and its tests are taken out (`TASK-114`). The NPC goes by the leaf tree only, as it did before.

## 2026-12-14 to 2026-12-20

+ The world is cut into leaves by the boxes themselves (chapter 13), and the guide, the search and the panels go by it (`TASK-105` to `TASK-119`).
+ The body turns only at rest (13.19), the cost of a turn is in the search (13.22), and a landing has room and a cap of speed (13.23, 13.24).
+ Long jumps (13.31), near tops (13.38), the sense of forward (13.40), the memory of tops (13.41) and the climb of a block (13.44 to 13.53).
+ The full log of the moves (`docs/npc_log_spec.md`), the mode to watch (13.39), and the tools of the measures (`Tools~/Measure`).

## 2026-12-13

+ The guide of the NPC (`CellGuide`) reaches Home on the three levels (119 of 123 runs on the desk), by a different way each run: a seed picks the habit of the run (Goal, Edge and Look) and the doors of the mind move the cost of each step (`docs/route_points_spec.md`).
+ The guide goes to an edge in a cell it has not stood in before the edge under its feet (11.7.13), and the way of Look-3 does not look round first (11.7.14, `TASK-097`). On the desk, Home is reached in 119 of 123 runs with no turn; on the PC, Level_2 is done in 22 to 35 seconds with no turn.
+ The note of the guide says why it turns and why it ends, with the counts of its map (11.7.12, `TASK-095`).
+ The real values of the three levels, read from the editor, are kept in `docs/level_values_2026-12-13.md`.

## v0.0.3 — 2026-08-21

+ Seeking moved into Modio, beside memory. The `germio` sensor plan
  broke in three places, all from one cause: seeking cut off from
  remembering. See `docs/modio_spec.md` §3.3.
+ Nothing blocks work now: no other repository must build a thing
  first.
+ Fading counted against a real level: `Level_1` holds 12 blocks, so
  fading at 120 seconds leaves nothing new at all.

## v0.0.2 — 2026-08-21

+ `docs/modio_spec.md` written again from nothing, on the three
  powers: Perceive, Remember, Enact.
+ A meeting may never stand in for seeking.

## v0.0.1 — 2026-08-20

+ First true draft of `docs/modio_spec.md`.
+ Repository set up to match the family standard (hooks, word lists,
  writing rules, checking tools).
+ `ROADMAP.md` and `TASKLIST.md` opened.
