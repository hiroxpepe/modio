# The route points

> Made 2026-12-13, on the word of the master, and written again the same day at
> his GO. This file is the source for the route points. The tables in
> `TASKLIST.md` do not copy it. The names of the points are fixed. What is
> chosen is in section 5 and is marked "chosen" in section 6. What is
> built is in section 8 (looked at again on 2026-12-23).

---

## 1. What a route point is

A route point is a place in the rules where the nature of the NPC may change
the route. It is not a place on the map, and it is not a way point (a stop on
the way). Here "route" and "way" mean the same thing: `Search` makes a way
over the leaves, and the route of the NPC is that way, step by step.

In this file an edge is an edge of the known: a cell next to a cell that is not seen. It is not the thin Unity edge of the older tasks, and it is not the edge of a drop.

The NPC does not look for the shortest way, and it does not look for the way
of least effort. A person first puts out the ways that he says no to, and then
takes one of the ways that are left, with little thought of length (section 5).
The rules of the route points follow that order.

The nature comes from the mind of the NPC through doors (section 3). A route
point reads the doors, and the seed of the run (rule D of section 5). It does
not read the mind in another way, and it does not take a number from the side.

---

## 2. The eight route points

The numbers are for talk only. The names are the ones to use.

| No. | Name | Place in the code | What it decides | Door it reads (a guess) |
| --- | --- | --- | --- | --- |
| 1 | Sight | `Sight`, and `SightLimit` (made by TASK-075) | What goes into the map | Fear |
| 2 | Moves | `Ways.Steps` | Which of run, climb, drop and jump are let in. This is the "no": a move past the line of the doors is put out (rule E) | Fear, Fatigue |
| 3 | Cost | `Cost`, and the costs in `Ways` | How dear each move is. It is only a weak order among the ways that are left (rule A) | Fear, Fatigue |
| 4 | Search | `Search.Find` | Which ways are in the band, and how wide the band is (rule F) | Sense of direction |
| 5 | Tie | `Search.Find` | Which one of the ways in the band is taken, by the seed (rule F) | Curiosity |
| 6 | Goal | `Guide.Next` | Home first, or an edge first, or a seen top first when the want to climb holds (rule H) | Sense of direction, Curiosity, Fatigue |
| 7 | Edge | `Edges.PickEdge` | Which edge to go to | Curiosity |
| 8 | Look | `Look.Next` | When to look round, and in which order | Sense of direction |

The column "Place in the code" says where the point is now. What each point
does in the code of now is in section 8.

Not route points:

+ The way the body runs a step (`CellWalk`) is how well the body runs. It does
  not choose the route.
+ The memory of places (`docs/place_memory_design.md`) has no wire to the guide
  yet. It may be added as route point 9 when it has one.

---

## 3. The doors

The doors are the values of the mind, each from 0 to 1: Fear, Fatigue, Curiosity
and Sense of direction. They are the doors of `IMind` that TASK-075 makes
(`Need(string)` and `SenseOfDirection`).

Checked on 2026-12-23:

+ `IMind` holds `Behavior`, `Lock` and `Affect` only. The guide does not read
  it. It reads the doors from `StubMind`, the stand-in (Fear, Fatigue and
  Curiosity). There is no door of Sense of direction in the code.
+ The Needs of `animo` in its code (`STANDARD_NEEDS` in `Scripts/Const.cs`) are
  `hunger`, `fatigue`, `fear`, `loneliness`, `confidence`, `curiosity`,
  `idle` and `frustration`. So Fear, Fatigue and Curiosity are Needs of
  `animo` now.
+ The sense of direction is in the spec of `animo` (`docs/animo_spec.md`, on a
  Kind and on a Persona), but no file of code in `animo` holds it.
+ Whether the Need `curiosity` is the right door for Tie and Edge is a guess.
  That `fear` is the right door for a jump and a drop, and `fatigue` for a
  climb, is a guess too.
+ Rule H reads Curiosity and Fatigue for the want to climb. `RouteDoors` holds
  Curiosity as the third door, and the stub moves it (rule C). It was `Fear`
  and `Fatigue` only before rule H.

---

## 4. Rules

+ A route point reads the doors and the seed only.
+ The middle of a door is not a standing state. The doors at the start of each
  run come from the mind, and they are not set to the middle (rule C of
  section 5). So the route is not the shortest one by default.
+ Until `animo` gives the doors, a stub gives them. The stub holds the doors and
  moves them by the rules of section 5. The word stub is in its name. It is taken
  out when a real part gives the doors from `animo`. The tasklist holds this
  condition.
