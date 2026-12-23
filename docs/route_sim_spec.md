# The route simulator

> Made 2026-12-23, on the word of the master. **The master said GO the same day (no garbage, tests first).** What is made is in section 8.
> This file stands by itself: what the tool is, what it does, and how far it can be believed are all here.

---

## 1. What it is

A tool that makes the choices of the NPC again and again, with no Unity and no body. It answers one question: **where does the NPC choose to go?** It does not answer how the body gets there.

The choice is plain C# with no Unity in it. So the tool does not copy the choice: it calls the same code that the game calls. What is not the game is one thing only: **each move is taken as done, and the body is put down at the end of it.**

### 1.1 What it can tell and what it can not

| No. | Question | Told by the tool | Told by the PC |
| --- | --- | --- | --- |
| 1 | How much the routes are different, by the panels | A sign, not a proof | yes |
| 2 | Whether the runs begin alike | yes | yes |
| 3 | Going about on one floor, going back, a dead end | yes | yes |
| 4 | Whether the mind changes the route | yes | yes |
| 5 | A run that never gets to Home by its choices | yes | yes |
| 6 | Falls, climbs that fail, jumps that land short | **never** | yes |
| 7 | The seconds of a run, and the 50 s | **never** | yes |

### 1.2 The place of it beside the older rules

| No. | Rule that stands | What it means here |
| --- | --- | --- |
| 1 | No copy of the body or of the way Unity moves it is made again (`docs/modio_spec.md` 11.6) | The tool has no speed, no fall, no push and no touch of a box. A move has a start and an end, and nothing is worked out between them but what the eye sees on a straight run |
| 2 | No number from the desk is a proof | The aim of 13.61.3 is met on the PC only. A report of the tool says so in its first line |
| 3 | A test does not run a whole level | The runs of the tool are not in `Tests~`. The tests of the tool are small worlds of a few boxes |
| 4 | Every tool is C# in the repository | `Tools~/Simulator`, so Unity does not read it |

---

## 2. The parts

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef game fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef tool fill:#FFE0C2,stroke:#F7893B,color:#343A4A

    START["Start: the boxes, the place, Home, the seed, the mind"]:::tool
    LOOK["Look: Known marks the leaves in sight"]:::game
    CHOOSE["Choose: the rows of 13.4.5, by NextMove and LookRound"]:::game
    TURN["Turn the eye a step"]:::tool
    PUT["Put the body at the end of the move"]:::tool
    TELL["Tell the mind that the move is done"]:::game
    END["Home, or nothing to go to, or too many moves"]:::tool

    START --> LOOK
    LOOK --> CHOOSE
    CHOOSE -->|look round| TURN
    TURN --> LOOK
    CHOOSE -->|a move| PUT
    PUT --> TELL
    TELL --> LOOK
    CHOOSE -->|the end| END
