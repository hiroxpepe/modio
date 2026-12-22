# HANDOFF

Where things stand right now, for whoever picks this up next.

## State

| No. | Part | State |
| --- | --- | --- |
| 1 | Phases | `PHASE-01`, `PHASE-03`, `PHASE-04`, and `PHASE-05` are done; `PHASE-02` (seeking) is in progress; `PHASE-06` (the join to `stemic`) is in progress |
| 2 | The way of the NPC | The leaf tree: `Scripts/Core/World`, `Route` and `Mind`, joined to the game by `Runtime/CellWalkEdge.cs` (`docs/modio_spec.md` chapter 13) |
| 3 | The old cell code | 11 files of `Scripts/Core` (`CellGuide` and the rest) still stand with their tests. No file of `Runtime/` uses them. `TASK-114` ends them |
| 4 | The tests | No test walks or jumps a body (`docs/modio_spec.md` 11.6). The tests give a guide its state from places that each test sets. A run, a jump or a climb is seen only on the PC, from the move log |
| 5 | A slow test | `Steps_AfterTheStartInTheWorldOfLevel3_TakeUnderASecondForAThousandCallsAndMakeNoGarbage` takes about 1.2 s in the sandbox and fails its limit of 1 s there |
| 6 | The climb of a block | `Climb` climbs a block of 1 m or less by itself (13.48 to 13.53). On the PC (3 runs of `Level_1`): no fall, 3, 2 and 2 climbs in a run, 2 of 3 runs over 50 s |
| 7 | The goal behind | Before Home is seen, a goal behind the body by more than 1 m is left out (13.40, `TASK-141`). Not seen on the PC |
| 8 | The memory of tops | The fix of the mark on a leaf in place of a top is made with tests (13.41, `TASK-139`). Not seen on the PC |
| 9 | Jumps that do not land | The new jumps from small floors to small low blocks (13.38.12, `TASK-138`) are open |
| 10 | The mode to watch | `Tools/Modio/NPC play` and `NPC log` (13.39, `TASK-140`). Fall and over, tick off, stop by hand, a failed push and `NPC log` off are not seen on the PC |
| 11 | The side panels | The orange panels of the sides of a block (13.46) are not seen on the PC |
| 12 | For the master to decide | 13.1: a floor leaf over a top whose edge is not on a line of 1 m has no floor leaf in the band 0.5 to 0.75 m from the edge (`TASKLIST.md`, "Question for the master") |
| 13 | The PC | It is not at the newest head. The next use of the PC starts with the pull, then the compile in Unity (the part `Climber` is now named `Climb`) |
| 14 | Points to make better | `docs/audit/` |

## Next work

One thing at a time; the spec first, then the GO of the master, then the code.

| No. | Task | What to do |
| --- | --- | --- |
| 1 | The stop to think (`G11`) | The PC logs of 13.53 show a stop of about 1 s with no button each time the body lands on a new top. Write spec 13.54: with Home not known the guide does not stop, it makes 1 leaf in each frame while it walks; with Home known it stops as before. Measure the longest call after the change |
| 2 | The turn on the spot (`W06`) | 10 to 13 s in a run on the PC. Measure from the log how much is the turn to face a block and how much is the guide, before a spec |
| 3 | The going back | `bdown` is in no line of the 6 runs of 13.52 and 13.53. See it on the PC. Add a test: the first call of a going that already faces the place puts the mark |
| 4 | The aim | 3 climbs or more in each of 3 runs of `Level_1`, no fall, 50 s or less |
| 5 | The levels | `Level_2` and `Level_3` are not run with the climb |
| 6 | The log tools | Make the reading of the stretches of `G12`, the seconds of each code and `bdown` C# in `Tools~/Measure`, with tests; take the seconds of a line from its `dt` |
| 7 | **Only after rows 1 to 6 are done**: the part that takes a deed and carries it out (`TASK-039` `DeedRunner`, `TASK-015`) | On the word of the master (2026-12-22): the way of the NPC comes first. Today no code hears `DeedRequested` or `NeedRequested` of `germio`, so a want of an NPC does nothing in a game. The first aim then: in `stemic`, one NPC with the body of Pete wants a new place, goes there by itself, and is content when it gets there. The spec comes first |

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