+ A new route point is put in the table of section 2 first, and then in the
  code.

---

## 5. Why the route must differ each time

On 2026-12-13 the master said four things:

+ A route that is the same each time is wrong at the root. A person does not walk
  the same way to the office each day, and the difference is not a random number.
+ The shortest way must not be the default. The world is not like that.
+ In the real world a choice is made by chance too.
+ A person puts out the ways he says no to. Among the ways he says yes to, he
  hardly thinks of the shortest or of the use of effort.

Why it was the same then (checked in the code on 2026-12-13, before the rules below were built):

+ There is no random number in `Scripts` or `Runtime`.
+ The costs are constants, and the search takes the one way of least cost.
+ The guide does not read the mind, and what happened in a run is not carried to
  the next run.
+ In the runs on the PC on the same day, the choices were the same each time.
  Only the angle of a turn moved, by up to 5 degrees.

The order of a choice, from the words of the master:

| No. | Step | What it is | Route point |
| --- | --- | --- | --- |
| 1 | No | A move that the NPC says no to is put out. The line of no comes from the doors (rule E). | 2 Moves |
| 2 | Yes | Among the ways that are left, no way is the one to take by length. The ways of the band are all yes, and the cost only gives a weak order (rules A and F). | 3 Cost, 4 Search |
| 3 | Chance | One way of the band is taken by the seed of the run (rules D and F). | 5 Tie |
| 4 | Yield | If no way is left, the line of no is moved back a step at a time until there is a way (rule B). | 2 Moves |

Why the way of a person differs, and what is made of it:

| No. | Why the way of a person differs | What is made |
| --- | --- | --- |
| 1 | The state of the day: hurry, being tired, mood. The same move is a yes on one day and a no on another. | The doors move the line of no (rule E), and the doors are carried from run to run (rule C). |
| 2 | Several ways are yes. The one taken is not chosen by length, and it comes by chance. | A band of ways and a seed (rules D and F). |
| 3 | The world changes: signals, people, weather. | Not made. The levels do not move now (section 7). |
| 4 | The body is not exact: the place of the foot is not the same each time. | Not made. The body already turns by up to 5 degrees, but the cells of the route do not change by it. |

Rules:

+ Rule A, the felt cost. The cost that the search uses is the base cost times a
  factor. The factor is 1 when the door is at the middle or under it. It goes up
  as the door goes up. It is never under 1. It does not choose the way. It gives
  a weak order of the ways inside the band (rule F). The first guess of which
  door goes with which cost (not checked):

  | No. | Door | Cost it raises |
  | --- | --- | --- |
  | 1 | Fear | A jump and a drop |
  | 2 | Fatigue | A climb |

  The doors Curiosity and Sense of direction do not change a cost. They are read
  by Tie, Goal, Edge and Look (section 2).
+ Rule B, the goal. A way that exists is never shut for good. If the moves that
  are let in give no way to the goal (or, where Home is not seen, to an edge),
  the line of no is moved back one step at a time, for this search only. The mind
  is not changed. At the last step every move is let in, so the NPC reaches the
  goal when a way exists. The factor of rule A is never under 1 and it has an end,
  so the straight-run guess (`Ways.Far`) is still under the real cost.
+ Rule C, the carry. The doors are not set back at the start of a run, and they
  are not set to the middle. What happened in a run moves them by fixed rules,
  through `IMind.Affect(need, delta)`: running and climbing raise Fatigue, a drop
  or a fall raises Fear, and time brings each door back toward the middle. The
  size of each move is not set here. It is set in the tasklist, and measured on
  the PC. Until `animo` gives it, the stub moves the doors by these rules. The
  doors at the start of the first run come from the mind of the day. The stub
  gives a fixed list that goes by the number of the run, so that no run starts at
  the middle by rule.
+ Rule D, the seed. A random number is not taken without a seed. At the start of
  each run one seed is taken, and the log holds it with the doors at the start.
  The same doors and the same seed give the same route, so a run can be made
  again. The routes differ between runs because the doors and the seed are not
  the same at the start of each run. The seed is one whole number of state, so no
  garbage is made.
+ Rule E, the line of no. Each door sets a line for the moves that it is read
  by (the table of rule A is the first guess). A move that is past the line is
  not let in by Moves: it is not a way for this search. The line is not a cost.
  The size of the line for each move is not set here. It is set in the tasklist,
  and measured on the PC.
