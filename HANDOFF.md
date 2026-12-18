# HANDOFF

Where things stand right now, for whoever picks this up next.

## State

State on 2026-12-17. Rows 1 to 10 are as of 2026-12-13 unless they say otherwise. Rows 11 to 14 are of 2026-12-16 and were checked in the tests, not on the PC.

| # | Part | State |
| --- | --- | --- |
| 1 | Phases | `PHASE-01`, `PHASE-03`, `PHASE-04`, and `PHASE-05` are done; `PHASE-02` (seeking) is in progress; `PHASE-06` (the join to `stemic`) is in progress: the NPC guide reaches Home on the three levels (row 8) |
| 2 | The code | `Scripts/Modio.csproj` holds the real, working code: `Seek`, `Memory`, `Deed`, `Hand`, `IMind`, `EngineMind`, the source windows, and `NameSourceAdapter` |
| 3 | The tests | 802 in `Tests~/CoreTests` and 106 in `Tests~/ConventionTests`, all pass. In some full runs one old test of zero garbage fails once and passes when it is run again (seen with `CellGuide` and `CellSearch` tests); its cause is not known |
| 4 | The thin edges | `Runtime/` holds `SightEdge`, `HeadingEdge`, `BroadPhaseEdge`, and `RayEdge` (built 2026-09-22); none has been run in a real Unity |
| 5 | Open work | `TASKLIST.md` marks each task. `TASK-094` (the run-up and the reach of a jump) is named in the notes of other tasks and is not opened in the list yet |
| 6 | The design | `docs/modio_spec.md` holds the whole design this build follows |
| 7 | Crossing (2026-12-12) | The PoC of §5.7: `Crossing` is built, with the length of a jump and the room over the head (`TASK-042`, `TASK-044`, `TASK-045`). On the desk (`TASK-043`) the NPC gets to `Home` in `Level_1`, `Level_2` and `Level_3`. Next, on the PC: `TASK-047` (`CrossingEdge`), the same in the real `stemic` (§5.7, the second check) |
| 8 | The guide (2026-12-13) | `CellGuide` walks the NPC to Home by what the eye has seen: edges, a look round only when no edge and no way is in view (11.7.6, 11.7.13, 11.7.14), a seed for the habit of each run, and the doors of the mind for the cost of each step (`docs/route_points_spec.md`). On the desk, 123 runs (3 levels, seeds 0 to 40) reach Home in 119 runs with no turn. On the PC, Level_2, three runs: Home in 25, 22 and 35 seconds with no turn; 2, 3 and 6 steps failed (the jump) |
| 9 | The levels (2026-12-13) | The real values of `Level_1`, `Level_2` and `Level_3` are in `docs/level_values_2026-12-13.md`. Each level has 22 pieces; the desk boxes of `Tests~/CoreTests/DeskLevels.cs` match them in size, and in place within 0.031 m |
| 10 | The way to measure on the PC | Give the editor an ask for a build and wait: the editor loads the code again and the next ask starts with 10 calls of `editor.status`. Then run a level in a group ask (`webio make-unity-group`), three runs at most for each ask |
| 11 | The cell world over leaves (2026-12-17) | Chapter 13 of `docs/modio_spec.md` is confirmed, and 13.13 gives the names. `TASK-106` to `TASK-113a` are done and pushed. On 2026-12-17 the classes were moved into the three places `World`, `Route` and `Mind` and the guide was cut in parts (`Trail`, `Edges`, `Tops`, `MindUse`, `Note`); the tests of `Core` stay green, and `Runtime` is not tried in Unity yet. The old cell code (`CellMap`, `CellGuide`, `CellEye` and the rest) still stands, and `CellWalkEdge` still uses it. `PlaneCells` and `PlanePanelPoc` are a trial of panels over planes: the master plays them on the PC, and says which base is kept |
| 12 | Next move | The marks of the NPC stand on the laying cells and stay over the faces of a box when the camera is near (`TASK-119`, seen on the PC on 2026-12-17). Next is the walk of the NPC (`TASK-113`): 9 runs gave 1, 2 and 1 clears, the falls are walks off the edge of a box, and the turns are not smooth (the log of `TASK-118`). Then the boxes that move (`TASK-120`), then `TASK-114` (end the old cell code). The positions of the boxes in the three scenes are set right through the tools of Unity (only positions) when the master is at the PC |
| 13 | The PC | The modio on the PC is at `78d77f1` (2026-12-17) and Unity has read it with no error in the console. The eye of the leaf world takes 1 to 3 s a level in the tests; its cost in Unity is to be judged in `TASK-113` |
| 14 | For the master to decide | 13.1: a floor leaf over a top whose edge is not on a line of 1 m has no floor leaf in the band 0.5 to 0.75 m from the edge (level 3, the platform at height 5). The guide works round it by a search for a floor leaf within 1.5 m. The root fix changes 13.1 and many tests (`TASKLIST.md`, "Question for the master"). Not decided. The trip of Goal way 2 and the Edge ways 1 to 4 on levels 2 and 3 are now covered by tests (2026-12-18), and they pass. |
| 15 | First on the PC (2026-12-18) | The list is in "The first things on the PC" below. Do it in that order the moment the master is home. |
| 16 | The aim now (2026-12-18) | The master said: first make the NPC that goes to its goal by itself complete. The roles and the wishes of many NPCs (enemies, people of a town) are the next phase, not this one. The order: the full log (`TASK-124`, `docs/npc_log_spec.md`); the flat sums in one part (`TASK-123`, 13.20); on the PC, read the causes with the log (the turn to the back, no climb, the stop with the run button held, the 37% at rest); then mend each cause with a spec of its own. `TASK-121` is closed (turned down). The spec of each of `TASK-123` and `TASK-124` is written and not yet said to be settled; no code is written for them. |

## The first things on the PC

Set on 2026-12-18 by the master. The PC modio is at `78d77f1`; the remote is at `392a746` (the turn only at rest, 13.19).

| No. | Step | What to read |
| --- | --- | --- |
| 1 | Pull ask to the PC (`make-run opinio 60 'cd ..\modio & git fetch origin & git reset --hard origin/master & git log -1 & git status -sb'`), then the build group ask (`editor.open` first when Unity is shut) | the log shows `392a746`; no error in the console |
| 2 | One run of `Level_2` with the MoveLog | At the start the NPC turns round to the back and goes back. Read the first 2 seconds: the target, the heading and the buttons. Guesses, not checked: the first target lies behind; or the body is stopped and `Phase.Back` (`Down`) works |
| 3 | The same run: the blocks that are not climbed | Did a climb step come into the way (`Ways.climb`)? When it did, did `Walk` end it as stopped and go back? When it did not, which of the tests there (the top over, `RayReaches`, a solid roof, the cost 1.6) failed |
| 4 | 3 levels, 3 runs each | the share of the time at rest to turn (was 37%), the falls, the clears (was 1/2/1; base 3/2/3) |
| 5 | Judge by 13.10 (`TASK-113`) | falls at the edge of a box; the turns (`TASK-118`) |
| 6 | Check `TASK-103` with the code | `TASKLIST.md` says the top of a climb is still to be taken away, and the code in `Ways.cs` shows no top: find which is right |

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
