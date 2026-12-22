# HANDOFF

Where things stand right now, for whoever picks this up next.

## State

The body on the desk is taken out (2026-12-22, `docs/modio_spec.md` 11.6): no test walks or jumps a body. A run, a jump or a climb is seen only on the PC.

State on 2026-12-19 (rows 3, 13 and 17 to 22). Rows 1 to 10 are as of 2026-12-13 unless they say otherwise. Rows 11 to 14 are of 2026-12-16 and were checked in the tests, not on the PC.

| # | Part | State |
| --- | --- | --- |
| 1 | Phases | `PHASE-01`, `PHASE-03`, `PHASE-04`, and `PHASE-05` are done; `PHASE-02` (seeking) is in progress; `PHASE-06` (the join to `stemic`) is in progress: the NPC guide reaches Home on the three levels (row 8) |
| 2 | The code | `Scripts/Modio.csproj` holds the real, working code: `Seek`, `Memory`, `Deed`, `Hand`, `IMind`, `EngineMind`, the source windows, and `NameSourceAdapter` |
| 3 | The tests | All pass on 2026-12-19 in `Tests~/CoreTests` and `Tests~/ConventionTests` (no number here: it is old the next day). There is one run and no long group: the core tests take 37 s and the convention tests 5 s (13.29). The walk of every jump is in it, and it lets the 74 known bad jumps be (13.26). Till 2026-12-19 some full runs had a test of zero garbage that failed by chance (14 runs in 20). The cause was the background collector of the test run, and `Tests~/CoreTests/CoreTests.csproj` now has `ConcurrentGarbageCollection` false: 20 full runs in 20 pass (`docs/audit/garbage_tests_audit_todo.md`) |
| 4 | The thin edges | `Runtime/` holds `SightEdge`, `HeadingEdge`, `BroadPhaseEdge`, and `RayEdge` (built 2026-09-22); none has been run in a real Unity |
| 5 | Open work | `TASKLIST.md` marks each task. `TASK-094` (the run-up and the reach of a jump) is named in the notes of other tasks and is not opened in the list yet |
| 6 | The design | `docs/modio_spec.md` holds the whole design this build follows |
| 7 | Crossing (2026-12-12) | The PoC of §5.7: `Crossing` is built, with the length of a jump and the room over the head (`TASK-042`, `TASK-044`, `TASK-045`). On the desk (`TASK-043`) the NPC gets to `Home` in `Level_1`, `Level_2` and `Level_3`. Next, on the PC: `TASK-047` (`CrossingEdge`), the same in the real `stemic` (§5.7, the second check) |
| 8 | The guide (2026-12-13) | `CellGuide` walks the NPC to Home by what the eye has seen: edges, a look round only when no edge and no way is in view (11.7.6, 11.7.13, 11.7.14), a seed for the habit of each run, and the doors of the mind for the cost of each step (`docs/route_points_spec.md`). On the desk, 123 runs (3 levels, seeds 0 to 40) reach Home in 119 runs with no turn. On the PC, Level_2, three runs: Home in 25, 22 and 35 seconds with no turn; 2, 3 and 6 steps failed (the jump) |
| 9 | The levels (2026-12-13) | The real values of `Level_1`, `Level_2` and `Level_3` are in `docs/level_values_2026-12-13.md`. Each level has 22 pieces; the desk boxes of `Tests~/CoreTests/DeskLevels.cs` match them in size, and in place within 0.031 m |
| 10 | The way to measure on the PC | Give the editor an ask for a build and wait: the editor loads the code again and the next ask starts with 10 calls of `editor.status`. Then run a level in a group ask (`webio make-unity-group`), three runs at most for each ask |
| 11 | The cell world over leaves (2026-12-17) | Chapter 13 of `docs/modio_spec.md` is confirmed, and 13.13 gives the names. `TASK-106` to `TASK-113a` are done and pushed. On 2026-12-17 the classes were moved into the three places `World`, `Route` and `Mind` and the guide was cut in parts (`Trail`, `Edges`, `Tops`, `MindUse`, `Note`); the tests of `Core` stay green, and `Runtime` is not tried in Unity yet. The old cell code (`CellMap`, `CellGuide`, `CellEye` and the rest) still stands, and `CellWalkEdge` still uses it. `PlaneCells` and `PlanePanelPoc` are a trial of panels over planes: the master plays them on the PC, and says which base is kept |
| 12 | Next move | The marks of the NPC stand on the laying cells and stay over the faces of a box when the camera is near (`TASK-119`, seen on the PC on 2026-12-17). Next is the walk of the NPC (`TASK-113`): 9 runs gave 1, 2 and 1 clears, the falls are walks off the edge of a box, and the turns are not smooth (the log of `TASK-118`). Then the boxes that move (`TASK-120`), then `TASK-114` (end the old cell code). The positions of the boxes in the three scenes are set right through the tools of Unity (only positions) when the master is at the PC |
| 13 | The PC | The modio on the PC is at `59c6e0a` (2026-12-19, the answer of the pull ask `20261219-082934-5e88`), and Unity has read it with no error in the console (ask `20261219-083019-3cc3`). 141 `.meta` files are in that folder and not in `git` (`docs/audit/unity_meta_2_audit_todo.md`). The eye of the leaf world takes 1 to 3 s a level in the tests; its cost in Unity is to be judged in `TASK-113` |
| 14 | For the master to decide | 13.1: a floor leaf over a top whose edge is not on a line of 1 m has no floor leaf in the band 0.5 to 0.75 m from the edge (level 3, the platform at height 5). The guide works round it by a search for a floor leaf within 1.5 m. The root fix changes 13.1 and many tests (`TASKLIST.md`, "Question for the master"). Not decided. The trip of Goal way 2 and the Edge ways 1 to 4 on levels 2 and 3 are now covered by tests (2026-12-18), and they pass. |
| 15 | The end of 2026-12-19 | The PC modio is at `c2390ef` and Unity has read it with no error; the editor is open and stopped. The log is now one file for the whole play, `Logs/modio_move_<date>_<time>.log`, with a `boxes` line in the head and, in each record, the speed across and ahead (`y`), the box stood on (`z`), the fall mark (`j`), the box under the body with its four edges (`q`, `m`) and what the NPC knows (`K`, `L`). The name of the file is in the console line `move log N records in ...` of each run |
| 16 | The aim now (2026-12-19) | The NPC that goes to its goal by itself, complete. Two falls of `Level_3` were read with the full log: the body landed from a jump at 4.8 m/s on a top, with 1.4 m of room in the way of the jump, and had `W03` (no button) to the edge. The plan of a jump never asks for room to stop after the landing (`Ways.reach` looks at the time in the air only). The stop of `Level_2` (`G04` for 44 s) is the landing on a box with no floor leaf (13.1). Neither is made right; no code for them is written |
| 17 | The jump (2026-12-19) | 13.23 (the room after a landing), 13.24 (the cap of the speed), 13.25 (jumps made from the landing) and 13.26 (the flight at the two speeds of a run) are made on the desk and not seen on the PC. `Search` keeps the answer of `Steps` for a leaf in a search: a way on `Level_3` takes 0.7 to 0.9 s on the desk |
| 18 | The points to make better (2026-12-19) | `docs/audit/` holds 13 points with the way to put each right, and `evidence_2026-12-19.md` with the numbers. Done: the garbage tests, the test of the 64 jumps, the two flights, the records. Open and measured: 74 of 20387 jumps of `Steps` do not get to their landing on the desk body (`GuideLevelTests`, red); a `Search` is 30 to 64 MB for each NPC; a search is 0.4 to 0.7 s in one frame; 5 parts are over 400 lines; the old cell code is 11 files |
| 19 | First on the PC | In this order (`docs/audit/pc_checks_audit_todo.md`): the pull ask; the build group and the errors of the console; `Level_3` 3 times and `Level_2` 1 time with the log; the table in `TASK-126` to `TASK-129`. And the master puts the `.meta` files in `git` one time |
| 20 | Different ways (2026-12-19) | 13.27 and `TASK-130`: the seed of a run puts a cost on each link of two tops (`Search.LINK_MOST` 30 s), so the runs go over different tops. On the desk, with only what the eye has seen: 24 runs of 24 at Home, and 6, 5 and 4 different ways in 8 runs of each level (it was 3, 3 and 1). Not seen on the PC. Next is `TASK-131`: a call of the guide takes up to 6.1 s on the desk, and a `Search` is 30 to 64 MB for each NPC |
| 21 | A short and small search (2026-12-19) | 13.28 and `TASK-131`. The numbers of rows 17, 18 and 20 for the time and the room are old: the longest call of the guide is now 0.04 to 0.11 s on the desk (it was 2.9 to 6.1 s) and a `Search` is 2.5 MB (it was 30 to 64 MB). The steps of the leaves are kept in `Kept`, and the guide thinks at rest with the reason `G11` while steps are still to make. The cost: 2 to 6 s more to Home. Next is `TASK-132`. Not seen on the PC |
| 22 | The panels (2026-12-19) | The trial panels of the planes (`PlanePanelPoc`, green, blue and orange squares on every top) were in `Level_1` and `Level_2` when they were played with nothing added. The master had them taken out (13.30, `TASK-133`). The only panels are those of the NPC (`UnseenTint`). The PC was put at `59c6e0a` on 2026-12-19 and Unity read it with no error |
| 23 | Long jumps (2026-12-19) | The search now has the jumps that the body makes only just after the push of a run, and every flight has room round it (13.31, `TASK-134`). On the desk the bad jumps went from 74 to 20, and the measure of how much the ways of 12 seeds are the same went from 0.95 to 0.71 on desk level 3. On the PC (`afd333e`, 13.31.7): 6 runs of `Level_2` and `Level_3`, no fall, the long jumps in use, but the aim for different ways is not got (0.92 on `Level_3`). The master named the cause: the way of least price is the same for every NPC. The measures of 13.32 (2026-12-19): the differences come from the chance on the prices, the doors of the mind do almost nothing, and a trial head that takes the next top at each place was under the present head. The measures of 13.33: the master said no to a mix by the NPC; the angle to Home in the price does nothing; one head that changes its way of thinking by the mind took the way of the master in 7 of 12 runs of desk level 3 with no fall. The master then stopped the use of animo for this and the work of the day (13.34): the ways are the same in the first half of a run, before Home is seen, and nothing that was tried made them more different on all three levels; a count of 13.32.3 was by parts of a floor and not by boxes. The aim was then measured a second time on the PC (13.35): no level gets all the rows, and the logs of the two times are kept in `Measures~/`. Open: why no NPC goes out of the floor of the start of desk level 3 by the blocks at the right |
| 24 | The way in orange (2026-12-19) | The panels under the way that the guide took last are drawn in orange by `UnseenTint`, and the other seen panels are yellow as before (13.36, TASK-135): `Guide.WayPlaces`, `Panels.MarkWay`, `CellWalkEdge.RefreshWay`. Made on the desk with tests first; seen on the PC by the master. What he saw: the points that the way is made to are too far, so the near tops are not used (13.37). It was measured on the desk (kept in `Measures~/2026-12-19_3/`) and a design was written (13.38, TASK-136): widen the goal of `Tops`; no code until the master says GO |
| 25 | The tools of the measures (2026-12-19) | The tools are C# in `Tools~/Measure` (not in `/tmp`): how much the runs are the same, the seconds and the jumps, from the PC logs, and the ends of the ways on the desk (`ReachMeasureTests`, `[Explicit]`). They are under the convention tests (`ConventionScan.TARGET_DIRS` has `Tools~`) (TASK-137) |
| 26 | The run on the PC and a bug (2026-12-20) | Steps 1 and 2 of 13.38 and the cut of the tree (13.38.10) are pushed (`c7d0714`) and were run on the PC: Home 2, 3 and 1 of 3 (it was 3, 3, 3), the order more different (0.32, 0.72, 0.46), 3 runs cut at 50 s. Found: the memory of tops marks leaves, not tops, so the same top is a stop again (13.38.13, TASK-139, shown on the desk). Spec of the fix is next, then the master's GO. The new bad jumps (TASK-138) stay open. The master said to skip the sync of the PC when he works on the PC |
| 27 | The mode to watch the NPC (2026-12-20) | `Tools/Modio/NPC play` (the NPC is put on `Human` for a watch run; panels; no limit of seconds; a clear waits for the scene to change so the NPC presses Start; then the buttons go back to the human; the tick taken off in the middle ends it at once) and `NPC log` (the log goes to `Measures~/<day>_watch`). `Tools/Modio/Push new logs...` pushes only the new logs. The head of the move log has `level` `result` `seconds` `falls`. A tool run is not changed. Pushed: `d73b1e2`, `97cf30a`. Seen on the PC: the clear goes to the next level, the buttons come back, the push works, the head words are there. Not yet seen: fall and over, tick off, stop by hand, a failed push, `NPC log` off, a tool run with the ticks on (13.39.10 row 6; TASK-140) |
| 28 | The sense of forward (2026-12-20) | Before Home is seen a goal (an edge or a top) that is behind the body by more than 1 m is left out; the forward is the heading at the first call. Spec 13.40, task TASK-141, code `Forward.cs` with `Edges` and `Tops`. Tests green; not yet seen on the PC. |
| 29 | The climb of a block (2026-12-20) | The part `Climb` climbs a block of 1 m or less by itself, with no search (13.48 to 13.53, `TASK-148` to `TASK-153`; pushed at `d409ad8`). With Home not known it goes head on to a block, stands at the middle of its face, holds B and up, ends only over the top, goes back with `Down` alone when the body does not rise and does not move for 1 s, and now also turns a going that is held at a wall into a try. On the PC (3 runs of `Level_1`, 13.52 and 13.53): no fall, and the long stops at a wall are gone, but a climb is 3, 2 and 2 times in a run (the aim is 3 or more in each), and 2 of 3 runs are still over 50 s. The going back (`bdown`) has not been seen on the PC yet |

