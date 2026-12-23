# The route points

> Made 2026-12-13, on the word of the master, and written again the same day at
> his GO. This file is the source for the route points. The tables in
> `TASKLIST.md` do not copy it. The names of the points are fixed. What is
> chosen is in section 5 and is marked "chosen" in section 6. What is
> built is in section 8 (written again on 2026-12-23).

---

## 1. What a route point is

A route point is a place in the rules where the nature of the NPC may change
the route. It is not a place on the map, and it is not a way point (a stop on
the way). No route is made before the NPC goes: the route is what is left
behind it.

In this file an edge is an edge of the known: a cell next to a cell that is not seen. It is not the thin Unity edge of the older tasks, and it is not the edge of a drop.

The NPC does not look for the shortest way, and it does not look for the way
of least effort. A person first puts out the ways that he says no to, and then
goes to one of the places that are left, with no thought of length (section 5).
On 2026-12-23 the master said that the way of least effort goes out of the code.
The rules of the route points follow that order.

The nature comes from the mind of the NPC through doors (section 3). A route
point reads the doors, and the seed of the run (rule D of section 5). It does
not read the mind in another way, and it does not take a number from the side.

---

## 2. The route points

The numbers are for talk only. The names are the ones to use. Written again on 2026-12-23: the points Cost, Search and Tie are ended, since no cost is in the choice any more, and Edge is one with Goal. How a pick is made is in `docs/modio_spec.md` 13.4.

| No. | Name | Place in the code | What it decides | Door it reads (a guess) |
| --- | --- | --- | --- | --- |
| 1 | Sight | `SightLimit` | What is seen | Fear |
| 2 | Moves | `Line.Lets` | Which of run, climb, drop and jump are let in. This is the "no" (rule E) | Fear, Fatigue |
| 6 | Goal | `NextMove` | Which top is the next place, by chance among those that can be gone to | Fear, Fatigue (rule F), Curiosity (rule H) |
| 8 | Look | `LookRound`, `Look.Next` | When to look round, and in which order | Sense of direction |

Not route points:

+ The way the body runs a step is how well the body runs. It does not choose the route.
+ The memory of places (`docs/place_memory_design.md`) has no wire to the guide.

---

## 3. The doors

The doors are the values of the mind, each from 0 to 1: Fear, Fatigue, Curiosity
and Sense of direction. They are the doors of `IMind` that TASK-075 makes
(`Need(string)` and `SenseOfDirection`).

Checked on 2026-12-23:

+ `IMind` holds `Behavior`, `Lock` and `Affect` only. The guide does not read
  it. It reads the doors by `IRouteMind`, and `StubMind`, the stand-in, is behind
  it (Fear, Fatigue and Curiosity). There is no door of Sense of direction in the code.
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
| 2 | Yes | Every place that can be gone to from here with the moves that are left is a yes. None is better for being near. | 6 Goal |
| 3 | Chance | One of them is taken by the seed of the run (rules D and F). | 6 Goal |
| 4 | Yield | If no place is left, the line of no is moved back a step at a time until there is one (rule B). | 2 Moves |

Why the way of a person differs, and what is made of it:

| No. | Why the way of a person differs | What is made |
| --- | --- | --- |
| 1 | The state of the day: hurry, being tired, mood. The same move is a yes on one day and a no on another. | The doors move the line of no (rule E), and the doors are carried from run to run (rule C). |
| 2 | Several places are yes. The one taken is not chosen by length, and it comes by chance. | The pick by the seed (rules D and F). |
| 3 | The world changes: signals, people, weather. | Not made. The levels do not move now (section 7). |
| 4 | The body is not exact: the place of the foot is not the same each time. | Not made. |

Rules:

+ Rule A, the felt cost, is ended on 2026-12-23. No cost is in the choice.
+ Rule B, the goal. A place that can be gone to is never shut for good. If the
  moves that are let in give no place, the line of no is moved back one step at a
  time, for this pick only. The mind is not changed. At the last step every move
  is let in.
+ Rule C, the carry. The doors are not set back at the start of a run, and they
  are not set to the middle. What happened in a run moves them by fixed rules,
  through `IMind.Affect(need, delta)`: running and climbing raise Fatigue, a drop
  or a fall raises Fear, and time brings each door back toward the middle. The
  size of each move is measured on the PC. Until `animo` gives it, the stub moves
  the doors by these rules. The doors at the start of the first run come from the
  mind of the day. The stub gives a fixed list that goes by the number of the run,
  so that no run starts at the middle by rule.
+ Rule D, the seed. A random number is not taken without a seed. At the start of
  each run one seed is taken, and the log holds it with the doors at the start.
  The same doors and the same seed give the same picks, so a run can be made
  again. The seed is one whole number of state, so no garbage is made.
+ Rule E, the line of no. Each door sets a line for the moves that it is read by:
  Fear for a jump and a drop, Fatigue for a climb. A move that is past the line is
  not let in. The line is not a cost.
+ Rule F, the pick. Each top in the pick has tickets, and one ticket is drawn
  (`docs/modio_spec.md` 13.4.6). The tickets come from the kind of the step and
  the doors: Fear takes from a jump and a drop, Fatigue from a climb, and a run
  has all of them. They are not a cost: no length, no time and no use of effort
  is in them (the word of the master on 2026-12-23: the mind shows in the pick).
  There is no band over the least.

