# The route points

> Made 2026-12-13, on the word of the master. This file is the source for the
> route points. The tables in `TASKLIST.md` do not copy it. Nothing here is
> built. The names of the points are fixed. The candidates are not chosen.

---

## 1. What a route point is

A route point is a place in the rules where the nature of the NPC may change
the route. It is not a place on the map, and it is not a way point (a stop on
the way). Here "route" and "way" mean the same thing: `CellWay` makes a way
over the cells, and the route of the NPC is that way, step by step.

In this file an edge is an edge of the known: a cell next to a cell that is not seen. It is not the thin Unity edge of the older tasks, and it is not the edge of a drop.

The nature comes from the mind of the NPC through doors (section 3). A route
point reads the doors. It does not read the mind in another way, and it does
not take a number from the side.

---

## 2. The eight route points

The numbers are for talk only. The names are the ones to use.

| No. | Name | Place in the code | What it decides | Door it reads (a guess) |
| --- | --- | --- | --- | --- |
| 1 | Sight | `Sight`, and `SightLimit` (made by TASK-075) | What goes into the map | Fear |
| 2 | Moves | `CellWay.stepsOf` | Which of run, climb, drop and jump are let in | Fear |
| 3 | Cost | `CellWay` (the costs are constants now) | How dear each move is | Fear |
| 4 | Search | `CellWay.Find` | How the search goes: the least cost, or another way | Sense of direction |
| 5 | Tie | `CellWay.Find` | Which way is taken when two cost the same | Curiosity |
| 6 | Goal | `CellGuide.Next` | Home first, or an edge first | Sense of direction |
| 7 | Edge | `CellFrontier.Nearest` | Which edge to go to | Curiosity |
| 8 | Look | `LookAround.Next` | When to look round, and in which order | Sense of direction |

Not route points:

+ The way the body runs a step (`CellWalk`) is how well the body runs. It does
  not choose the route.
+ The memory of places (`docs/place_memory_design.md`) has no wire to the guide
  yet. It may be added as route point 9 when it has one.

---

## 3. The doors

The doors are the values of the mind, each from 0 to 1: Fear, Curiosity and
Sense of direction. They are the doors of `IMind` that TASK-075 makes
(`Need(string)` and `SenseOfDirection`).

Checked on 2026-12-13:

+ `IMind` holds `Behavior`, `Lock` and `Affect` only. Nothing in the guide
  reads it.
+ The Needs of `animo` in its code (`STANDARD_NEEDS` in `Scripts/Const.cs`) are
  `hunger`, `fatigue`, `fear`, `loneliness`, `confidence`, `curiosity`,
  `idle` and `frustration`. So Fear and Curiosity are Needs of `animo` now.
+ The sense of direction is in the spec of `animo` (`docs/animo_spec.md`, on a
  Kind and on a Persona), but no file of code in `animo` holds it.
+ Whether the Need `curiosity` is the right door for Tie and Edge is a guess.
+ Fatigue is a Need of `animo` too (`fatigue`). Section 5 reads it for the cost of a climb. That it is the right door for the climb is a guess.

---

## 4. Rules

+ A route point reads doors only.
+ With every door at the middle, each route point does what it does now, so
  the runs on the PC do not change.
+ Until `animo` gives the doors, a stub gives them. The stub holds the doors and
  moves them by the rules of section 5. The word stub is in its name. It is taken
  out when a real part gives the doors from `animo`. The tasklist holds this
  condition.
+ A new route point is put in the table of section 2 first, and then in the
  code.

---

## 5. Why the route must differ each time

On 2026-12-13 the master said that a route that is the same each time is wrong at the
root: a person does not walk the same way to the office each day, and the
difference is not a random number.

Why it is the same now (checked in the code on 2026-12-13):

+ There is no random number in `Scripts` or `Runtime`.
+ The costs are constants, and the search takes the one way of least cost.
+ The guide does not read the mind, and what happened in a run is not carried to
  the next run.
+ In the runs on the PC on the same day, the choices were the same each time.
  Only the angle of a turn moved, by up to 5 degrees.

Why the way of a person differs, and what is made of it:

| No. | Why the way of a person differs | What is made |
| --- | --- | --- |
| 1 | The state of the day: hurry, being tired, mood. The same way feels long or short. | The cost that the NPC feels is the base cost times a factor from the doors (rule A). |
| 2 | Several ways are near in length. The one taken is not the only shortest. | With the felt costs, a small change of a door turns the least way to another near way. No band of near costs is made first (Search-5 in section 6 is not chosen). |
| 3 | The world changes: signals, people, weather. | Not made. The levels do not move now (section 7). |
| 4 | The body is not exact: the place of the foot is not the same each time. | Not made. The body already turns by up to 5 degrees, but the cells of the route do not change by it. |

Rules:

+ Rule A, the felt cost. The cost that the search uses is the base cost times a
  factor. The factor is 1 when the door is at the middle or under it. It goes up
  as the door goes up. It is never under 1. The first guess of which door goes
  with which cost (not checked):

  | No. | Door | Cost it raises |
  | --- | --- | --- |
  | 1 | Fear | A jump and a drop |
  | 2 | Fatigue | A climb |

  The doors Curiosity and Sense of direction do not change a cost. They are read
  by Tie, Goal, Edge and Look (section 2).