## Work for 2026-12-21, in this order

Set on 2026-12-20 by the master at the end of the day. One thing at a time; the spec first, then his GO, then the code.

| No. | Task | What to do |
| --- | --- | --- |
| 1 | The stop to think (`G11`) | The PC logs of 13.53 show a stop of about 1 s with no button each time the body lands on a new top; in all, 6 to 10 s in a run. The cause is the rule 6 of 13.28: the guide gives no button while the line of leaves is not empty. Spec 13.54 to write: with Home not known the guide does not stop, it makes 1 leaf in each frame (`WARM`) while it walks; with Home known it stops as before. Ask the master for the GO first. The slow search that 13.28 cut (2.9 to 6.1 s in one call) must not come back: measure the longest call after the change |
| 2 | The turn on the spot (`W06`) | In the 3 runs of 13.52 the turn with no move was 10 to 13 s in a run. How much of it is the turn to face a block (it is in `G12`) and how much is the guide is not known. Measure it from the log before a spec |
| 3 | The going back | `bdown` was in no line of 6 runs (13.52 and 13.53). A try that fails and is sent back has not been seen on the PC. One more test is needed: the first call of a going that already faces the place must put the mark (13.53 says it is not caught by a test) |
| 4 | The aim | 3 climbs or more in each of 3 runs of `Level_1`, no fall, 50 s or less. Now 3, 2 and 2 climbs. Read why a run stops at 50 s with 2 climbs: where the body is at the end of the log |
| 5 | The levels | `Level_2` and `Level_3` were not run with the climb. With Home known the climb is only the line mode of 13.48 |
| 6 | The tools | The scripts that read the logs of this day (the stretches of `G12`, the seconds of each code, `bdown`) were made only in a temporary place and are not in the repository. Make them C# in `Tools~/Measure`, with tests, as the rule says; the lengths of a line in seconds are only a guess there (50 s divided by the number of lines) and should come from the `dt` of each line |
| 7 | The side panels | The orange panels of the sides of a block (13.46) were not seen on the PC |