+ Rule F, the band and the pick. The ways to the goal that use only the moves
  that are let in are the ways of the band, when their felt cost is within a wide
  band over the least. Search takes the band and Tie takes one way of it by the
  seed. How wide the band is is not set here. It is measured on the PC. It is
  wide, since the NPC does not think much of length. How the way is taken from
  the band in the code is not set here.

What this does not do:

+ On a map that has one way only, the route is the same. Where Home is not seen,
  Edge, Goal, Look and Tie still change with the doors and the seed, so the
  search for Home differs even on such a map (not checked: section 7).
+ A way outside the band, or one that uses a move that is put out, is not taken
  unless rule B has to move the line back.

---

### Rule G: the habit of a run

At the start of a run the seed picks one way for each of Goal, Edge and Look
(`Habit.Of`). A seed of 0 picks the first way of each, which is what the code
did before. A pick does not change in the run. The numbers are first guesses,
set and not measured.

| No. | Point | Ways | What each way does |
| --- | --- | --- | --- |
| 1 | Goal (3) | 0 Goal-1 (now) | Home if there is a way to it, if not, an edge |
| 2 | Goal (3) | 1 Goal-2 | When a way to Home is known, an edge is gone to first if the way to it has less than `NEAR_EDGE` (0.5) times the steps of the way to Home |
| 3 | Goal (3) | 2 Goal-3 | An edge is gone to first if the way to Home has `MANY_JUMPS` (2) jumps or more |
| 4 | Edge (5) | 0 Edge-1 (now) | The nearest edge, by cost |
| 5 | Edge (5) | 1 Edge-2 | The edge that costs the most to reach |
| 6 | Edge (5) | 2 Edge-3 | When Home is known, the edge nearest to it in a straight line; if not, the nearest by cost |
| 7 | Edge (5) | 3 Edge-4 | The edge with the least turn from the heading now |
| 8 | Edge (5) | 4 Edge-5 | The edge with the most cells next to it that are not seen |
| 9 | Look (4) | 0 Look-1 (now) | Only when stuck, the nearest direction first, the right side on a tie |
| 10 | Look (4) | 1 Look-2 | The left side on a tie |
| 11 | Look (4) | 2 Look-3 | When a turn is needed, the first turn is to the unseen direction nearest to the back (11.7.14 of `docs/modio_spec.md`). It does not look round before it goes to an edge |
| 12 | Look (4) | 3 Look-4 | When Home is known, the first turn is to the side of Home |

Goal-2 and Goal-3 are trips to an edge, at most `MOST_TRIPS` (2) in a run, so
that the body still reaches Home. Goal-4 is what the guide does now: an edge with
no way to it is marked, and another edge is taken. Look-5 (one turn, and then it
gives up) is not built, since the body could be left with no way to Home, and
every run has to reach Home.

---

### Rule H: the want to climb

A child who sees a block that can be climbed climbs it, and then the next one,
until the want is gone. The guide does the same. There is no number of climbs
for a run, and no chance of a climb. The want is a state of the mind, and the
mind moves it by the rules of rule C. It is not a way of the habit, so the seed
does not set it.

| No. | Rule of H |
| --- | --- |
| 1 | The want holds when Curiosity is greater than Fatigue (`TopWay.Wants`). When they are equal, it does not hold |
| 2 | While the want holds and a top is in view, the guide goes to the nearest top first. It does so when Home is seen and there is a way to Home too |
| 3 | A top is the nearest seen cell that the body can stand on, that is at least `CLIMB_VIEW` (0.5) m higher than the cell it stands on, that it has not stood on in this run, that the line of no (rule E) does not put out, and the way to it has a climb step. A face that cannot be climbed is never a top |
| 4 | There is no limit on the climbs in a run. The limit is in the mind: each climb that is done takes `CURIOSITY_PER_CLIMB` (0.25) off Curiosity, and puts `FATIGUE_PER_CLIMB` (0.1) on Fatigue |
| 5 | A climb that fails changes neither door, since a want that is not met stays (5.5 and 5.6 of `docs/modio_spec.md`). The top that failed is marked, so the guide does not go to it again in this run |
| 6 | With time both doors go back toward the middle (rule C), so the want comes back after a rest |
| 7 | When Curiosity is not greater than Fatigue, the guide takes no top for play, and goes on to Home as before. So a run still ends at Home |
| 8 | The doors at the start have a Curiosity for each entry. The first guesses are 0.7, 0.3, 0.5 and 0.6 for the entries 0 to 3 |
| 9 | The same mind and the same seed give the same pick (rule D). The pick makes no garbage |