+ Rule B, the goal. The factor is never under 1, and it has an end (it is not without limit). So a way
  that exists stays open, the NPC reaches the goal, and the straight-run guess
  (`CellWay.Far`) is still under the real cost.
+ Rule C, the carry. The doors are not set back at the start of a run. What
  happened in a run moves them by fixed rules, through `IMind.Affect(need, delta)`:
  running and climbing raise Fatigue, a drop or a fall raises Fear, and time
  brings each door back toward the middle. The size of each move is not set here.
  It is set in the tasklist, and measured on the PC. Until `animo` gives it, the
  stub moves the doors by these rules.
+ Rule D, no random number. The same doors give the same route. The routes differ
  between runs because the doors are not the same at the start of each run. The
  log holds the doors at the start of each run, so a run can be made again.
+ With every door at the middle, each route point does what it does now (section
  4), since the factor is 1.

What this does not do:

+ On a map that has one way only, the route is the same. Where Home is not seen,
  Edge, Goal, Look and Tie still change with the doors, so the search for Home
  differs even on such a map (not checked: section 7).

---

## 6. Candidates (not chosen)

Each name is the route point and the number of the candidate. The one marked
"now" is what the code does now. Sight has one candidate and Search has five.
The others have five, and Cost has six.

Sight (now: reach 30, half yaw 90, half pitch 45, eye height 1.6):

| No. | Candidate |
| --- | --- |
| Sight-1 | The reach is shorter when fear is high (`Reach` of TASK-075, the first to build) |

Other candidates for Sight are not listed yet.

Moves:

| No. | Candidate | Note |
| --- | --- | --- |
| Moves-1 | Run, climb, drop and jump (now) | |
| Moves-2 | No jump (run and climb only) | Some levels may have no way (not checked) |
| Moves-3 | No drop, so that it does not go where it cannot come back | |
| Moves-4 | A lower limit on the length of a jump | |
| Moves-5 | A higher limit on the length of a jump | The body may not reach (not checked) |

Cost (now: run 0.28 for each 1 m, climb 1.6, drop 1.0 and 0.3 for each step
down, jump 1.2 and 0.25 for each cell, a corner 1.414 times):

| No. | Candidate | Note |
| --- | --- | --- |
| Cost-1 | The least time, with these costs (now) | |
| Cost-2 | Cautious: a jump and a drop cost more | |
| Cost-3 | Bold: a jump costs less | |
| Cost-4 | Lazy: a climb costs more | `animo` has a fatigue Need |
| Cost-5 | Keep to seen floor: a cell on an edge, or next to a drop, costs more | |
| Cost-6 | Felt cost: the base cost times a factor from Fear and Fatigue (rule A of section 5) | The first to build for a route that differs each time |

Search:

| No. | Candidate | Note |
| --- | --- | --- |
| Search-1 | The least cost (now) | |
| Search-2 | Go to the cell nearest to Home, and come back at a dead end | Not the shortest |
| Search-3 | Go on as far as it can, and come back at a dead end | Not the shortest |
| Search-4 | Go the way that was gone before | Needs a memory |
| Search-5 | Take any way within a band of the least cost, by the doors | Not chosen: with Cost-6 a small change of a door already turns the least way |

Tie:

| No. | Candidate |
| --- | --- |
| Tie-1 | The order of the moves in the code (now) |
| Tie-2 | The right side first |
| Tie-3 | The left side first |
| Tie-4 | The way with the least number of turns first |
| Tie-5 | A random choice with a seed, so that it can be made again |

Goal:

| No. | Candidate |
| --- | --- |
| Goal-1 | Home if there is a way to it, if not, an edge (now) |
| Goal-2 | An edge near it first, even if there is a way to Home |
| Goal-3 | An edge first, if the way to Home has many jumps |
| Goal-4 | At a dead end, go back, and try another edge |

Edge:

| No. | Candidate |
| --- | --- |
| Edge-1 | The nearest edge (now) |
| Edge-2 | The far edge |
| Edge-3 | The edge nearest to the side where Home was seen |
| Edge-4 | The edge nearest to the heading now |
| Edge-5 | The edge with the most cells not seen round it |

Look:

| No. | Candidate |
| --- | --- |
| Look-1 | Only when stuck, the nearest direction first, and the right side on a tie (now) |
| Look-2 | The left side on a tie |
| Look-3 | At each new cell |
| Look-4 | The direction of Home first |
| Look-5 | One turn only, and then it gives up |

---

## 7. Not checked

+ What a short reach does to the route of Level_2. All the boxes of Levels 1
  to 3 are within 30 m of the start now.
+ The routes of Level_1, Level_2 and Level_3 on the PC all had jumps. Whether
  another route exists is not checked. If there is none, Cost and Moves may
  show little there. A map made on the desk with two routes is needed to test
  them.
+ Which candidates are made first. Cost-6 (section 5) is the first for a route that differs each time. The others wait for the master.
+ The first guess of the door for each cost (rule A of section 5), and the size of each move of the doors (rule C). Both are measured on the PC.
+ How many different routes come in 10 runs of each of Level_1, Level_2 and Level_3, on the PC. A level with one way only gives one route.
+ The world that changes (row 3 of section 5): the levels do not move now, so it is not made.
