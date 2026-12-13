# HANDOFF

Where things stand right now, for whoever picks this up next.

## State

State on 2026-12-13, checked against the code and against the real editor.

| # | Part | State |
| --- | --- | --- |
| 1 | Phases | `PHASE-01`, `PHASE-03`, `PHASE-04`, and `PHASE-05` are done; `PHASE-02` (seeking) is in progress; `PHASE-06` (the join to `stemic`) is in progress: the NPC guide reaches Home on the three levels (row 8) |
| 2 | The code | `Scripts/Modio.csproj` holds the real, working code: `Seek`, `Memory`, `Deed`, `Hand`, `IMind`, `EngineMind`, the source windows, and `NameSourceAdapter` |
| 3 | The tests | 548 in `Tests~/CoreTests` and 106 in `Tests~/ConventionTests`, all pass. In some full runs one test of zero garbage fails once and passes when it is run again; it fails also without the work of 2026-12-13, and its cause is not known |
| 4 | The thin edges | `Runtime/` holds `SightEdge`, `HeadingEdge`, `BroadPhaseEdge`, and `RayEdge` (built 2026-09-22); none has been run in a real Unity |
| 5 | Open work | `TASKLIST.md` marks each task. `TASK-094` (the run-up and the reach of a jump) is named in the notes of other tasks and is not opened in the list yet |
| 6 | The design | `docs/modio_spec.md` holds the whole design this build follows |
| 7 | Crossing (2026-12-12) | The PoC of §5.7: `Crossing` is built, with the length of a jump and the room over the head (`TASK-042`, `TASK-044`, `TASK-045`). On the desk (`TASK-043`) the NPC gets to `Home` in `Level_1`, `Level_2` and `Level_3`. Next, on the PC: `TASK-047` (`CrossingEdge`), the same in the real `stemic` (§5.7, the second check) |
| 8 | The guide (2026-12-13) | `CellGuide` walks the NPC to Home by what the eye has seen: edges, a look round only when no edge and no way is in view (11.7.6, 11.7.13, 11.7.14), a seed for the habit of each run, and the doors of the mind for the cost of each step (`docs/route_points_spec.md`). On the desk, 123 runs (3 levels, seeds 0 to 40) reach Home in 119 runs with no turn. On the PC, Level_2, three runs: Home in 25, 22 and 35 seconds with no turn; 2, 3 and 6 steps failed (the jump) |
| 9 | The levels (2026-12-13) | The real values of `Level_1`, `Level_2` and `Level_3` are in `docs/level_values_2026-12-13.md`. Each level has 22 pieces; the desk boxes of `Tests~/CoreTests/DeskLevels.cs` match them in size, and in place within 0.031 m |
| 10 | The way to measure on the PC | Give the editor an ask for a build and wait: the editor loads the code again and the next ask starts with 10 calls of `editor.status`. Then run a level in a group ask (`webio make-unity-group`), three runs at most for each ask |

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