The numbers `CLIMB_VIEW`, `CURIOSITY_PER_CLIMB`, `FATIGUE_PER_CLIMB` and the
start values are first guesses, set and not measured. The fall of 0.25 for a
climb is the size of the fall of `curiosity` in the rule `rule_explore` of
`animo`, on a scale of 0 to 1.

---

## 6. Candidates

Each name is the route point and the number of the candidate. The one marked
"now" is what the code does now. The one marked "chosen" is chosen in section 5
on 2026-12-13, and is built (section 8). The others are not chosen.

Sight (now: reach 30, half yaw 90, half pitch 45, eye height 1.6):

| No. | Candidate |
| --- | --- |
| Sight-1 | The reach is shorter when fear is high (`SightLimit.Reach` of TASK-075). Built: the reach times 1 less 0.5 times fear, a first guess |

Other candidates for Sight are not listed yet.

Moves:

| No. | Candidate | Note |
| --- | --- | --- |
| Moves-1 | Run, climb, drop and jump (now) | |
| Moves-2 | No jump (run and climb only) | Some levels may have no way (not checked) |
| Moves-3 | No drop, so that it does not go where it cannot come back | |
| Moves-4 | A lower limit on the length of a jump | |
| Moves-5 | A higher limit on the length of a jump | The body may not reach (not checked) |
| Moves-6 | A line of no from the doors, moved back a step at a time when no way is left (rules E and B) | Chosen. It takes the place of Moves-2 and Moves-3 as the main way, since moving the line back answers their note "some levels may have no way" |

Cost (now: run 0.28 for each 1 m, climb 1.6, drop 1.0 and 0.3 for each step
down, jump 1.2 and 0.25 for each cell, a corner 1.414 times):

| No. | Candidate | Note |
| --- | --- | --- |
| Cost-1 | The least time, with these costs (now) | The base of the felt cost. It is not the default of the route |
| Cost-2 | Cautious: a jump and a drop cost more | |
| Cost-3 | Bold: a jump costs less | |
| Cost-4 | Lazy: a climb costs more | `animo` has a fatigue Need |
| Cost-5 | Keep to seen floor: a cell on an edge, or next to a drop, costs more | |
| Cost-7 | A climb costs less when Curiosity is high (not built; it is taken up after rule H is measured on the PC) | |
| Cost-6 | Felt cost: the base cost times a factor from Fear and Fatigue (rule A of section 5) | Chosen, as a weak order only. It is built already (TASK-079) |

Search:

| No. | Candidate | Note |
| --- | --- | --- |
| Search-1 | The least cost (now) | Put out as the default by section 5 |
| Search-2 | Go to the cell nearest to Home, and come back at a dead end | Not the shortest |
| Search-3 | Go on as far as it can, and come back at a dead end | Not the shortest |
| Search-4 | Go the way that was gone before | Needs a memory |
| Search-5 | Take any way within a wide band of the least felt cost, with the moves that are let in | Chosen (rule F). It was not chosen before the master said that a person does not think of the shortest |

Tie:

| No. | Candidate |
| --- | --- |
| Tie-1 | The order of the moves in the code (now) |
| Tie-2 | The right side first |
| Tie-3 | The left side first |
| Tie-4 | The way with the least number of turns first |
| Tie-5 | A random choice with a seed, so that it can be made again (chosen: rules D and F) |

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
| Look-3 | The first turn to the back (the first guess of "at each new cell" was put away on 2026-12-13) |
| Look-4 | The direction of Home first |
| Look-5 | One turn only, and then it gives up |

---

## 7. Not checked

+ What a short reach does to the route of Level_2. All the boxes of Levels 1
  to 3 are within 30 m of the start now.
+ The routes of Level_1, Level_2 and Level_3 on the PC all had jumps. Whether
  another route exists is not checked. If there is none, then when Fear is high
  the line of no puts the jump out, there is no way, and rule B has to move the
  line back each time. Then the line of no changes little there. A map made on the
  desk with two routes, one with a jump and one without, is needed to test it.
+ The size of the line of no for each move, and which door goes with which move
  (rules A and E). Both are measured on the PC.
+ How wide the band is (rule F), and how the way is taken from the band in the
  code. How long the search takes with it is not measured. The frame has to
  stay free of garbage (rule D, and the zero garbage rule of the tasklist).
+ Where the seed comes from. A clock at the start of the run is the first guess.
+ Whether a route that comes from the band looks like the walk of a person, and
  not like a wander. This is seen on the PC, with the log of the doors, the seed
  and the route of each run.
+ The size of each move of the doors (rule C), and the list of the doors at the
  start that the stub gives. Both are measured on the PC.