```

Grey is the code of the game. Orange is the tool.

| No. | Part | Where | New |
| --- | --- | --- | --- |
| 1 | `LeafWorld`, `Tree`, `StepTable`, `Known`, `Seen` | `Scripts/Core/World`, `Route` | no |
| 2 | `NextMove`, `LookRound`, `Trail`, `MindUse` | `Scripts/Core/Mind` | no |
| 3 | `StubMind`, `SharedMind`, `SightLimit`, `Chance` | `Scripts/Core` | no |
| 4 | **`RouteChoice`**: the order of 13.4.5 (rows 1 to 5, the look round, rows 7 to 10, the line of no moved back), and what is kept beside it: the tops stood on, forward, Home when it is seen, and what the mind gives | `Scripts/Core/Mind` | **moved out of `Guide.Next`** |
| 5 | `RouteRun` and `IRouteGoal`: one run, the loop of the picture | `Tools~/Simulator` | yes |
| 6 | `RouteLevel`: many runs of one level, and the report | `Tools~/Simulator` | yes |
| 7 | `LogCheck`: the choices of a log of the PC, made again (section 6) | `Tools~/Simulator` | yes |
| 8 | `PanelPath`, `RunLog` | `Tools~/Measure` | no, used as they are |

Row 4 is the one change in the code of the game. Today that order is inside `Guide.Next`. If the tool wrote the order again, there would be two of it, and one day they would not agree. So it is moved to one part that the guide and the tool both call. The NPC does nothing new by it, and every test of the guide must pass as it is.

---

## 3. One run

| No. | Step | Rule |
| --- | --- | --- |
| 1 | The world | From the line `boxes` of a move log of the PC. So the level is the one that was played |
| 2 | The start | The first record on the ground in the same log: the place and the heading |
| 3 | Home | From the line `marks` of the same log, or from `--home <across>,<up>,<ahead>` for a log that has no such line. It is given to the run only when `Known.SeesPlace` says that it is in sight, as in the game |
| 4 | The seed | Made from the number of the run by a mix of its bits, and not 1, 2, 3: the start of the mind goes by the last two bits of the seed, so with 1, 2, 3 the three runs of a group would always have three other minds, and look more different than they are. The same number gives the same run |
| 5 | The mind | `StubMind.Start` with the seed, as the first run of a play in the game. With `--carry` the mind goes on to the next run, as it does from level to level |
| 6 | The choice | `RouteChoice`, at the leaf of the body |
| 7 | What the guide keeps | The tops that were stood on, the leaves, and the sense of forward are kept at the start and at the end of each move, by the same calls as in `Guide.Next` |
| 8 | The end | The goal is walked to; or a run goes by it (section 3.3); or nothing to go to; or 300 moves |

### 3.1 What a move does

The body first turns to its target, and then it is put at the stand place of the leaf that the step comes to. Before a climb it goes to the place before the block that `Climb.Place` gives. After it, it is put just over the side of the top on that line (`Ways.OverTop`), since `Climb` ends there and not in the middle. What the eye sees on the way is taken so:

| No. | Kind | Eye on the way | Panels gone over |
| --- | --- | --- | --- |
| 1 | Run | A look at each 0.25 m of the straight line, facing along it. `NextMove` took the line only when it is clear | Those under the line, asked at each 0.05 m |
| 2 | Jump, drop | A look at each 0.25 m of the line, at the height that `JumpFlight.HeightAt` gives (the sum that `Ways` uses for its table). In 1 of the 3 logs of 2026-12-22 Home was found in the air of a jump, so the air can not be left out | Those under the start and the end |
| 3 | Climb | A look at the start, facing the block, and a look at the end | Those under the start and the end |
| 4 | A turn: before a move, and in the look round | The heading goes 1.08 degrees at a time (120 degrees in a second, a frame of 0.009 s as in the 3 logs), with a look at each. The size matters: `LookRound` asks for a move at each 12th call | The one under the body |

The eye is the eye of the game: 1.6 m over the body, 30 m of reach (less with Fear, by `SightLimit`), 90 degrees to each side, 45 degrees up and down. When the floor round the feet is not seen it looks down too (`LeafWorld.FeetNeeded`), as in the game.

### 3.2 The seconds that the mind is told

The mind gets tired by the seconds of a run and rests with time, so it must be told some. These seconds are for the mind only. **No report shows them.**

| No. | Kind | Seconds | Where from |
| --- | --- | --- | --- |
| 1 | Run | The length over 4.0 m in a second | 3 logs of `Level_1`, 2026-12-22: 3.96 to 3.99 |
| 2 | Turn | The angle over 120 degrees in a second | `Walk.TURN_SPEED` |
| 3 | Jump | 1.3 | The same logs, 8 jumps: 1.1, 1.4 and 1.3 in the mean of each run |
| 4 | Drop | 1.2 | The same logs, 4 drops: 1.2, 1.2 and 1.4 |
| 5 | Climb | 1.3 | The same logs, 8 climbs: 0.7 to 2.1 |

### 3.3 The goal can be changed

The master: with `germio` and `modio` he wants to make games in which many NPCs live by their own mind, with no Home at all. So a run does not know Home. It knows a goal, `IRouteGoal`, that answers three things: where it is, whether the eye sees it, and whether a body at a place has got to it.

| No. | Goal | Now |
| --- | --- | --- |
| 1 | `HomeGoal`: seen by `Known.SeesPlace`; got to when the body is at 0.5 m or less from its middle, across and ahead, with the feet at 1 m or less from its floor | made |
| 2 | A friend that moves, a floor to paint, a walk with no goal | Not made. Each is a new class, and `RouteRun` is not changed for it |

The pick itself (`NextMove`) still knows one goal place, under the name of Home. To give it more is not in this tool.

### 3.4 Garbage

The world and the table of the steps are made one time for a level. Each run makes its own NPC at its start, as the game does. From the first look to the end of the run there is no garbage. The report makes text, after the runs.

---

## 4. The report

`dotnet run --project Tools~/Simulator/Modio.Simulator.csproj -- --level Level_1 a.log --runs 300`

The first line is always: `choices only: every move is taken as done; the aim is read on the PC`.

| No. | Number | How it is made | What a bad one means |
| --- | --- | --- | --- |
| 1 | Home | How many runs get there | The rows let the NPC down: a dead end or a loop |
| 2 | Moves | The least, the middle and the most | A long tail is an NPC that goes about |
| 3 | **The middle one of 3** | Runs 1 to 3 are one group, 4 to 6 the next. For each group the middle one of its three pairs, by the panels (13.61.1). Told: how many groups in 100 are 0.75 or more, and the middle group. 300 runs are 100 groups, and the number is then good to about 10 in 100 | **The rule is not good enough under 90 in 100.** The aim asks for all three levels: with 50 in 100 each, all three are met in 1 time of 8; with 90, in 7 of 10 |
| 4 | **The start** | For moves 1 to 5: how many runs in 100 go to the top that is gone to the most, and among how many tops the pick was | Near 100: the runs begin alike. With one top only to go to, it is the level and not the rule |
| 5 | The rows | How many of the moves come from each row of 13.4.5 | Many of row 7, 9 and 10: going about and going back |
| 6 | Panels gone over again | The area of the panels gone over more than one time, over the whole area, in the middle run | The same |
| 7 | By the mind | Rows 1 to 3 again, for each of the four starts of the mind | All alike: the mind does not show |
| 8 | The run with the most moves | Its seed and its rows in order | It can be made again with `--seed` and read step by step |

With `--seed 57` one run is written move by move: the row, how many tops were in it, the kind of the step, the leaf and the place.

---

## 5. Edge cases

| No. | Case | What is done |
| --- | --- | --- |
| 1 | The log has no line `boxes`, or there is no Home from it or from `--home` | The tool stops with an error that names the file |
| 2 | Nothing to go to | The run ends as not at Home, with its last leaf in the report |
| 3 | 300 moves | The run ends as not at Home, and is named as a loop |
| 4 | A run with little room for a landing (row 8) | Taken as done, as every move. Row 5 of the report tells how often it is used, since such a jump is the one that falls on the PC |
| 5 | Less than 3 runs | Row 3 of the report is `none` |
| 6 | A number of runs that 3 does not divide | The runs left over are not in row 3 |
| 7 | A log from before the code of 13.4 | It is good for the boxes, the start and Home. It is no good for section 6 |
| 8 | A log with a fall, or with more than one level in it | The guide was made again in the middle (the wish of a record goes back to 0), and the line `marks` has only the last one. Check 1 stops with an error that says so |
| 9 | A log whose first records are gone (the ring holds 12000 records, about 105 s) | Check 1 stops with an error: what was seen before is not known |

---

## 6. How far it can be believed

This is the heart of the tool. It is checked in two ways, and both need logs from the PC that are made with the code of 13.4. **There are none yet.** Till then a report has a second line: `not checked against the PC`.

| No. | Check | How | Good when |
| --- | --- | --- | --- |
| 1 | The same choice | The whole `Guide` is made again and is given the log, frame by frame: the place, the heading, the speed, the ground and the time, with the same eye before it, as in `CellWalkEdge.Update`. The seed and the mind are those of the log. The picks are set beside the wishes of the log, in order, till the first one that is not the same | In each of 3 runs every pick is the same to the end. When one is not, its frame is told and the cause is found |
| 2 | The same kind of routes | 300 free runs of the tool are set beside the runs of the PC on the same level | The middle pair is 10 points or less from that of the PC, and the middle count of moves is 20 percent or less from it |

Check 1 has no part of 100, since after one other pick the body of the log goes one way and the guide another, and nothing after it can be set beside. It says that the eye and the choice are those of the game. It does not say that the moves of the tool are: that is check 2. The numbers of check 2 are first guesses for the master to set. With 3 runs of the PC it can say only that something is wrong, not that all is right; it gets better with each run that is put in.

| No. | Check 1 | Check 2 | What is taken from it |
| --- | --- | --- | --- |
| 1 | good | good | The tool may be used to set two rules beside each other before the PC |
| 2 | good | not good | The choice is right. The moves are not as on the PC (they fail, or end in another place), and the cause is looked for. Till then the report is used for loops and dead ends only |
| 3 | not good | any | The tool or the log is wrong. No report is used till it is found |

### 6.1 What is missing in the log for check 1

Seen in the code on 2026-12-23: the move log does **not** hold the seed or the mind. They are in the console only (`docs/route_points_spec.md` rule D says that the log holds them, and it does not). With no seed a pick can not be made again.

So the line `marks` gets four numbers more: the seed (a whole number, with no part lost), and Fear, Fatigue and Curiosity at the start. A log with no such numbers is read as before. **This is to be made before the runs on the PC**, or those runs can not be used for check 1.

---

## 7. The tests to write first

Small worlds of 1 to 5 boxes, 100 ms or less each, no garbage in the loop of a run.

| No. | Test | Expected |
| --- | --- | --- |
| 1 | `RouteChoice` for each row of 13.4.5 | The row, and the leaf that the seed gives |
| 2 | Every test of the guide after row 4 of section 2 is moved | They pass, not changed |
| 3 | One floor with Home in sight | Home in 1 move, row 1 |
| 4 | Two floors with a gap, Home on the second | Home in 2 moves, and the panels of both floors |
| 5 | A floor with no way off it and Home on another | Not at Home, and it ends |
| 6 | The same seed two times, and two seeds | The same moves, and other moves |
| 7 | A run of 4 m | 16 looks and one at the start, and each panel under the line one time |
| 8 | A box that hides Home till the body is past it | Home is known only after the look past the box |
| 9 | The start of 10 runs of which 7 go to one top | 70 in the row of the start |
| 10 | A made log with a seed | Check 1 finds every pick the same; with one pick changed it names that frame |
| 11 | Home that is seen only from the top of a jump | Home is known after the jump |
| 12 | A log with a fall, and one with its first records gone | The error of section 5 |
| 13 | The starts of the mind in the first 300 runs | Each of the four in 20 to 30 of 100 |
| 14 | A goal of another kind (a place that is got to at once) | The run ends by it, and `RouteRun` is the same |
| 15 | A run after its start | 0 bytes of garbage |

---

## 8. The steps

Each step has its own tests first, and all of them wait for the GO.

| No. | Step | Done when | Where |
| --- | --- | --- | --- |
| 1 | The seed and the mind in the line `marks` (`MoveMarks`, `MoveLog`, `CellWalkEdge`, `RunLog`, `docs/npc_log_spec.md`) | The tests of the log pass. That Unity writes it is seen on the PC only | Can be made while out |
| 2 | `RouteChoice` is moved out of `Guide` | Every test of the guide passes, not changed | Can be made while out |
| 3 | `RouteRun`, `RouteLevel` and the report | Tests 3 to 9, 11 and 13 to 15 pass; 300 runs of each level are read | Can be made while out |
| 4 | `LogCheck` | Tests 10 and 12 pass | Can be made while out |
| 5 | The papers: a line in 11.6 of `docs/modio_spec.md` that this tool is let in and why, `README.md`, and a README of the tool | The checks of the papers pass | Can be made while out |
| 6 | The two checks of section 6 (steps 1 to 5 were made on 2026-12-23) | The logs of the 3 runs of each level | After the PC |

---

## 9. Not known

| No. | Point | How it will be known |
| --- | --- | --- |
| 1 | How long 300 runs take | Known: about 2 to 3 minutes for a level in the sandbox |
| 2 | How much the moves that fail change the routes, and which way: a failed move may make two runs more different or less | Check 2 |
| 3 | How much the end place of a move matters: on the PC the body is in the leaf beside the target in 2 of 46 runs, and the pick goes by the leaf | Check 2 |
| 4 | `Level_2` and `Level_3` as they are today | The logs of 2026-12-19 have their boxes and not Home, so Home is given by `--home` from `docs/level_values_2026-12-13.md`. The first log of the PC with the code of 13.4 says if the boxes are the same |

---

## 10. The first reading (2026-12-23)

300 runs of each level with the pick of 13.4 as it was made the same day. **Not checked against the PC.**

| No. | Number | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | Home | 300 | 300 | 300 |
| 2 | Moves: least, middle, most | 4, 7, 27 | 5, 10, 23 | 7, 12, 33 |
| 3 | Groups of three that are different by 0.75 or more, in 100 | 15 | 14 | 3 |
| 4 | The middle group | 0.61 | 0.65 | 0.56 |
| 5 | The top gone to the most at move 1, in 100 | 28 | 40 | 39 |
| 6 | Tops to pick from at moves 1 to 5, in the mean | 3.0, 1.9, 1.8, 1.6, 1.4 | 2.2, 1.6, 1.8, 1.5, 1.4 | 1.8, 1.4, 1.2, 1.1, 1.2 |

What it says, as far as it can be believed:

+ No loop and no dead end in 900 runs.
+ The runs do not all begin alike.
+ Row 3 is far under the 90 of section 4. After the first moves there is often one top only to pick from.
+ The mind with much Fear (start 2) goes the longest way, and its runs are the most alike: 0 of 81 groups.

The boxes are those of the logs: `Level_1` of 2026-12-22, `Level_2` and `Level_3` of 2026-12-19, with Home from `docs/level_values_2026-12-13.md`.

---

## 11. What takes the tops out of the pick (2026-12-23)

The GO of the master: find which rule of 13.4 takes the most tops out, and try one change of it in the simulator only. The pick of the game stays as it is.

### 11.1 The count

At each pick from row 3 on, each other top that a step of the table goes to from the top of the body is put in one class. A top that more than one step goes to has the last class of the table that one of them comes to. It is read from the pick of the game (`NextMove.CutOf`), and is not worked out again in the tool.

| No. | Class | The top is not in the pick, since |
| --- | --- | --- |
| 1 | `Used` | it is used up or was given up |
| 2 | `Door` | it is over the line of no |
| 3 | `Unseen` | the leaf to come to is not seen |
| 4 | `Blocked` | the leaf to come to is blocked |
| 5 | `Stood` | it was stood on |
| 6 | `Behind` | it is not forward |
| 7 | `Room` | the crossing has little room |
| 8 | `Later` | a row before it had a move |
| 9 | `Start` | the leaf to leave from is not seen |
| 10 | `Line` | the leaf to leave from is seen, and there is no clear line to it |
| 11 | `Picked` | (it is in the pick) |

### 11.2 The trials

`--off <words>` takes a rule off for the runs of the tool. With no word the pick is the one of the game, move for move.

| No. | Word | What is taken off |
| --- | --- | --- |
| 1 | `rows` | Rows 3 and 4: a near block and a higher top are in row 5 with the others |
| 2 | `forward` | The sense of forward |
| 3 | `room` | The mark of little room |
| 4 | `early` | The early pick: before Home is seen, the look round of row 6 is made to its end before a move is picked |
| 5 | `doors` | The line of no: a kind that the mind shuts has 1 ticket (13.4.6.1) |
| 6 | `straight` | The straight walk over a floor: one time on each top, before rows 1 to 5 are read, the body walks to a place of the top by chance, by the area of its leaf. The place is seen, in a clear line, forward, and more than 1 m from the body. It is row 7 in the report. A top with no such place is left as before |

Rows 1 to 5 take a rule off. Row 6 is the change that 11.3 asked for: what is the same is mostly the line over the floors that each run has to cross.

The game never sets it. When the master has said which rule changes, that rule is written in 13.4 and the words go out.

### 11.3 Where the runs are the same

For each pair of runs in a group of three, the panels that are in both, by the floor (box) that they are on, over the area of the run that has less (`docs/modio_spec.md` 13.61.1 row 5). The report gives the mean over the pairs, and the floors with the most. All the floors together and the mean difference make 1. This says whether the runs are alike since they go to the same floors, or since they walk the same line on a floor that each run has to cross.

The report gives the groups one more time with the floor of the start and the floor of the goal left out. Each run has to be on these two floors, so this says how much the way between them is different. **It is no new aim**: the aim of 13.61.3 counts every panel.

### 11.4 The reading of the trials (2026-12-23)

300 runs of each level, with the same seeds in each trial. **Not checked against the PC.** The numbers are the groups in 100 that are different by 0.75 or more, and the middle group.

| No. | Off | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | nothing: the pick of the game | 15, 0.61 | 14, 0.65 | 3, 0.56 |
| 2 | `rows` | 11, 0.55 | 18, 0.64 | 10, 0.58 |
| 3 | `forward` | 8, 0.59 | 7, 0.62 | 4, 0.51 (8 of 300 runs not at Home) |
| 4 | `room` | 23, 0.68 | 10, 0.58 | 30, 0.71 |
| 5 | `early` | 16, 0.60 | 15, 0.66 | 2, 0.56 |
| 6 | `doors` | 27, 0.65 | 19, 0.66 | 2, 0.53 |
| 7 | `straight` | 12, 0.66 | 13, 0.65 | 7, 0.62 |
| 8 | `room`, `doors` | 41, 0.71 | 13, 0.60 | 23, 0.66 |

`room`, `doors` and `straight` together were stopped before the end and are not read.

The tops of a pick, in the mean, with nothing off:

| No. | Class | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | `Door` | 1.56 | 1.15 | 0.62 |
| 2 | `Room` | 0.47 | 1.44 | 1.02 |
| 3 | `Stood` | 0.73 | 0.82 | 1.64 |
| 4 | `Behind` | 0.25 | 0.38 | 0.85 |
| 5 | `Picked` | 1.72 | 1.50 | 1.18 |

What is the same in two runs, as a part of a run, with nothing off:

| No. | Floor | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | All the floors | 0.42 | 0.38 | 0.46 |
| 2 | The floor of the start and the floor of Home | 0.37 | 0.22 | 0.21 |

What it says, as far as it can be believed:

+ No trial comes near to 90 in 100. To take a rule of the pick off is not enough.
+ To be 0.75 different, 0.25 of a run may be the same. The two floors that each run has to be on take most of it, and in `Level_1` more than all of it.
+ `room` may bring falls on the PC (13.23), and the tool can not see a fall.
+ The pick of the game is not changed. The first thing is to check the tool against the logs of the PC (section 6): with no check, this table is a sign only.
