# Modio

**Tulving-driven memory and seeing ahead, for game agents.**

The HOW layer of the STUDIO MeowToon game stack.

[![Unity](https://img.shields.io/badge/Unity-6%20LTS-black?logo=unity)](https://unity.com/)
![Package](https://img.shields.io/badge/package-0.0.1-orange)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

---

## In thirty seconds

1. **What it is.** A Unity package that gives a game character a past, and a
   way to carry out one want as one deed.
2. **What it holds.** Plain numbers only. No LLM, no server, no key.
3. **What it is made for.** The aim, in the master's word of 2026-11-14: a
   game should go after how wise and how natural its enemies and other
   characters are, before how fine its pictures are.
4. **Where it stands.** An NPC that goes to its goal by itself, and climbs the
   blocks on its way, is built and run on the PC. It is not yet joined to the
   true mind of `animo`, nor to any deed that `germio` asks for
   (see "Where it stands today").

---

## The three questions

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef here fill:#FFE0C2,stroke:#F7893B,color:#343A4A

    GERMIO["germio: WHAT<br/>holds the world"]:::normal
    ANIMO["animo: WHY<br/>holds the want"]:::normal
    MODIO["modio: HOW<br/>holds the deed"]:::here

    GERMIO --> ANIMO --> MODIO
```

`animo` gives back one Behavior each tick: a plain string, holding no place,
no object, no other agent. `germio` holds the world, but knows nothing of
want. **Modio takes one Behavior and carries it out as one Deed: a thing with
a start, a middle, and one of three ends.**

---

## Why a memory layer at all

`animo` holds the state of now. `germio` holds the state of now. **Neither
holds the past.**

So a want for new places cannot work, because no one knows which place is
new. A want to give cannot work, because no one knows who was given to
already. **Modio is the only layer with a past.**

What enemies and other characters in most games do not have, and what Modio
gives in its place:

| No. | What most games do | What Modio does (`docs/modio_spec.md`) |
| --- | --- | --- |
| 1 | a character notes the player in a cone of sight, looks a while, and gives up by a clock | seeking comes from a want, and is done on purpose (section 3.1) |
| 2 | a character knows where the player is, through walls | it knows only what it has seen and what it keeps in memory |
| 3 | a character has no past of its own | it holds what this one character did (section 2.2) |
| 4 | a new level or scene wipes its memory | places and other characters are kept into the next level, and saved |
| 5 | a character never loses its way | it puts the same signs together that a person does, and may go wrong as a person does |

Why games do little of this: a wise enemy is hard to test and may make a
player angry, it costs time to work out, and a picture sells better than a
wise enemy. Modio goes wrong only the way a person does, so a mistake does
not make a player angry. It keeps few places, so memory stays small. It makes
no garbage at run time.

---

## The three powers

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
mindmap
  root((Modio))
    Perceive
      to know the world
      seeking
      reports, never judges
    Remember
      to hold a past
      place
      edge
      letting go
    Enact
      to carry a thing through
      Deed
      three ends
```

Tulving held that the true point of the memory of living is not remembering.
It is that **the same paths let a mind picture what is to come.** So `Recall`
faces two ways: back ("have I touched that block?") and ahead ("where will my
Needs sit in 30 seconds?"). Facing ahead works because `animo`'s own `rates`
are fixed and plain. The future of a want can be worked out; it need not be
guessed.

---

## One tick, from a want to a body that moves

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
sequenceDiagram
    participant Animo as animo
    participant Mind as Modio mind
    participant Mem as Memory
    participant Body as Body in Unity

    Animo->>Mind: one Behavior (a plain string)
    Mind->>Mem: what is new, what is gone, what has moved
    Mem-->>Mind: the past of this one character
    Mind->>Body: the buttons of the walk
    Body-->>Mind: place, heading, speed, on the ground or not
    Mind-->>Animo: the deed goes on, or it ends
```

---

## A Deed ends in one of three ways

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
stateDiagram-v2
    [*] --> Started
    Started --> Going
    Going --> Going: a step is done
    Going --> Done: the end is met
    Going --> Failed: nothing found, or the time ran out
    Going --> Dropped: let go part way
    Done --> [*]
    Failed --> [*]
    Dropped --> [*]
```

A failed deed is a move, not a fault (`docs/modio_spec.md` section 5.5).
Only Done writes to memory and to the world (section 5.1 of that spec).

---

## What sets this apart

NPCs that remember are no longer new. But every one found runs on an LLM with
a search by meaning: a server, a key, a sum paid per call, and an answer that
shifts run to run.

| No. | | LLM-backed NPC memory | **Modio** |
| --- | --- | --- | --- |
| 1 | What runs it | an LLM, by meaning | plain numbers |
| 2 | Where it runs | a server | all on its own |
| 3 | Same input, same answer | no | **yes** |
| 4 | Mobile | no | **yes, with no garbage at run time** |

---

## Seeking sits here, beside memory

Seeking, finding a thing still far off, is the ground the whole layer rests
on. A meeting (two bodies touching) is proof of arrival, never a way of
seeking.

Sums from the spec, on a field 30 steps across: seeking brings two characters
together in **8 seconds**; waiting to be run into takes **316 seconds**.
These are worked out on paper in the spec. They are not a run in a game.

Seeking was first planned for `germio`. It broke in three places, all from
one cause: "find a Block not yet met" is one act, and cannot be split across
two apart builds (`docs/modio_spec.md` section 3.3).

---

## How the NPC goes to its goal

Chapter 13 of the spec cuts the world into leaves: cells of 1 m, and of 0.5 or
0.25 m where a side of a box goes through. There is one world and one table of
ways. What an NPC has of its own is what its eye has seen, and it goes only
there.

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A
    classDef yes fill:#CFF0D6,stroke:#343A4A,color:#343A4A
    classDef no fill:#FBD0D5,stroke:#DD4656,color:#343A4A

    EYE["The eye: the leaves that have been seen"]:::normal
    PICK{"Can it go somewhere new from here, in one move?"}:::normal
    MOVE["yes: NextMove picks one by chance, with the tickets of the mind"]:::yes
    LOOK["no: LookRound turns the body, one time at each place"]:::no
    LATER["still no: another place on this top, a tight jump, or back"]:::no
    WALK["Walk: runs, jumps and drops, as buttons"]:::normal
    CLIMB["Climb: the climb of a block, as buttons"]:::normal
    BODY["The body moves, and the log writes the frame"]:::normal

    EYE --> PICK
    PICK --> MOVE
    PICK --> LOOK
    LOOK --> LATER
    MOVE --> WALK
    LATER --> WALK
    WALK -->|a step that climbs| CLIMB
|a step that climbs| CLIMB
    WALK --> BODY
    CLIMB --> BODY
    BODY -->|at rest on the next top| EYE
```

The parts, by the names in `Scripts/Core/`:

| No. | Part | What it does |
| --- | --- | --- |
| 1 | `Guide` (`Mind/Guide.cs`) | finds the leaf the body is in, picks the next place, gives the buttons till the body is there, and begins again |
| 2 | `NextMove` (`Mind/NextMove.cs`) | what can be gone to from here in one move, and one of it by chance. No way to Home is made, and nothing is better for being near (section 13.4) |
| 3 | `Walk` (`Route/Walk.cs`) | turns the steps of a move into buttons |
| 4 | `Climb` (`Mind/Climb.cs`) | makes each climb, up to 1 m (section 13.48 to 13.53, 13.58 and 13.59) |
| 5 | `LookRound`, `Forward` (`Mind/`) | the look round when there is nothing new to go to, and the sense of forward |
| 6 | `StepTable` (`Route/StepTable.cs`) | the runs, climbs, drops and jumps from every leaf, made once when the level starts; more than one NPC can read it (section 13.60) |
| 7 | `Known`, `Seen` (`World/`) | the one true world, and what each NPC has seen of it; a thing is found only when its middle is in sight |
| 8 | `MoveLog` (`Route/MoveLog.cs`) | the full record of the moves, for the check on the PC |

---

## The climb of a block, step by step

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
stateDiagram-v2
    [*] --> OFF
    OFF --> GO: the guide gives a block, and the body is off its middle
    OFF --> HIT: the guide gives a block, and the body is on the line of its middle
    GO --> HIT: the body is at the place, or it is held 1 second
    HIT --> OFF: the middle of the body is over the top
    HIT --> BACKING: 1 second with no rise and no move, or the face is at the body at the start
    BACKING --> HIT: the body has stepped back
    HIT --> OFF: given up after 2 tries back, 8 seconds, or a fall
    GO --> OFF: given up after 8 seconds, or a fall
```

The constants are in `Climb.cs`. A block whose climb was given up is
left out from then on.

---

## Where it stands today

Measured on the master branch, 2026-12-23.

| No. | What | Result |
| --- | --- | --- |
| 1 | `Tests~/CoreTests`, run with `dotnet test` | 1054 passed, 0 failed |
| 2 | `Tests~/ConventionTests` | 118 passed, 0 failed |
| 3 | C# files in `Scripts/Core` | 94 |
| 4 | C# files in `Runtime` | 13 |
| 5 | `docs/modio_spec.md` | 13 chapters; "What holds now" at its top says which parts are of the past |

No test walks a body. How the NPC moves is seen only on the PC, from the move
log. The runs there, in `Level_1` of `stemic`, 3 for each spec:

| No. | Spec | Seconds | Climbs | Falls |
| --- | --- | --- | --- | --- |
| 1 | 13.52 | 2 over 50, one 48.4 | not kept here | 0 |
| 2 | 13.53 | 2 over 50, one 34.0 | 3, 2, 2 | 0 |
| 3 | 13.58, the blocks in the way | 33.2, 29.8, 49.3 | 1, 0, 5 | 0 |
| 4 | 13.59, the end of a climb | one over 50, one fall, one 29.3 | 4, 0, 2 | 1 |
| 5 | 13.60, the ways made once | 24.4, 22.0, 34.2 | 2, 2, 3 | 0 |

+ The body no longer stops to think: 0.1 seconds at the most in a run. It was
  11.1 seconds in the mean before 13.60.
+ The fall of row 4 comes from a bug of the body in `germio` (`TASK-115`
  there). Its code is made, and is not yet seen on the PC.
+ The count of the climbs changes with the mind: a tired NPC does not climb.
  It is told, and is no aim.
+ `Level_2` and `Level_3` have not been run with the code of 13.58 to 13.60.
+ No row is of the code of 13.4 (the NPC goes where it can go, and looks again).
  It is made and tested, and not seen on the PC yet.
+ The mind of these runs is a stand-in (`StubMind`). The true `Engine` of
  `animo` is not joined yet, and no NPC takes a deed from `germio` yet.

---

## The code, in its places

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
flowchart TB
    classDef normal fill:#EEF0F4,stroke:#343A4A,color:#343A4A

    CORE["Scripts/Core<br/>plain C#, no Unity<br/>World · Route · Mind and the rest"]:::normal
    RUNTIME["Runtime<br/>the thin edges: SightEdge · HeadingEdge · RayEdge<br/>CellWalkEdge · UnseenTint · WatchRun"]:::normal
    EDITOR["Editor<br/>WatchMenu · WatchPushWindow"]:::normal
    TESTS["Tests~<br/>CoreTests · ConventionTests"]:::normal
    TOOLS["Tools~/Measure and Tools~/Simulator<br/>C# tools: the logs, and the choices with no body"]:::normal

    CORE --> RUNTIME
    RUNTIME --> EDITOR
    CORE --> TESTS
    CORE --> TOOLS
```

`Scripts/Core` holds the sums and the choices. `Runtime` calls Unity's own
`Physics` straight and hands back a plain list. `Scripts/` judges that list.

---

## How a run is measured on the PC

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'primaryColor': '#EEF0F4', 'primaryBorderColor': '#343A4A', 'primaryTextColor': '#343A4A', 'lineColor': '#343A4A', 'secondaryColor': '#FFE0C2', 'tertiaryColor': '#FBD0D5'}}}%%
sequenceDiagram
    participant Claude as Claude
    participant Webio as Webio
    participant Unity as Unity editor
    participant Log as Logs folder

    Claude->>Webio: an ask: build, then play Level_1 three times
    Webio->>Unity: the ask is run
    Unity->>Log: modio_move_date_time.log
    Webio-->>Claude: the answer, with the log
    Claude->>Claude: read the seconds of each code, the climbs, the falls
```

---

## Where to read next

+ `docs/modio_spec.md`: the full reference spec
+ `ROADMAP.md`: the phases
+ `TASKLIST.md`: the open work
+ `docs/route_points_spec.md`: the points where one NPC goes another way each run
+ `docs/npc_log_spec.md`: the full record of what an NPC does and why
+ `docs/testbed_spec.md`: the test bed, which plays a game by itself and measures it
+ `docs/level_values_2026-12-13.md`: the real values of the three levels, read from the editor
+ `HANDOFF.md`: where things stand now

---

## Rights to use

MIT. See `LICENSE`.
