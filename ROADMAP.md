# ROADMAP

<!-- format: v1 | fields: status, phase, title -->

+ [x] PHASE-01: Settle every real-world limit, before any code
+ [~] PHASE-02: Build Perceive — seeking, with memory beside it
+ [x] PHASE-03: Build Remember — the memory, and its own fading
+ [x] PHASE-04: Build Enact — the Deed, ending three ways
+ [x] PHASE-05: Build the far look — the memory, faced the other way
+ [~] PHASE-06: Join Modio to a real Germio game, and check it by real play
+ [~] PHASE-XX: Work that does not fit the phases above

## Detail

### PHASE-01

Seeking sits in Modio itself, beside memory (`docs/modio_spec.md`
§3.3), so no other build must make a thing first.

**Settled 2026-08-22.** Every limit this phase asked after is now
worked out, and each by real sums rather than by feel:

| Settled                       | How                                                              |
| ----------------------------- | ---------------------------------------------------------------- |
| how much a memory holds       | half of what stands in the world (`Memory.RoomFor`)              |
| how near counts as of a sort  | 3.0 in reach, 1.0 in height, off `stemic`'s own build            |
| what questions may be put     | three, and no fourth (§4.7.4)                                    |
| where a line over a head goes | `germio`, split into the sums and the drawing                    |
| how many characters at once   | 64 (Master's own word), worked out at 3,200 wide checks a second |

What follows is the older wording, kept as it was.

Owed here: a fading rate set against how many things there are (a
fixed number breaks — `Level_1` holds 12 blocks, and fading at 120
seconds leaves nothing new), a full working out of every
forward-facing question, and word to `germio` that its own sensor
plan should be cut back to the plain physical ask.

### PHASE-02

State on 2026-12-23. Two ways of seeing are built. The seek of a deed (the
wedge check, `SeekResolver`) is built and tested in `Scripts/Core`, and no game
uses it yet (`TASK-026` to `TASK-031`). The eye of the NPC of the game (`Eye`,
`Known`, `Seen`) is built, and is seen on the PC (chapter 13 of
`docs/modio_spec.md`).

Build Perceive, in two parts held apart: `Runtime/` calls Unity's own
`Physics` straight and hands back a plain list (angle, distance,
name); `Scripts/` judges that list against memory. Picks things by
name (`germio`'s own `Env.cs` type marks), never by layer: `stemic`
holds only Unity's own five stock layers.

The drop-off check comes here too, not `germio`: an edge worth
keeping away from is a thing worth remembering.

**Meeting is not seeking; it belongs to PHASE-04, as proof of arrival.**

### PHASE-03

Build the memory table (`when`/`what`/`object`/`with`), the three
depths of meeting, and the fading PHASE-01 settles. Must make no garbage
on the hot path — the bar `animo` met with a test running `Live()`
100,000 times.

### PHASE-04

Build `Deed`: one Behavior, carried through over time, ending Done,
Failed, or Dropped. Held together by `animo`'s own `Lock(Soft)`
while it plays out. Every test written first.

### PHASE-05

Build the far look: the same memory, read facing the other way, plus
`animo`'s own `rates` and `GetNeed`. **One road, two ways** —
Tulving's own claim, put to work.

### PHASE-06

State on 2026-12-23. The body is joined: an NPC goes to Home in `stemic` by
itself, over the blocks. Its routes are still too much alike (`docs/modio_spec.md`
13.61.4). Its mind is a stand-in.
Left, in this order:

| No. | What | Task |
| --- | --- | --- |
| 1 | The bug of the body in `germio` is seen to be gone on the PC | `TASK-115` of `germio` |
| 2 | The way of least cost is out (2026-12-23); the three levels are to be run against the aim of 13.61.3 | `TASK-156`, `TASK-089` |
| 3 | The first two frames of a level, and the longest frame | `TASK-132` |
| 4 | The buttons go to the NPC only | `TASK-066` |
| 5 | A deed is taken from `germio` and carried out | `TASK-039` |
| 6 | The true `Engine` of `animo`, and the two personas | `TASK-015` |

The aim of the phase, as it was set: put Modio into `stemic`, driving the two given personas
(`place_curious`, `company_seeking`), and check by real play that
each truly seeks, remembers, and acts on both.

### PHASE-XX

Work that does not fit any of the phases above is tracked here
instead. See `TASKLIST.md` for the open work under this phase.