## Tomorrow (2026-12-20), in this order

Set on 2026-12-19 by the master ("tomorrow"). One thing at a time; the spec first, then his GO, then the code.

| No. | Task | What to do |
| --- | --- | --- |
| 1 | The room after a landing | Write the spec: a jump step is in the search only when the top has room after the landing point, in the way of the jump, for the stop from the speed of the landing. Get the stop distance from the logs of the PC first (speed against way after a landing; one sample says about 1.9 m from 4.9 m/s, not checked). Then GO, RED, code |
| 2 | The jump to a box with no floor leaf | The stop of `Level_2` (run 3, `G04` for 43.85 s at (1.24, 1.05, 4.19)): the box at (1.25, 0, 4) of size 1 has no floor leaf on its top, because its place is not on a line of 1 m. This is 13.1, the question for the master (row 14) |
| 3 | Runs after the changes | 3 runs of `Level_2` and 3 of `Level_3` in the panel mode (`/Human` with `CellWalkEdge`, `UnseenTint`, `PanelAudit`), with the falls read from the log. So far: rest turn 24% and 32% on `Level_2` (was 47%), 35% on `Level_3` (was 37%); no turn of 130 degrees or more |
| 4 | The time of a frame with the log off | Not measured (`TASK-124` step 4); with the log on it is 9 to 13 ms. The log of 12000 records is near the 4 MB limit of the file: look at it when the records grow |
| 5 | The time in the log | The sum of the frame times of the log of `Level_3` is 24.7 s and the run says 37.6 s; the frames of 0.333 s are the guess for the lost time (not checked) |
| 6 | After the changes | Write the numbers in `TASKLIST.md` (`TASK-124`, `TASK-125`) and in 13.22; this file again at the end of the day |

