# HANDOFF

Where things stand right now, for whoever picks this up next.

## State

Looked at again on 2026-12-23, against the code and the runs on the PC.

| No. | Part | State |
| --- | --- | --- |
| 1 | Phases | `PHASE-01`, `PHASE-03`, `PHASE-04`, and `PHASE-05` are done; `PHASE-02` (seeking) and `PHASE-06` (the join to `stemic`) are in progress. `ROADMAP.md` has what is left, in order |
| 2 | The way of the NPC | The leaf tree: `Scripts/Core/World`, `Route` and `Mind`, joined to the game by `Runtime/CellWalkEdge.cs` (chapter 13 of `docs/modio_spec.md`; "What holds now" at the top of it says which parts are of the past). There is one world; the ways of every leaf are made once at the start (`StepTable`), and an NPC has only the flags of what it has seen (13.60). Seen on the PC in `Level_1`: 3 of 3 runs to Home, no fall, 0.1 s at rest at the most |
| 3 | The tests | All pass. No test walks or jumps a body (11.6). A run, a jump or a climb is seen only on the PC, from the move log |
| 4 | Home | Found only when its middle is in sight, with no box on the line from the eye (13.60 rule 8). Seen on the PC in 3 of 3 runs |
| 5 | The climb of a block | Before Home is seen `NextMove` picks a near block first, `Walk` goes to the place before it, and `Climb` makes every climb (13.58, 13.59). Seen on the PC: 2, 2 and 3 climbs in the last 3 runs, each to its end |
| 6 | Where the NPC goes | Made again on 2026-12-23 (13.4, `TASK-156` steps 1 to 5): what can be gone to in one move, one of it by chance with the tickets of the mind, and again at the next place. The search of the least cost is gone, with all the costs. **Not seen on the PC yet.** The route simulator (`docs/route_sim_spec.md` 10) says that it is not different enough: 15, 14 and 3 groups in 100, and it is to be 90. The routes of the code before it were alike: the middle pair was 72 percent different on `Level_1` (2026-12-22), and 29 to 68 percent in the 6 groups of 2026-12-19 |
| 7 | The memory of tops | 13.41, `TASK-139`. `Level_1` is good; `Level_2` and `Level_3`, where the bug was seen most, are not run again |
| 8 | Jumps that do not land | Not known (`TASK-138`). To be read from the logs of the PC |
| 9 | The mode to watch | `Tools/Modio/NPC play` and `NPC log` (13.39, `TASK-140`). Fall and over, tick off, stop by hand, a failed push and `NPC log` off are not seen on the PC |
| 10 | The side panels | The orange panels of the sides of a block (13.46) are not seen on the PC |
| 11 | The mind | A stand-in, `StubMind`, behind `IRouteMind` (13.4.6.1), which is all that the guide asks of a mind. The true `Engine` of `animo` is not joined, and no code hears a deed that `germio` asks for |
| 12 | For the master to decide | 13.1: a floor leaf over a top whose edge is not on a line of 1 m has no floor leaf in the band 0.5 to 0.75 m from the edge |
| 13 | The PC | Unity read the code of `28401ee` with no error (2026-12-22). The code of 13.4 (2026-12-23) was never read by Unity |
| 14 | Points to make better | `docs/audit/`, each with its state of 2026-12-23 |

## Next work

One thing at a time; the spec first, then the GO of the master, then the code.

| No. | Task | What to do |
| --- | --- | --- |
| 1 | The bug of the body in `germio` (`TASK-115` there) | `Human.cs` took the touch of the next floor in a jump as a landing, and the body fell. The code to put it right is made and pushed in `germio` (`bfc026a`). Left: the check on the PC, in the order written in `TASK-115` there (the old code first). Then make `Touch.SideOf` here one with `FootState` of `germio` |
| 2 | Where the NPC goes (`TASK-156`) | Steps 1 to 5 are made. On the PC first: Unity reads the code with no error, and one run of `Level_1` with the log (the rows of the picks, the time of a pick and of the table: 13.4.10) |
| 2a | The route simulator (`TASK-157`) | Steps 1 to 5 are made. After the first runs on the PC: `--check` with their logs. No change of the pick before that: seven trials are read (`docs/route_sim_spec.md` 11.4), and none is near to the aim |
| 2b | The test bed (`TASK-158`) | Steps 1 and 2 are made: the code is in `TestBed`, the spec is `docs/testbed_spec.md`. On the PC: one round of SN2, whose `HANDOFF.md` has the commands. No game but SN2 gives a table yet |
| 3 | The runs (`TASK-156` step 6, `TASK-089`, `TASK-139`, `TASK-141`) | 3 runs of each level against the aim of 13.61.3: all at Home in 50 s, no fall, and the middle one of the three pairs 75 percent or more different by the panels |
| 4 | The first two frames of a level (`TASK-132`) | 3.6 and 1.2 s, 0.51 s of it for the table of the steps. The rest was never measured before, so it is not known if it got longer |
| 5 | The buttons (`TASK-066`) | Give them to the body of the NPC only |
| 6 | The log tools | Make the reading of the climbs, the stretches of `G12` and `bdown` C# in `Tools~/Measure`, with tests |
| 7 | The older crossing by pieces (`TASK-154`) | Take it out |
| 8 | **Only after rows 1 to 7 are done**: the part that takes a deed and carries it out (`TASK-039` `DeedRunner`, `TASK-015`) | On the word of the master (2026-12-22): the way of the NPC comes first. Today no code hears `DeedRequested` or `NeedRequested` of `germio`, so a want of an NPC does nothing in a game. The first aim then: in `stemic`, one NPC with the body of Pete wants a new place, goes there by itself, and is content when it gets there. The spec comes first |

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
  The three long-owed pieces of `TASK-015` (`animo`'s personas, `germio`'s Rule work, Modio's own build) all stand done. Two gaps are left: the
  true tie of `EngineMind` to `animo`'s own `Engine`, and the part that hears a deed and carries it out (`TASK-039`).

## What is not settled

The two gaps above are the blocks left before the two personas can live in `stemic` (`TASK-015`). After them comes the real Unity check of the thin edges (`TASK-031`, by eye, with the Profiler).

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