+ How many different routes come in 10 runs of each of Level_1, Level_2 and
  Level_3, on the PC. A level with one way only gives one route.
+ A climb of 1.0 m on the PC was done on 2026-12-14: Level_2, 1 run of 6, and the log has `done; Climb from (-1,0,1) to (-1,1,2)`. It came from the first form (one trip to a top, as a way of the habit), which rule H takes the place of. One climb tells nothing about how often a climb fails, and that is not measured.
+ How many climbs come in 10 runs of each of Level_1, Level_2 and Level_3 with rule H, how many climbs fail, and whether the time to Home stays near what it is now. The numbers `CLIMB_VIEW`, `CURIOSITY_PER_CLIMB`, `FATIGUE_PER_CLIMB` and the start values of Curiosity are set from this. On the desk, Level_1 has 9 cells that a climb reaches, Level_2 has 13 and Level_3 has 9, and all of them can be reached from the start. Whether a want that never ends in a wide level keeps the body from Home too long, and whether Fatigue ends it in time, is also not checked. On the PC on 2026-12-14, 3 runs of Level_2 with rule H gave 1 climb that was done and 0 that failed. The want held in 1 run only (Curiosity 70 and Fatigue 60 at the start), and it was gone after the climb. In the other 2 runs it did not hold (50 against 85, and 30 against 40), and the guide did not climb. 3 runs are too few: the rest is still to be measured.
+ One of the 3 runs of Level_2 on the PC on 2026-12-14 ended before Home: after a jump of 5 cells down to a floor 2 m lower, at (1,-2,14), with Home seen, the guide turned twice and ended with `no way from (1,-2,14)`. The floor goes on to z 18.75, so a way on is there. No climb had failed in the run, and no cell was marked blocked, so the want to climb is not the cause as far as the log shows. The 13 runs before did not end so, and a run on the desk with the same seed did not end so. The guide of that run is ended (TASK-114); an end before Home is now in TASK-089.
+ The corner ways of `Ways` (a step to the side and ahead at once, 4 of the 8 ways, 2026-12-15). A corner way costs 1.414 times a run, so the search takes it each time that both side cells fit, for 1 m costs 0.40 seconds that way and 0.56 seconds in two straight steps. The master asked why the NPC takes a corner way. A person crosses open floor at an angle too, but not by the same angle each time, and the rule "no default of the shortest" (section 5) is not in this cost yet. Ideas to weigh, none decided: a small spread of the cost of a corner way from `Chance` (for each cell and step, as rule F); a cost for a turn, so a route with less turns is taken; or no change. Nothing is changed.
+ The world that changes (row 3 of section 5): the levels do not move now, so it is not made.
+ Whether the doors that are carried (rule C) stay between two plays of a level,
  on the PC. `SharedMind` keeps one mind in a static field, and it is not checked
  that a new play keeps it.

---

## 8. What the code does now

Checked in the code on 2026-12-23. All the rules A to H are built.

| No. | Rule | Place | What it does now |
| --- | --- | --- | --- |
| 1 | A, the felt cost | `Cost.Factor`, `Cost.Of` | The factor from Fear (a jump, a drop) and Fatigue (a climb) |
| 2 | B, the goal | `Search`, `Line.Limit` | When no way is left the line goes from 0.8 to 0.9 and then to 1, for that search only |
| 3 | C, the carry | `SharedMind`, `StubMind` | One mind goes through the levels; the doors at the start come from a list of 4, by the seed |
| 4 | D, the seed | `Chance`, `SharedMind.Begin` | One seed for each run, from the clock; it is in the log with the doors |
| 5 | E, the line of no | `Line.Lets`, asked in `Search` | A jump and a drop go out when Fear is over the line, and a climb when Fatigue is. The steps are made once for all (`StepTable`, 13.60 of `docs/modio_spec.md`), so the line is put on them in the search and not in `Ways.Steps` |
| 6 | F, the band and the pick | `Search` | The cost of each step is made up to `BAND` (0.5) times more by the seed. It is one way of a wide band, and not a list of the ways |
| 7 | G, the habit | `Habit`, `MindUse`, `Edges`, `Turns` | As in section 5 |
| 8 | H, the want to climb | `TopWay.Wants`, `Tops` | As in section 5. Before Home is seen a near block comes first and the want is not asked (13.58 of `docs/modio_spec.md`); rule E still holds, so an NPC with much Fatigue does not climb |
| 9 | Sight-1 | `SightLimit.Reach`, called in `CellWalkEdge` | The reach is shorter when Fear is high |