Notes: the first run of a group ask after a play start may lose the link to Unity (`Cannot connect ... 7800`) while the run goes on; send a status ask, then an ask that waits for `RunMark.Ended`. The master has not said what the words "search panel" mean; the panel mode above is the one he accepted.

## What is settled

+ Modio is the HOW layer: it turns one Behavior into one Deed.
+ A Deed ends Done, Failed, or Dropped. Only Done writes anything.
+ The memory holds four columns: `when`, `what`, `object`, `with`.
+ `Recall` is one road, two ways: back to memory, ahead to what comes.
+ Modio holds three powers, and may drop none: Perceive (seeking),
  Remember (a past), Enact (a Deed over time).
+ Modio never picks what to want, never moves a body itself, never
  writes into `animo`, and never lets a want quietly fall away.
+ `animo`'s own `Engine` already holds almost every member `IMind` asks for (`Behavior`, `Lock`, `Affect`). `EngineMind` stands, built against the
  stand-in shape `IEngineFacing` (5 tests, `TASK-021`); its true tie to `animo`'s own `Engine` waits on a thin piece, not yet built.
+ No game (`stemic`, `tropika`, `flugi`) holds a real `Need` yet -- `Persona` data lives only in `animo`'s own `examples/` folder today.
  The three long-owed pieces of `TASK-015` (`animo`'s personas, `germio`'s Rule work, Modio's own build) all stand done -- the one real gap left is the
  true tie of `EngineMind` to `animo`'s own `Engine`.

## What is not settled

A fading rate set against the count (a fixed number breaks —
`Level_1` holds 12 blocks, and fading at 120 seconds leaves nothing
new), the whole set of forward-facing questions, a home for a line
said over a head, word to `germio` that its own sensor plan should be
cut back, and a hard-questioning G review.

The true tie of `EngineMind` to `animo`'s own `Engine` (a thin piece, not yet built) is the one block left before `stemic` can be joined and
checked by real play (`TASK-015`). The other is the real Unity check of the thin edges (`TASK-031`, by eye, with the Profiler).

## The one rule to hold to

**Nothing goes in on a guess.** `animo` stands on 605 tests, zero
garbage, and five rounds of hard questioning. Modio meets the same
bar, or it does not ship.

## Giving a change to the master (the ask file)

This place cannot push to GitHub. A change goes to the master as an
ask file, and Webio pushes it from the PC of the master.

1. Make the change in a copy here, and run the checks of this
   repository.
2. Give the master one commit message, with its length, and wait for
   an OK.
3. Make the ask with `webio make-push <folder> "<message>" --out
   <folder>` (the program is in `app/src/CLI` of opinio). It runs the
   hooks, and makes `webio-ask-<id>.zip` only if they pass.
4. Give the file in the chat. The master clicks it in Webio, reads
   each file on the GO screen, and says Yes. Webio pushes, and the
   answer comes back in the same chat:
   `pushed <commit id> into refs/heads/master`.
5. When this place cannot get the newest head from GitHub, give that
   id with `--parent <commit id>`, and keep a copy with the same files
   as that commit.
6. For a change to more than one repository at once, make one group
   ask with
   `webio make-group "<message>" --out <folder> <folder> <folder> ...`.
   The master says Yes one time, and the answer is a list, one for each
   repository.

The rules of the ask file are in `docs/webio_bridge.md` of opinio.
