# CHANGELOG

## 2026-12-22

+ The old cell code (11 files of `Scripts/Core`) and its tests are taken out (`TASK-114`). The NPC goes by the leaf tree only, as it did before.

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