What this does not do:

+ On a map that has one place to go to each time, the route is the same but for
  where it goes over the floors.

---

### Rule G: the habit of a run

At the start of a run the seed picks one way to look round (`Habit.Of`). A pick does not change in the run. The ways of Goal and Edge (the nearest, the dearest, the least turn, the most not seen, and the trips) are ended on 2026-12-23: each of them looked for a best one.

| No. | Point | Ways | What each way does |
| --- | --- | --- | --- |
| 1 | Look (4) | 0 Look-1 | Only when stuck, the nearest direction first, the right side on a tie |
| 2 | Look (4) | 1 Look-2 | The left side on a tie |
| 3 | Look (4) | 2 Look-3 | When a turn is needed, the first turn is to the unseen direction nearest to the back |
| 4 | Look (4) | 3 Look-4 | When Home is known, the first turn is to the side of Home |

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
| 2 | While the want holds, the guide goes to a higher top that can be gone to first (row 4 of 13.4.5 of `docs/modio_spec.md`), one by chance. It does so when Home is seen too, unless Home can be gone to in one move |
| 3 | A higher top is a seen top that the body can stand on, that is at least `CLIMB_VIEW` (0.5) m higher than the place it stands on, that it has not stood on in this run, and that the line of no (rule E) does not put out. A face that cannot be climbed is never a top |
| 4 | There is no limit on the climbs in a run. The limit is in the mind: each climb that is done takes `CURIOSITY_PER_CLIMB` (0.25) off Curiosity, and puts `FATIGUE_PER_CLIMB` (0.1) on Fatigue |
| 5 | A climb that fails changes neither door, since a want that is not met stays (5.5 and 5.6 of `docs/modio_spec.md`). The top that failed is marked, so the guide does not go to it again in this run |
| 6 | With time both doors go back toward the middle (rule C), so the want comes back after a rest |
| 7 | When Curiosity is not greater than Fatigue, the guide puts no higher top first, and goes on as in the other rows |
| 8 | The doors at the start have a Curiosity for each entry. The first guesses are 0.7, 0.3, 0.5 and 0.6 for the entries 0 to 3 |
| 9 | The same mind and the same seed give the same pick (rule D). The pick makes no garbage |

The numbers `CLIMB_VIEW`, `CURIOSITY_PER_CLIMB`, `FATIGUE_PER_CLIMB` and the
start values are first guesses, set and not measured. The fall of 0.25 for a
climb is the size of the fall of `curiosity` in the rule `rule_explore` of
`animo`, on a scale of 0 to 1.

---

## 6. Candidates

The candidates of Cost, Search, Tie, Goal and Edge are ended on 2026-12-23. Those that are in use are in section 5: Sight-1 (the reach is shorter when Fear is high), Moves-6 (the line of no, moved back a step at a time), and Look-1 to Look-4.

---

## 7. Not checked

+ The size of the line of no for each move, and which door goes with which move (rule E). Both are measured on the PC.
+ Whether a route that comes from the pick looks like the walk of a person, and not like a wander. This is seen on the PC, with the log of the doors, the seed and the row of each pick.
+ How much the routes are different, Home and the falls: `docs/modio_spec.md` 13.61.3. A sign of it, with no body, is in `docs/route_sim_spec.md` 10.
+ The size of each move of the doors (rule C), and the list of the doors at the start that the stub gives.
+ How many climbs come with rule H, and how many fail. The numbers `CLIMB_VIEW`, `CURIOSITY_PER_CLIMB`, `FATIGUE_PER_CLIMB` and the start values of Curiosity are set from this.
+ The world that changes (row 3 of section 5): the levels do not move now, so it is not made.
+ Whether the doors that are carried (rule C) stay between two plays of a level, on the PC. `SharedMind` keeps one mind in a static field, and it is not checked that a new play keeps it.

---

## 8. What the code does now

Checked in the code on 2026-12-23, after steps 1 to 5 of `TASK-156`. It is as sections 2 and 5 say. It is not seen on the PC yet.

| No. | Rule | Place | What it does now |
| --- | --- | --- | --- |
| 1 | A, ended | | Gone |
| 2 | B, the goal | `Guide.Next`, `Line.Limit` | The line goes from 0.8 to 0.9 and then to 1, for that pick only |
| 3 | C, the carry | `SharedMind`, `StubMind` | One mind goes through the levels; the doors at the start come from a list of 4, by the seed |
| 4 | D, the seed | `Chance`, `SharedMind.Begin` | One seed for each run, from the clock; it is in the line of marks of the log with the doors at the start (made on 2026-12-23: before, it was in the console only) |
| 5 | E, the line of no | `Line.Lets`, asked in `NextMove` | A jump and a drop go out when Fear is over the line, and a climb when Fatigue is |
| 6 | F, the pick | `NextMove` | By the tickets of the mind, and by the area of the leaves |
| 7 | G, the habit | `Habit`, `MindUse`, `LookRound` | The way to look round |
| 8 | H, the want to climb | `TopWay.Wants`, `NextMove` | Row 4 of 13.4.5 |
| 9 | Sight-1 | `SightLimit.Reach`, called in `CellWalkEdge` | The reach is shorter when Fear is high |
