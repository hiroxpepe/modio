# Modio Specification

> **Tulving-driven Memory and Seeing Ahead, for Game Agents**
> **v0.0.3** (seeking moved in, 2026-08-21) / written again from nothing v0.0.2 / first draft 2026-08-20
> STUDIO MeowToon — h.adachi

---

## About this document

**No test walks or jumps a body (2026-12-22, 11.6).** Where a part of this document speaks of a run, a walk or a jump on the desk, or of a number got there, it tells of work done with a copy of the body that is gone. Such a number is no proof of what the game does.

This is the **English reference spec** for Modio, the HOW layer.
It follows the project writing rule
(`docs/standard/writing_standard.md`), so readers whose first
language is not English can read it with no trouble.

Style rules:

+ Short sentences. One idea per sentence.
+ Active voice. Do not use the passive form where you can help it.
+ Technical words stay as they are; each is given its sense in
  `docs/standard/tech_terms.md`.
+ Avoid long chains of describing words.
+ Common verbs and nouns. Do not use rare words.

### Why this was written twice over

v0.0.1 held a way out: where the sensor was missing, it said a
meeting would do instead. **That was wrong, and it was wrong in a
way this family has already paid for once.**

`animo` was built to a very high bar on the inside — 452 tests, no
garbage on the hot path, five rounds of hard questioning — and then,
the first day it met a real game, a whole side of it was found
missing: it knows no place at all. Building inward, and calling the
outside somebody else's work, is how that happened.

**Reaching for a meeting in place of a sensor is that same move.**
A meeting is two bodies touching. A sensor finds a thing that is
still far off. **One waits; the other looks.** A character that
waits to knock into a friend is not seeking company, whatever `animo`
may have wanted.

v0.0.2 held no way out, and named the sensor in `germio` as the one
thing that had to come first.

v0.0.3 went further. Held up against what Modio truly asks, the
`germio` sensor plan broke in three places — and all three came from
one cause: **seeking had been cut off from remembering.** So seeking
moved here, beside memory. See §3.3.

---

## 1. What the HOW layer is for

### 1.1 The three questions

| Repository | Question | Holds     |
| ---------- | -------- | --------- |
| `germio`   | WHAT     | the world |
| `animo`    | WHY      | the want  |
| `modio`    | HOW      | the deed  |

### 1.2 The one job

**Modio carries a want through, inside a world.**

`animo` gives one Behavior — a plain string — every true tick. It
holds no place, no thing, no other agent, by design. `germio` holds
a world that moves, but knows nothing of want.

**Between a want and a world lies everything that makes the want
real.** That is Modio.

---

## 2. The three powers

To carry a want through, Modio must be able to do three things.
**Not one of them may be left out.**

### 2.1 Perceive — to know the world

A want cannot be carried through by a character that knows nothing.
**"I am alone, so I look for someone" — looking is a thing done on
purpose.**

| Way of knowing | What it is                                                                 |
| -------------- | -------------------------------------------------------------------------- |
| **Seeking**    | **on purpose** — finding a thing still far off                             |
| Meeting        | by chance — two bodies touch. **Proof of arrival, never a way of seeking** |

**Seeking belongs to Modio itself.** It was once meant to sit in
`germio`, as a sensor there. That was wrong, and §3.4 sets out why:
seeking and remembering are one act, and splitting them across two
apart builds breaks both.

### 2.2 Remember — to hold a past

Knowing the world as it is now is not enough.

+ "A want for new places" needs someone who knows which place is new.
+ "A want to give" needs someone who knows who was given to already.

`animo` holds the state of now, and no past at all. `germio` does hold
a past — `Store` keeps a history of the game (§4.2) — but it is the
**world's** past, one for all: "a rule fired", "a node was entered".

**Modio holds a past of its own: what *this one character* did.** That
is what Tulving's own memory of living means, and no other layer has
it.

### 2.3 Enact — to carry a thing through over time

A want is of the moment. **A deed takes time, and may fail part way.**

`animo` says `"Explore"` this tick, and again the next. It never
learns whether the character truly went anywhere.

### 2.4 The three powers are Tulving's own claim, laid out

| Power    | Time                      |
| -------- | ------------------------- |
| Perceive | now                       |
| Remember | past ⇄ what is to come    |
| Enact    | now, reaching a little on |

Tulving held that the true point of the memory of living is not
looking back. It is that **the same paths let a mind picture what is
to come.** So Remember faces both ways by nature, not as an added
part.

This is settled science, not a guess: work on people who have lost
their memory, shared brain activity seen in scans, and studies of
what people do, all point the same way.

---

## 3. Perceive

### 3.1 Seeking is the ground everything else stands on

Every want that reaches outside the character needs seeking:

| Want                    | What must be sought           |
| ----------------------- | ----------------------------- |
| Go to another character | that character, still far off |
| Find a new place        | a place not yet met           |
| Go where it is safe     | a known, held place           |
| Give a thing            | who to give it to             |

**Meeting cannot stand in for any of these.** A body that waits to
be run into does not seek. It waits.

Real sums, on a field 30 steps across, two characters set down at
random: seeking brings them together in **8 seconds**; waiting to be
run into takes **316 seconds** — forty times longer. `loneliness`
climbs at 1.0 a second and stops at 100. **Waiting means it is pinned
at the top long before they meet, and never falls again.** The want
is not slowed. It is broken.

### 3.2 Perceive reports, and never judges

§2.4 gives Perceive one time only: **now**.

| Belongs to Perceive                     | Belongs elsewhere                          |
| --------------------------------------- | ------------------------------------------ |
| "a Ground sits 2.0 ahead, 3.0 below"    | "that is a fall; keep away" — **Remember** |
| "a Human sits 8.5 off, 20 degrees left" | "go to them" — **Enact**                   |
| "a Block sits 1.0 ahead, 0.5 up"        | "that can be climbed" — **Enact**          |

**Where Perceive judges, the line between the three powers is lost.**
An early draft had Perceive hand back how wide and deep each
thing was, so a fall could be worked out from that. That was
Remember's work, slipped in where it did not belong. It was cut.

### 3.3 What Perceive hands back

Five fields. Not one more.

```text
kind      what it is
id        which one it is
angle     how far round, from straight ahead
distance  how far off
height    how far up or down, from where the feet are
```

**Why each one, and no other:**

| Field      | Why it must be there                                                     | Ground for it |
| ---------- | ------------------------------------------------------------------------ | ------------- |
| `kind`     | `seek` names a kind (`"Ground"`, `"Human"`), and something must match it | §3.4          |
| `id`       | memory's own `object` column must name the same thing twice, on two days | §4.1          |
| `angle`    | Enact turns the body before walking (`face`)                             | §5            |
| `distance` | `until` with `near` needs a number to test                               | §5            |
| `height`   | how far up or down a thing sits, from where the feet are                 | §4.3          |

**What is left out, and why:**

| Left out                             | Why                                                                                           |
| ------------------------------------ | --------------------------------------------------------------------------------------------- |
| How wide, how deep, how big          | Judging a fall from size is Remember's work (§3.2)                                            |
| `Vector3`, `Transform`, `GameObject` | Perceive must be open to a check with no Unity at all (§3.6)                                  |
| Whether it may be held               | That is `germio`'s own live state, read at the moment of taking, not seen from a distance     |
| The full name string                 | `kind` and `id` say all Modio needs; a name would draw a reader into taking meaning out of it |

### 3.3.1 `id` — how a thing is known to be the same thing twice

`id` is Unity's own `GetInstanceID()`. Every `GameObject` carries one
already; nothing is added, nothing is attached.

Three other ways were weighed, and each was dropped:

| Tried                      | Why it was dropped                                                                                                                                                                                    |
| -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| The object name            | **Not one to a piece.** Counted 2026-08-21: `Level_1` holds 24 pieces, and three names are used twice over — `Ground_5.0x0.5x5.0_Green_2`, `Ground_5.0x0.5x5.0_Green_1`, `Block_1.0x1.0x1.0_Green_1`. |
| A mark added to each piece | It would take a `MonoBehaviour`, and `germio`'s own `Common` runs three `FixedUpdate` chains. On 24 pieces that is 72 chains, every step of the motion work, for nothing.                             |
| Where it stands            | Two ways of doing one job, one for things that move and one for things that do not. **One way, no exceptions.**                                                                                       |

**Written out, an `id` takes a letter in front: `g_1042`.** Measured
2026-08-21 against `germio`'s own `ExprLexer`: a value inside
`history.count(kind=..., target_id=...)` must be an Identifier, and an
Identifier is `[a-zA-Z_][a-zA-Z0-9_-]*` — **it may not start with a
number.** `GetInstanceID()` gives back a plain number, so `1042` on its
own would throw at parse time. `g_` in front makes it hold, and costs
nothing.

This also settles a whole row of edge cases: a number can hold no
space, no dot, no round mark, so the written-out `id` can never break an
expression it sits inside.

`GetInstanceID()` is made new when a scene is read again — and that is
right, not wrong. **A scene read again is a world built new: the
old pieces are gone.** A memory of a piece that no longer stands has
lost what it spoke of, and should go with it.

**This holds only for things near by.** A memory of another character,
or of a place, is named otherwise and lives on — see §4.5.1.

### 3.3.2 `heading` — which way the character itself faces

`Perceive` hands back one thing more, and it is not about a thing
found. It is about the character:

```text
heading   which way it faces, against the world
```

Two jobs need it:

+ **Writing a place down.** `angle` and `distance` are told from where
  the character stands. To keep where a thing was, they must be turned
  into a place in the world — which takes `heading`.
+ **"South is done; try north."** A way cannot be named without a
  fixed sense of which way is which.

This does not widen §3.3. Those five fields tell of a **thing found**;
`heading` tells of **the character**. Two reports, not one.

**Where `heading` comes from, settled 2026-09-18.** `Runtime` reads it
straight off the character's own `transform.forward`, in Unity. This
is not a fixed value set when the prefab was made: `germio`'s own
`Human.cs` already turns the body toward the way it walks, tick by
tick (`Quaternion.Slerp`), so `transform.forward` is where the
character is truly facing, right now. `animo` plays no part here —
its `IMind` (§6.2) holds no heading at all, and was checked for one.
The same `transform.forward` is the line the `Sight` wedge points along
(§3.7.3); the two are one value, read once.

### 3.4 The world is read the way `germio` names it

`germio`'s own `Env.cs` holds the marks a thing is known by:

```text
GROUND_TYPE  = "Ground"     the floor underfoot
BLOCK_TYPE   = "Block"      a solid thing in the way, or to climb
WALL_TYPE    = "Wall"       a bound not to pass
PLAYER_TYPE  = "Human"      a character, player-led or not
ITEM_TYPE    = "Item"       a thing that may be taken
HOME_TYPE    = "Home"       a place come back to
```

`germio` reads these by name — `Like(type)` is `name.Contains(type)`
— and has done so through all three builds (`super-nekokun`, then
`germio`, then `tropika`).

**Perceive reads the world by the same marks.** Not by Unity layer:
`stemic` holds only Unity's own five stock layers (Default, Water,
UI, one for see-through art, and one that lines pass through) with no Block, Ground or
Player layer at all — a check on 2026-08-21. Not by the name a piece
was built under, either: the size written into such a name
(`Ground_10.0x0.5x10.0_Green`) is `briko`'s own doing, for laying
out a level in the Editor, and is no part of what a character sees.

**So `kind` is one of `germio`'s own marks, and nothing else.** Where
`germio` gains a mark, Modio gains a kind. Where it does not, Modio
cannot invent one.

### 3.5 How a seek is asked, and answered

```text
asked:    kind, reach, spread, and what memory to leave out
answered: every thing found, nearest first
```

| Asked           | Sense                                                           |
| --------------- | --------------------------------------------------------------- |
| `kind`          | which of `germio`'s own marks to look for                       |
| `reach`         | how far out to look                                             |
| `spread`        | how far round to look, in degrees                               |
| `not_in_memory` | which memory mark to leave out (`met`, `gave`, `shown`, `edge`) |

**Every thing found comes back, not one.** An early draft gave back
one thing only. It broke at once: "a place not yet met" needs the
whole near set, weighed against memory. One thing back, already met,
leaves no second try.

Nearest first, so that where two are alike, the near one wins with no
further sorting.

### 3.5.1 What is new, what is gone, what has moved

Each tick, what `Perceive` hands back is set against what memory
holds. Three answers come out:

| Where it sits           | What it means                      | Used for                          |
| ----------------------- | ---------------------------------- | --------------------------------- |
| in both                 | seen before                        | not new any more                  |
| **found only now**      | **never seen**                     | the mark of a want for new places |
| **held only in memory** | **gone: broken, taken, or hidden** | stop reaching for it              |

This is how a virtual DOM works, turned to a different end. A virtual
DOM sets a copy against the real thing to **write the real thing
back**; Modio sets what it sees against what it holds **to know what
has changed**, and writes nothing.

**And this is why `id` cannot be dropped.** With no `id`, "three
blocks" against "three blocks" says nothing at all. With `id`, a piece
that has gone is known to have gone.

The four ways `germio`'s own world moves are all met here:

| In the world | In the answer                                                          |
| ------------ | ---------------------------------------------------------------------- |
| broken       | held only in memory                                                    |
| made         | found only now                                                         |
| carried off  | held only in memory (out of sight)                                     |
| **moved**    | **same `id`, new `angle` and `distance`** — known to be the same thing |

The last is the one a virtual DOM keeps a `key` for. Without `id`,
a thing that moved would read as one thing gone and another made.

### 3.6 Two parts, held apart

| Part       | Does                                                                                                       | Knows Unity? |
| ---------- | ---------------------------------------------------------------------------------------------------------- | ------------ |
| `Runtime/` | reads `Sight` and `transform.forward`, asks Unity's own `Physics`, and turns each hit into the five fields | yes          |
| `Scripts/` | takes that list, weighs it against memory, and picks one                                                   | **no**       |

This is the shape `signo` already holds, with its own `Scripts` apart
from `Audition~`, and `quyno` with its own `Core` apart from
`Bridge~`. **Modio's own two are named `Scripts/` and `Runtime/`,
neither with a `~`**: unlike `Audition~` or `Droid~`, both are read by
Unity, since Modio is taken in as a package.

#### 3.6.1 What stands in `Scripts/` today

Built 2026-08-22, and every one of them free of Unity:

| Name        | Holds                                                               |
| ----------- | ------------------------------------------------------------------- |
| `Found`     | one thing seeking found: kind, id, angle, distance, height          |
| `Near`      | one thing a wide check turned up. No height: only a line tells that |
| `Self`      | which way the character faces, against the world                    |
| `Seek`      | what a deed looks for, and the three questions it may put           |
| `StageGate` | which of the near things are worth a straight line                  |
| `Perceive`  | weighs what was found against memory, and takes one                 |
| `Row`       | one thing remembered: the four posts, and what it was like          |
| `Memory`    | the table one character keeps. A ring, held at a fixed size         |
| `Depth`     | how deep a meeting sits, and so what goes when a row must           |
| `Until`     | when a deed is done: near, meets, time up, or while                 |
| `Deed`      | one Behavior, carried through over time                             |
| `IMind`     | what Modio asks of a mind, and no more                              |
| `Hand`      | Modio's own hold on a mind, while a deed plays out                  |

And in `Scripts/Tools/`, for checking a whole round with no Unity:

| Name     | Holds                                          |
| -------- | ---------------------------------------------- |
| `Seen`   | one thing, seen at one time                    |
| `Trace`  | every tick of a run, and how it ended          |
| `Runner` | carries a deed through a world written by hand |

**Not one of these names Unity, `germio` or `animo`.** What Runtime
knows of those three, it keeps to itself.

**Why it must be so:** `animo` proved itself with 452 tests, no
garbage on the hot path, and a runner giving the same answer every
run — all because it holds no place at all. Modio must hold places.
**If judging and Physics sat in one part, none of that could be
proved.** Held apart, the judging takes a plain list, and a test may
write that list by hand:

```text
self:    heading=90
given:   Ground/id=1042  angle=20   distance=8.5   height=0.0
         Ground/id=1055  angle=-45  distance=12.0  height=0.0
memory:  actor=place_curious_01, deed=met, thing=1042
asked:   kind=Ground, and not met
then:    id=1055 is picked
```

No Physics. No Transform. Same answer, every run.

#### 3.6.2 What is to stand in `Runtime/`

**Not one line of `Runtime/` is built yet, as of 2026-09-19.** What
follows is what it is to hold, settled here so it may be built
straight:

| Name       | Holds                                                                                                  |
| ---------- | ------------------------------------------------------------------------------------------------------ |
| `Sight`    | a `MonoBehaviour` on the prefab: `reach`, `halfYaw`, `halfPitch`, `eyeHeight`, `eyes` (§3.7.3, §3.7.5) |
| the reader | reads `Sight` once at start, and the `eyes` thing's own forward each tick, into `Self`                 |
| stage one  | one `Physics.OverlapSphereNonAlloc` into a buffer of 16 made at start, then the wedge check (§3.7.3)   |
| stage two  | one `Physics.Raycast(out hit)` from the eyes (§3.7.5) for each near thing `StageGate` marks            |
| the names  | asks `germio`'s own table, through an interface Modio holds, for a kind and an id string (§3.7.3)      |

Every one of these knows Unity, and that is the whole point of the
part. What it hands `Scripts/` is plain: a `Self`, a list of `Near`, a
list of `Found`. `Scripts/` is never told that `Sight` exists.

**Nothing here may make garbage on a tick.** This is the same bar the
memory was held to, and met (§4). Every call named above is a
no-garbage one: `OverlapSphereNonAlloc` fills a buffer made at start
rather than making an array; `Raycast(out hit)` hands back a struct;
the names come from a table keyed by `int`, never from `name`, which
makes a new string every read. Both lists are arrays of 16, made at
start, filled again each tick, with a count kept beside them.

**One thing `Runtime/` cannot have yet:** Modio holds no `.asmdef` of
its own today, so a Unity project cannot take it in as a package at
all (see `TASKLIST.md`, TASK-023). That must come first; `Runtime/`
(TASK-024) stands on it.

### 3.7 What `Runtime` does, and what it costs

Two stages, carried over from the older plan that once sat in
`germio`:

| Stage | What                                                                       | How often                            |
| ----- | -------------------------------------------------------------------------- | ------------------------------------ |
| One   | a wide, cheap check — is anything near at all, and within `Sight` (§3.7.3) | every tick                           |
| Two   | a straight-line check — is it truly in sight, and how high                 | only where stage one finds something |

Measured on `stemic`: every Ground and Block piece carries a
`BoxCollider`, with no `MeshCollider` anywhere, so a straight-line
check against one stays cheap. **The saving is in not running stage
two every tick, for every character.**

`Level_1` holds 24 pieces set down, from 8 kinds. A wide check at 30
reach turns up a few, not a great number. **A fixed list of 16 holds
every case seen so far**, and `Runtime` fills the same list again each
tick, so nothing is made new.

**How many characters at once: 64** (Master's own word, 2026-08-21).
Worked out at 50 ticks a second:

| What                       | How much                                                            |
| -------------------------- | ------------------------------------------------------------------- |
| Stage one, wide and cheap  | 64 × 50 = **3,200 a second**                                        |
| Stage two, one line thrown | only where stage one finds something — at 3 in 10, **960 a second** |
| Memory, all 64 together    | 15 rows each = 960 rows, near **37 KB**                             |
| The found-list             | 16 to a character, filled again each tick, never made new           |

**A note on the 3 in 10, added 2026-09-19.** These sums were worked
out with stage one taking in the whole sphere. Now that stage one
keeps only what falls within `Sight` (§3.7.3), less reaches
stage two, so 3 in 10 should fall. The old sums are kept as they were;
no new count has been made yet.

**Every character runs, seen or not** (Master's own word): one that
walked off screen goes on wanting, seeking, and remembering, so a
player coming back finds it somewhere else, doing something else.
Holding still what cannot be seen would be cheaper, and would make the
world stop where no one looks. **Should the cost ever bite, that is
when to weigh it** — see §9.

### 3.7.1 What stands in the way is not seen

Stage two throws one straight line. Where a wall or a block stands
between, the line stops there.

```text
character ────────█────── the other one
                block

the line meets   : the block
Perceive hands back: the block. Not the other one.
```

**Modio is not told that something was hidden.** To it, this reads the
same as an empty field. That is right: a person cannot tell, by
looking, whether someone walked away or stepped behind a rock.

What follows from it:

| Then                               | And so                                           |
| ---------------------------------- | ------------------------------------------------ |
| A deed finds nothing               | it ends **Failed**; no `Affect` is called        |
| The Need does not fall             | `animo` asks for the same thing again, next tick |
| Something known drops out of sight | it reads as **held only in memory** (§3.5.1)     |

**And this is what makes seeking worth doing at all.** A place behind
a wall is not handed back, so it stays never-seen until the character
walks round. **With nothing in the way, one could stand still and take
in the whole world.**

### 3.7.2 The same power serves more than Modio

Seeking asks one plain question — *what of this kind stands within
this reach and this spread, with nothing in the way* — and more than
one caller wants the answer:

| Caller                    | Why                              |
| ------------------------- | -------------------------------- |
| A deed, in Modio          | to carry a want through          |
| **`flugi`'s own `Radar`** | **to draw marks on a screen**    |
| A drop-off check          | to keep from walking off an edge |

`angle` and `distance` are just what a radar draws; a thrown line
hides what stands behind a hill; `id` is a mark with no name to build.

**So seeking is written to be called from outside Modio, not only by a
deed.** Whether `flugi` takes it up is `flugi`'s own call, and belongs
in `flugi`'s own task list, not here.

### 3.7.3 `Sight` — how far, and how wide, one character sees

Every character sees a different amount. A guard sees far and
wide; a villager sees little. This is of the body, not of the deed:
the eyes do not change with what the character is doing. So the
limit is held on the character's own prefab, in a small part named
`Sight`, with five things set from the Inspector:

| Value       | What it holds                                                                          |
| ----------- | -------------------------------------------------------------------------------------- |
| `reach`     | how far ahead the character can see at all — the sphere                                |
| `halfYaw`   | how far to each side, as an angle from straight ahead                                  |
| `halfPitch` | how far up and down, as an angle from straight ahead                                   |
| `eyeHeight` | how far above its own base the character's eyes sit (§3.7.5)                           |
| `eyes`      | which `Transform` the character truly looks from — its head, where it has one (§3.7.5) |

`Runtime` reads these once, when the character starts (§3.7.6), and hands
Modio's own `Scripts/Core` plain numbers. `Scripts/Core` never sees
`Sight` itself, so it stays free of Unity, as §3.6 asks. **The
numbers themselves are not settled here** — they are set per prefab,
and are to be looked at again later. Nothing in `Runtime` holds a
number of its own.

**`Sight` and `Seek`, taken together.** A `Seek` (§7.4) asks for a
`reach` and a `spread` of its own — how far this one deed looks. The
character's `Sight` is the wall it cannot look past. `Runtime` takes
the smaller of the two, value by value:

```text
reach     = the smaller of  Sight.reach      and  Seek.reach
halfYaw   = the smaller of  Sight.halfYaw    and  Seek.spread / 2
halfPitch = the smaller of  Sight.halfPitch  and  Seek.spread / 2
```

From this, one thing follows on its own, with no special line of
code: **a character with weak sight cannot find what a deed asks
for.** Give the same Rule to two characters; the one that sees far
finds the thing, the one that sees little finds nothing, and its deed
ends **Failed** (§5.5). The difference sits in the two `Sight` parts
alone.

**The shape seen.** It is a wedge cut out of the sphere, pointing the
way the character faces (`heading`, §3.3.2, read off
`transform.forward`). Checked as a true 3D model, 2026-09-18, and
given a pass; two parts, held apart on purpose:

+ **The dome** — the far face, lying on the sphere throughout. For
  an angle `theta` run round the rim, and a scale `s` from `0` at the
  middle to `1` at the rim:
  `yaw = s * halfYaw * cos(theta)`, `pitch = s * halfPitch * sin(theta)`,
  `dir = (sin(yaw) * cos(pitch), sin(pitch), cos(yaw) * cos(pitch))`,
  `point = dir * reach`. `dir` is always of length `1`, so every point
  sits on the sphere; only the angle grows toward the rim.
+ **The walls** — straight lines from the character's own position to
  the rim of the dome, and to the rim alone. Seen from the side or from
  above, each wall is one straight line, as a plain cone would give.

**Why two angles, and not one.** `Vector3.Angle` gives back one
angle, and one angle always cuts a round cap — as wide every
way round. A person's sight is not round: it is wider from side to
side than up and down. Two half-angles are needed for that; hence
`halfYaw` and `halfPitch` apart. The dome above is a true ellipse only
because the two are kept apart.

**What stage one does, then**, put whole:

```text
1. Physics.OverlapSphereNonAlloc(own position, reach, buffer of 16)
                                                — one Unity call
2. for each thing found:
     dir   = its position - own position
     yaw   = its angle to the side of straight ahead
     pitch = its angle up or down from straight ahead
     keep it only where (yaw/halfYaw)^2 + (pitch/halfPitch)^2 <= 1
3. hand back what was kept, as the near-list
```

Only step 1 calls Unity. Steps 2 and 3 are plain sums, so stage one
stays wide and cheap. What falls outside the wedge — to the side,
behind, straight up, straight down — is gone before stage two ever
sees it. Stage two (§3.7.1) is then left with one question alone: is
there a wall between.

**A full buffer says nothing of its own.** Unity's own reference: the
call does not grow the buffer, and when it is full it simply returns
the buffer's own length. So where the count comes back equal to 16,
things were cut off and no one was told — a character would be blind
to whatever was dropped. Stage one checks for that count and warns.

**Triggers are not seen, settled 2026-09-19.** Step 1 passes
`QueryTriggerInteraction.Ignore`. This was settled by counting
`stemic`'s own `Level_1`: of every collider in that scene, three are
triggers — `Despawn` (the catch for a fall), `RayBox` and
`MainCamera`, all three the engine's own working parts, none of them
a thing to be sought. `Ground` and `Block`, which are what a seek is
after, are plain colliders on their own prefabs. So nothing sought is
lost, and three things no one should see are kept out of a buffer
that holds only 16. **One to watch:** `germio` holds `Home` as a
kind, and a persona may hold `GoHome` as an act, but no `Home` stands
in `Level_1` today. When one is put down, look at whether it is a
trigger; if it is, this call must be weighed again.

**Where a thing is taken to be, settled 2026-09-19.** A `Ground`
piece may be 10 units across: its middle may fall outside the wedge
while its near edge falls inside. So stage one takes the near edge —
`Collider.ClosestPoint(own position)` — not the middle
(`transform.position`). Checked against `stemic`'s own `Level_1`:
every collider there is either a `BoxCollider` or a convex
`MeshCollider` (`Despawn` alone, and it is a trigger, held out
already). Unity's own reference holds `ClosestPoint` true for both a
`BoxCollider` and a convex `MeshCollider`, never a plain one.

**How `Runtime` learns a thing's kind and id, settled 2026-09-19.**
Not by naming `germio`. Reading `name` on a tick is out of the
question — Unity makes a new string each read, and 16 things, 64
characters, 50 ticks a second would make over 50,000 strings a
second. So the names are read once, at scene load, into a table held
by `germio` (its own TASK-067), keyed by `GetInstanceID()`. Modio
holds an interface for asking it — an `int` in, a kind and an id
string out — and `germio` answers it. **This is the shape `IMind`
already holds toward `animo`** (§6.2): what stands there in a real
game is not named here. So `Runtime/` names neither `animo` nor
`germio`, and the whole of Modio stays free of both.

**What stands in where a number is left out, settled 2026-09-19.**
`§7.4` says a left-out `reach` or `spread` has a set value stand in,
but never said what it is. It is this:

| Left out      | What stands in | Why                                                                                |
| ------------- | -------------- | ---------------------------------------------------------------------------------- |
| `Seek.reach`  | 30             | the number §3.7 already counts its sums with — a wide check at 30 on `Level_1`     |
| `Seek.spread` | 360            | a deed that names no spread asks to look all round; `Sight` is then the only bound |

**So a deed that names neither looks as far and as wide as the
character's own eyes allow, and no further.** This follows from the
smaller-of-two rule above: with `Seek` at 360, `Sight` wins every
time. It is the right way round — a deed says what it wants, the body
says what it can, and the body always has the last word.

**Where no `Sight` part stands on the prefab at all.** `Runtime`
warns once, at start, and stands in `reach` 30, `halfYaw` 180,
`halfPitch` 90 — a full sphere. The character then sees all round,
which is plainly wrong for a real body, but it is loud and easy to
see in play, and it never quietly blinds a character that was meant
to see. **A missing part must never read as a character with no
eyes.**

**What is still owed on all this** — what the spec marks open, what
it never says, and what cannot be known until it runs — is kept
together in `docs/sight_checklist.md`, with the order to take them in.

#### 3.7.4 The bounds on `Sight`, and what is done outside them

Settled 2026-09-19, following the shape `animo`'s own `Engine.Lock`
already holds: throw on what cannot mean anything, cut down quietly
what is merely too much, warn on what is allowed but strange.

| Value       | Bound                | Outside it                                     |
| ----------- | -------------------- | ---------------------------------------------- |
| `reach`     | 0 or more            | below 0 throws at start                        |
| `reach`     | 100 at most          | above it is cut down to 100, with a warning    |
| `halfYaw`   | above 0, 180 at most | 0 or less throws; above 180 is cut down to 180 |
| `halfPitch` | above 0, 90 at most  | 0 or less throws; above 90 is cut down to 90   |

**Why a throw for a half-angle of 0, and not a cut-down.** A `reach`
of 0 is a thing someone may truly want: a character that, for this
moment, sees nothing at all. A `halfYaw` of 0 is not — it says the
character sees along one line as thin as a hair, which no real eye does and
no deed could use. The first is a choice; the second is a mistake, and
is stopped where it is made.

**Why 100 and 180 and 90.** 180 and 90 are the whole of a sphere:
past them there is nothing more to see. 100 for `reach` is set against
`stemic`'s own `Level_1`, which is far smaller than that across; a
`reach` past 100 would take in the whole level and every other
character in it, and is more likely a slip of a key than a wish.

**`reach` of 0 takes no Unity call at all.** Stage one returns an
empty near-list without asking `Physics` anything. This holds whether
the 0 comes from `Sight` or from `Seek`, since the smaller of the two
is what is used.

#### 3.7.5 Where the character looks from, and how high a thing is

**Stage two throws from the eyes, not from the feet.** `Sight` holds
one value more for this: `eyeHeight`, how far above the character's
own base its eyes sit. A line thrown from the feet would meet the very
floor the character stands on, and a character would report itself
blind to everything across a flat room.

**Which way the character looks is its head's own way, not its body's
— settled 2026-09-19.** A body turns to walk; a head turns to look,
and the two part ways every time a character keeps walking while
watching something to the side. `germio`'s own `Human.cs` turns the
body alone (`Quaternion.Euler(0, y, 0)` — never leaning up or down), and moves no
head at all. But `stemic`'s own `Pete` is a Humanoid rig with a real
`Head` bone in it, so a head is there to be asked.

So `Sight` holds one thing more: **`eyes`, a `Transform`**. Whatever
it points at is where the character looks from and which way it faces:

| `eyes` is            | Then                                                                                       |
| -------------------- | ------------------------------------------------------------------------------------------ |
| left empty           | the character's own `Transform` — the body's own way, which is what `Human.cs` turns today |
| set to the head bone | the head's own way, which is what a person would call looking                              |
| set to anything else | that thing's own way — a gun on a tower, a light on a post                                 |

**Why a `Transform` and not a bone name.** A bone name would ask every
prefab to be a Humanoid rig, and a block-shaped thing with no head at
all could never answer it. A `Transform` is set once in the Inspector,
read once at start (§3.7.6), and costs nothing on a tick —
`GetBoneTransform` on every tick would not.

**`eyeHeight` stands whatever `eyes` points at.** It is measured from
the character's own base, never from the `eyes` thing, so it stays
true when the head moves.

**What is still not held:** the head turns only as the animation turns
it. Nothing yet turns a head toward what a character wants to watch.
`animo` names a Behavior and Modio carries out a Deed, but neither
says *look there*. Where a game needs that, it belongs to whatever
moves the body — `germio` — not here.

**`Found.Height` is worked out from the feet, not from the eyes:**

```text
height = (the point the line met).y - (the character's own base).y
```

So a thing at eye level reads as `height` = `eyeHeight`, not 0, and a
thing on the floor reads as 0. **This is on purpose.** Height is
written into memory as a place in the world (§4.3), and a place must
not move when a character bends low. The feet are where the character
is; the eyes are only where it looks from.

#### 3.7.6 `Sight` is read once, and changing it later does nothing

`Runtime` reads the four `Sight` values once, when the character
starts, and holds them. **Changing them in the Inspector while the
game runs has no effect at all**, and nothing is said about it.

This is on purpose, and it is the cheap answer: reading a
`MonoBehaviour` field every tick, for 64 characters, buys nothing
where no game yet asks sight to change. **Should one ever ask** — a
character in the dark, a character whose eyes are shut — this is where it changes,
and `docs/sight_checklist.md` holds the question open.

**How the name was settled, 2026-09-19.** `Eyes` was the first word
put forward. `Scout` was weighed and dropped: it says *looking for an
enemy*, and here an NPC and an enemy are read the same way, with no
line between them. `Sensor` was dropped too: it is the name of the
plan that once sat in `germio` and broke in three places (§3.4). `Sight`
was taken, since §3.7 already says *in sight* of stage two, and the
one word now names both the part and the check.

### 3.8 Meeting is proof of arrival

A meeting (`OnCollisionEnter`) says one thing, and says it well:
**"you got there."**

|         | Seeking                   | Meeting                |
| ------- | ------------------------- | ---------------------- |
| When    | before, from far off      | at the moment of touch |
| Says    | "the thing is over there" | "you are here"         |
| Used by | `seek`                    | `until`                |

**Modio uses a meeting to close a deed, never to open one.** This is
why `seek` will not take a meeting, in any form, ever.

**Touch, as the body's own feel, is not a meeting (settled 2026-12-12,
the master's word).** The body may use what it touches to know its own
ground under the feet and what it is up against, inside a move. See §5.7.1.

## 4. Remember

### 4.1 The four posts

Tulving set out what a memory of living is made of: **who, when,
where, what.** Modio holds these four, and holds nothing else.

| Post      | Column  | Sense                                           |
| --------- | ------- | ----------------------------------------------- |
| **who**   | `actor` | whose memory this is                            |
| **when**  | `at`    | the time it happened                            |
| **where** | `place` | the stretch of world it happened in             |
| **what**  | `deed`  | `met`, `held`, `gave`, `shown`, `asked`, `edge` |
|           | `thing` | what it was done to (an `id`, may be empty)     |
|           | `other` | who it was done with (an `id`, may be empty)    |

Six columns, four posts. `what` takes three, because a doing has a
shape: **what was done, to what, and with which other.**

**A row is written only where a deed ends Done.**

### 4.2 Why `actor` must be a column

`germio` already holds a past. `Store.RecordHistoryEvent` writes
`kind`, `target_id` and `timestamp` — three of the same four posts.
`docs/dsl_cookbook.md` §7 reads them back with
`history.count(kind=..., target_id=...)`.

**What it does not hold is `who`.** There is one `Store` for the whole
game, so its past is the **game's** past: "a rule fired", "a node was
entered".

| Held by            | Whose past            | How many                  |
| ------------------ | --------------------- | ------------------------- |
| `germio`'s `Store` | the world's           | one, for all              |
| **Modio**          | **a character's own** | **one to each character** |

Tulving's word for a memory of living is first-person by
definition — **what *I* did.** Take `who` away and it is no longer
that kind of memory at all.

Two characters given minds, both asking the same thing, show it
plainly: `germio` can only raise one flag, `flags.told_food`. It
cannot say which of the two asked. **Modio can.**

### 4.3 `place` — where a thing was done

A `thing` can be broken, carried off, or newly made. **The ground it
stood on cannot.** So `place` is what makes a memory hold up in a
world that moves.

**How a place is made.** Modio makes places as it walks; nothing
outside gives them. Standing on a stretch of ground, the character
holds a place. Step to ground that touches it, and it is the same
place. Step across a drop, or round a wall, and a new place is begun.

**What a place is worth.** `Level_1` holds 24 pieces, but a character
walking it meets a much smaller number of places — the ground under those pieces runs
together. So the number of places stays small, and the memory with it.

**What a place is written as.** Where the character stood when the
place was begun, turned into the world's own reckoning (§3.3.2), and
rounded. Two things done on the same stretch of ground fall to the same
`place`.

**Not built yet, read in the code 2026-11-14:** no code makes a place
name. **Put forward, 2026-11-14 (the master holds the way of the trial good):** the name is made
by the character's own mind, as its guess of where the body stands,
rounded, so a wrong guess gives a wrong place, the way a person goes
wrong (`docs/place_memory_design.md`, §10 and §11). Nothing of it is
built.

**Whether a `place`'s own name should ever be taken wrong for
another's — and what real study of a living body's own sense of
place says about that — is worked out in full in
`docs/place_memory_design.md`. Nothing there is built yet; it stands
as talk on paper alone.**

| Held      | `thing` | `place` | Lives                       |
| --------- | ------- | ------- | --------------------------- |
| **thing** | yes     | yes     | while that one thing stands |
| **place** | empty   | yes     | on, past a scene read again |

A scene read again makes every `id` new, so every memory of a
**thing** loses what it spoke of — as it should, since those things
are gone. Every memory of a **place** stands.

### 4.4 How deep a meeting sits

Master's own word: seeing, touching, and holding are three depths of
one meeting, not three separate things.

| Depth    | How it happens      | Fades   |
| -------- | ------------------- | ------- |
| **seen** | seeking found it    | fast    |
| **met**  | the bodies touched  | slower  |
| **held** | it was made a child | slowest |

**This mirrors `animo`'s own five stages: `animo` holds want in
layers; Modio holds meeting in layers.**

### 4.5 `edge` — a place to keep away from

`met` says "no longer new". **`edge` says the opposite: keep away.**

A step too high, or a fall in front, is written as `edge`. A place
held as `edge` is left out of every later seek, so the character turns
aside before reaching it, not after knocking into it.

Two rows, one table, opposite uses — which is why `edge` is its own
mark, and not a kind of `met`.

**This is why the drop-off check belongs here, and not in `germio`.**
A character that walks to the same drop, turns away, and walks back
again has taken in nothing. Knowing an edge is dangerous **is**
remembering it.

### 4.5.1 Three memories, three lives

Master's own word, 2026-08-21: a character carries what it feels from
one level into the next, and a game may be saved and taken up later.
That settles how long each memory lives, and what names what.

| Memory                | Named by          | Lives past a level? | Saved?  |
| --------------------- | ----------------- | ------------------- | ------- |
| **a thing near by**   | `GetInstanceID()` | no                  | no      |
| **another character** | **`agent_id`**    | **yes**             | **yes** |
| **a place**           | where it stood    | **yes**             | **yes** |

**Each name suits the life it must hold.**

+ A block, a step, an item picked up — these belong to one level, one
  reading of one scene. `GetInstanceID()` is made new each time, and
  so is the memory. **Nothing is lost that had anything left to say.**
+ Another character is named in `animo.json` and in `germio.json` both
  (`agent_id`, §7.1). **That name goes on past any scene, past any save.** So
  "I have given to this one" holds true a week later.
+ A place is where it is. Nothing names it but itself (§4.5).

**This is why the three could never share one name.** An earlier
draft held all memory under `GetInstanceID()`, which would have made
"I gave to them" go dark the moment a level was left. Three lives,
three names.

### 4.5.2 Carrying it over, and saving it

`animo`'s own `Engine.Snapshot()` reads a whole state out. Its other
half — `Restore` — is being built (`animo`'s own TASK-014).

| At a level's end | What Modio does                                               |
| ---------------- | ------------------------------------------------------------- |
| Needs            | `Snapshot()` each Engine, and hold it                         |
| memory           | keep the rows named by `agent_id` and by place; drop the rest |
| a deed running   | let it go — it belonged to a world now gone                   |
| a lock           | let it go with the deed                                       |

At the next level's start, `Restore` puts the Needs back, and the kept
rows go on standing. **A character walks into a new level still worn out,
still alone, and still knowing who it has given to.**

A save writes the same two things — the Snapshots, and the kept rows.
`germio`'s own save already carries the world (`Store`); these ride
beside it.

### 4.6 Letting go

Two ways of letting go were weighed. **`germio` already does both, and
Modio takes both.**

**By count.** `Store` holds `history.max_entries`, set to 1000, and
drops the row longest past, once over that. So the table cannot grow with no end.

**How many rows Modio holds is set against the world**, not written in:
`Memory.RoomFor(things)` gives back half of what stands there. Half is
left new, always, so a character can neither run out of somewhere to go
nor turn straight back to where it came from — on a level of 4 or a
level of 48 alike.

An earlier draft here set a fading time instead — a row gone after so
many seconds. **Counted on a real level, that broke.** `Level_1` holds
12 blocks; fade at 120 seconds and every one of them still sits in
memory, so nothing is new and the want for new places dies flat out.
The right time turns on how many things there are, which a written-in
number cannot know. **A count does.**

**By age, read at the time of asking.** `Memory.Since(deed, thing,
now)` gives how long since a thing was last done to, or `NEVER` where
it never was.

```text
"target": { "kind": "Ground", "not_in_memory": "met", "new_again_after": 60.0 }
```

**"New again, if it has been a while."** The row is never touched. Age
is weighed each time the question is put.

**`germio`'s own `history.time_since` is not this**, and must not be
taken for it. Checked 2026-08-22: that one gives back **the time mark
on the latest matching row**, counted from when the session began — not
how long since. So `history.time_since(...) > 60` reads "written down
later than the 60 second mark", which is another thing altogether. And
it reads the world's own past, not a character's own (§4.2).

| Way   | The row                     | Holds                                  |
| ----- | --------------------------- | -------------------------------------- |
| count | dropped, longest past first | the table stays small                  |
| age   | left alone                  | a place met long ago becomes new again |

**The two do different work, and Modio needs both.** Count keeps the
table from growing; age is what makes a place new again. Neither
stands in for the other.

Where the two meet: what fades is set to how deep the meeting was
(§4.4). Rows of `seen` are dropped first, `met` next, `held` last —
so the least deep goes before the deepest, as it does in a person.

### 4.7 Facing the other way

The same table, read facing the other way, says what is to come.
**One table, one way of reading it. Only the question changes.**

| Facing  | Asks                                 |
| ------- | ------------------------------------ |
| Back    | "have I met **that** one?"           |
| Forward | "what came of the ones **like** it?" |

Tulving's own claim, put to work: the paths that bring a past thing
back are the paths that build a picture of what is to come. **Not two
machines. One, faced two ways.**

#### 4.7.1 What "like it" means

Facing back matches on the `thing` — one `id`, one row. Facing forward
matches on **what Perceive hands back about it** (§3.3): its `kind`,
how far off, how far up or down.

```text
a Ground, 12 off, 3.0 down     was met, and written `edge`
a Ground, 14 off, 2.8 down     was met, and written `edge`
                ↓
now: a Ground, 13 off, 3.1 down
                ↓
"ones like this went badly"
```

**Nothing is worked out. Nothing is run forward.** The rows already
say it.

#### 4.7.2 Why not run the Needs forward instead

An earlier draft had Modio read `animo`'s own rates and work out where
a Need would sit in thirty seconds. Three things were wrong with it.

**It cannot be done.** `_rates_flat` and `_decay_rates` are held
private, and `GetActionScore`, `GetAllNeedNames`, `GetAllActionIds`
are all `internal`. Nothing outside `animo` can read them. To work a
Need forward, Modio would have to hold `animo`'s own sums over
again — suppression, influences, the commitment bonus — and then there
would be two of everything, drifting apart.

**It would not help even if it could.** Checked by real sums,
2026-08-21: at `fatigue` 55, `Rest` scores 40.8 and `GoHome` 6.9. Push
`exposure` up with an influence and it still loses — at `fatigue` 85,
`Rest` 78.4 against `GoHome` 36.7. **Maslow's own holding-back says
so, and says it well: one who is worn out rests where they stand.**
No amount of looking ahead changes which want wins; that is `animo`'s
to say, not Modio's.

**And it is not what Tulving said.** He held that the memory of living
is what lets a mind picture what is to come — not a sum worked out
from a rate. **A person does not work out how worn out they will be in thirty
seconds. They know how it went last time.**

#### 4.7.3 Where the forward-facing question is put

Not to `animo`. **To the seek.**

`animo` says what is wanted; that is settled, and Modio never touches
it. What Modio settles is **which thing to reach for**, and there the
past speaks:

```text
seeking hands back : Ground, 13 off, 3.1 down
Modio's own memory : Ground, 12 off, 3.0 down  →  edge
                     Ground, 14 off, 2.8 down  →  edge
                            ↓
                     "ones like this went badly"  →  left out of the seek
```

**This is settled inside Modio, before the deed ever starts.** It is
not written in `germio.json` at all, and `germio`'s own Evaluator never
sees it: the rows it would need — how far off, how far up or down — are
Perceive's own, and live only here (§7.7).

So a character keeps away from a drop it has never stood on, because
it stood on ones like it. **It does not know. It expects.** That is
what a memory of living buys, and it buys it with no sum at all.

#### 4.7.4 Every question there is

Counted against the 10 the two given personas hold, **there are
three, and no fourth**:

| Asked                                | Matched on               | Written       |
| ------------------------------------ | ------------------------ | ------------- |
| have I had to do with **that one**?  | the id itself            | `NotInMemory` |
| have I done that **with them**?      | the other one's own name | `NotGivenTo`  |
| how did it go with **ones like it**? | kind, reach, height      | `KeepFrom`    |

`Rest` and `Call` ask nothing of the world at all; `GoHome` has its one
place to be. The other seven each ask one of the three, or none.

**A character has no "like it".** `place_curious_01` and
`company_seeking_01` are two, not two of a kind. So a question about
another is put by name, where a question about a thing may be put
about its sort — and that is why there are three and not four.

#### 4.7.5 The three times, held together

| Time    | Held by             | How it is known                      |
| ------- | ------------------- | ------------------------------------ |
| past    | the table           | rows, matched on `thing`             |
| now     | Perceive            | what stands within reach, this tick  |
| to come | **the table again** | rows, matched on **what it is like** |

**Modio is the only layer that holds all three**, and it holds them in
one place, because Tulving said they are one thing.

### 4.8 What Modio never remembers

| Not held                 | Why                                                                                   |
| ------------------------ | ------------------------------------------------------------------------------------- |
| What was said            | `germio`'s own rules hold that. Modio holds **that** it asked, never **what**         |
| How the world stands now | `germio` holds that. Modio holds only what has been done                              |
| What it wants            | `animo` holds that. Modio holds no Need at all                                        |
| A full copy of the world | Modio's own picture is full of holes, and worn by time — and still it serves (§3.5.1) |

## 5. Enact

### 5.1 `Deed` — one thing done

A Deed takes one Behavior and carries it through over time. It ends
one of three ways, and only one of them writes anything at all:

| End         | To `animo`                      | To memory | To the world |
| ----------- | ------------------------------- | --------- | ------------ |
| **Done**    | `Affect` (may be more than one) | written   | written      |
| **Failed**  | nothing                         | nothing   | nothing      |
| **Dropped** | nothing                         | nothing   | nothing      |

+ **Done** — the Deed reached its end. The Need falls; the row is kept.
+ **Failed** — nothing was found, what was found left, or the time ran
  out. The Need does not fall, so `animo` asks again next tick.
+ **Dropped** — the deed was let go part way. Two things do this:
  `animo` giving a different Behavior, or `germio` moving to another
  Node. **A Node holds its own rules, so a Node change takes away the
  very rule the deed was carrying out.** Either way the deed folds,
  nothing is written, and the next one starts.

**Done is the one gate into memory.** Every row in the table (§4.1)
was written by a Deed that reached its end. Nothing else may write
there.

### 5.2 The steps within one Deed

A Deed is not one motion. Up to three steps run, in this order:

| Step | What                       | Runs when           | Ends when              |
| ---- | -------------------------- | ------------------- | ---------------------- |
| face | turn toward what was found | there is a `target` | it faces — of itself   |
| move | do what `motion` says      | always              | **`until` says so**    |
| act  | do what `act` says         | there is an `act`   | it is done — of itself |

**Only the middle step is watched.** `until` (§7.6) belongs to it, and
to it alone: facing ends when the turn is finished, and an act ends
when it is carried out. Neither needs watching.

**Steps are skipped where they do not apply.** `Rest` holds no
`target` and no `act`, so it runs one step: stand still, until so many
seconds have gone by. `Give` runs all three.

`super-nekokun`'s own `Player.cs` shows this shape already, in taking
something up: it turns to face the thing (`faceToObject`), then lifts,
then holds.

Where the middle step cannot end, the whole Deed ends **Failed**.

### 5.3 Holding a Deed together, while it plays out

`animo` already holds what a Deed needs: `Lock(duration, LockMode)`.

| Mode     | What it does                                                                                                                             |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------- |
| **Soft** | scores still work on the inside; only what is given back is held. `animo`'s own spec calls this "a spoken line, that may be broken into" |
| Hard     | everything held                                                                                                                          |

**Soft is what a Deed wants**: the Behavior holds steady while the
deed plays out, and a sudden Need — fear, say — can still break in and
drop it.

**Modio never names `animo` in `Scripts/`.** What it asks of a mind is
three things — what is wanted now, a way to hold that steady, a way to
say a want was met — and they are set out as a way in (`IMind`).
`animo`'s own `Engine` answers to all three already, so a thin piece
in `Runtime/` joins them. **So a test may stand a plain mind in place
of the whole engine**, and `modio` stays free of a build it need not
know.

**How long a Deed may run** rests on two numbers `animo` already
holds, and they are not the same:

| Number                         | Value | What it is                                    |
| ------------------------------ | ----- | --------------------------------------------- |
| `LOCK_DURATION_WARN_THRESHOLD` | 30 s  | past this, `animo` warns — but still takes it |
| `LOCK_DURATION_MAX`            | 600 s | past this, `animo` cuts it down to 600        |

**Modio holds to 30 seconds**, the warning mark, and does not go
near the hard cap. A deed that has run half a minute and not landed is
a deed that will not land.

**Which Behavior to read.** `Engine.Behavior` gives back what was last
picked. `Engine.LockedBehavior` gives back what a lock is holding, and
is empty where no lock stands. **Modio reads `Behavior`, always** — a
lock Modio itself set holds that very Behavior steady, so the two say
the same thing while a deed runs, and `Behavior` is the one that keeps
saying something after.

Where a Deed ends, by any of the three ways, the lock is let go at
once. **A Deed that has ended must never hold `animo` still.**

### 5.4 A Deed may satisfy more than one Need

`super-nekokun`'s own `Player.cs` shows one deed reaching three layers
at once: the body (`transform.parent`), the character
(`doUpdate.holding`), and the game itself (`gameSystem.hasKey`).

So a Deed's own close may call `Affect` more than once. Reaching a
friend may quiet both "I am alone" and "I am cut off" together.
**One arrival, two wants met.**

This is not a small point. `company_seeking` holds `separation` at Stage 2
and `loneliness` at Stage 3, and `Call` — standing still and calling
out — cannot quiet `separation` on its own. **Were `Approach` to quiet
only `loneliness`, `separation` would climb with no way down, and
`Call` would win for ever.** Two `Affect` calls on one arrival is what
closes that round.

### 5.5 Failed is a move, not a fault

**Failed is how a character turns away from what will not work.**

| Then                              | And so                                        |
| --------------------------------- | --------------------------------------------- |
| Nothing of that kind is in sight  | Failed. The Need holds; `animo` asks again    |
| A wall stands in the way (§3.7.1) | Failed. To Modio this reads as an empty field |
| Every near thing is already met   | Failed — **and this is "south is done"**      |

The last one is worth setting out in full. "South is done; try north"
needs no new part at all:

```text
Explore begins, facing south
  → seeking finds Ground, but every one is already met
  → nothing to take           → Failed
  → curiosity does not fall
  → next tick, Explore begins again, facing another way
  → something not yet met     → walk to it → Done
```

**Turning away comes out of Failed, and nothing else.** A Deed that
gave up quietly, or stood in something easier, would break this: the
character would seem to have explored, while `curiosity` fell for
nothing.

### 5.6 What a Deed never does

| Never                       | Why                                                               |
| --------------------------- | ----------------------------------------------------------------- |
| Picks what to want          | `animo`'s work. A Deed only carries out what came back            |
| Writes on Failed or Dropped | A want unmet must stay unmet, or `animo` is given a false account |
| Stands in something easier  | Ending Failed is honest; seeming to succeed is not                |
| Runs past its lock          | 30 seconds, and the lock is let go (§5.3)                         |

### 5.7 Crossing — over a gap, or up a step (a PoC)

Put in on 2026-12-12, on the master's word. This is the first test of
the whole stack: an NPC with the body of `stemic`'s Pete gets to the
goal (`Home`) of `Level_1`, `Level_2` and `Level_3` by itself.
It sees only what its sight gives, and keeps only what its memory
holds. **It is never given the whole level.** Moving a body is not the
aim; the aim is that seeing, remembering and doing, together, get it
there.

**The parts, by layer:**

| No. | Layer | What it does here | Stands today |
| --- | --- | --- | --- |
| 1 | `animo` | wants to get to `Home` | for the PoC, a plain mind stands in place of the engine (§5.3), and always wants to get to `Home` |
| 2 | Modio, seeing | sees `Home`, and the ground ahead the way it faces: `GroundProbe.Look` of `germio` (`EdgeDistance`, `GapLength`, `NextHeight`, `RiseDistance`, `RiseHeight`) | `GroundProbe` is built in `germio` (its TASK-102). One more number is needed: how far down the ground is, just past an edge (`DropHeight`) |
| 3 | Modio, remembering | a place it could not get past is written as `edge` (§4.5), and is left out after | built |
| 4 | Modio, doing | picks the `motion` each tick, by the table below | new |
| 5 | `germio`, body | turns a `motion` into the buttons held for `Human`, through `ButtonSet` | the way in is built (its TASK-070, TASK-100); the turn from a `motion` to buttons is not |

**The numbers of a jump** are those of `germio`'s `ROADMAP.md`, PLAN-06
(worked out from the code, not yet checked): up at 6.0 a second when
running, a top speed ahead of 3.25, and a fall of 9.81. A running jump
from the edge gets over a gap `g` up a rise `h` when
`3.25 * t >= g`, with `t = (6.0 + sqrt(36 - 2 * 9.81 * h)) / 9.81`.
Once the master's play has numbers (a look, `germio` TASK-104),
they take the place of these.

**Decision table of the move step, each tick, facing the way of the
deed:**

| No. | On ground | Ahead | `motion` | Then |
| --- | --- | --- | --- | --- |
| 1 | no | any | nothing new (the jump goes on) | — |
| 2 | yes | no edge and no rise as far as `GroundProbe.REACH` | `run` | — |
| 3 | yes | a rise of `0.3` or less | `run` | the body goes up it of itself |
| 4 | yes | a rise a jump gets up, nearer than `TAKE_OFF` | `run` and `jump` | — |
| 5 | yes | a gap a jump gets over, to the next height, the edge nearer than `TAKE_OFF` | `run` and `jump` | — |
| 6 | yes | an edge with ground below it, no more than `FALL_MOST` down | `run` | the body goes off the edge, down to that ground |
| 7 | yes | an edge or a rise a jump does not get past, nearer than `TAKE_OFF` | `stop` | the place is written as `edge`; the deed ends Failed (§5.5) |
| 8 | any | `Home` met (§3.8) | — | Done |

**Which way a deed faces.** The first deed faces `Home`. A deed that
ends Failed (row 7) is followed by one that faces away from the line to
`Home` by the next of `0`, `+30`, `-30`, `+60`, `-60`, `+90` and
`-90` degrees, leaving out a way whose ground ahead holds a place
written as `edge`. A deed that faces away from `Home` ends Done when
the ground ahead on the line to `Home` is open by rows 2 to 6, so the
next deed faces `Home` again.

**To be settled by the PoC:**

| No. | Value | First guess | Why |
| --- | --- | --- | --- |
| 1 | `TAKE_OFF` | `0.3` | how near the edge a jump starts. Too far, and the gap is longer; too near, and the body is past the edge |
| 2 | `FALL_MOST` | `3` | `Level_2` goes down `2.25` at one edge; the ground that takes a body away lies `5` below the start |
| 3 | The ways tried | `0` to `90` degrees, by `30` | the way through `Level_1` turns at two corners |

**How the PoC is checked:**

| No. | Where | What | Passes when |
| --- | --- | --- | --- |
| 1 | the desk (`dotnet test`) | the 22 boxes of each level, taken from the scene files as data, and a body moved by the numbers of a jump above, at `1/120` a frame | the NPC meets `Home` in all three levels, with no deed over 30 seconds (§5.3) |
| 2 | the PC (`stemic`, through MCP) | the same NPC in the real levels | `HomeReturned fired` in the log of each of the three levels |

The desk check is only as good as the numbers of a jump. Where the PC
check goes wrong and the desk check does not, the numbers are put
right from the master's play first, and the desk check is run again.

**The first run on the desk (2026-12-12, `TASK-043`):** the NPC gets to
`Home` in `Level_1` in 8.7 seconds, with 2 jumps. In `Level_2` and
`Level_3` it jumps past a small ground and falls away. A jump is
always the longest one, and in the air `Human` takes no stop (its
`Ready` needs the ground). So the length of a jump must be set before
it starts: by the speed on the ground (a walk or a run), and by cutting
the jump short (`abort_jump`). For that, the NPC must see how long the
next ground is, past the gap. This is the next design of this section.

**The length of a jump (put in 2026-12-12, after the first run).** The
ground ahead gives one more number, `NextLength`: how long the ground
landed on goes on, from where it starts (the risen ground, the ground
past the gap, or the ground under the edge). The body lands well on it
when it comes down between `LAND_MARGIN` (`0.3`) past its start and
`LAND_MARGIN` short of its end. Before a jump, the deed works out where
each way of jumping comes down, by stepping the flight at `1/120` with
the numbers of a jump, and takes the one that comes down nearest the
middle of the ground:

| No. | Way of jumping | On the ground before it | Up at | In the air |
| --- | --- | --- | --- | --- |
| 1 | a run jump | `run` | `6` | `run`: the push goes on while the whole speed is under `3.25` |
| 2 | a walk jump | `walk` | `4.8` | no push |
| 3 | a short run jump | `run` | `6`, cut short at once | `abort_jump`, then `run` |
| 4 | a short walk jump | `walk` | `4.8`, cut short at once | `abort_jump` |
| 5 | a still jump | `stop` | `6` | `run` only while higher than the ground landed on, and under a speed ahead the deed picks (`0.75`, `1.5`, `2.25` or `3.25`) |

Going down off an edge is worked out the same way, at a walk or a run.
How `Human` takes these (a walk at once after a run, a push in the air)
is worked out from its code and is checked only on the PC.

**The second run on the desk (2026-12-12, `TASK-044`):** the NPC gets to
`Home` in `Level_1` and `Level_2`. In `Level_3` it gets up to a height
of 3.75 (a still jump up onto a box of 1), and on the last jump its
head meets a box over it, and it falls. The plan does not yet look over
the head.

**The third run on the desk (2026-12-12, `TASK-045`):** with the room
over the head (`HeadRoom`) in the plan, a jump that would meet what is
over the head is not taken, and the NPC tries another way. It gets to
`Home` in all three levels: `Level_1` in 8.8 seconds, `Level_2` in 19,
and `Level_3` in 25. The second check, in the real `stemic` on the PC,
is next.

#### 5.7.1 Crossing by pieces and by touch (settled 2026-12-12)

**Why it was made again.** In the real `stemic` (`TASK-047`, `TASK-048`),
the NPC got to `Home` in `Level_1`, but not in `Level_2`. It came to a
stop with its middle `0.02` to `0.05` from the side of the ground it
stood on, less than the half of its body (`0.15`), and did
nothing more for about 40 seconds. It went up to a block with its face
against it, and jumped, and stayed `0.12` up. The plan saw only
lengths on lines thrown down; it did not know what thing it stood on,
which thing it was against, or which way was which. The master's word:
think in the pieces of the level, use what the body touches, and get
out of a stop.

**The three senses.**

| No. | Sense | Part | What it gives |
| --- | --- | --- | --- |
| 1 | Eye | the seeking of §3 and §3.7: `SightEdge`, `BroadPhaseEdge`, `RayEdge`, `HeadingEdge`, and the name of a thing (`INameSource`) | each piece in sight, with its kind (`Ground`, `Block`, `Wall`, as `germio` names them) and its bounds: the lowest and highest x, y and z of its collider. This takes the place of the lines that `CrossingEdge` threw down and up by itself |
| 2 | Touch | a new thin part on the body, `ContactEdge` | the piece the body stands on, and each piece it is against, with the side (north, east, south or west; +z is north, +x is east), from `OnCollisionEnter`, `OnCollisionStay` and `OnCollisionExit`; and the piece the `RayBox` of `stemic` is in, from its `OnTriggerEnter` and `OnTriggerExit` |
| 3 | Mind | `Scripts/Core`, no Unity | the map of pieces, the links between them, the path, and getting out of a stop. Tested on the desk |

Both edges only give what they get; they make no choice (§3.2).

**Touch is the body's own feel, not a meeting (settled 2026-12-12, the
master's word).** §2.1 and §3.8 keep their rule: a meeting is the proof
of arrival, it closes a deed and never opens one, and `seek` never
takes a meeting. Touch, here, is how the body knows the ground under it
and what it is up against, the way a person knows the floor under their
feet without looking. It is used only inside a move (§5.7) and never
to find a thing or to open a deed.

**A piece.** Every ground and block of `stemic` has a `BoxCollider`
(§3.7). A piece is kept as its id, its kind, and its bounds. Its top is
its highest y; its base is its lowest y. Only things of the kinds
`Ground`, `Block` and `Wall` are kept as pieces; a `Wall` is never
stood on. A link is only across one side of `A` (north, east, south or
west), and only when `A` and `B` have at least the size of the body
(two times its radius) of that side in common. A piece whose top is at
or under the height that takes the body away (`Despawn`) is never the
end of a link.

**The links between two pieces.** `A` is the piece stood on; `B` is
another piece. `gap` is the space between the sides of `A` and `B` on
the way from `A` to `B` (`0` or less when they meet); `rise` is the top
of `B` less the top of `A`. The numbers named are those of §5.7
(`CLIMB_MOST` `1`, `FALL_MOST` `3`); `BODY_HEIGHT` is the height of
the body's collider (`0.8`); and `RAY_BASE` is how high the base of the
`RayBox` is over the feet (`0.0425`, below). A real body does not walk
up a step any higher than that (measured, below).

| No. | When | Link |
| --- | --- | --- |
| 1 | the base of `B` is at the top of `A` plus `BODY_HEIGHT`, or higher | none: `B` is over the head, with room under it. It only limits the room over the head |
| 2 | `gap` is `0` or less, and `rise` is from `-RAY_BASE` to `RAY_BASE` | walk |
| 3 | `gap` is `0` or less, and `rise` is over `RAY_BASE` and no more than `CLIMB_MOST` | climb |
| 4 | `gap` is `0` or less, and `rise` is over `CLIMB_MOST` | none: a wall |
| 5 | `gap` is `0` or less, and `rise` is under `-RAY_BASE` and no less than `-FALL_MOST` | go down (walk to the side, and jump off it) |
| 6 | `gap` is over `0`, and `Crossing.Plan` (§5.7) finds a way of jumping, with the edge at the side of `A`, the gap, `rise` as the next height, the length of `B` on the way as the landing length, and the room over the head from the pieces over the way | jump |
| 7 | none of rows 2 to 6, and a run jump from the side of `A` takes hold of a face of `B` ("Jumping, and taking hold", below) | jump and take hold |
| 8 | any other | none |

**Keeping off the side.** The inside of a piece is its bounds made
smaller by the radius of the body's collider (`0.15`) on every side. A
piece not wide enough for that has, as its inside, the line down its
middle.
The body stops and turns only with its middle inside the piece it
stands on. For a walk or a going down, it goes from the inside straight
over the side. For a jump or a climb, it goes from the inside to the
side, on the way to `B`.

**The climb, by the `RayBox` (read from the scenes, 2026-12-12).** The
`RayBox` is a trigger child of the body, at `(0, 0.2, 0.225)` from it,
`0.125` by `0.425` by `0.125`. So it goes out `0.2875` in front of the
middle, and its base is `0.0425` over the feet. The climb of `stemic`
starts only at the frame the `RayBox` goes into a piece with `y` held
(see `germio` `docs/npc_input_compat_checklist.md`).

| No. | Step | When it ends |
| --- | --- | --- |
| 1 | If the `RayBox` is in `B`: go back | the `RayBox` comes out of `B` |
| 2 | Run at `B` (up and `y`) | the `RayBox` goes into `B` (its enter): the climb starts |
| 3 | Keep the run | the body stands on `B`: done |

This takes the place of going back `CLIMB_BACK` (`1.1`) in `TASK-048`.

**A run holds `y`.** So a run into the side of any piece that comes
up more than `RAY_BASE` over the feet starts a climb. This is how a
real body gets up even a small step. Measured on 2026-12-12, at the one
small step of the three levels (`0.25` high, in `Level_1`, from x
`-0.5` to `2` and z `11.25` to `13.75` up to the ground to the north):
at a walk (up only), the body came to a stop `0.17` from the side, did
not go up, and went on moving east (`Freeze` of `germio`); at a run (up
and `y`), it was on the top at the first read, and ran on north. So a
step of any height over `RAY_BASE`, up to `CLIMB_MOST`, is a climb.

**Jumping, and taking hold (the master's word: an important move).**
Climb has no need of the ground, so a body that jumps with `y` held
takes hold of a face its `RayBox` meets in the air, and goes up it
(`germio` `docs/npc_input_compat_checklist.md`, "Jumping, and taking
hold in the air"). This is the way onto a ground with room under it, and
onto a piece higher than `CLIMB_MOST`, and the way across in any
direction, not only north, east, south and west.

| No. | Point | Value or rule |
| --- | --- | --- |
| 1 | The jump | a run jump: `y` and up held, and `b` held, not let go, so the jump goes up all the way (feet up to `JUMP_TOP`, `1.77` measured; `1.83` from the code) |
| 2 | How high a face is met | the `RayBox` goes from `RAY_BASE` to `RAY_TOP` (`0.4675`) over the feet; so, over the top of `A`, from `RAY_BASE` up to `JUMP_TOP` plus `RAY_TOP` (`2.24`), going up, and from there down again, coming down |
| 3 | When it is a link | `B` is apart from `A` across (no side link between them), the top of `B` is over the top of `A` plus `RAY_BASE` (a run jump to a piece as high or lower goes past a small piece: read in the real `Level_2` on 2026-12-12, from a block of `1` to a block of `1`, the body went over it and off the level), the space across from `A` to `B` on a straight line (at any angle) is no more than `GRAB_REACH`, no other kept piece is between them (in the space between, made wider by the radius) from the top of `A` plus `RAY_BASE` to the top of `A` plus `JUMP_TOP` plus `0.8`, and the flight comes to `B` high enough (row 4) |
| 4 | High enough | at the space across, the feet are at the top of `A` plus `6.0 t` less `9.81 t t` over `2`, with `t` the space across over `3.25`; the top of the `RayBox` must be at least `GRAB_MORE` (`0.1`) over the base of `B` |
| 5 | `GRAB_REACH` | `4.5`. Measured: a run jump with `b` held went `5.4` across to come down `0.5` higher (row "Measured with `b` held", below). It is kept under that, to have room. The speed across in the air was more than `3.25`; why is not yet known |
| 6 | The aim | the point of `B` nearest `A`, `AIM_IN` (`0.5`) inside its sides (its middle when it is smaller): never a corner |
| 7 | The move | walk on `A` to the start of the run: `RUN_UP` (`1.5`) back from the side of `A` nearest `B`, on the line to the aim, inside `A`; face the aim; run (`y` and up); jump at the side of `A` (`TAKE_OFF`); keep the run (`y`, up and `b`) in the air until the body stands on `B` |

Measured once, on 2026-12-12, in `Level_3`: from the top of the block
of `1` (x `-1` to `0`, z `2` to `3`), a run jump to the north west
(`-42`) took hold of the south east corner of the ground with room
under it (x `-7.25` to `-2.25`, z `4.5` to `9.5`, from `1.0` to `1.5`)
at the feet `0.66`, went up it, and got on its top. **It was a chance,
not a way** (the master's word): `b` was let go at once, which cut the
jump short at `0.34` up, and only the corner was met.

**Measured with `b` held, on 2026-12-12, in `Level_3`.** From the top of
the same block, at `-36`, with `y`, up and `b` held: the feet went up
`1.77` (the code gives `1.83`); the body went over the east face of that
ground and came down on its top, at the feet `1.5`, with no climb. From
where it went up to where it came down was about `5.4` across. Rows 1
and 5 above are set by this.

**A jump with no room for its run.** When a jump is not possible
from where the body is, or the body is slower at the side than `0.8`
times the speed its way of jumping needs (`3.25` for a run, the walk
speed for a walk, `0` from still), and the side of `A` is nearer than
`RUN_UP`, the body goes back to `RUN_UP` from the side, and runs again.
When the jump is still not possible at the side, the move ends as
stopped. Read in the real `Level_2` on 2026-12-12: the body stood still
at the side, the jump was not taken, and the move ended at once; and a
run jump from still would be short, as the body of `germio` has no
speed at its start.

**Turning while moving.** Letting the up button go is a stop in
`germio`: the speed is put to `0`. So the body does not stop for a small
turn. While it moves (`0.5` or more a second), it goes on, and turns at
once, up to `STEER_MOST` (`30` degrees); over that, it stops and turns in
place. From still, it turns in place to `FACE_NEAR` (`5` degrees) first,
so a run or a jump starts on its way. A place nearer than `NEAR_PLACE`
(`1`) is walked to only when it is faced to `FACE_NEAR`, so the body does
not go round and round it (read in the real `Level_2` on 2026-12-12: on a
block of `1`, the body went round the start of its run). At the side, a jump is always
taken. Read in the real `Level_2` on 2026-12-12: a walk with a turn of
`5` degrees stopped and went again each `4` frames.

**How a move ends, read by touch.**

| No. | What touch says | The move is |
| --- | --- | --- |
| 1 | the body stands on `B` | done |
| 2 | the body stands on a third piece `C` | over; the path is made again from `C` |
| 3 | the body still stands on `A` and is against a piece, and no climb is under way | stopped |
| 4 | a climb was started, and the body does not stand on `B` after the time of the climb (`rise` over `1.5` a second) and `1` second more | stopped |
| 5 | the piece stood on and the pieces touched have not changed for `3` seconds while a move is under way | stopped (the last guard) |
| 6 | the body went under the height that takes it away | lost; nothing more is done |

**Getting out of a stop.** Go back until the body is against nothing
(the last touch comes to an end), then walk to the middle of the inside of
`A`, then make the path again. Each link keeps how many times it
stopped. At the second stop, the link is shut, and is never taken
again in this run.

**The path.** From the piece stood on, the links known are followed to
the piece under `Home` (the place of `Home` is given, as before; the
piece under it is known once it is seen). The path with the smallest number
of links is taken; a jump counts as two links, so a walk round is taken
over a jump of the same length.

**Looking (the master's word, 2026-12-12: "do not go round and round;
when the crystal is seen, go to it; jump down; do not go back").**

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The crystal | `Home` is the crystal. The body knows where it is only after it has seen it once: `Home` is in the sight of the eye, and a line from the eye to it meets no piece first. From then on, it is kept as seen |
| 2 | No turning round | the body never turns round in place to look. It sees what is in front of it (the sight is `180` degrees wide) as it goes |
| 3 | When the crystal is seen | a path to the piece under it, when that piece is known; if not, the link to the piece nearest the crystal (across and up or down) |
| 4 | When the crystal is not seen | the link to a piece not yet stood on: the lowest first, then the one most in front of the way faced |
| 5 | Not going back | a piece already stood on is never taken by rule 3 or 4. When there is no other link, the path through pieces stood on to a new piece is taken; when there is none, the body walks on to the side of its piece most in front, and stands there (it does not turn) |
| 6 | Going down | a link to a lower piece (go down) is a walk to the side, and a jump off it with the walk (`b` with up, no `y`), so the body is clear of the side |
| 7 | A run that needs room | a jump whose way needs the run speed is a link only when the piece stood on is at least `RUN_ROOM` (`0.6`) long on the way (the body gets to the run speed in about `0.2`, as its speed goes up by `30` a second); the body goes back only while there is ground of its piece behind it (to `BACK_ROOM`, `0.3`, from the back side) |

**The map.** At most 64 pieces and 128 links are kept, in arrays made
once, so a tick makes no garbage. Pieces are kept as places (§4.3): a
scene read again makes them new.

**What goes.** `CrossingEdge` no longer throws its own lines; it takes
the eye and touch. `germio`'s `GroundProbe` (`TASK-106` to `TASK-109`)
is then not used by `modio`; whether to keep it is for later. The going
back of `TASK-048` is replaced by the `RayBox` steps above.

**Not yet known (each is a task, or is said in one):**

| No. | Point | How it is settled |
| --- | --- | --- |
| 1 | Whether the `Human` of `stemic` has a `Sight` on it | read on the PC, 2026-12-12: it has not, in all three levels (its parts are `Rigidbody`, `CapsuleCollider`, `Human_Abilities`, `Animator` and `SimpleAnimation`). One is put on in the run |
| 2 | The eye height of `Sight` is `1.6` by default; the body is `0.8` high | the eye is put at the top of the body's collider, `0.8` over the feet |
| 3 | Whether the pieces of the three levels are all turned square to the world (bounds work only for such boxes) | read on the PC, 2026-12-12: every piece and every part over it is not turned at all (99 read) |
| 4 | How a real body goes up a small step | measured on the PC, 2026-12-12: not at a walk; at a run, by the climb ("A run holds `y`", above) |
| 5 | Whether the `RayBox` is always a child of the body (it is found by its name in `stemic`) | read in the scenes: it is, in all three levels; `ContactEdge` takes the `RayBox` under its own body only |
| 6 | Whether `OnCollisionStay` gives the contacts with no garbage | `Collision.GetContacts` into an array made once; checked by the zero-garbage test of `TASK-031` |
| 7 | Which way Unity points the normal of a contact | read on the PC (`TASK-049`) |
| 8 | Whether any piece of the three levels moves | read on the PC, 2026-12-12: no piece has a script or an `Animator` (each of the 22 pieces of each level has only a `MeshFilter`, a `MeshRenderer` and a `BoxCollider`). Every piece is still. Each level has 10 grounds and 12 blocks, and no wall; the name of each holds its size, as `Block_1.0x1.0x1.0_Green_1` |
| 9 | `Freeze` of `germio` moves a body that is against a side with up held | a move ends as stopped as soon as the body is against a piece with no climb under way ("How a move ends", row 3), so `Freeze` is not waited on |
| 10 | A run jump with `b` held, to the middle of a face, and `GRAB_REACH` | measured on the PC, 2026-12-12: up `1.77`, about `5.4` across to come down `0.5` higher ("Measured with `b` held") |

## 6. What Modio needs, and what stands today

### 6.1 From `germio`

| # | Needed                              | Today                                                         | Blocks Modio? |
| - | ----------------------------------- | ------------------------------------------------------------- | ------------- |
| 1 | **sensor — seeking**                | **written, not built** (TASK-014)                             | **YES**       |
| 2 | Body — the seven doing-states       | built (`FixedUpdate`)                                         | no            |
| 3 | Proof of arrival — meeting, holding | built (`OnCollisionEnter`, `transform`)                       | no            |
| 4 | Writing to the world                | built (`Scenario.initial_state`)                              | no            |
| 5 | Saying a line                       | `Store.NotifyRequested` only; no line over a character's head | open          |

### 6.2 From `animo`

| # | Needed                         | Today |
| - | ------------------------------ | ----- |
| 1 | `Behavior` — the want          | built |
| 2 | `Affect` — giving back         | built |
| 3 | `Lock(Soft)` — holding a Deed  | built |
| 4 | `GetNeed` — for facing forward | built |

### 6.3 Nothing blocks Modio now

Seeking sits in Modio itself (§3.3), so no other build has to
make a thing first. Work may start.

**What must never be done is stand a meeting in for seeking.**
Without seeking, every want reaching outside the character falls back
on waiting to be run into — and a character that waits is not
carrying a want through. It would look as though it worked, while
quietly throwing away everything `animo` decided.

Real sums show the cost: on a field 30 steps across, seeking brings
two characters together in **8 seconds**; waiting to be run into
takes **316 seconds**, forty times longer. `loneliness` climbs at 1.0
a second and stops at 100. **Waiting means it is pinned at the top
long before arrival, and never falls again.** That is how a whole
side of `animo` came to be missing, and this spec will not walk the
same road twice.

---

## 7. No DSL of its own

**Modio holds no language of its own. It reads `germio.json`.**

An early draft set out a `modio.json`, with words of its own —
`seek`, `until`, `then`. It was thrown out. Two files, each holding
half of what a character does, would drift apart the first time one
was changed and the other forgotten.

**One file. `germio` reads the rules with no `actor`; Modio reads the
rules that name one.**

### 7.1 What `germio` gains

Three things, and no more (see `germio`'s own TASK-016 to TASK-018):

| Added to  | Name           | Shape                                      |
| --------- | -------------- | ------------------------------------------ |
| `Rule`    | `actor`        | a plain name. Empty means the world's rule |
| `Command` | `request_deed` | work that takes time                       |
| `Command` | `update_need`  | the one way to reach `animo`               |

Each was named to sit beside what is already there:

| New            | Sits beside                            | Why                                                |
| -------------- | -------------------------------------- | -------------------------------------------------- |
| `actor`        | `kind`, `scene`                        | a plain noun, as every `Rule` and `Node` field is  |
| `request_deed` | `request_transition`, `request_notify` | all three ask for what does not finish on the spot |
| `update_need`  | `update_counter`, `update_inventory`   | same shape: a key, and a change to it              |

### 7.2 `update_need` — a list, never one

```json
"update_need": [
  { "key": "loneliness", "delta": -30 },
  { "key": "separation", "delta": -40 }
]
```

| Field   | Type   | Sense                                          | May be left out |
| ------- | ------ | ---------------------------------------------- | --------------- |
| `key`   | text   | which Need, by the name `animo` holds it under | no              |
| `delta` | number | how far it moves. Below zero to quiet a want   | no              |

**A list, always — even where it holds one.** §5.4 sets out why:
`company_seeking` holds `separation` at Stage 2 and `loneliness` at
Stage 3, and one arrival must quiet both. Were this one pair only,
`separation` would climb with no way down, and `Call` would win for
ever.

### 7.3 `request_deed` — the five parts

```json
"request_deed": {
  "target":    { "kind": "Ground", "reach": 15.0, "spread": 90.0 },
  "condition": "",
  "motion":    "walk",
  "until":     { "meets": "$target" },
  "command":   { ... }
}
```

| Part        | Type      | Sense                           | May be left out                                          |
| ----------- | --------- | ------------------------------- | -------------------------------------------------------- |
| `target`    | see §7.4  | what to seek                    | **yes** — for a deed that seeks nothing (`Rest`, `Call`) |
| `condition` | text      | which of the found ones to take | yes — empty takes the nearest                            |
| `motion`    | text      | how the body moves              | no                                                       |
| `until`     | see §7.6  | when the deed is done           | no                                                       |
| `command`   | `Command` | what to do once it lands        | no                                                       |

**`given` is checked again, right before the `act`.** Two characters
may reach for the same thing at the same moment: both saw it free,
both walked to it, and the first to arrive takes it. Were the second
to go on and hand over what it no longer holds, one item would land in
two places. **So the check runs twice — once to start the deed, and
once more before the act — and a deed that fails the second check ends
Failed.**

**`command` is `germio`'s own `Command` type, held inside.** So
`update_need`, `record_event`, `set_flag` — every command there is —
works here with nothing new added. **A `request_deed` inside a
`request_deed` is not let through (`germio`'s own V032).**

### 7.4 `target` — what to seek

| Field             | Type   | Sense                                          | May be left out              |
| ----------------- | ------ | ---------------------------------------------- | ---------------------------- |
| `kind`            | text   | one of `germio`'s own type marks               | no                           |
| `reach`           | number | how far out to look                            | yes — 30 stands in (§3.7.3)  |
| `spread`          | number | how far round to look, in degrees, taken whole | yes — 360 stands in (§3.7.3) |
| `not_in_memory`   | text   | leave out any this was already done to         | yes                          |
| `not_given_to`    | text   | leave out any this was already done **with**   | yes                          |
| `keep_from`       | text   | leave out any of a sort with what went badly   | yes                          |
| `new_again_after` | number | how long before a thing done to is new again   | yes                          |

**`reach` and `spread` are what this one deed asks to look over — not
what the character is able to see.** That limit is the character's own
`Sight` (§3.7.3), set on its prefab. `Runtime` takes the smaller of the
two for each value, so a deed may ask for less than the eyes give, but
never more. Give the same Rule to a character that sees far and to one
that sees little: the first finds the thing, the second finds nothing
and its deed ends Failed (§5.5). No line in the Rule is different; the
two `Sight` parts are.

`spread` is one number, and is read as the half-angle both to the side
and up and down. The ellipse the character truly sees (wider than it is
tall) comes from `Sight` alone, which holds the two apart. Should a deed
ever need to ask *wide, but not tall* on its own, `target` would want
two numbers here in place of one; today it does not.

**The last four are the questions a deed puts to its own past** (§4.7.4).
They are written here, and not in `condition`, for three reasons:

+ **`condition` is read too late.** `germio`'s own Evaluator reads it,
  and it holds `$target` — which is only known once Modio has looked.
+ **`condition` reads the wrong past.** `history.*` reads the world's
  own record, one for the whole game; these questions are put to the
  memory Modio keeps for each character (§4.2).
+ **`keep_from` cannot be written as an expression at all.** It matches
  on kind, reach and height, and `germio`'s own `HistoryEntry` holds
  none of the three.

**`kind` takes one of these, and nothing else** (`germio`'s own
`Env.cs`, read by name — §3.4):

| `kind`    | What it names                         |
| --------- | ------------------------------------- |
| `Block`   | a solid thing, in the way or to climb |
| `Ground`  | the floor under the feet              |
| `Wall`    | a bound not to pass                   |
| `Item`    | a thing that may be taken             |
| `Coin`    | a thing picked up for a count         |
| `Balloon` | a thing that lifts what holds it      |
| `Human`   | a character, player-led or not        |
| `Vehicle` | a thing ridden                        |
| `Home`    | a place come back to                  |
| `Scene`   | a mark that a level ends here         |
| `Despawn` | a mark that what falls here is gone   |

**Eleven, read straight off `germio`'s own `Env.cs` (checked
2026-08-21).** Where `germio` gains a mark, Modio gains a kind; where
it does not, Modio cannot make one up.

### 7.5 `motion` — how the body moves

**One of `germio`'s own seven doing-states, and nothing else**
(`FixedUpdate`):

| `motion`     | What the body does                 |
| ------------ | ---------------------------------- |
| `idle`       | stands still                       |
| `walk`       | goes forward, slowly               |
| `run`        | goes forward, quickly              |
| `backward`   | goes back                          |
| `jump`       | leaves the ground                  |
| `abort_jump` | cuts a jump short                  |
| `stop`       | brings to a stop what it was doing |

**Turning to face comes first, and is not named here.** Every deed
with a `target` turns toward it before the `motion` begins (§5.2).

#### `act` — doing, where moving is not enough

Some of them end in a doing that no motion covers: handing a thing over,
holding one up. These take an `act`, written beside `motion`:

| `act`       | What happens                                       |
| ----------- | -------------------------------------------------- |
| `hand_over` | what is held is made a child of the target instead |
| `take_up`   | the target is made a child of this one             |
| `put_down`  | what is held is let go, and stands on its own      |

| Field    | May be left out | Sense                                   |
| -------- | --------------- | --------------------------------------- |
| `motion` | no              | how the body moves, while getting there |
| `act`    | **yes**         | what is done once there. Most need none |

Holding has been the parent-child tie through three whole builds
(`super-nekokun`'s own `Item.cs`, then `Holdable.cs`, then `germio`'s
own `Common.Holdable` with `tropika`'s own `Block_Holdable`), so an
`act` moves that tie and nothing else.

**Without `act`, `Give` and `ShowFind` cannot be written at all.**

### 7.6 `until` — when a deed is done

**`until` is not read by `germio`'s own Evaluator.** That reads
`history.*` and the state of the world; `until` watches how a deed
itself is going — how near, how long, what was touched. **The one
carrying the deed out is the one that knows.** So Modio reads it, and
it is written as a shape, not a line of text:

| Written                     | Done when                                             | Takes      |
| --------------------------- | ----------------------------------------------------- | ---------- |
| `{ "near": 2.0 }`           | within that far of the target                         | a number   |
| `{ "meets": "$target" }`    | the bodies touch                                      | `$target`  |
| `{ "elapsed": 4.0 }`        | that many seconds have gone by                        | a number   |
| `{ "while": "other_near" }` | **never done of itself** — held while the state holds | a set name |

**One key to an `until`, never two.** Where a deed must watch for two
things, it is written as two of them, each with its own trigger — the
same road §7.7 takes for conditions.

**There is no `until` for a tie moving, and none is needed.** Handing
a thing over is an `act`, and an act ends on its own clock (§5.2). A
deed that hands something over is watched to the point of arrival —
`{ "near": 1.5 }` — and the handing is what follows.

**Counted off against every deed the two given personas hold:**

| Deed       | `until`                     | `act`       |
| ---------- | --------------------------- | ----------- |
| `Rest`     | `{ "elapsed": 4.0 }`        | none        |
| `Call`     | `{ "while": "other_near" }` | none        |
| `Approach` | `{ "near": 2.0 }`           | none        |
| `Explore`  | `{ "meets": "$target" }`    | none        |
| `GoHome`   | `{ "near": 1.5 }`           | none        |
| `ShowFind` | `{ "near": 1.5 }`           | `show`      |
| `Tend`     | `{ "near": 1.2 }`           | `tend`      |
| `Give`     | `{ "near": 1.5 }`           | `hand_over` |

**Every one of the 10 is written with one `until` and no more.**
Where a deed takes time once it arrives — `Tend` cares for a few
seconds — that time belongs to the `act`, not to `until` (§5.2). So no
deed ever needs two.

`{ "while": ... }` is the odd one. It marks a deed that has no end of
its own: `Call` (standing and calling out) goes on until something
else brings it down — the lock running out (§5.3), or `animo` giving
another Behavior. **A deed that ends this way ends Failed, never
Done.**

**And that is meant.** `Call` never quiets `separation` by itself: a
call is not an answer. What quiets it is the other one arriving, and
`Approach` carries that (§5.4, two `update_need` entries on one
arrival). So `Call` is a deed that shows what a character feels, and
never a deed that puts it right.

Read with §5.1, this holds together: `separation` keeps climbing while
`Call` runs, which is right — the character is still cut off. Once it
climbs past what holds `Approach` down, `Approach` wins, and the round
closes.

### 7.7 `$target` — the one new mark

A rule as written today names everything up front:

```text
"flags.route_forest == true"                    a name, fixed
"record_event": { "target_id": "stage_01" }     a name, fixed
```

**A deed cannot.** What it finds is known only once it looks. So
`$target` stands for whatever was found.

**Where `$target` may be written:**

| Place                                        | Read by                             | Example                  |
| -------------------------------------------- | ----------------------------------- | ------------------------ |
| `request_deed.condition`                     | Evaluator, after it is put in place | `target_id=$target`      |
| `request_deed.until`                         | Modio                               | `{ "meets": "$target" }` |
| any text field inside `request_deed.command` | Executor, after it is put in place  | `"target_id": "$target"` |

**Nowhere else.** It has no meaning in a `Rule`'s own `condition`,
because no deed is running yet.

**How it is put in place.** Before the Evaluator or the Executor is
called, the text `$target` is put aside for what the deed found:

```text
before : history.count(kind=gave, target_id=$target) == 0
after  : history.count(kind=gave, target_id=g_0041) == 0
```

**`ExprLexer`, `ExprParser` and `Evaluator` are untouched.** `$`
belongs to no token kind today, so it runs into nothing else.

**What it holds** is the `id` of §3.3.1, written out with its letter
in front: `g_1042`.

**Where the mark is looked for, and where it is not:**

| Place                                                        | Looked for | Read by                                  |
| ------------------------------------------------------------ | ---------- | ---------------------------------------- |
| `request_deed.condition`                                     | yes        | Evaluator                                |
| `request_deed.until`, in its value                           | yes        | Modio                                    |
| every text field inside `request_deed.command`, however deep | yes        | Executor                                 |
| `Rule.condition` (outside a deed)                            | **no**     | — no deed is running                     |
| `Rule.trigger`, `Rule.id`, `actor`                           | **no**     | — these name the rule, not what it found |
| any number, any true-or-false                                | **no**     | — the mark is text only                  |

**How the change is made:**

| Rule                                   | Why                                                                                                       |
| -------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| The whole word `$target`, and no other | `$targets` and `$targe` are other words, and are left alone                                               |
| Big and small letters count            | `$TARGET` is not the mark                                                                                 |
| Every time it appears                  | `like=$target, target_id=$target` takes the id in both places                                             |
| **Once, and never again**              | what is put in is never looked at a second time, so a value holding `$target` cannot run away with itself |
| Where the deed found nothing           | **the deed ends Failed, and nothing is evaluated at all** — an empty value would make a broken line       |

**Facing forward is asked of Modio's own memory, never of `germio`'s.**
Checked 2026-08-22: `germio`'s own `HistoryEntry` holds three things —
`kind`, `target_id`, `timestamp` — while being of a sort is judged on
what Perceive hands back: the kind, how far off, how far up or down
(§4.7.1). **Neither distance nor height is written there, and neither
belongs there.**

The deeper reason is §4.2: that `Store` holds **the world's** past, one
for the whole game. `like` asks *"how did it go for **me**, with things
of this sort"* — a first-person question, and so a question for the
memory Modio keeps for each character.

| Asked of               | Question                     | Written                                  |
| ---------------------- | ---------------------------- | ---------------------------------------- |
| `germio`'s own history | did this happen in the world | `history.count(kind=..., target_id=...)` |
| **Modio's own memory** | **how did ones like it go**  | **matched on kind, reach and height**    |

So a deed's own `condition` may hold `$target` and be read by
`germio`'s own Evaluator; the forward-facing question is settled by
Modio before the deed ever starts, in choosing which found thing to
take (§4.7.3).

### 7.8 Why a mark of `germio`'s own making is needed

`$target` must hold something that means the same thing twice.
Counted on a real scene, 2026-08-21: **the object name will not do.**

| Tried             | Why it fails                                                  |
| ----------------- | ------------------------------------------------------------- |
| The name          | `Level_1` holds 24 pieces; three names are used twice over    |
| `GetInstanceID()` | made new on every scene load — **and that is right** (§3.3.1) |
| `GlobalObjectId`  | Editor only; cannot be read while the game runs               |

`GetInstanceID()` serves: it holds while that one thing stands, and a
memory of a thing that no longer stands has lost what it spoke of.
**Nothing is added to `germio` for this** (its own TASK-015, dropped).

### 7.9 One condition to a rule, by design

`germio`'s own `docs/dsl_spec.md` §6 sets a limit: a `history.*` call
works alone, or right inside one comparison. **Inside `&&`, `||` or
`!` it gives back `false`, always.**

Modio holds to this, and writes one condition to a rule. Where two
must be true at once, two rules are written, each with its own
trigger — the way that spec itself calls for.

**A limit taken on with open eyes, not a limit walked into.**

### 7.10 How a Behavior becomes a deed

`animo` gives back a Behavior — a plain string, `"Explore"` — every
tick. `germio`'s own rules fire on a trigger. **Something must join
the two, and that something is Modio.**

Each tick, for each character it holds a mind for:

| Step | What Modio does                                                   |
| ---- | ----------------------------------------------------------------- |
| 1    | reads `Engine.Behavior`                                           |
| 2    | where it has not changed since last tick, does nothing            |
| 3    | where it has changed, calls `Bus.Publish(signal, actor)`          |
| 4    | `germio` fires whatever rule matches that trigger, for that actor |
| 5    | a `request_deed` in that rule comes back to Modio (§7.11)         |

**The trigger name is worked out, never written by hand:**

```text
"sig_behavior_" + the Behavior, in lower letters

"Explore"  →  sig_behavior_explore
"Give"     →  sig_behavior_give
"ShowFind" →  sig_behavior_show_find
```

A name in more than one word (`ShowFind`) is broken at each big
letter, and joined with a low line — the same shape `germio`'s own
JSON keys take (`set_flag`, `update_counter`).

**Why worked out, and not written by hand:** an `animo` persona and a
`germio` rule set are two files, written apart. A hand-written trigger
would fall out of step the first time an Action was given a new name on one
side. **Worked out from the Behavior itself, it cannot.**

**Step 2 matters.** `animo` gives back the same Behavior tick after
tick while a want holds. Firing every tick would start a fresh deed
each frame, and no deed would ever run its course. **A signal goes out
only where the Behavior has changed** — which is also when a running
deed ends **Dropped** (§5.1).

### 7.11 Who hears what `germio` fires

`germio` knows nothing of `animo`, and nothing of Modio. So the
Executor calls neither: it fires an event out of the `Store`, and
whoever is listening picks it up. This is the road
`request_notify` already takes — the Executor calls
`store.RequestNotify(id)`, `Store` fires `NotifyRequested`, and
`NoticeSystem` hears it.

| Command          | `Store` fires     | Heard by                                      |
| ---------------- | ----------------- | --------------------------------------------- |
| `request_notify` | `NotifyRequested` | `germio`'s own `NoticeSystem`                 |
| `update_need`    | `NeedRequested`   | **Modio**, which calls `animo`'s own `Affect` |
| `request_deed`   | `DeedRequested`   | **Modio**, which starts the deed              |

**Modio is the one listening for both.** Nothing in `germio` hears
them, and nothing in `germio` needs to.

`Store` holds two events today — `TransitionRequested` and
`NotifyRequested` — and the two above must be added beside them
(`germio`'s own TASK-040 and TASK-041). The shape is already set by
what stands: a `public event Action<...>`, and a method that fires it,
called from the Executor.

**The Executor takes them without trouble.** It runs a plain row of
`if (command.X != null)` checks — not a `switch` — so two more sit
beside the 10 already there, and none of those 10 is touched. **This
is also why one `Command` may hold `update_need` **and**
`record_event` at once (§7.3): the Executor was built that way from
the start.**

### 7.12 A deed, written out whole

```json
{
  "id": "rule_explore",
  "trigger": "sig_behavior_explore",
  "actor": "place_curious_01",
  "condition": "",
  "command": {
    "request_deed": {
      "target": { "kind": "Ground", "reach": 15.0, "spread": 90.0 },
      "condition": "",
      "motion": "walk",
      "until": { "meets": "$target" },
      "command": {
        "update_need": [ { "key": "curiosity", "delta": -25 } ],
        "record_event": { "kind": "met", "target_id": "$target" }
      }
    }
  },
  "once": false
}
```

And one that hands a thing over, running all three steps (§5.2):

```json
{
  "id": "rule_give",
  "trigger": "sig_behavior_give",
  "actor": "company_seeking_01",
  "condition": "",
  "command": {
    "request_deed": {
      "target": { "kind": "Human", "reach": 30.0, "spread": 120.0 },
      "condition": "history.count(kind=gave, target_id=$target) == 0",
      "motion": "walk",
      "act": "hand_over",
      "until": { "near": 1.5 },
      "command": {
        "update_need": [ { "key": "togetherness", "delta": -30 } ],
        "record_event": { "kind": "gave", "target_id": "$target" },
        "set_flag": { "key": "gift_given", "value": true }
      }
    }
  },
  "once": false
}
```

**Every word in both but four is `germio`'s own already.** `id`,
`trigger`, `condition`, `command`, `once`, `record_event`, `set_flag`,
`history.count` — all stood before Modio did.

## 8. What Modio never does

+ **It never picks what to want.** That is `animo`'s own work.
+ **It never moves a body itself.** That is `germio`'s own work.
+ **It never writes into `animo`.** It calls `Affect`, and no more.
+ **It never lets a want quietly fall away.** Where a want cannot be
  carried through, the Deed ends **Failed**, and `animo` is left to
  ask again. It never stands in something easier and calls it done.

And these belong elsewhere, by design:

| Not Modio's                          | Whose                                                                                                                                                           |
| ------------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Two bodies knocking together         | `germio`'s own motion work. Modio names a `motion`; what happens when two characters meet on the way is the body's own doing, and works as it does for a player |
| What a character looks like doing    | the game's own, through its `Animator` (Master's own word, 2026-08-21: this is handled apart)                                                                   |
| Sound                                | `germio`'s own `SoundSystem`. Nothing is wired to it yet — see §9                                                                                               |
| A character falling out of the world | `germio`'s own. Where the body goes, the mind goes: the Engine is let go with it, as a running deed and its lock are (§4.5.2)                                   |
| Being blocked by a player            | nothing at all. A character that cannot get past waits, and its deed ends Failed at 30 seconds (§5.3). **That is the answer, not a hole in it**                 |

---

## 9. Still open

Checked against the code, 2026-08-22. **Read back and made new
again
2026-09-20** — a month of real work (`place_memory_design.md`,
`sight_checklist.md`, and `TASK-021`'s own real findings) had gone
by with this whole part never read back once against it.

### 9.1 Settled since this spec was written

| Was open                           | How it came out                                                                                                                                                                                                                                                                             |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Three things in `germio`           | **Done.** `Rule.actor`, `request_deed`, `update_need`, and 4 more on `Target` — all with tests there                                                                                                                                                                                        |
| Facing forward, in full            | **Done.** Three questions, and no fourth (§4.7.4)                                                                                                                                                                                                                                           |
| Same answer, every run             | **Done.** `Scripts/Tools/` holds `Seen`, `Trace`, `Runner`                                                                                                                                                                                                                                  |
| Zero-GC (`Recall`'s own table)     | **Done.** The table is a ring at a fixed size; tests count the bytes and find 0. **Not yet true of `Runtime`/`Sight` — see 9.2, #1**                                                                                                                                                        |
| How much is let go of              | **Done.** Half of what stands in the world (`Memory.RoomFor`), and by depth (§4.4)                                                                                                                                                                                                          |
| Saying a line                      | **Half done.** The sums sit in `germio`'s own `SpeechSize`; the drawing is its own TASK-059                                                                                                                                                                                                 |
| What a Deed holds of what it found | **Done, checked live 2026-09-20 — read back wrong below for a month.** `TASK-019` built `Deed.Holding`, a `Choice` (`Kind`, `ID`, `Angle`, `Distance`, `Height`), carried from the seek through to the row written at the end. This was long marked open in 9.2 after it was already closed |

### 9.2 Still open

| # | Point                              | What is owed                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |
| - | ---------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1 | `Runtime/`                         | Nothing in `Runtime/` is built at all. Unity's own `Physics`, the tie to `animo`'s own `Engine`, and the tie to `germio`'s own two events all wait there. **This is the whole of what stands between here and real play.**                                                                                                                                                                                                                                                                                    |
| 2 | How places are drawn               | `place_memory_design.md` (2026-09-19) set this out as a 4-by-3, 12-cell picture of wall-distance, each in one of four bands. **Thrown out by the master, 2026-11-14: a run on `Level_1` showed it would not truly work (`place_memory_design.md`, §5.3). No design of how places are drawn stands now.**                                                                                                                                                                                                      |
| 3 | The cost at 64 characters          | Worked out: 3,200 wide checks a second, near 960 thrown lines, 37 KB of memory (§3.7). **Not measured on a real phone.**                                                                                                                                                                                                                                                                                                                                                                                      |
| 4 | How long a deed truly takes        | 30 seconds is the most one may run (§5.3), and nothing says how long one truly takes. Every persona number resting on that is a guess until it is measured.                                                                                                                                                                                                                                                                                                                                                   |
| 5 | Sound                              | `germio` holds `SoundSystem`, and `signo`/`quyno` stand behind it. **Nothing here calls any of them.** To be taken up later (Master's own word).                                                                                                                                                                                                                                                                                                                                                              |
| 6 | Reading a level's rules            | `germio`'s own `Grapher.RulesByActor` sorts them, but nothing calls it yet: a reader — a tool, a page, an editor — is owed.                                                                                                                                                                                                                                                                                                                                                                                   |
| 7 | `IMind` wired to a real `Engine`   | **Found true, `TASK-021`.** `animo.Engine` holds almost every member `IMind` asks for, but two do not truly match: `Lock` wants a plain `bool`, `Engine.Lock` takes a real `LockMode`; `Affect`'s own arity differs too. A thin `EngineMind` adapter is designed in full in `TASK-021`, but not one line of it stands built. No real `.asmdef` stands for `Modio` either (`TASK-023`)                                                                                                                         |
| 8 | The head, turned apart from a Deed | **Held in `sight_checklist.md` §4, 2026-09-20.** `Sight` moves to `germio`, not `Modio` (keeps the depend-on-nothing order true, and keeps the wedge check open to `dotnet test`). The head's own turn, while `Explore` runs, is `stemic`'s own work, wholly apart from any `Deed` — `Modio` never knows it runs. A real target's own `Choice.Angle` (already built, `TASK-019`) could feed it once `Runtime/` stands and truly fills a `Choice`; until then, only a made-up, `Sight`-free sweep may be built |
| 9 | Crossing (§5.7)                    | **Put in 2026-12-12, as a PoC.** Designed, not built. Its first test is the three levels of `stemic`                                                                                                                                                                                                                                                                                                                                                                                                          |

---

## 10. Where this came from

Every part of this spec was found by reading real code:

+ `germio`'s own `FixedUpdate` holds seven doing-states, and no more.
+ `germio`'s own `Env.cs` already names `Home`, `Item`, `Block`, `Human`.
+ `Like()` picks a thing by the name it carries.
+ `germio`'s own `Triggers/Home.cs` already fires on reaching home.
+ Holding has been the parent-child tie for three whole builds
  (`super-nekokun`'s own `Item.cs`, then `Holdable.cs`, then
  `germio`'s own `Common.Holdable` with `tropika`'s own `Block_Holdable`).
+ `super-nekokun`'s own `Enemy.cs` shows a wandering NPC: random
  turns, a plate to stay on, a line said out loud, a timer for waiting.
+ `super-nekokun`'s own `Player.cs` shows one deed reaching three
  layers at once.
+ `animo`'s own `Lock(LockMode.Soft)` was already made for a thing
  that takes time and may be broken into.

**Modio adds one thing none of them hold: a past — and, by the same
paths, a look at what is to come.**

## 11. The world of 1 m cubes (2026-12-12)

**The code of this chapter ended on 2026-12-22 (`TASK-114`). The code of now is in chapter 13, and 13.6 says what is in the place of each part. A name of a class here that is not in 13.13 is a class that is taken out. The rules that 13.6 keeps still hold.**

The crossing by pieces and points (§5.7) is not used now. The master
saw it go round and round, keep too near the edges, and not get out of
a stop. The master's word: think of the world as cubes of 1 m, as the
pictures that go square by square in an old game, and test the moves first.

### 11.1 The cells

+ A cell `(i, k, j)` is the cube from `(i, k, j)` to `(i + 1, k + 1, j + 1)`:
  `i` is across (x), `k` is up (y), `j` is ahead (z). Its middle is
  `(i + 0.5, k + 0.5, j + 0.5)`.
+ A cell is solid when a box of the level has the middle of the cell,
  across and ahead, in it (from its low side, not to its high side),
  and covers `0.5` or more of the height of the cell.
+ The body can stand in a cell when the cell under it is solid and the
  body, at the place it stands at with its feet on the top of the boxes
  under it, meets no box (11.1.1). It stands at the top of the boxes that
  make the cell under it solid. (Before 2026-12-13 the rule was that the
  cell and the cell over it were not solid: a body of 2 m. The body is
  `0.8` high, so a gap of 1 m under a box was a place it could not
  stand in, and the NPC that landed there was lost, `TASK-090`.)
+ The boxes do not keep to the lines of the cells (some are at steps
  of `0.25`); the rule above puts each of them on the cells in one way.
+ Put right on 2026-12-12 (`TASK-064`): a cell with its middle on the
  edge of a box is solid, and the place to stand at in a cell is
  `0.25` or more in from the sides of the box under it, so it may be a
  little off the middle of the cell.

### 11.1.1 The body in the cells (2026-12-13, `TASK-090`)

The body has one height and one size across in the map: `BODY_HIGH` is `0.8`
(the collider of the body, `BODY_HEIGHT` of §5.7) and `BODY_WIDE` is
`0.15` from its middle. Every question of whether the body is in the
way of a box is asked with these two numbers, and with no count of
cells.

+ The body at a place `(x, z)`, with its feet at a height `h`, **meets** a
  box when `x` is within `BODY_WIDE` of the box across, `z` is within
  `BODY_WIDE` of the box ahead, the bottom of the box is under
  `h + BODY_HIGH - NEAR`, and the top of the box is over `h + NEAR`.
  A box that is under the feet (its top is at `h`) is not met.
+ A cell can be stood in (`StandPlace`) when the cell under it is
  solid, as in 11.1, and the body at the place to stand at, with the feet at
  the height to stand at, meets no box. No cell over it is asked.
+ A cell **fits** the body (`Fits`) when the cell is not solid and the
  body at the middle of the cell, with the feet at the bottom of the cell,
  meets no box. A step out over an edge (a drop) and the cells at the
  sides of a step at a corner are asked with `Fits`.
+ The jump keeps its column of three cells (the cell, the one over it and
  the next): that is the way a jump goes up and down (`HeadRoom`, `TASK-045`), not the
  body. The climb keeps its two cells over the body, for the same reason.

| No. | The floor top | The bottom of the box over it | The gap | Can the body stand | The old rule |
| --- | --- | --- | --- | --- | --- |
| 1 | `1.0` | `2.0` | `1.0` | yes | no |
| 2 | `1.0` | `1.7` | `0.7` | no | no |
| 3 | `1.25` | `2.1` | `0.85` | yes | no |
| 4 | `1.0` | none | open | yes | yes |

The first row is the case found on the PC on 2026-12-13: `Level_3`, a
floor at `5.0` and a box of 1 m with its bottom at `6.0`, over the
place `(-2.5, 24.5)`. The NPC landed under the box, and could not find
the cell that it was in.

The yellow panels of `UnseenTint` (a thin square over each seen cell that
can be stood in) follow this rule, so the panels are on the floor under
such a box after this task.

### 11.1.2 A climb needs the `RayBox` to touch the piece (2026-12-13, `TASK-091`)

A climb of the real body starts only when the `RayBox` goes into the
piece (§5.7, "The climb, by the `RayBox`"). The `RayBox` is over the
feet from `RAY_BASE` (`0.0425`) to `RAY_HIGH` (`0.4675`). So a piece
that floats with its bottom at or over `feet + RAY_HIGH` is not touched
by the `RayBox`, and no climb starts under it, even when its top is less
than `CLIMB_UP` (`1.0`) over the feet.

+ The map gives a climb (`CellMove.Climb`) only when it gives the rule of
  11.2 **and** the piece that is climbed onto (the piece whose top is
  the height to stand at in the target cell, and that is over the middle
  of the target cell) has its bottom under `feet + RAY_HIGH - NEAR`,
  with `feet` the height to stand at in the cell of the start.
+ `CellMap.RayReaches` asks this: the target cell, the height of the feet
  and the top of the piece. It makes no garbage.

| No. | The feet | The bottom of the piece | The top of the piece | The climb |
| --- | --- | --- | --- | --- |
| 1 | `1.0` | `1.0` (on the floor) | `2.0` | yes |
| 2 | `1.0` | `1.45` | `1.95` | yes (`1.45` is under `1.4675`) |
| 3 | `1.0` | `1.5` | `2.0` | no (the `RayBox` ends at `1.4675`) |

The case found on the PC on 2026-12-13 is the third row: `Level_3`, a
floor with its top at `1.5` and a platform with its bottom at `2.0` and its
top at `2.5`, over the cells `(-5, 3, 14)`. The `RayBox` ended at `1.9675`, the
body pushed at the side of the platform, slid along it, and fell off the
end of the floor.

### 11.2 The moves, as tested on the PC

Tested in a PoC on 2026-12-12 (`Level_1` and `Level_3`, with the
buttons given through `UseButtonSet`). Each move goes to the middle of
a cell, so the body keeps `0.5` from the edge of a cell. Before each
move, the body turns to the middle of its target cell, so a small
error does not add up.

| No. | Move | Buttons | What the PoC gave |
| --- | --- | --- | --- |
| 1 | Turn | `left` or `right`, with the body at rest | 90 degrees in about 0.75 seconds; ends 1 to 2 degrees off |
| 2 | Walk, run | `up`; `y` and `up` to run | Ends 0.02 to 0.06 from the middle of the target cell |
| 3 | Up 1 m onto a block | `y` and `up`, into the face of the block | Up in about 1 second, from the south and from the north |
| 4 | Down 1 m | `up`, over the edge | Down in about 0.8 seconds |
| 5 | Jump | `y` and `up`, then `b` for 0.35 seconds | By a run: 3.6 from rest, 4.5 after 0.7 of run (3 to 4 cells); by a walk: 1.6 (1 to 2 cells). The feet go 1.6 up by a run, 1.1 by a walk. A jump into the face of a block takes hold of its edge and goes up on it |

A jump for a given cell is not yet fixed: the length of a jump comes
from the run before it, so the run is to be chosen by the cells to go.

### 11.2.1 A step ends at its target (2026-12-13, `TASK-092`)

A step is **done** only when the body is at rest on the ground, at the
target of the step: within `ARRIVE_NEAR` (`0.6`) of the place to stand at,
across and ahead, and with its feet within `ARRIVE_UP` (`0.3`) of the
height to stand at. At rest anywhere else, the step has **failed**. A step
that goes on into the next one (a run that goes on) is not asked: it is
not at rest.

A failed step is told to the mind as before (a jump or a drop: `Fall`),
the note says `failed;`, and the guide plans again from the cell where the
body stands. The mind then makes the same step cost more
(`TASK-079`), so a way that does not work is not taken for ever.

| No. | The step | The body at rest | Result |
| --- | --- | --- | --- |
| 1 | Jump of 3 cells to `(0, 0, 3)` | on the ground at `z` `3.45` | done |
| 2 | The same jump | on the ground at `z` `1.9` (short by `1.6`) | failed |
| 3 | Drop to a floor `1.0` down | on the ground at `1.0` down | done |
| 4 | The same drop | on the ground at `0.5` down | failed |

Found on the PC on 2026-12-13, `Level_2`, the run with seed `809270483`:
the way to Home was a jump of 4 cells from `(-8, 2, 12)` to `(-4, 0, 12)`,
and the body, which jumped from rest, came down `2.4` m on, on the same
floor. The note said `done;`, the mind was told nothing, and the same plan
came again, 4 times in 18 seconds, to the end of the time.

### 11.2.2 A climb has no top height (2026-12-15, `TASK-103`)

The real body has no limit of height in a climb (row 8 of the table of 5.7: "There is no limit of height"). The cell map held a limit of `1.0` (`CLIMB_UP`) that the body does not have, so a wall of 2 m was no way and the search never took a climb on it. The master said that a wall over 1 m is climbed in the real game. The limit is taken away.

| No. | Point | The rule |
| --- | --- | --- |
| 1 | The wall | As in 11.2: one of the 4 straight ways (not a corner), and the next cell is solid in the cell of the start, `k` |
| 2 | The top | Going up from `k + 1` in the cell of the wall, the first cell that is not solid is the top cell, `kt`. The target is that cell. The place to stand at is `StandHeight` of it, and it must not be null. A wall that is solid up to the top of the map is no way |
| 3 | The touch | `RayReaches` is asked as in 11.2, for the first piece, the one at the feet. The cells over it need no ask, for the `RayBox` goes up with the body and keeps touch while the wall goes on |
| 4 | The room | The cells over the start cell, from `k + 1` up to `kt + 1`, are all not solid. For a rise of one cell this is `k + 1` and `k + 2`, as it was |
| 5 | The rise | The top of the target less the feet. No number is put on it |
| 6 | The cost | `1.6` while the rise is `1.0` or less, as it was, so no run that was measured changes. Over `1.0` it is `1.6 + (rise - 1.0) / 1.5`: each 1.0 m over the first is at the real speed of the climb, `1.5` m a second |
| 7 | The old limit | `CLIMB_UP` is taken out. The loop up the wall stops at the top cell or at the top of the map, so no new number is added |
| 8 | The pieces | `Crossing.CLIMB_MOST` and the rules of 5.7 are about pieces and are not changed here |
| 9 | Garbage | The loop is on the stack. No list, no string and no object |

**The cases,** with feet at `1.0` and the top of the wall over the start:

| No. | The wall | The rise | The climb | The cost |
| --- | --- | --- | --- | --- |
| 1 | 1 cell, top at `2.0` | `1.0` | yes | `1.6` |
| 2 | 2 cells, top at `3.0` | `2.0` | yes | `2.2667` (within `0.001`) |
| 3 | 3 cells, top at `4.0` | `3.0` | yes | `2.9333` (within `0.001`) |
| 4 | 2 cells, and the cell `k + 2` over the start is solid | | no (no room) | |
| 5 | 2 cells, on a corner way | | no | |
| 6 | solid up to the top of the map | | no | |
| 7 | the first piece has its bottom at or over `feet + RAY_HIGH - NEAR` | | no (as 11.2) | |
| 8 | the top cell has no place to stand at | | no | |

**The check on the PC.** A wall of two blocks, one on the other (2 m), is put by a PoC in a scene that is not saved. The real body climbs it with `y` and `up` held. The seconds from the first touch to the stand on the top are read, and then the same wall is given to the map, and the climb with the rise `2.0` is asked. If the seconds for each 1.0 m are not near `0.67`, the speed in row 6 is put right from the number that was read.

**Not checked:** a hole in a wall that is less than a cell high, for the map does not see it. Whether anything still reads the rules of the pieces (`Crossing.CLIMB_MOST`).

### 11.3 The way over the cells

The way from a cell to the cell of Home is the way of least cost over
the steps walk, climb, drop and jump, in 8 ways. The rules and their
numbers are in `TASK-057`: each number comes from the PoC (§11.2) or
from the trace of the master. On the three levels of `stemic`, the way
of `Level_3` goes as the master went: up onto the block, a jump on a
corner way to the high ground, then up by climbs and jumps to Home.

### 11.4 Walking the way

The walk part gives the buttons for one step at a time, as the PoC did
(`TASK-058`): turn to the middle of the next cell, then the move of
the step, then rest. After each step, the way is found again from the
cell the body is in, so a jump that goes too far, or a step that goes
wrong, does not end the run (`TASK-059`). When the body is in the goal cell, the last
walk goes to the place of `Home` itself, not to the middle of the
cell, because the crystal is only 0.5 m wide and may be on the line
between two cells.

### 11.5 The moves of the body, read from the code (2026-12-12)

The map and the walk part of §11.1 to §11.4 were made before the code of
the body was read. In the real `Level_2` the NPC did not move, and in
`Level_1` it went by a walk, cell by cell, as the master never does.
So the code was read (`germio`: `Human.cs`, `Human_Acceleration.cs`,
`Human_DoUpdate.cs`, `Human_Extensions.cs`; `stemic`:
`Human_Climbable.cs`), and the trace of the master was read by its
numbers. The NPC is made again on these.

| No. | Move | Buttons | What the code does |
| --- | --- | --- | --- |
| 1 | Turn | `left`, `right` | 120 degrees a second. It works in the air too |
| 2 | Walk | `up` | Only on the ground. A push ahead while the speed is under `1.5` |
| 3 | Run | `up` and `y` | On the ground and in the air. A push ahead while the speed is under `3.25`; one push adds about `1.8`, so the speed goes between `3.2` and `4.8` |
| 4 | Stop | `up` let go | On the ground, the speed is made `0` at once |
| 5 | Jump | `b` pressed | Only on the ground. Up at `6.0` with `y` held, or with no `up` and no `down`; at `4.8` with `up` and no `y` |
| 6 | Cut a jump | `b` let go in the air | `0.05` seconds after, the speed up is made `0`. So the hold of `b` sets the height and the length of a jump |
| 7 | Land | — | On the top of a block or on a ground, the speed is made `0` |
| 8 | Climb | `y` held, then `up` | Starts at the frame the `RayBox` goes into a ground or a block with `y` held; up at `1.5` a second while `up` is held; ends when the `RayBox` comes out. There is no limit of height |
| 9 | The odd way of a climb | — | A face the `RayBox` is in already does not start a climb. The body goes back first, then comes to the face again |
| 10 | Moved by the side of a block | `up` or `down`, at rest against a side | The body is moved up, down or to the side, by its height on the block (`GetReach`) |

**The play of the master, by the numbers of the trace.** In all three
levels the master never walks: it is always a run. All 10 jumps are
`b`, `y` and `up`. The hold of `b` goes from `0.13` to `0.50` seconds:
short to go down (`Level_2`), long to go up (`Level_3`). A jump goes
`3.3` to `5.4` across, `0.98` to `1.77` up, and takes `0.83` to `1.12`
seconds. In `Level_1` and `Level_2` the body takes hold of the edge of
the ground it comes to, and climbs.

**What was wrong before.** A number of a box may be off by about
`0.000002`, and the map had no room for it (`TASK-060`). The length of
a jump was a fixed number; it comes from the hold of `b` and the speed
of the run (`TASK-061`).

### 11.6 The NPC made again

**The body on the desk is taken out (2026-12-22).** It did not move as the
real body does, so it and the tests that stood on its moves are gone. How
the body moves is seen only on the PC, from the move log. The tests give a
guide its state from places that each test sets. No copy of the body or of the way Unity moves it
is to be made again.

The cells of 1 m stay (§11.1). The order of the work is `TASK-060` to
`TASK-066`: the map with room for small errors; the flight of a jump
from the hold of `b`; a body on the desk (now gone); the way and the walk part made again from
the real moves; the map made only from what the eye has seen; and the
buttons given to the body of the NPC only. Until `TASK-065` and
`TASK-066` are done, the NPC still reads the whole level and takes the
body of the player: these two are owed, and are not hidden. They are put in detail in §11.7.

### 11.7 The NPC that knows only what it has seen (2026-12-13)

**The rule.** The NPC acts only on what its own eye has seen. Every number
comes from the body (`Sight`, §3.7.3) or from the mind (`animo`); the
`Runtime` part holds no number of its own. This is the design of `TASK-065`,
`TASK-066` and `TASK-067`, cut into the tasks `TASK-068` to `TASK-076`.

**What is owed today.** The check of the whole game (2026-12-12) passed with a
map of the whole level, a Home that was found by name, and buttons given to
every body that can take them (§11.6). The three owed things are put right
here, in this order, and each is written in the list of tasks.

#### 11.7.1 The flow

| No. | Step | What it does | Where it lives |
| --- | --- | --- | --- |
| 1 | The eye | `Sight` (`reach`, `halfYaw`, `halfPitch`, `eyeHeight`, `eyes`) gives a wide check, then the wedge, then one line (§3.7) | `Runtime` reads it once (§3.7.6) |
| 2 | A found box | The box of each thing found is given to the map only for the part of it that was seen (11.7.2) | `Scripts/Core/SeenBox.cs` |
| 3 | The seen cells | A cell is seen when its middle is in the wedge and no seen solid box is in the way (11.7.3) | `Scripts/Core/SeenCells.cs` |
| 4 | The map | `CellMap` takes a box only when it is given, one at a time (11.7.4) | `Scripts/Core/CellMap.cs` |
| 5 | Home | Home is known only after it has been seen (11.7.5) | `Scripts/Core/CellGuide.cs` |
| 6 | The edge of the known | When Home is not seen, the way goes to the nearest cell that touches a cell not yet seen (11.7.5) | `Scripts/Core/Edge.cs` |
| 7 | Looking around | When nothing in view gives a way, the body turns to look, by the rules of 11.7.6 | `Scripts/Core/Look.cs` |
| 8 | The way and the walk | `CellWay`, `Walk` and `JumpFlight` stay as they are (§11.3, §11.4) | `Scripts/Core` |
| 9 | The buttons | The set of buttons goes to the `InputMapper` of the body that holds the part, and to no other (`TASK-066`) | `Runtime/CellWalkEdge.cs` |
| 10 | Start | At Home, and beaten: press Start (`StartPress.Due`, as in germio.json). At Title and Ending a part of the scene reads the same rule table (`TASK-076`) | `Scripts/Core/StartPress.cs` |

#### 11.7.2 A found box is cut to what was seen

`BroadPhaseEdge` gives the bounds of the whole collider. A floor is one big
box, so the whole floor would be known when a small part of it is seen. So a
box is given to the map only for the part of it that has been seen.

+ A box is seen where a cell that it touches, or that lies against one of its faces, is seen by 11.7.3. The cell above a floor that is seen shows the floor under it, though a line aimed at the middle of the floor cell itself would pass through the floor cells near the eye. The eye decides
  this from the real boxes of the scene: a wall that the map does not hold yet still hides what is
  behind it. This table is read in the eye only, and the guide never reads it.
+ The map is given each box cut, in across and ahead, to the least span (low and high across and ahead) that holds the seen cells of that
  box. The height is not cut. A box that no seen cell touches is not given.
+ A cut is given again only when its span has grown.
+ A box that is in reach, but behind the body, over the pitch, or hidden by another box, is not known.

The first step (2026-12-13) cut a box only to the square of side `2 * reach`
round the eye. On the PC this made all 22 boxes of Level_1 known at the first
look, so the check of seeing was not used. The rule above replaces it.

#### 11.7.3 The cells that are seen

A cell is seen when its middle is inside `reach`, `halfYaw` and `halfPitch`
from the eye, and when a straight line from the eye to its middle, stepped
cell by cell, does not go through a solid cell of a box already taken. A cell
that is seen and holds no box is known to be empty. When the eye looks down, it also sees the cone under it (11.7.11). This is how a hole in the ground is known:
the cells over it are seen, and no floor is in them. The cost of the stepping
is to be measured on the PC; a test of the core must keep to 0.1 second.

#### 11.7.4 The map that grows

+ `CellMap` has a second constructor that makes an empty map of a fixed block of cells (`arena`) round the start, and a method `Learn` that takes one box. `Learn` clears the tops kept for the cells that box covers, and for no other.
+ The three levels reach, from the start at (0, 0.05, 0): across -9.8 to 4.8, up -5.5 to 8.0, and ahead -1.2 to 32.5 (measured from `DeskLevels` on 2026-12-13). A test keeps every box of the three levels inside the block. The numbers of the block are set when the first test is written.
+ A map is made for each level, and thrown away when the level changes. When the body falls and the level goes back to its start (`sig_despawn`), the map stays, for it is the same level.
+ The map that grows can learn up to 4096 boxes (it was 512): a box is given again each time its seen span grows (11.7.2).
+ A tick that finds no new box makes nothing (zero garbage, `TASK-031`). A tick that finds a new box makes nothing either: the eye cuts the box into a float array that it keeps, and `Learn` copies it (11.7.10).

#### 11.7.5 Home, and the edge of the known

Home is not given to the guide at the start. It is known when a box with the
name `Home` has been seen (by the way of `Tag` and `INameSource`, §3.6). Until
then the way goes to the nearest cell that can be stood on and touches a cell
that is not yet seen (`Edge`). When Home is seen, the way goes to Home.
When Home is seen but no way to it is known yet (the cells between are not yet seen),
the way goes to the nearest edge in the same manner, and the plan is made again at each
step. The guide ends only when it has no way to Home and no edge to go to.
Three levels have Home 28.75 ahead of the start, so Home is not seen from the
start, and the NPC has to go and look.

#### 11.7.6 Looking around

The body turns on the spot only when it has a reason, and the reason is put in
the log. The rules:

| No. | Rule | What it says |
| --- | --- | --- |
| 1 | When | Only when no cell of the edge of the known is in view and Home is not in view. If one is in view the body walks to it; if Home is in view it goes to Home. |
| 2 | What is kept | The place where the body stands is cut in 8 directions of 45 degrees (as the moves are). Each is marked seen or not seen. |
| 3 | Where to turn | To the nearest direction that is not seen, by the shorter way round. |
| 4 | When to stop | When the wedge covers that direction, it is marked seen, and the body goes on to the next. At once, if a new edge or Home comes into view. |
| 5 | The limit | When all 8 are seen, the place is done. **The body never looks around again in that place.** |
| 6 | When nothing is found | The body goes to the next nearest edge of the known. |
| 7 | The reason | Every turn has a reason in the log (`no_edge_in_view`, for example). A turn with no reason fails a test. |
| 8 | In the log | The place, the reason and the angle turned, for each look. On the PC the total turned in one place must not be over 360 degrees, and no place is looked at twice. |

The guide uses these rules as follows (2026-12-13, on the word of the master, after Level_2 stopped on the PC):

+ When no way to Home is known, the guide goes to the nearest edge. If the nearest edge is under its feet, or there is no edge at all, it looks around at the cell where it stands, by rows 2 to 5 above.
+ It turns to the direction that `Look.Next` gives, holds the button for that side until the heading is within 4 degrees of the aim, and asks again. While it turns, it looks every 12 calls for an edge or a way, and stops the turn at once if one is found.
+ When the place is done and there is still no edge, the body waits if Home is not known (it does not end), and ends if Home is seen and no way to it is known.
+ A place that is done is never looked at again.

Not known yet: how fast the body turns (a number was measured earlier, to be
found in the code), and if the body has a head (`Sight` `eyes`) that can turn
without the body. If it has, a turn of the head comes first.

A look down at the feet comes before any turn of this section (11.7.11).

#### 11.7.7 The mind, and how it shows in the way

`IMind` is given two more doors: `float SenseOfDirection { get; }` (0 to 1) and
`float Need(string need)` (settled by the master on 2026-11-14, in
`docs/place_memory_design.md`). `Runtime` reads them once at the start, as it
reads `Sight`, and gives `Scripts/Core` plain numbers.

| No. | Value | Shows in | Form (the numbers are measured later) |
| --- | --- | --- | --- |
| 1 | `fear` (a Need of `animo`) | The range that is looked at | The range used is never more than `reach`. With no fear it is the whole `reach`. More fear gives less, and never nothing. And the body looks all round when it comes into a new place |
| 2 | The sense of direction | How many seen boxes stay in the map | At 1 all stay. Lower, the boxes of the least `Depth` are let go first, and a place may be looked at again |
| 3 | `Depth` | The order in which they are let go | As §3.2 of `place_memory_design.md` |

A body with no fear and a sense of direction of 1 must clear the three levels
as it does today. That is the test that comes first. That a nature shows is
shown by a number from the PC: a nature with more fear takes more steps or time
in the same level.

`animo` has `fear` as a Need. The sense of direction is in the design of
`animo` (schema 1.5) but was not found in its code on 2026-12-13, so it is the
first thing `animo` owes. Its scale for `fear` looks to be 0 to 100 in the
examples; `Runtime` changes it to 0 to 1 (not known yet).

#### 11.7.8 A view of what is not seen, for the one who looks

For debugging only. A part in `Runtime` (`UnseenTint`), in the editor and in a
development build only, gives a dark grey to everything that has not been seen,
and takes it off when it is seen. The rules:

+ The colour is put with `MaterialPropertyBlock`, on both `_Color` and `_BaseColor`, and never on a shared material, so no file changes.
+ All the colours are taken off when play stops, and when the part is taken away.
+ The part reads every thing drawn in the scene, but it only gives colour. Nothing it reads goes to the NPC (a test keeps it out of `Scripts/Core`).
+ A floor is one box, so it cannot show a part seen. A thin mark of 1 m is put on each seen cell of the floor.
+ What is seen is taken from the same set as the map, so the picture and the knowledge cannot differ.
+ The panels have two shades, the view now and the memory (11.7.15).

The picture is also the first proof that the NPC does not know the whole level:
`capture.game_view` can take it.

#### 11.7.9 What is still owed, and not hidden

+ The wish of the mind (to go home, to look, to rest) should come from `animo` through a deed (`Seek`, `Deed`). The NPC has one wish only, to reach Home, so there is no deed layer here. This is a debt.
+ The sense of direction is not yet in `animo` (11.7.7).
+ The way of looking when Home is not in view (11.7.5, 11.7.6) is a proposal of 2026-12-13 and is not found in the older design papers.
+ The height of the head, and whether the body has a head that turns, are not known. The body has the bone `Neck` and `Head`, and a head that turns apart from the body can be made by `stemic` (`sight_checklist.md` 4.4 and 4.8), but nothing has been run. The look down of 11.7.11 is a switch of the eye, so it does not wait for the bone.

#### 11.7.10 The way and the guide make no garbage

The bar of 3.7 holds for the guide too: a call of `Next` makes no garbage once the same call has been made before. The master set this on 2026-12-13, after a count of the bytes found that one call of `CellWay.Find` made about 138 KB.

+ `CellSearch` is made once for a map. It holds, for each cell of the block of the search, the cost, the cell before and the step before, and a heap of the cells to look at. A search that is larger than any before makes the heap larger, once.
+ `CellSearch.Find` puts the way in a list that the caller gives. `CellSearch.Nearest` asks an `ICellGoal`, not a function made on each call.
+ `CellWay.Find` and `CellWay.Nearest` stay, for the older tests. They make garbage, and they give the same answer as `CellSearch`.
+ The cells that are done, looked round or blocked are kept in flat arrays of the same block, not in a `HashSet`.
+ The note of a step is built in a `StringBuilder` that is kept. `Note` makes the string when it is read; `NoteLength` tells if there is one.
+ Not counted: the first call of a method (the runtime makes it ready) and a search larger than any before (the heap grows once).
+ A start outside the block of the search makes no garbage either: `CellSearch` looks at the steps from that start itself, and gives the same answer as `CellWay`.
+ `CellWalkEdge` writes its lines with `Debug.Log` only in the editor or in a development build, because a string cannot be given to `Debug.Log` with no garbage. A player of the game makes none.
+ `UnseenTint` keeps its two lists and clears them each time it builds the marks.
+ A count of the bytes of `Next`, over a run, is a test (`ZeroGarbageGuideTests`).

#### 11.7.11 The eye looks down at the feet (2026-12-13, `TASK-093`)

**What was found.** On the PC, three runs of Level_2 (seeds 12, 28 and 29) ended with no way. The body jumped, `Jump 4 from (-1,-2,18) to (-1,-5,22)`, and landed on a thin floor at height -3.5 (the box `{-0.75, -4, 21.25, 2.5, 0.5, 2.5}`) that it had not seen. The note `failed;` was right (11.2.1). Then the guide could not find its own cell (`CellGuide.find` was false), so it made no way, and the yellow panel of the way was not drawn. The same hole shows at the start of play: the cells round the body are not seen.

**The cause.** The eye looks level. The wedge of 11.7.3 is `halfPitch` up and down from the level line, and the eye is high above the feet, so the cells near the feet are never in it. A floor that the body lands on is never seen, however long it looks round by turning (11.7.6). A person who lands, or who starts, looks down at the feet. This body must do the same, with its own eye, and the guide must not be given what the eye did not see.

**The rule.** The eye has one switch more: `look_down`, off at first. When it is on, the eye sees the cone under it, as well as the wedge.

+ The cone holds each cell whose middle is within `reach` and is lower than the eye by an angle more down than `halfPitch`, over any yaw. It is the part that the level wedge can never see: it reaches out about as far as the eye is high.
+ A cell of the cone is seen when the line from the eye to its middle goes through no solid cell (11.7.3). Nothing else changes: with the switch off, the eye is as it was.
+ The cells at the feet are the 9 cells in the layer under the feet: the cell under the body and the 8 cells round it. The layer is the cell below the cell that the body stands in (`CellGuide.find`, `FEET` and `FEET_ROOM`).
+ When the body is on the ground (`grounded`, 11.4) and one of the 9 cells is not seen, the body looks down: the switch is on for one look of the eye, and then off. All the 9 cells are then in the cone, so they are seen.
+ The look down is made once for each cell that the body stands in. If a cell at the feet is still not seen after it (a solid cell is in the way of the line), the body does not look down again in that cell, and the guide goes on by 11.7.5 and 11.7.6.
+ A look down comes before the guide plans, in the same call of the part, so the guide gives no button while it lasts. It lasts one look.
+ A change of the switch marks the cells again, as a turn of the heading does (`CellEye.Look`).
+ The look down has a reason in the log: `feet_not_seen`, with the place. The part writes it, in the editor and in a development build only.
+ `SeenCells.Contains`, `Sees` and `Mark` take the switch, and a call that does not give it means off, so every test of today holds.
+ How long the look takes, and the turn of the neck bone for it, are not set here (11.7.9). The look is at once until `stemic` turns the head, and the time is then set on the PC.
+ `UnseenTint` takes its marks from the same set (11.7.8), so the cells at the feet show as seen when the eye has seen them.
+ A call of the check and of `Look` makes no garbage (11.7.10).

**The table of cases.**

| No. | Body | The 9 cells at the feet | What happens |
| --- | --- | --- | --- |
| 1 | at the start, on the ground | one is not seen | look down (`feet_not_seen`), then off |
| 2 | landed, on the ground | one is not seen | look down (`feet_not_seen`), then off |
| 3 | on the ground | all seen | no look down |
| 4 | in the air | any | no look down |
| 5 | on the ground, a look down was made in this cell | one is still not seen | no second look down in this cell; the guide goes on as before |
| 6 | on the ground, in another cell | one is not seen | look down, once for that cell |

**What this does not do.**

+ It does not make the reach of the jump right. The plan of `Jump 4 from (-1,-2,18) to (-1,-5,22)` took the landing for a lower floor, and the walk does not reach it (11.2, the end). Only the landing is now seen. The run-up and the reach of a jump are the next task.
+ It does not make a floor known that the eye has not seen. No box comes in by touch.

**The check on the PC.** On Level_2, the seeds 12, 28 and 29: after the `failed;` of the landing, the log has `feet_not_seen`, then a new way (a `way` line), and the body goes on. At the start of each level the log has one `feet_not_seen`, and the cells round the body show as seen in `capture.game_view`. Level_1 and Level_3 keep their results. The test of the core uses the seeds 0 to 40 on the three levels (before this task, 38 of 41 reached Home on Level_2).

#### 11.7.12 The guide says why it ends (2026-12-13, `TASK-095`)

**What was found.** On the PC, a run of Level_2 (seed 638963167) ended with `no way from (0,-2,14)`. The body had seen Home, and it had turned twice. A run of the same seed, doors and sight on the desk did not end, so the cause of that end is not known. The master asked for the cause to be put right, and not only its sign (2026-12-13). The note of the end says only where the body stood, and that is not enough to find the cause.

**The rule.** When the guide ends, the note goes on after `no way from (i,k,j)` with the counts of its map, in this form:

`no way from (i,k,j) known K edges E done D blocked B home (i,j)`

| No. | Word | What it counts |
| --- | --- | --- |
| 1 | `known` | The cells in the block of the map that are seen |
| 2 | `edges` | The cells in the block that can be stood on, are seen, and have a cell next to them, at their level, that is not seen. The cells that are done or blocked are counted too |
| 3 | `done` | The places that are marked done |
| 4 | `blocked` | The columns that are marked blocked |
| 5 | `home` | The cell of Home, across and ahead |

How to read it: `edges` 0 says there was nothing to go to. `edges` more than 0 with `done` and `blocked` as many says that each edge was tried. A small `known` says that the map was small, as after a jump.

+ The counts are made once, at the end, and not at each call. The note stays one line, and the text before `known` does not change.
+ No string is made and no garbage is made (11.7.10).
+ It changes no move and no end. Whether the guide should end at all when Home is seen (the four rules of the master, 2026-12-13) is not decided here; it is decided after the counts are read on the PC.

**The check on the PC.** A run that ends gives one line with the counts. The log of a run that does not end is the same as before.

#### 11.7.13 An edge in a cell not yet stood in is gone to first (2026-12-13, `TASK-096`)

**What was found.** After `TASK-095`, three runs of Level_2 on the PC turned 11, 3 and 7 times. The first run turned four times at the start, 465 degrees in one place, and the way came only after the turns. The cause is in the code. A cell that the body stands in is an edge when a cell next to it is not seen, and the eye does not see behind the body. The cost of that cell is 0, so it is the nearest edge, and the body turns on the spot before it goes to any other edge, even when a way to one is clear. The master said that this is a fault (2026-12-13): a body that has a way before it goes on.

**The rule.**

| No. | Rule | What it says |
| --- | --- | --- |
| 1 | Stood in | A cell is marked `stood` when the body is found in it. The mark stays for the run |
| 2 | First | The edge that is gone to is taken, by the way of Edge of the run, from the edges in cells that are not `stood`. The cell under the feet is `stood`, so it is not one of them |
| 3 | Last | When no edge is left in a cell that is not `stood`, the edges in cells that are `stood` are taken, as before. The cell under the feet may be the nearest, and then the body looks round (11.7.6) |
| 4 | In a turn | While the body turns, an edge in a cell that is not `stood`, or a way to Home, ends the turn at once |
| 5 | Done and blocked | They stay as in 11.7.5 |

The rule is for the choice of the edge. It does not change when the guide ends (11.7.6) and it does not change the ways of Goal and of Look. The way of Look-3 (to look round in a new place before it goes to an edge) is the opposite of this rule; the master said on 2026-12-13 that it goes, and it is changed in 11.7.14.

**The line of a turn.** The note of a turn is now:

`turn A reason unseen U D edges E fresh F`

| No. | Word | What it says |
| --- | --- | --- |
| 1 | `A` | The angle of the turn, in degrees |
| 2 | `reason` | `no_edge_in_view`: no edge at all. `own_edge`: the nearest edge is under the feet and there is no edge in a cell that is not `stood`. `look_first` is not given any more (11.7.14) |
| 3 | `U` and `D` | `U` is how many of the 8 cells round the body, at its level, are not seen. `D` is 8 digits, one for each of those cells, in the order of (across, ahead): (-1,-1), (-1,0), (-1,1), (0,-1), (0,1), (1,-1), (1,0), (1,1). 1 is not seen |
| 4 | `E` | The edges that are not done and not blocked, in a cell other than the one of the body, in 12 cells across and ahead and 3 up and down of the body |
| 5 | `F` | Of those, the ones in cells that are not `stood` |

+ A turn with `own_edge` and `F` more than 0 is a fault: the test of the guide holds that it does not happen.
+ The edges are counted only when a turn is begun, in a block of about 4 000 cells. No string is made and no garbage is made (11.7.10).

**The check on the PC.** Level_2, three runs: the turns are not as many as 11, 3 and 7, and none is at the start; each run reaches Home. The seeds 0 to 40 on the three levels on the desk (123 runs) reach Home in a number of runs that is not smaller than before (116).

#### 11.7.14 The way of Look-3 does not look first (2026-12-13, `TASK-097`)

The way of Look-3 made the body turn in each new place, also with an edge in view. The turns had no aim: the body turned, went on, turned and came back. The master said that a body with a clear way goes on. Every way of Look now turns only when it has a reason.

| No. | Point | The rule |
| --- | --- | --- |
| 1 | When | A turn is begun only when no edge in a cell that is not `stood` and no way to Home is known (11.7.6, 11.7.13 row 3). This holds for all four ways of Look |
| 2 | Look-3 | The first turn in a place is to the direction that is not seen and is nearest to the back of the body (the heading plus 180 degrees). The turns after it are as in the other ways, to the direction nearest to the heading |
| 3 | Look-1, Look-2, Look-4 | They stay as they were |
| 4 | The reason | The note of a turn does not give `look_first` any more. The reasons are `own_edge` and `no_edge_in_view` (11.7.13) |
| 5 | The number of ways | It stays 4. No number is moved, so the notes of the old runs keep their sense |
| 6 | Garbage | None. The first turn adds no string and no list |

**The check on the desk.** The seeds 0 to 40 on the three levels (123 runs, `StubMind`): Home is reached in a number of runs that is not smaller than 116, and the turns of the 123 runs are not as many as 2 227 (the number with the way of Look-3 as it was).

**The check on the PC.** Level_2, three runs: no line of the log has `look_first`, and in each run that has the way of Look-3 the turns are not more than in the other runs by more than 2.

**What was found (2026-12-13).**

| No. | Check | Result |
| --- | --- | --- |
| 1 | The desk, 123 runs | Before: Home in 116 runs, 2 227 turns, all of them in the 45 runs of the way of Look-3. After: Home in 119 runs, no turn |
| 2 | The PC, Level_2, three runs (commit `e699f26`) | Home in 25, 22 and 35 seconds. No turn, no `look_first`. The habits were 0 2 2, 0 1 3 and 2 3 0 |
| 3 | The steps that failed | 2, 3 and 6 in the three runs. They are jumps (the run-up and the reach, not in this task) |

The real values of the levels, read from the editor on the same day, are in `docs/level_values_2026-12-13.md`.

#### 11.7.15 The panels show the view now and the memory (2026-12-15, `TASK-101`)

The panels of 11.7.8 were of one colour: a cell that was seen once kept its panel for good, so the panels did not tell what the body sees now. The master asked for three things: a panel only in the view, a panel that goes at once when the cell is out of view, and the view as the picture of the panels. The answer is one colour with two shades.

| No. | Point | The rule |
| --- | --- | --- |
| 1 | The two sets | Seen (11.7.3) is the memory and is never cleared. In view is a second set in the same map, made again every 6 frames. A cell is in view when it is seen and the eye sees it now (`SeenCells.Sees`, with the heading of now and the look down of now, 11.7.11) |
| 2 | The order | In view is always a part of seen. A cell that the eye sees now but that is not marked seen yet has no panel, so the picture never shows more than the NPC knows |
| 3 | The colour | One yellow, `(1, 0.9, 0.2)`. A cell in view has the fourth number 0.5, as in 11.7.8. A cell that is seen but not in view has 0.18. A cell that is not seen has no panel |
| 4 | The new making | Every 6 frames the set is made again, and the two sets of marks are built again, from the one pass over the seen cells. So a panel gives way at once when its cell goes out of view, and the pale panel is there already |
| 5 | The place | In `Runtime` only, for the editor and a development build, as 11.7.8. `CellEye.View` makes the set, `CellWalkEdge.RefreshView` gives it the eye of now, and the debug part calls it. The NPC never calls it, and the guide never reads the set. A test keeps the debug part out of `Scripts/Core` as before |
| 6 | The memory of the NPC | It does not change. The guide, the search and the rule of seen are as they were |
| 7 | Garbage | The set is a fixed array, cleared with `Array.Clear`. The making again makes no string, no list and no object |
| 8 | The grey | The dark grey on what is not seen stays as it was, taken from the seen set |

**The check on the PC.** Level_2, one run, with `capture.game_view` at about 2 and 8 seconds: the bright panels lie in the cone of the eye, the pale panels lie on the cells that were left, and no panel is bright behind the body. The frame time with the debug part on is not more than twice the frame time with it off.

#### 11.7.16 The end of a run is told by the game (2026-12-15, `TASK-102`)

A check of a level waited for a fixed time, and the master said that this waiting is a waste: the run must tell its end at once, as a clear or as a fall. A PoC on the PC (2026-12-15) gave the facts: `job.wait` of the editor tools can read a static member of the game, and it gives the answer in about 1.5 seconds when the condition is met (2 frames seen). When the condition is not met, it waits about 58 seconds whatever `timeout` says (`TASK-065`). So the game must always end with a mark, and the check waits for that mark only.

| No. | Point | The rule |
| --- | --- | --- |
| 1 | The three ends | `clear`: the flag `flags.player_at_home` of the game (`GameSystem.Home`) is true. It is set before time stops, so it is read in place of `CellGuide.ReachedHome` (the `TASK-066` fix). `fell`: the first `Despawn.Despawned` after the run began. A fall sends the level back to its start (11.7), but a check ends at the first fall, and the number of falls is kept. `over`: the seconds of the run reach the limit of the part |
| 2 | The order | If the home flag is true, the end is `clear`, even when a fall came in the same frame. Else if a fall came, it is `fell`. Else if the seconds are equal to or more than the limit, it is `over`. Else the run goes on |
| 3 | The judge | A pure function in `Core`: `RunJudge.Decide(bool homeReached, int fallCount, float seconds, float limit)` gives `RunEnd`: `Running` 0, `Clear` 1, `Fell` 2, `Over` 3. A limit of 0 or less means that there is no limit, and `Over` never comes. Seconds below 0 give `Running`. It makes no string, no list and no object. The test is `Tests~/CoreTests/RunJudgeTests.cs` and it takes less than 100 ms |
| 4 | The seconds | The part counts `Time.unscaledTime` from its start. The game stops time at the clear (`timeScale` 0), so the clock of the game cannot be used |
| 5 | The mark | A static class `RunMark` in `Runtime`: `Ended` (bool), `End` (int, the value of `RunEnd`), `Seconds` (float), `Falls` (int), `Limit` (float). The part sets them once, at the end of the run, and sets `Ended` last. At the start of a play it sets all of them back (the editor may keep the old values between plays) |
| 6 | The log line | One line at the end, made once and only in the editor and in a development build. An example: `[Modio Run] result clear seconds 12.5 falls 0`. The word after `result` is `clear`, `fell` or `over`. The per frame path makes no garbage |
| 7 | The part | `RunResult`, a `MonoBehaviour` in `Runtime`, for the editor and a development build, as 11.7.8. It is made by code at the start of a play (`RuntimeInitializeOnLoadMethod`, after the scene is loaded) with `HideAndDontSave`, so no scene is changed. The PoC showed that a part added to a scene in the editor did not run in the play. It reads `GameSystem.Home`, listens to `Despawn.Despawned`, and calls `RunJudge.Decide` in `Update` |
| 8 | The limit | The field `Limit` of the part, in seconds of the clock that time scale does not touch (`Time.unscaledTime`). Its value is 50. The runs on the PC on 2026-12-15 (the editor in the back, about 9.5 frames in a second) ended in 18.8, 34.3 and 35.1 seconds for a clear, and in 22.3 and 25.6 seconds for a fall; the Level_2 clears took 23 to 34 seconds. The slowest clear is 35.1, and 50 is a margin of 40 percent. A run that is stuck (the guide stops and does not reach Home) ends as `over` at 50 seconds |
| 9 | The NPC | It never reads the mark. The guide, the search and the rule of seen are as they were |
| 10 | The wait | The check asks the editor tools to wait until `RunMark.Ended` equals `true`. `timeout` is not trusted. The limit of the part makes `Ended` true at the latest, so the wait never reaches the 58 seconds |

**The check on the PC.** Level_2, 3 runs. Each run gives one `[Modio Run]` line. `Ended` becomes true within the limit. `End` is the same as what is on the screen. The time of a run is the time to the end, not a fixed time.

**Not made in this task:** the ask of the editor that builds, runs and reads the end (`opinio` 17.25), and any change of `germio`, since the events are there already.

#### 11.7.17 The panels on the side of a wall that is climbed (2026-12-15, `TASK-104`)

The master asked for a panel on the side face of a block that can be climbed, as there is on the floor. Now the panels (11.7.15) are on the tops only, so a wall that is a way shows nothing.

| No. | Point | The rule |
| --- | --- | --- |
| 1 | The face | The side of a wall that gives a climb by 11.2.2, from a start cell that has a place to stand at. One panel for each cell of the wall, from `k` up to `kt - 1`, on the face that looks at the start cell. The panel stands on the real face of the box that makes the cell solid (row 9), not on the edge of the cell |
| 2 | The same height as the climb | There is no top height (11.2.2), so a wall of 2 m or 3 m has 2 or 3 panels, one over the other |
| 3 | Seen and in view | As 11.7.15: a panel for a wall cell only when that cell is seen. It is bright when the cell is in view now, and pale when it is only seen. A cell that is not seen has no panel, so the picture never shows more than the NPC knows |
| 4 | The colour | The same yellow, with the fourth number `0.5` and `0.18`. The panel stands off the real face, toward the start cell, by the lift of the floor panels, so the two do not fight |
| 5 | The one pass | Made in the same pass as the floor panels in `buildMarks`, into the same two sets of marks. The cap of the marks counts both |
| 6 | Where it is not | Not on a corner way, and not where 11.2.2 gives no climb |
| 7 | The memory of the NPC | It does not change, as in 11.7.15. The panel is in `Runtime` only |
| 8 | Garbage | The same fixed lists. No new object each time |
| 9 | The real face (2026-12-15) | The boxes of a level are at steps of `0.25` and `0.5`, so the edge of a cell is often `0.25` or `0.5` away from the side of a box (a block of 1 m with its middle at `x = -1.0` has its sides at `-1.5` and `-0.5`, and it makes the two cells `-2` and `-1` solid, whose edges are at `-2` and `0`). A panel on the edge of a cell then floats in the air. So the panel is put on the box: the box that makes the wall cell solid (11.2, the same test as `Solid`: it covers the cell by `0.5` up and the middle of the cell is in its sides, with `0.1` to spare). The plane is the side of that box that looks at the start cell (when there are two boxes, the one that is nearest to the start cell). Up, the panel goes from the larger of the bottom of the box and `k` to the smaller of the top of the box and `k + 1`, each end drawn in by `0.05`. Along the face, it is the middle of the cell with `0.3` each way, cut to the sides of the box |

**The check on the PC.** First, a list of `IsSeen` and `StandHeight` for the tops that are climbed in `Level_2`, because the gap of 11.7.3 (a cell whose middle is hidden and whose edge is seen counts as not seen) can be why some tops have no panel, and the side panels use the same mark. Then the panels are looked at with `capture.game_view`, on a wall of 1 m and on a wall of 2 m from 11.2.2.

**Not checked:** whether a cell that is solid gets the seen mark from its face. This is read in the list above before any code. The first panels (6c5a20d) were put on the edge of the cells, and on the PC (2026-12-15) they stood off the blocks, in the air; row 9 puts it right.

## 12. The measuring instrument of the world (2026-12-15)

**The cells that this chapter measures ended on 2026-12-22 (`TASK-114`). The instrument (12.1 to 12.4) stays, and is the judge of 13.10.**

The panels and the walk of the NPC are made of cells of 1 m that stand
on the world in fixed lines. The boxes of a level do not stand on those
lines. A block of 1 m with its middle at `x = -1.0` has its sides at
`-1.5` and `-0.5`, and the panel of a cell is a square of `0.9` round
the middle of the cell. So a panel hangs over the top of a block, or
covers a part of its face only. The master's word (2026-12-15): the
walk of the NPC is out of line for the same reason, and the cells must
be made from the objects. The cell stays `1 m` at the base. It is split
into `0.5 m` and `0.25 m` where a face of a box crosses it (chapter 13,
to be written after this chapter).

Before any change of the cells, the present state is measured with
numbers, so that the change can be held against them. The rule: nothing
is called fixed or right without the numbers of this instrument.

### 12.1 The three readings

| No. | Reading | Where it is made | Note |
| --- | --- | --- | --- |
| 1 | The steps of the boxes: how far each face of each box is from a multiple of `1`, `0.5`, `0.25` | `Scripts/Core/BoxSteps.cs`; read in the scene by `Runtime/PanelAudit.cs` | 12.2 |
| 2 | The cover of the panels: how much of a face a panel covers, and how much of a panel hangs over | `Scripts/Core/PanelCover.cs`; read in the scene by `Runtime/PanelAudit.cs` | 12.3 and 12.4 |
| 3 | The base of the cell version: clears, seconds and different routes in `Level_1`, `Level_2`, `Level_3` | A script on the log of a run (not part of the product) | 12.5 |

The two pure parts (`BoxSteps`, `PanelCover`) make no garbage and are
tested on the desk. `PanelAudit` is not built on the desk; it is read
on the PC.

### 12.2 The steps of the boxes

+ A box is a row of 6 numbers, as in `CellMap`: the middle across, the
  bottom, the middle ahead, then the size across, up, ahead. It has 6
  faces: low and high across `x = middle ∓ size / 2`, low and high up
  `y = bottom` and `bottom + size`, low and high ahead (as across).
+ `Gap(value, step)` is the distance from `value` to the nearest
  multiple of `step`. It is `0` on a multiple and `step / 2` at most.
+ A face is on a step when its gap to that step is the allowed gap or
  less. The allowed gap is `0.05` (the gap that the panels can take; it
  is given as a number, so a test can use another).
+ The class of a face is the biggest step it is on: `ON_ONE` (a multiple
  of `1`), else `ON_HALF` (of `0.5`), else `ON_QUARTER` (of `0.25`),
  else `OFF`. The numbers are `OFF` `0`, `ON_ONE` `1`, `ON_HALF` `2`,
  `ON_QUARTER` `3`.
+ `Count(boxes, allowed, counts, biggest)` counts the faces of all boxes by
  class into `counts` (4 places, set to `0` first) and gives in `biggest`
  the biggest gap to a multiple of `0.25` of any face. Nothing is made
  new in the call.
+ What it tells: the faces `OFF` are the faces that a split to `0.25 m`
  cannot meet (they are held by the allowed gap of the split, chapter
  13). The faces `ON_HALF` and `ON_QUARTER` are where a cell must be
  split.

### 12.3 The cover of a panel

+ A panel is a flat shape with 4 straight sides, and so is a face. The
  sides go along the world directions, and the two are in the same
  plane. Each is two ranges: `panel_low_first`, `panel_high_first` and
  `panel_low_second`, `panel_high_second` for the panel,
  `face_low_first`, `face_high_first` and `face_low_second`,
  `face_high_second` for the face (the first range of each is in the
  same direction).
+ `Area(low_first, high_first, low_second, high_second)` is
  `(high_first - low_first) * (high_second - low_second)`, or `0` when a
  range is empty (`high` is not over `low`).
+ `Common(...)` is the area of the part that the panel and the face have
  in common. It is `0` when they are apart or only touch.
+ `Out(...)` is the longest that the panel goes out over the face on one
  side: the biggest of `face_low_first - panel_low_first`,
  `panel_high_first - face_high_first`,
  `face_low_second - panel_low_second`,
  `panel_high_second - face_high_second` and `0`.
+ From these: the part of a panel that hangs over is
  `1 - Common / Area(panel)`; the part of a face that is covered is the
  sum of the `Common` of the panels on it, over `Area(face)`, and not
  over `1` (the panels of one plane do not lie on each other, except the
  two panels of a wall from two start cells, which are cut at `1`).
+ Nothing is made new in a call.

### 12.4 The reading in the scene (`Runtime/PanelAudit.cs`)

+ It is put on the Human with the others (like `UnseenTint`). It reads
  the boxes as `CellWalkEdge` does (every `Collider` that is not a
  trigger and whose name starts with `Ground` or `Block`), and every
  `6` seconds (a constant) it puts the lines below, that start with
  `[Audit]`, in the log.
+ The boxes, once: `[Audit] boxes n on_one a on_half b on_quarter c off d biggest w`
  and a line for each `OFF` face: `[Audit] off box n face f value v gap g`.
+ The panels: it reads the `Mesh` of each of the objects `UnseenTintMarks` and
  `UnseenTintView`. Each 4 points of a `Mesh` (in the order made) are one
  panel. A
  panel is a floor panel when its 4 heights are the same (within
  `0.001`), else a side panel.
+ A floor panel belongs to the top face of the box whose top is the
  nearest under it (within `0.1`) with the most `Common`; a side panel
  belongs to the side face of a box whose plane is the nearest (within
  `0.1`) with the most `Common`. A panel that belongs to no box is
  counted as `none`.
+ The lines of a reading:
  `[Audit] floor panels n over_mean m over_biggest w out_biggest o none z`,
  `[Audit] side panels n over_mean m over_biggest w out_biggest o none z`,
  `[Audit] tops n covered_mean m covered_least l empty e` and
  `[Audit] sides n covered_mean m covered_least l empty e` (here `n` is
  the number of faces that have a panel, and the mean and the least are
  of those only; `e` is the number of faces that have none, which is not
  a fault, as a face that the NPC has not seen has no panel).
+ The frames: `[Audit] frame mean m biggest w` (the mean and the longest
  `Time.unscaledDeltaTime` since the last reading, in seconds). This is
  the base of the time of the walk for the change of the cells (the
  size of the search).
+ A call that is not for the master's eye is silent: the lines are made
  only when `PanelAudit` is on the Human.

### 12.5 The base of the cell version

+ In each of `Level_1`, `Level_2`, `Level_3`: runs by the way of
  `docs/how_to_work_with_unity_editor.md` (at most `3` runs in one ask,
  as the runs are not steady in many; as many asks as needed). A run
  ends by the line `[Modio Run] result <clear|fell|over> seconds <s> falls <n>`.
+ The route of a run is the list of its `Jump` and `Climb` steps, read
  from the lines `[Modio Cells] ... Jump|Climb ... from (i,k,j) to (i,k,j)`.
  Two runs are of one route when the two lists are the same.
+ The numbers for each level: the runs, the clears, the mean seconds of
  the clears, the different routes. They are kept in
  `docs/base_cell_version_2026-12-15.md` with the date and the commit
  of the code that gave them.

### 12.6 Not measured

+ A box that is turned, a slope, or a collider that is not a box: the
  reading in the scene takes `Collider.bounds` (a box that is not turned). Such a thing is out
  of the scope of chapter 13 and is noted there.
+ The time of the search for one way (only the frames are read).

## 13. The world of objects (2026-12-15)

**Confirmed by the master on 2026-12-16: the decisions D1 to D9 (13.9) and the
aims of 13.10, all as proposed except D3 (13.2).**

The master's word of 2026-12-15: make the cells from the objects (the
prefabs), not from lines drawn in the air. The NPC moved a little off
because the cells did not keep to the boxes. The measure of chapter 12
gave the proof (the code of `4081ee1`, one run in each of the 3 levels):

+ About two in three of the faces of the boxes are not on a multiple of
  1 m: 48 of 132, 47 of 132 and 45 of 132 are on 1 m, the rest on `0.5`
  or `0.25` (12.2). No face is off the steps of `0.25`.
+ The panels on the floor are over the real top by `0.11` to `0.12` in
  the mean, and by `0.61` to `0.75` at the most; they go out past the
  top of a box by `0.45` at the most (12.3).
+ The tops that the NPC has seen are covered by a panel `0.55` to `0.71`
  in the mean, and some of them not at all (12.3).

The base cell stays 1 m. A cell that a face of a box goes through is
cut in 8 cells of 0.5 m, and again in 8 cells of 0.25 m. Where no face
goes through a cell, it stays one cell of 1 m, as it is now.

### 13.1 The cell tree

+ A **root** is a cell of 1 m as in 11.1: `(i, k, j)`, the cube from
  `(i, k, j)` to `(i + 1, k + 1, j + 1)`.
+ A **leaf** is a root, or a cell that a cut of a root made. A leaf has a
  size of 1, `0.5` or `0.25` m, and a low corner `(x, y, z)` in m.
+ A box **cuts** a leaf when the box is in the leaf in all three ways (it
  has some of its body inside the leaf, by more than `SNAP` in each) and a
  face of the box is inside the leaf, by more than `SNAP` from each of
  its sides. A face that is within `SNAP` of the side of a leaf is taken
  to be on that side, and cuts nothing. `SNAP` is `0.05`, the gap that
  12.2 allows.
+ A cut leaf has 8 children of half its size. The child number is
  `dx + 2 * dy + 4 * dz`, where each of `dx`, `dy`, `dz` is `1` for the
  high half in that way and `0` for the low half.
+ A leaf of `0.25` is not cut again. A face that is off every step of
  `0.25` by more than `SNAP` is taken to the nearest step for the walk
  and noted once in the log (`[Modio Cells] face off the steps`). The
  three levels have none. The panels (13.5) are drawn on the real faces.
+ The cuts are not the same for two levels, and not the same after a new
  box is new to the map (13.5). The tree is a thing of the map, not a number in a file.

### 13.2 The leaves that are solid, and the floor

+ A leaf is **solid** when its middle is in a box (from the low side of
  the box, not to its high side). After the cuts, a box covers a leaf
  wholly or not at all (apart from `SNAP`), so the rule of 11.1 that asked
  for `0.5` of the height (`COVER`) is not needed.
+ A leaf is a **floor** when it is not solid, the box under it has its top
  at the bottom of the leaf (within `SNAP`), the leaf is wholly on the
  top of boxes, the middle of the leaf is `INSET` (`0.25`) or more in from
  the edge of the top of the box under it (13.2), and the body at the place to stand at, with its feet at
  the bottom of the leaf, meets no box (11.1.1).
+ The place to stand at is the middle of the leaf across and ahead, and
  the bottom of the leaf up. The rule that the place is `INSET` (`0.25`)
  in from the edge of the box under it stays (the master's word of
  2026-12-16: always `0.25` or more in from the edge). So a leaf of
  `0.25` at the edge of a top is no floor, and a top that is less than
  `0.5` across has no floor. `REACH` goes, as the place is the middle of
  the leaf. The exact rule where two boxes with one top meet is in the
  next point.
+ **The edge is the edge of the top as a whole (2026-12-16, TASK-107).**
  The old `StandPlace` moved the place a little off the middle of the
  cell, so the body stood well in from the edge of one box; a floor made
  of two boxes with one top (the two platforms of Level_3, with top `2.5`
  and the join at `-0.25` across) was a floor over the join. The place now
  does not move, so the boxes that are next to each other and have the
  same top height (within `SNAP`) are taken as one top, and the join is no
  edge. A leaf is a floor when the area around its middle is wholly on
  tops at the bottom of the leaf. The area goes from the middle by the half
  size of the leaf each way, or by `INSET` when that is more. It is asked with the
  cells of `0.25` in the world that the area touches by more than `SNAP`:
  the middle of each of them must be on the top of a box. The boxes are on
  steps of `0.25` (13.1), so a cell of `0.25` is wholly on a top, or not
  at all. For one box this is the same as: the middle of the leaf is
  `INSET` or more in from each edge of the top, and the leaf is wholly on it.
  The feet are at the bottom of the leaf, and the top may be over it by up
  to `SNAP`, so a box with its top within `SNAP` of the feet is the floor
  and is not met by the body (the rule of 11.1.1 asks the top over the
  feet by `SNAP`, in the place of `NEAR`).
+ The rules of 11.1.1 (`Meets`, `Fits`, `BODY_HIGH`, `BODY_WIDE`) and of
  11.1.2 (the `RayBox`) are kept as they are: they ask the real boxes,
  not the cells.

### 13.3 The leaves that are joined, and the ways

+ Two floor leaves are **joined** when a side of one and a side of the
  other are on one plane and have a part in common that is more than
  nothing. A leaf of 1 m may be joined to as many as 4 leaves of `0.5`
  or 16 leaves of `0.25` on one side.
+ The joins of a side are found from the leaf alone (TASK-108, `Joins`).
  The side is read at the pitch of `0.25`; at each place of the pitch, a
  point `0.125` out of the side is asked of the tree, at three heights over
  the feet of the leaf (`-0.125`, `+0.125`, `+0.375`). The leaf found is
  joined when it is a floor leaf and its feet are not more than `RUN_STEP`
  (`0.3`) off the feet of the leaf. A leaf that is found at more than one
  place is given once. A leaf that is not a floor leaf has no joins. A way
  by a corner is given by the leaf that holds the point `0.125` out of the
  corner, and only when that leaf and the two leaves at the sides of the
  corner are all floor leaves that are not more than `RUN_STEP` off in
  height. Note: a step of `0.25` between two tops has no run join, as the
  place to stand at keeps `0.25` in from the edge (D3) and so the first
  leaf over the higher top is not a floor leaf; that step is a climb, and
  TASK-109 has the test of it.
+ The ways over the leaves are made by `Ways` (TASK-109), from a floor leaf, at the cost of the place to stand at
  of one leaf to the place of the next, in m, times `RUN_COST` (`0.28`). The run is a join (above). The climb is over
  a side: the leaf out of the side at the feet is solid, and the first floor leaf over the wall, asked at `0.125`,
  `0.375`, `0.625`, `0.875` and `1.125` into it, is the end. It is a climb only when `RayReaches` is true for the place
  of that leaf (one box, with that top, whose bottom is under the RayBox over the feet), so two pieces one on the other
  give no climb to the top of the second (the game stops there, TASK-103), and when the leaves over the start, up to
  `0.875` over the top, are not solid. Its cost is `1.6` for a rise up to 1 m, and over that `1.6` and the rise over 1 m
  divided by `1.5`. The drop is over a side with no run: the leaf out of the side is free for the body, and the first
  floor leaf under it, not more than `3` m down, is the end; its cost is `1` and `0.3` for each m of the fall. The jump is
  along each of the 8 ways, for 2 to 5 steps (`1` m on a side way, the root of two on a corner way): the points between
  must be free for the body and not solid up to 2 m over the feet, and the end is the first floor leaf under the point
  from 2 m over the feet to 3 m under; the jump is made when the flight of 11.2.3 reaches (`reach`, the same as the old
  code), and costs `1.2` and `0.25` for each step. The drop is made over the 4 sides only; the old code had it over the
  corners too, and a drop over a corner is now a run or a jump and a drop (to be asked in TASK-113).
+ A way of the NPC keeps its four kinds (11.2): run (the leaf that it is
  joined to, on the same floor), climb (a wall that the body goes up, as
  11.2.2), drop (a floor under, as far as `DROP_CELLS`) and jump (a floor
  across a gap, as far as `JUMP_CELLS`). The numbers of 11.2 are in m
  already (`JUMP_UP`, `JUMP_RUN`, `LOW_SPEED`, `HIGH_SPEED`); the ones
  that are in cells are made m (13.8).
+ The 8 ways: 4 by the sides of a leaf, and 4 by its corners. A way by a
  corner is taken when the two leaves at the sides of the corner fit the
  body (`Fits`), as it is now.
+ The cost of a step is the true distance, in m, from the middle of
  one leaf to the middle of the next, times the cost of 1 m. The cost
  of 1 m is `RUN_COST` (now `0.28` for a cell of 1 m, so `0.28` for
  1 m). `CORNER` (`1.414`) goes, as a corner way has its own distance.
+ The climb and the jump are asked with the real boxes (`RayReaches`),
  as in 11.2.2, so a leaf of any size is the same to them.

### 13.4 The search over the leaves

+ A node of the search is a floor leaf. The arrays of the search (the
  cost, the leaf before, the heap) are made once, with one place for each
  node of the pool (13.7), and are not made again in a run, so the search
  makes no garbage (as now, `CellSearch`).
+ `Far`, the least cost to the goal, is `RUN_COST` times the straight
  distance in m across and ahead. It is never more than the true
  cost, so the way found is the least one.
+ The goal is the leaf that the place of `Home` is in, or the floor leaf
  nearest to it.
+ The chance of the cost of a step (`Chance.Unit(seed, cell, step)`,
  `BAND`) is kept. The **number of a leaf** is `root * 73 + node`, where
  `root` is the number of its root and `node` is `0` for the root,
  `1 + c` for a child and `9 + 8 * c + d` for a child of a child (`c`
  and `d` are the child numbers of 13.1). It is the same in every run,
  and does not change when other roots are cut.
+ The **number of a root** `(i, k, j)` in a range of roots is
  `(i - low_across) * ups * aheads + (k - low_up) * aheads + (j - low_ahead)`,
  where `ups` and `aheads` are the sizes of the range up and ahead. The
  size and the low corner of a leaf are made from its number: the root
  gives the low corner of the 1 m cube; for `node` 1 to 8 the size is
  `0.5` and the low corner is moved by `0.5` in each way where the bit of
  `c` is set; for `node` 9 to 72 the size is `0.25` and the corner is moved
  by `0.5` for the bits of `c` and by `0.25` for the bits of `d`.
+ Made in TASK-110 (`Search`): the arrays of the search have one place for each leaf number (`Tree.LeafRoom`, the roots
  times 73), not one for each node of the pool, so no table of leaf numbers is needed; a level much larger than the desk levels
  may need such a table, and that is to be asked when it is met. The goal of `Find` is a point: a floor leaf holds it when the
  point is in the leaf, or out of it by not more than `0.25` (`GOAL_MARGIN`, how far in from the edge the place to stand at is), as a point on
  the edge of a top has no floor leaf of its own. The start must be a floor leaf. The doors, the line and its give, the chance
  (`Chance.Unit` with the leaf number as the cell) and `BAND` are as in 11.7.10 and the route spec 5.

### 13.5 What the NPC has seen

+ The flag of a seen leaf is kept for each leaf. A cut leaf gives its
  flag to its 8 children. The rules of 11.7 (the eye, the look round, the
  memory) are kept, but they are asked of leaves.
+ **Learn.** A box that is new to the map in a run may cut leaves that are not cut yet.
  Only those leaves are cut again; the others stay as they were. The flags
  go down to the children, and the way is found again from the leaf that
  the body is in, as in 11.4. A leaf that the NPC stood on is never
  taken from under it: the floor leaves of the same place are found again
  from the children.
+ **Made in TASK-111a.** The flag is kept for each leaf number, and the flag
  of a leaf is read from the leaf and from each cell above it, so a cut leaf
  gives its flag to its children with no hook in `Learn`. The eye marks a leaf
  when the middle of the leaf is in the cone and the line to it, in steps of
  `0.125` m, meets no other solid leaf. A solid leaf that is the end of the
  line is seen, so the face of a wall is seen.
+ **Made in TASK-111b-1.** The guide with Home known finds the floor leaf of the
  body, and when the body is where no leaf is a floor, the floor leaf whose
  place to stand at is the nearest within 1.5 m. The steps of a leaf are short and
  the walk was made for 1 m, so runs that go straight are joined in one step. A jump
  starts only from a leaf that has no floor ahead in its way, so it starts at the edge.
+ **Made in TASK-111b-2.** What the NPC knows is kept in a known tree that
  starts with no box, apart from the true tree that the eye reads. A seen leaf
  that touches a box gives the span of the box that it touches; the box is put
  in the known tree, cut to that span across and ahead, with its whole height.
  The air leaf over a top touches the top, so a far top is taken in when its
  air is seen. The guide with Home not known goes to the nearest edge leaf (a
  seen floor leaf with a leaf that is not seen beside it), turns round there
  in eight directions, and goes on to the next one, until Home is seen. The
  eye follows its line from leaf to leaf, and looks only at the leaves that are
  within 1.5 m of a box of the world.
+ **Made in TASK-111b-3.** The guide over the leaves has the mind and the
  habit of 11.7: the three ways of the habit come from the seed, the want of
  the top from the doors, and the first call writes them in the note. The edge
  is taken by the way of Edge (the nearest by cost, the one that costs most, the nearest
  to Home, the least turn, or the most not seen round it), a seen top that is
  0.5 m or more over the stand of the body is gone to first when it is wanted
  and the way to it has a climb, and with Home known the body may go to an edge
  first (the trip, at most two times). With Home known and no way to it, the
  guide goes to the edges, and ends only when none is left, with the counts in
  its note.
+ **The panels** (11.7.17) are the true faces of the leaves: a panel on the
  top of each seen floor leaf, and a panel on each side of a solid leaf
  that is joined to a seen floor leaf. A panel is a square of the leaf
  with a margin of `0.05` of the size of the leaf on each side (the same
  `0.9` as `MARK_SIDE` now), so a panel is over a face by none, and
  covers `0.81` of it, not less.
+ A panel is drawn at the face of a leaf, so it is on the top or the side
  of the real box that gave the leaf (the cuts are on the faces of the
  boxes). The shift of the side panels, in the pictures of
  2026-12-15, is ended by this and not by a number.
+ **Made in TASK-112.** `Panels` gives the squares as numbers: the top
  square of each seen floor leaf and the side squares of the seen solid
  leaves next to the side that a Climb step goes up. `Count`, `Corners`,
  `Full` and `InView` are what the Unity part reads in TASK-113.

### 13.6 What each part of 11 becomes

| No. | Part | What it becomes |
| --- | --- | --- |
| 1 | 11.1 The cells | 13.1 and 13.2; the rule of `COVER` and of `INSET` goes |
| 2 | 11.1.1 The body | Kept as it is |
| 3 | 11.1.2 The `RayBox` | Kept as it is |
| 4 | 11.2 The moves | The moves are kept; the cost and the cells in the rules are made m (13.3 and 13.8) |
| 5 | 11.2.2 A climb has no top height | Kept; the wrong rule of `RayClimbs` is ended in the same work (see the note of `TASK-103`): a climb is asked with `RayReaches` |
| 6 | 11.3 The way | 13.3 and 13.4 |
| 7 | 11.4 Walking the way | The same; the walk goes to the middle of a leaf |
| 8 | 11.5, 11.6 | Kept as they are |
| 9 | 11.7 The NPC that knows only what it has seen | 13.5; the rules are kept, the flags are on leaves |
| 10 | 11.7.17 The side panels | 13.5 |
| 11 | 12 The measure | The judge of the new cells (13.10) |

### 13.7 The pool, and no garbage

+ The cut cells (the nodes) are in one pool that is made once. A root
  that is not cut has no node: it is a leaf of 1 m that is known by its
  number. The first cut of a root makes the node of the root and the 8
  nodes of its children (9 nodes); each cut of a child makes 8 more. A
  node has the number of its first child (the children are side by side,
  so one number is enough; none for a leaf) and its flags (solid, floor,
  seen). The size and the low corner of a leaf come from its number
  (13.4), so they are not kept. A table from the number of a root to its
  node is made once for the range of the roots.
+ The pool has `16384` nodes. A count made once on the desk, on the three
  levels (the roots from the lowest face to the highest face in each way,
  the cuts of 13.1), gave `7070`, `7394` and `7483` nodes, for `438`,
  `442` and `443` cut roots: the pool is more than twice what a level
  needs. A first count that kept a node for every root, cut or not, gave
  `9257`, `12202` and `11940`: that is why a root that is not cut has no node.
+ When the pool is full, no cell is cut more, and one line is written
  (`[Modio Cells] pool full`). The walk goes on with the cells that it has.
+ After the pool is made, no call of the map, the search or the guide
  makes garbage (the test of the garbage of each, as now).

### 13.8 The numbers that were of a cell of 1 m

| No. | Number | Now | What it becomes |
| --- | --- | --- | --- |
| 1 | `COVER` | `0.5` | Goes (13.2) |
| 2 | `INSET`, `REACH` | `0.25`, `0.3` | `INSET` stays `0.25` (13.2); `REACH` goes |
| 3 | `EDGE` | `0.1` | Goes: after the cuts a leaf middle is `0.125` or more from every face (a face within `SNAP` of a side is taken on the side) |
| 4 | `SAMPLE` | `0.125` | Kept; it is a distance in m, and is the least leaf over 2 |
| 5 | `ROOM` | `8` | Kept: cells of 1 m past the boxes, each way |
| 6 | `RUN_COST` | `0.28` | Kept, for 1 m |
| 7 | `CORNER` | `1.414` | Goes (13.3) |
| 8 | `MOST_STEPS` | `64` | Is read again: the most joins of a leaf (13.3) may be 16 on one side, so the number is to be as large as the most that the tree gives (a test finds it) |
| 9 | `HEAP_ROOM`, `WAY_ROOM` | `32768`, `512` | Set from the pool (13.7) |
| 10 | `MARKS_MOST` | `6000` | Set from the number of floor leaves that the 3 levels give (`840` the most, with `4` panels of side to a leaf, so a little over `6000`; to be read) |
| 11 | `AROUND`, `AROUND_UP` | `12`, `3` | They count cells of 1 m round the body; they are made m (`12` and `3`) |
| 12 | `HEIGHT_ROOM`, `PLACE_ROOM` | `0.3`, `0.9` | Kept; they are m |
| 13 | `FEET`, `FEET_ROOM` | `0.055`, `0.05` | Kept |
| 14 | The digits of the look round, `U` and `D` | 1 cell | Made the leaf of the body and the leaves round it; set in the task |

### 13.9 Decisions of the master (2026-12-16)

All as proposed, except D3: the master's word is that the place is always
`0.25` or more in from the edge.

| No. | Decision | The proposal | Why |
| --- | --- | --- | --- |
| D1 | The gap that is taken as the same plane | `SNAP 0.05` | The gap of 12.2; the biggest gap in the levels is `0.031` |
| D2 | The least leaf | `0.25` (2 cuts) | The master's word; every face of the levels is on a step of `0.25` |
| D3 | The place to stand at on a leaf of `0.25` | The middle, and `0.25` or more in from the edge of the top under it (the master's word) | The same as the old `INSET`; a leaf of `0.25` at the edge of a top is no floor |
| D4 | A face off the steps | The nearest step, and one line in the log | The levels have none; the panels keep the real faces |
| D5 | The pool | `16384` nodes; when full, no more cuts | A little over twice what the levels need |
| D6 | The number of a leaf | `root * 73 + node` | Stable when other roots are cut |
| D7 | The old cell code | Ended on 2026-12-22, on the word of the master, before the judge of 13.10 (`TASK-114`) | No code of the game used it, and `git` keeps it |

### 13.10 How the new cells are judged

The measure of chapter 12 and the base of `docs/base_cell_version_2026-12-15.md`
are the judge. The master took these as proposed on 2026-12-16:

| No. | Reading | The base | The aim |
| --- | --- | --- | --- |
| 1 | Floor panels, over the real top, the mean | `0.11` to `0.12` | `0.00`, and the most `0.05` |
| 2 | Floor panels, out past the box, the most | `0.451` | `0.00` |
| 3 | Seen tops covered, the mean | `0.55` to `0.71` | `0.80` or more |
| 4 | Seen sides covered, the mean | `0.60` to `0.65` | Read only (changed on 2026-12-17: see 13.18, point 9) |
| 5 | Tops with no panel | `1`, `1`, `5` | `0` |
| 6 | The runs of each level that clear, in 3 | `3`, `2`, `3` | Not less than the base, in 3 runs |
| 7 | The mean seconds of the clears | `25.4`, `27.3`, `35.0` | Not more than the base by `10` of 100 |
| 8 | The different routes in 3 runs | `3`, `3`, `3` | `2` or more |
| 9 | The mean frame time | `0.010` to `0.012` | `0.020` or less |

### 13.11 The order of the work, and what is not done

+ The order: the tree of cuts and the pool (on the desk levels, no
  garbage); the solid and floor leaves; the joins; the ways; the search;
  the guide, the eye and the seen flags; the panels; the switch of
  `CellWalkEdge` to the new map, with the reading of 13.10 on the PC; the
  end of the old cell code and its tests.
+ Not done here: a box that is turned, a slope, a collider that is not a
  box (12.6); the crossing by pieces and points (`Crossing`, `Pieces`,
  `PieceCrossing`), which the cells never used; a leaf under `0.25`.
+ Not changed here: the rules of the jump run (`TASK-094`), the dead end
  after a landing (`TASK-100`), and the number `half` of 11.7.17 (the
  spec says `0.3`, the code `0.45`). They are noted in the task list.

### 13.12 The class that Runtime uses (TASK-113)

The window of the game cannot be tried in the cloud, so what can be tried
is put in `Core`, in one class, `LeafWorld` (`Scripts/Core/World/LeafWorld.cs`).
`CellWalkEdge`, `UnseenTint` and `PanelAudit` call it and do little else.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | Making | `LeafWorld(float[,] boxes, int panel_room = PANEL_ROOM)` makes the true tree and the known tree over one range of roots that comes from the boxes: on each line, from the whole m under the lowest low side to the whole m over the highest high side, with `ROUND` (2) roots more on each side across and ahead and under, and `AIR` (3) roots of air over the highest top. The range is not fixed to the old 64 by 32 by 96. It makes `Known`, `Guide` (over what is known, with Home not known) and `Panels`. Each tree has a pool of `POOL` (65536) nodes, and `PANEL_ROOM` is 4096 squares |
| 2 | The parts | `Know`, `Guide` and `Panels` are public, get only |
| 3 | The feet | `FeetNeeded(x, feet, z, grounded)` is `FeetLook` on the leaves. It is false in the air. On the floor it is true when the body is in another root cell (across, ahead, and the whole m of the height under the feet) than at the last true, and one of the nine root cells round the body, at 0.1 m under the feet, holds a leaf of the true tree that is not seen (`Known.IsUnseenAt`) |
| 4 | The view | `View(eye_x, eye_y, eye_z, heading_degrees, reach, half_yaw, half_pitch, look_down)` makes the view (`Known.View`) and then the squares (`Panels.Build`) |
| 5 | The note | `FullToTell()` is true one time, the first time that `Panels.Full` is true, and false after that. `FULL_NOTE` is its line, and `Runtime` writes it with its mark |
| 6 | No garbage | After the start, `FeetNeeded`, `View` and `FullToTell` make no garbage |
| 7 | The grey | `SeesBounds(min_x, min_y, min_z, max_x, max_y, max_z)` is the `anySeen` of `UnseenTint` on the leaves: true when a leaf that is seen is in a root cell in the box or next to it (0.5 m round it). A root that is not in the range has no leaf. It makes no garbage |
| 8 | What `Runtime` does | `CellWalkEdge` makes a `LeafWorld` from the boxes of the scene, and gives the body to `Guide`; `UnseenTint` paints a thing grey when `SeesBounds` is false for it, and draws the squares of `Panels` in the two `Mesh` objects that it has, with the same names and 4 points for each square, so `PanelAudit` reads them as it did and is not changed. The old classes stay until `TASK-114` |

### 13.13 The names and the places on disk (2026-12-17)

The classes of the leaf world are in three places, and each place is a namespace
(the namespace is the place on disk, as the check of the repo needs). The names are short nouns, as in
the other projects of the family, and no class has the name of its own namespace.

| No. | Namespace | Classes | Work |
| --- | --- | --- | --- |
| 1 | `Modio.Core.World` | `Tree`, `LeafWorld`, `PlaneCells`, `WallCells`, `Known`, `Seen`, `Marks`, `Eye`, `Panels` | The world cut in leaves, what is seen and what is known |
| 2 | `Modio.Core.Route` | `Joins`, `Ways`, `Step`, `Search`, `Walk`, `WalkButtons`, `Runs`, `MoveLog`, `IGoal`, `IScore` | The ways from leaf to leaf, the search and the buttons of a walk |
| 3 | `Modio.Core.Mind` | `Guide`, `Trail`, `Edges`, `EdgeNotes`, `Tops`, `MindUse`, `Note`, `Turns` | The guide and the parts of it |

The old names that are gone: `LeafGuide`, `LeafEye`, `LeafSeen`, `LeafMarks`, `LeafKnown`,
`LeafPanels`, `LeafWays`, `LeafSearch`, `LeafStep`, `CellTree`, `CellJoins`, `CellWalk`, `ILeafGoal`
and `ILeafScore`. `LeafWorld` and `PlaneCells` keep their names until the master says
which of the two bases is the one to keep (the leaves cut from the world, or the planes cut
from the boxes). The property `Known.Known` is now `Known.Map`.

The guide was one class of 967 lines. It is now cut in parts, and its public form is the same:

| No. | Part | Work |
| --- | --- | --- |
| 1 | `Guide` | The call of each frame: the leaf of the body, the way, the buttons |
| 2 | `Trail` | What the guide holds as one: the done, looked round, stood in and blocked leaves, the note, Home and the heading |
| 3 | `Edges` | The edge that is gone to, the look round and the turns of it (rule G) |
| 4 | `EdgeNotes` | What is written in the note about the edges: the counts at the end and the points round a leaf |
| 5 | `Tops` | The top that is climbed to (rule H) |
| 6 | `MindUse` | What the mind gives each call: the three ways of the habit and the want of the top |
| 7 | `Note` | The note of the last call, made with no garbage |
| 8 | `Runs` and `Turns` | Plain sums: the runs that join in one step, and the turn of an angle |

`Joins.NearFloor` is the leaf of the body when the body is in no floor leaf. No part of the guide is
more than 360 lines now (`Guide` is 353, `Edges` is 330); to cut `Guide` to 330 would gain 23 lines and move many tests (2026-12-17). `LeafStep` is now `Step`, and each of `Step` and `WalkButtons` has its own file.

### 13.14 The trial cells of the planes, from the middle (2026-12-17)

The panels that the master plays on (`PlanePanelPoc`, a trial that the NPC does not read) are made by `PlaneCells`. It
cut a plane from its low corner, so the rest was left at one edge: a block of 2.5 m got cells of 1 m, 1 m and 0.5 m on a
side. The master said on 2026-12-17 that the cut must be from the middle. A block of 2.5 m square is four cells of 1 m,
in the form of a field with its cross at the middle of the block, and a ring of cells of 0.25 m round them. The floors
are cut in the same way. This is the plane base of 13.13 (the planes cut from the boxes), and it is to be judged on the PC.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The middle | A plane is the tops that touch at one height (as before). A box that stands alone is a plane of one box, so its middle is its own middle. Floors that touch are one plane, and the middle is the middle of the whole plane. |
| 2 | The cut of a side | The length L of a side is on the steps of 0.25 m. The whole m are cells of 1 m, and the rest (L less the whole m) is split at the two ends. The low end gets half of the rest, taken down to a step of 0.25 m, and the high end gets what is left. |
| 3 | The rest | Rest 0: no strip. Rest 0.5 m: 0.25 m at each end. Rest 0.25 m: none at the low end and 0.25 m at the high end. Rest 0.75 m: 0.25 m at the low end and 0.5 m at the high end. An odd quarter goes to the high end. In the 150 sides of Level_1, Level_2 and Level_3 the rest is only 0 or 0.5 m, so every box is the same on the two sides. |
| 4 | The strips | A strip at an end is cut to squares of 0.25 m only. A block of 2.5 m square is four cells of 1 m and 36 cells of 0.25 m. A block of 0.5 m square is four cells of 0.25 m (changed by 13.16: it is one cell of 0.5 m). |
| 5 | The holes | As before: a box that stands on a plane is a hole in it, and a cell that is in part in a hole is cut in four, down to 0.25 m. |
| 6 | The seams | Floors that touch at one height are one plane, so there is no ring between them. The ring is at the edge of the plane only. |
| 7 | Not changed | The planes, the snap of 0.05 m, the step of 0.25 m, the room of 8192 cells and the sign that the room was full. The colour of a panel by the size of its cell is as in `PlanePanelPoc`. |
| 8 | The tests | No real editor. The data is made by the test, and each test is under 100 ms. Reading a cell makes no garbage. |
| 9 | What is not decided | Which base is kept (13.13), and whether a ring of 0.25 m on a block is wanted for the NPC. This is a trial for the eyes of the master. |

### 13.15 The trial cells of the sides of the boxes (2026-12-17)

The panels of 13.14 are on the tops only. The master said on 2026-12-17 that the sides are to have panels too. The sides are cut by `WallCells`, a trial like `PlaneCells` that the NPC does not read. The master decided on 2026-12-17: the four sides of every box (`Ground*` and `Block*`) for a start, and the sides that can be climbed are chosen later (the climb height is not yet in the spec as 2 m).

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The faces | Each box has four side faces: low x, high x, low z and high z. A face is flat: it has a length along the wall and a height from the bottom of the box to the top. Each box is cut by itself; two walls in one line are not joined (a trial). |
| 2 | The cut | As 13.14, in two lengths: the length and the height of the face are on steps of 0.25 m. The whole m of each are cells of 1 m, and the rest is split at the two ends (low end half, taken down to a step; the high end gets what is left). What is at the ends is cut to squares of 0.25 m only. |
| 3 | The holes | A point of a face is hidden when the point just outside the face (0.05 m out from it) is in another box. A square that is in part hidden is cut in four, down to 0.25 m, and a square that is all hidden is left out. So the part of a wall that stands on the floor or against a block has no panel. |
| 4 | The place of a cell | A cell has the face (0 low x, 1 high x, 2 low z, 3 high z), the low edge along the wall (z for the faces of x, x for the faces of z), the low edge up, the side, and the place of the face (x or z). |
| 5 | The room | 8192 cells, and the sign that the room was full, as in `PlaneCells`. |
| 6 | The drawing | `PlanePanelPoc` puts a square on each cell, `0.04` out from the face, with the same colours and the same order of drawing as the tops (1 m green, 0.5 m blue, 0.25 m orange). |
| 7 | The tests | No real editor. The data is made by the test, and each test is under 100 ms. Reading a cell makes no garbage. |
| 8 | What is not decided | Which faces are wanted (all, or the climbed ones only), and whether walls in one line are joined. This is a trial for the eyes of the master. |

### 13.16 A side that is under 1 m is cut by 0.5 m (2026-12-17)

The master saw that the side of a low floor (0.5 m high) was cut in two rows of 0.25 m, and asked why it was not 0.5 m. By the rule of 13.14 only the whole m are cells of 1 m and the rest is cut to 0.25 m, so a side that has no whole m was all rest. The master said OK on 2026-12-17 to a change for the tops and for the sides.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | When | The big cell is 1 m when both lengths of the plane (or of the face) are 1 m or more. When one of them is under 1 m, the big cell is 0.5 m. |
| 2 | The cut | As 13.14 with the big cell: the number of big cells that a length holds is the length divided by the big cell, taken down; the rest is split at the two ends (low end half, taken down to a step of 0.25 m, the high end gets what is left); what is at the ends is cut to squares of 0.25 m. |
| 3 | The results | A floor of 0.5 m square is one cell of 0.5 m. A floor of 0.75 m square is one cell of 0.5 m and five of 0.25 m. A floor of 5 m by 0.5 m is 10 cells of 0.5 m. The side of a floor of 2.5 m by 0.5 m high is five cells of 0.5 m. |
| 4 | Not changed | A plane or a face with both lengths of 1 m or more: a block of 2.5 m square is still 4 cells of 1 m and 36 of 0.25 m. The holes cut a cell in four as before. |
| 5 | The tests | In `PlaneCellsTests` and `WallCellsTests`, with data that the test makes, each under 100 ms. |

### 13.17 The log of the moves of the NPC (2026-12-17)

The master saw the NPC turn in a rough way for no reason and gave a mark of zero to its way of moving. The cause cannot be read from the notes of today, which say only that a step is done. This log writes what the body and its buttons do, so that the cause can be read.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | When | One line for every 5 frames (a tick). |
| 2 | A turn | When the heading changes by 20 degrees or more in one frame (the short way round), the frames before it that are not made yet (3 at most), that frame (turn), and the 3 frames after it (after) are made as lines. A turn inside those 3 frames makes a turn line and the 3 frames start again. |
| 3 | The line | `[Modio Move]`, the tag, then the time, the place, the heading, the change of the heading, the speed, the ground (1 or 0), the buttons (up, down, left, right, run, jump, joined with a plus, or none), the target (across and ahead), how far the target is and the degrees to turn to face it. Numbers have two digits after the point. |
| 4 | Where | `MoveLog` in `Scripts/Core/Route` makes the text with no garbage; `CellWalkEdge.Update` calls it once for each frame and writes the lines to the console, in the editor and in a development build only. The target, the distance and the turn come from `Walk` through `Guide`. |
| 5 | The tests | `MoveLogTests` (with data that the test makes, each under 100 ms) and one test each in `WalkTests` and `GuideTests`. |

### 13.18 The panels of the NPC are put on the laying cells (2026-12-17)

The master saw that a panel of 1 m was cut to 0.5 m in some places, because the leaf tree is cut on the lines of the world, 1 m apart, and not from the edge of the box. The cut of the panels by the leaves is dropped (it takes the place of the face rule of 13.5 and 13.12). The panels now use the cells of the laying trial: `PlaneCells` for the tops (13.14) and `WallCells` for the sides (13.15 and 13.16). Only boxes that do not move are in this round.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The cells | Made once from the table of the boxes: a square on each cell of `PlaneCells` and of `WallCells`. Nothing is cut again after the start. |
| 2 | A top | A top cell has a square when the leaf at the middle of the cell, 0.01 m over its top, is open air (not solid) and is seen. It need not be a place to stand on: the body cannot stand within 0.25 m of an edge, and a rule of "a floor" kept the cells of 0.5 m and 0.25 m at the edge from ever getting a square (the master saw it on 2026-12-17; on the three levels 493, 320 and 199 top cells were hidden). It is in view when that leaf is in view. |
| 3 | A side | A side cell has a square when the leaf at the middle of the cell, 0.01 m inside the box, is seen. It is in view when that leaf is in view. All the seen sides get a square, because the master said that the sides can be climbed on the levels now. |
| 4 | The limit | A side that cannot be climbed gets a square too. This is known and is left for the later work. |
| 5 | The colour | As in 13.12: yellow where it is seen now, pale yellow where it is in the memory, nothing where it is not seen. The size never changes the colour. |
| 6 | The look | A square is set in by 0.05 of the size of its cell; it stands 0.02 m off the face (0.03 m when in view). The room is 4096 squares; when it is full the flag is set. |
| 7 | Things that move | Not in this round. Moving boxes need the tree and the route search to be made again first; they are in TASK-120. Each side cell keeps the row of its box (`WallCells.Box`) so that a box that has moved can be cut again. |
| 8 | The tests | `PanelsTests` (data made by the test, each under 100 ms) and `WallCellsTests.Box_OfACell_IsTheRowOfItsBox`. On the levels the cells are 1249, 1084 and 1049 and the room is enough. |
| 9 | The reading of the sides | The mean cover of the sides is read for the whole face, so a face that is only partly seen cannot reach `0.80`; the squares are also set in by 0.05 of each cell, so even a face seen in full ends near `0.81`. On 2026-12-17 the reading was `0.68`, `0.65` and `0.67`, and the tops `0.80`, `0.80` and `0.73`. The master agreed that row 4 of 13.10 is read only, and that it is judged by the test that a seen cell always has a square (`PanelsTests`, with all seen on the three levels). |
| 10 | The order of drawing | The boxes of the levels use the material code `Germio/ColorShadeOutLine`, which is in the queue for things that can be seen through, and it writes depth. The things in that queue are drawn from the far to the near by the middle of each object, and the marks are one big object with its middle at the middle of the level, so a box that is nearer to the camera than that middle is drawn after the marks and paints over them (the master saw the panels go when he came near, 2026-12-17). The two materials of the marks get a place in the queue after the boxes: 3500 for the marks and 3501 for the marks in view (as `PlanePanelPoc` has had). |

### 13.19 The body turns only at rest (2026-12-18)

The master said that a turn is made only when the body is at rest, and that this is to be held by the code (2026-12-18). This changes the rule of "Turning while moving" in 11.2: a body that moves is no more turned while it moves, up to `STEER_MOST`.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The rule | The left button and the right button are never held with the up, run or jump button. A turn is made only with the speed under `REST_SPEED`. |
| 2 | Where it is held | In one place: `Walk.Next` gives its buttons through a guard that takes the left and the right button away when one of up, run or jump is held. No other part may give a turn with a move. |
| 3 | A turn at rest | A turn of more than `TURN_ROOM` (2 degrees) is made at rest, before a run, a jump or a step that goes on. The old limit `SHARP` (30 degrees) does not decide any more. |
| 4 | During a run | The run is not turned. If the way to the target is more than `RUN_OFF` (10 degrees) off while the target is more than `TURN_NEAR` away, the body lets go, comes to rest, and turns (Phase.Turn). |
| 5 | A step that goes on | The run to a place on the line is not turned. If the body is more than `RUN_OFF` off the line, it lets go and turns at rest, and the step is no more a step that goes on. |
| 6 | A jump | The run before a jump is not turned. The body is turned to `JUMP_TURN` (1 degree) at rest before the jump. |
| 7 | What is expected | The body stops at each turn. The log of 2026-12-17 (`TASK-118`) showed that 37% of the time (7.6 of 20.3 seconds) was already spent at rest to turn, with 22 turns, since the goals are 28 to 72 degrees off and go left and right in turn. The time at rest will not be less with this rule; the way to cut it is to put the goals of one direction in one (to be specified). |
| 8 | The value of `RUN_OFF` | 10 degrees is taken, not read from the PC: a body that starts within 2 degrees and is not turned is 6 degrees off at 1 m from a target that was 3 m away. It is to be read in the three levels on the PC (the falls, the seconds and the clears). |
| 9 | Tests | The left or the right button is never held with up, run or jump, for every heading from -180 to 180 degrees, for a run, a jump, a step that goes on, at rest and at speed. A run that is 15 degrees off, at speed, lets go. A run that is 5 degrees off, at speed, goes on, straight. |

### 13.20 One home for the flat sums (2026-12-18)

The master said that the same sum is not to be written again at each change, and that the cause is to be mended, not the sign (2026-12-18). The code was read for this. The sums of the flat ground (across and ahead) are written out again and again, with no shared part.

| No. | Sum | Where it is written now | Times |
| --- | --- | --- | --- |
| 1 | The distance between two places on the ground (`Math.Sqrt` of the two sides) | `Runs.cs` 43, 70, 71; `Walk.cs` 217, 306, 372; `Ways.cs` 113, 314 | 8 |
| 2 | The direction from a place to another, in degrees (`Math.Atan2`) | `Walk.cs` 219, 314; `Turns.Bearing` (the part that is made for it) | 3 |
| 3 | The turn from one direction to another, from -180 to 180 | `Walk.turnOf`; `Turns.Wrap` | 2 |
| 4 | How far a place is from a line, and how far along it | `Runs.Join` (the line and the side); `Runs.GoesOn` (the cross); `Walk.run` (the line and the way on it) | 3 |

`Turns` (in `Mind`) has the sums 2 and 3 already, and `Walk` does not use it. The work that is to come (a cost for a turn in the search, a floor check on a straight line, no stop at a corner) needs all four sums, so without a shared part the places would go up from 16 to about 20.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The part | A new static class `Flat` in `Scripts/Core/World/Flat.cs` (namespace `Modio.Core.World`). Only `float` values in and out, no garbage, no state. It is the only place in `Route` and `Mind` where the four sums are written. |
| 2 | `Flat.Distance` | `Distance(from_x, from_z, to_x, to_z)`: the length of the line, 0 or more. The sum is done in `double` and then made `float`, as it is now. |
| 3 | `Flat.Bearing` | `Bearing(from_x, from_z, to_x, to_z)`: degrees, 0 is ahead (along `z`), 90 is to the right (along `x`), as in `Turns.Bearing`. For two places that are the same it is 0. |
| 4 | `Flat.Wrap` | `Wrap(angle)`: an angle brought to the range from -180 to 180, for any size of angle (720 gives 0). An angle of exactly 180 or exactly -180 keeps its sign, so the turn never has one fixed side: the way round is the way that the sign of the angle says. |
| 5 | `Flat.Turn` | `Turn(from, to)`: `Wrap(to - from)`, the turn that the body makes from the direction `from` to the direction `to`. |
| 6 | `Flat.Along` and `Flat.Side` | `Along(from_x, from_z, line_x, line_z, x, z)` is how far the place is along the line `from` to `from + line`, and `Side(...)` is how far it is off the line, to the right as over 0. Both are in m. For a line of no length (under 0.0001) both give 0. |
| 7 | The one change in meaning | `Walk.turnOf` keeps the sign of an angle of exactly 180 or -180, and `Turns.Wrap` gave 180 for both. `Flat` takes the way of `Walk` (the body is the one that turns, and it keeps the way it has now). The only code that changes is that of `Edges.cs`, and only for an angle of exactly -180, which a float does not often give. The master said (2026-12-18) that a turn that is always to the right is not wanted. |
| 8 | What is not moved | `Eye.cs` (the sums with the height, three sides) stays as it is. `Ways.Far` stays (it is the cost of a run and it calls `Flat.Distance`). The old `Cell*` code stays till `TASK-114`. |
| 9 | What is taken away | `Turns.cs` is taken away. Its three users in `Edges.cs` call `Flat`. |
| 10 | No change of the walk | No value, no limit and no order of steps is changed. The tests of the 877 that pass now are to pass in each step with no change, except those of `Turns`, which move to `FlatTests`. |
| 11 | The rule that keeps it so | A Convention test reads the files of `Scripts/Core/Route` and `Scripts/Core/Mind` and fails on `Math.Sqrt` and `Math.Atan2`. Then a new sum of this kind can only be put in `Flat`, and that is a place where it is seen. |

The cases for each sum (the tests are written from this table, with data made by the test, each under 100 ms):

| No. | Case | Expected |
| --- | --- | --- |
| 1 | `Distance` from (0,0) to (3,4), and from (3,4) to (0,0) | 5 and 5 |
| 2 | `Distance` of two places that are the same | 0 |
| 3 | `Bearing` ahead, to the right, behind, to the left | 0, 90, 180, -90 |
| 4 | `Bearing` of two places that are the same | 0 |
| 5 | `Wrap` of 180, -180, 181, -181, 360, 720, 540, -540 | 180, -180, -179, 179, 0, 0, 180, -180 |
| 6 | `Turn` from 170 to -170, and from -170 to 170 | 20 and -20 (the short way round) |
| 7 | `Turn` from 0 to 180, and from 0 to -180 | 180 and -180 (the sign is kept; row 7 above) |
| 8 | `Along` and `Side` of a place on the line, to the right of it, to the left of it, behind the start | along as the length, side 0; side over 0; side under 0; along under 0 |
| 9 | `Along` and `Side` of a line of no length | 0 and 0 |
| 10 | No garbage | 1000 calls of each part take 0 bytes of memory |
| 11 | The Convention test | fails on a file of `Route` or `Mind` with `Math.Sqrt` or `Math.Atan2` (tested on a text made by the test) and passes on the code after the work |

The order of the work (each step is pushed when the tests pass, and none needs the PC, because no behaviour changes):

| No. | Step | Done when |
| --- | --- | --- |
| 1 | `Flat` and `FlatTests` (RED, then GREEN). `Flat` is not used yet. | the new tests pass |
| 2 | `Runs.cs` calls `Flat` (the sums 1 and 4). | all the tests that passed pass |
| 3 | `Walk.cs` calls `Flat` (the sums 1, 2, 3 and 4). | all pass; `Walk` is shorter |
| 4 | `Ways.cs` calls `Flat` (the sum 1). | all pass |
| 5 | `Turns.cs` is taken away and `Edges.cs` calls `Flat`; the Convention test of row 11 is added. | all pass; the Convention test passes |

Not in this round, and each needs a spec of its own before any work: a cost for a turn in `Search`; a floor check on the straight line in `Runs.Join`, with a wider room than `STRAIGHT_ROOM` (0.1 m); a corner that is taken with no stop. The value of each is not set, and the first two are to be read against a log from the PC.

### 13.21 The full log of the moves (2026-12-18)

The log of 13.17 is taken in the own spec `docs/npc_log_spec.md` (the master said on 2026-12-18 that it is to be written by itself, for every check from now on, and that it is to hold many NPCs of many roles with no goal in it). That spec takes the place of rows 1 and 2 of 13.17; the rest of 13.17 stays until the work of that spec is done.

### 13.22 The cost of a turn in the search (2026-12-18)

The log of the real run of `Level_2` (2026-12-18, 29.7 seconds, 3301 frames, `docs/npc_log_spec.md`) shows where the time goes. The master said "GO, zeroGC": the part is to be specified now, and it is to make no garbage.

| No. | What was read | Number |
| --- | --- | --- |
| 1 | Time at rest to turn (`W06`) | 14.09 s of 29.7 s: 47%, in 33 turns (Level_3 on 2026-12-17: 37%). |
| 2 | Turns of 130 degrees or more | 5 turns, 6.3 s: 21% of the run (173, 172, 175, 137 and 106 degrees). |
| 3 | Time of a turn | 172 degrees in 1.43 s: 1 second for 120 degrees, as in 11.5 row 1. |
| 4 | Cost of running 1 m | `Ways.RUN_COST` is 0.28: a run of 1 m is 0.28 of a second at about 3.6 m/s (the mean speed read in the log of the run was 3.96 m/s). The costs of the search are seconds. |
| 5 | What the search does not know | The cost of a way is the length of its steps only. A way with turns and a way with none, of the same length, cost the same, and the way is made from the middles of the leaves, which are not on a line. So a turn is paid for in the real run and not in the search. |

#### The rule

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The cost | A turn of more than `RUN_OFF` (10 degrees, 13.19) between a step and the step before it (or the heading of the body, for the first step) costs the degrees divided by `TURN_SPEED` (120 degrees a second), in seconds. A turn of `RUN_OFF` or less costs 0: it is made while running. 180 degrees costs 1.5. |
| 2 | Where it is added | In `Search.spread`: the cost of a step is its own cost plus the cost of the turn into it. `Find`, `Best` and `Nearest` all use it, so the choice of the goal (the nearest edge, the best edge, the top) also feels the turn: a goal behind the body costs more than a goal ahead of it. |
| 3 | The start | `Search.Heading` (degrees, a property like `Doors` and `Seed`) is the heading of the body. `Guide.Next` sets it once for each call. When it is not a number (the value at the start), the first step costs no turn: the search is as it is today. |
| 4 | The state | A state is a leaf and the part of 45 degrees (8 parts) that the step into it points to. A leaf can so be reached from two sides with two costs, and the cheaper one on each side is kept. The turn is read from the exact bearing of the step that came in, stored for each state (a float), so that a bearing of 20 degrees and one of 40 degrees in one part are not taken as the same. |
| 5 | The bearing of a step | From the place to stand at in the leaf the step leaves to the place to stand at in the leaf it enters, by `Flat.Bearing` (13.20). A step with no length across and ahead (a climb or a drop straight) keeps the bearing before it, so it costs no turn. |
| 6 | The doors | The cost of a turn is not changed by the doors or the seed in this round: the doors are about fear and fatigue, and no number says how they change a turn. |
| 7 | The guess | The straight cost to the goal (`farFrom`) stays the same, and it is still never over the real cost, since a turn costs 0 or more. |
| 8 | Zero garbage | All the memory is made in the constructor, one place for each state (the leaf room times 8) for the cost, the round, the leaf before, the part before, the move, the length and the bearing. No list, no string, no box. A test reads the bytes taken by 100 searches after the first one with `GC.GetAllocatedBytesForCurrentThread`: 0. |
| 9 | What is not in this round | The joins of `Runs.Join` (a floor check with a wider room than 0.1 m); a corner taken with no stop; the targets that are very near after a landing (rows 4 and 5 of the table below). Each needs its own spec. |

#### The turns that are not of the search

| No. | Turn in the log | What is known | What is not known |
| --- | --- | --- | --- |
| 1 | 173 and 172 degrees at 5.89 s and 11.91 s | A way ended (step 11 of 11), and the new way began with a run of 3 to 4 m to a place behind the body. | Why that goal was taken. The rule 2 above makes a goal behind cost 1.5 s more, which may or may not change the choice: it is read on the PC. |
| 2 | 137 and 175 degrees at 21.1 s and 22.4 s | After a jump the body turned for a target 0.7 m away, and then for another 0.64 m away: 2.6 s for 0.6 m. | Which way and which goal gave these targets. The log has no field for it yet (step 3 of the order). |

#### The order of the work

| No. | Step | Done when |
| --- | --- | --- |
| 1 | `Flat` and its tests (13.20, steps 1 and 2 of its order: `Flat`, then `Runs`), since the rule 5 uses `Flat.Bearing`. | the tests pass |
| 2 | The tests of the next section (RED), then `Search` with the states and `Search.Heading` (GREEN). | all the tests pass, the old ones with no change |
| 3 | `Guide.Next` sets `Search.Heading`; `Guide.Fill` gives the wish (a number and two values) for the way chosen: 1 way to Home, 2 way to an edge, 3 trip to an edge, 4 way to a top, 5 no way; the values are the steps in the way and its cost. | the tests pass |
| 4 | The run on the PC: `Level_2` and `Level_3`, three runs each, read from the log: the time at rest to turn, the turns of 130 degrees or more, the falls and the clears. Before: 14.09 s (47%) and 5 turns (6.3 s) in `Level_2`. | the numbers are put in the task list, with the old ones beside them |

#### The tests

| No. | Test | Expected |
| --- | --- | --- |
| 1 | No heading (not a number) on every floor of the tests of `Search` | the same ways and the same costs as before (all the old tests pass with no change) |
| 2 | A straight way between two walls, the body facing along it | the cost is the length cost only: no turn |
| 3 | A way of 2 turns of 90 degrees and a way of 1 turn of 90 degrees, the same length | the way of 1 turn is taken, and its cost is the length cost plus 0.75 |
| 4 | A way of 12 m with a turn of 9 degrees, and a way of 12.1 m with no turn | the first is taken: 9 degrees costs 0 |
| 5 | The same body with the goal ahead at 5 m and the goal behind at 4.5 m, heading to the first (`Nearest`) | the goal ahead is taken; with no heading the one behind is taken, as today |
| 6 | The body facing away from the only way | the first step costs 1.5 more than with the body facing it, at 180 degrees, and -180 and 180 cost the same |
| 7 | A leaf reached from two sides | the cheaper of the two costs on each side is kept, and the way read back is the way that was counted |
| 8 | The levels of the desk (`DeskLevel`, 1 to 3) with every edge way | the body still gets to Home as in the tests that pass today |
| 9 | 100 searches after the first | 0 bytes of garbage |
| 10 | Each new test | under 100 ms, with data made by the test |

### 13.23 Room to stop after a landing (2026-12-19)

The log of the real run of `Level_3` (2026-12-19, `docs/npc_log_spec.md` 14 and 15) shows two falls with one cause. The master said that to jump there is the mistake: the plan of a jump does not ask whether the body can stop after it.

| No. | What was read | Number |
| --- | --- | --- |
| 1 | The fall at 14.57 s (the second fall) | The body was over the top of the box -21330 at 12.98 s, at 4.77 m/s, 1.38 m from the edge in the way of its speed. It had no button (`W03`) and went off the edge at 13.47 s at 1.80 m/s. The first fall (9.55 s) was the same jump, the same code, and the same edge |
| 2 | What the plan asks | `Ways.reach` asks only whether the jump is in the air for the time that a speed of 3.3 to 4.9 m/s needs. It does not ask what is after the landing |
| 3 | The speed at the landing | The jump holds `Run` and `Up` up to the landing (codes 20 to 25 of `Walk`), so the speed at the landing is the speed of a run, `HIGH_SPEED` (4.9 m/s) |
| 4 | The slowing on the floor | With no button: 4.27 to 2.13 m/s in 1.29 m and 0.45 s, and 4.24 to 1.79 m/s in 1.34 m and 0.50 s: about 4.8 m/s a second less each second (two cases only). The body has no drag (`Rigidbody` drag 0) and the collider has no material, so the rub of the floor is all: 0.6 times 9.81, at most 5.9 |
| 5 | The way to stop | From the speed `v` the way is `v * v / (2 * 4.8)`: 1.1 m from 3.3 m/s and 2.5 m from 4.9 m/s. The frame by frame numbers of the log (about 10) are noise and are not used |

#### The rule of the room after a landing

The first form of this rule took the jump out of the search when the room was short. The desk showed that `Level_2` and `Level_3` then lost the way to Home (7 of the guide tests failed), and the master said that the jump is not to be forbidden: only a jump that clearly has too little room is to be less likely, and the NPC is not to be a body that never fails. So the rule is a cost, not a test that shuts the jump out.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The room | The room of a landing is the way, from the place to stand at in the landing leaf, in the bearing of the jump (from the place to stand at in the leaf of the jump to the place to stand at in the landing leaf), over floor leaves of the height of the landing, to the edge of the last one (a walk of 0.25 m steps, 8 m at the most, with the last step cut in two 10 times). The body goes off when its middle is off the edge, so the room is measured to the edge itself |
| 2 | The room that is needed | `StopWay(HIGH_SPEED)` plus `EDGE_ROOM`: 2.50 m plus 0.1 m. The speed at the landing is `HIGH_SPEED` (row 3 above) |
| 3 | The cost | The cost of a jump is its own cost plus `RiskCost(room)`. `RiskCost` is `FALL_COST` times the part of the needed room that is short: 0 when the room is the needed room or more, `FALL_COST` when there is no room. `FALL_COST` is 10 seconds: a fall sends the body to the start, and the two falls were 9.6 and 14.6 seconds into a run |
| 4 | The values | `STOP_SLOW` 4.8 m/s a second (row 4), `EDGE_ROOM` 0.1 m, `FALL_COST` 10 s: named constants of `Ways`, with this section as the source |
| 5 | What it does | A landing with 1.5 m of room costs 4.2 s more; with 2.5 m, 0.39 s more; with the needed room, nothing. A jump is still in the search for every landing, so a way that has only that jump is taken, and the body may still fall. The search takes a jump with room and a run after it, in place of a long jump to a leaf near the edge, when the cost of the run is less than the risk |
| 6 | Where | In `Ways.jump`: the cost of the step. No test that takes a jump out. A new method `Room` and a static `StopWay` and `RiskCost`. No new class |
| 7 | The brake | The body may be slowed by `Down` after a landing, which would make the room smaller. It is not known how much `Down` slows the body (it is used only at the start, `W04`). A run on the PC is to measure it: a `Down` of 0.2 s after a landing, and the speed read in the log. Until then the cost does not count the brake |
| 8 | Zero garbage | No list and no new memory: the walk along the line uses floats only. A test reads the bytes of 100 calls |
| 9 | The check on the desk | The guide tests of the levels 1 to 3 (every edge way, and the habit) still reach Home: they did not when the jump was taken out (7 failed) |
| 10 | The check on the PC | `Level_3`, 3 runs, with the log: no fall at the landing of a jump (a record with the event 1 whose `W22` is in the 2 s before it) is the aim. A fall may still come; it is read in the log |

#### The tests of the room after a landing

| No. | Case | Expected |
| --- | --- | --- |
| 1 | `StopWay` of 4.9, of 3.3 and of 0 | 2.50 m, 1.13 m, 0 |
| 2 | `RiskCost` with the needed room, and over it | 0 |
| 3 | `RiskCost` with no room, with half the needed room, with 1.5 m, with a room under 0 | 10 s, 5 s, 4.23 s, 10 s |
| 4 | A landing with room (3.5 m) | The jump costs its old cost, 1.95 |
| 5 | A landing with 1.5 m of room | The jump is in the search, at 1.95 plus 4.23 |
| 6 | A landing with 2.5 m of room | The jump costs 0.39 more |
| 7 | A gap that has only a landing with no room | The jump is kept, at a cost over 6.95 |
| 8 | A floor that goes on past the leaf, a step down, a corner (45 degrees) | The room is read to the last leaf, ends at the step, and is read in the bearing |
| 9 | A gap with floor to 8 m, the goal 1.5 m on | The search takes a jump of 3 steps and a run, and not a jump of 4 steps |
| 10 | 100 calls of `Room` | 0 bytes of garbage |
| 11 | Each new test | under 100 ms, with data made by the test |

### 13.24 The speed at a landing that has short room (2026-12-19)

The run of `Level_3` of 2026-12-19 on the PC with the cost of 13.23 fell again at the same jump (the log `modio_move_20261218_234659.log`, the fall at 16.02 s of the log). The boxes of its head line were put in the search on the desk, and the search was read.

| No. | What was read | Number |
| --- | --- | --- |
| 1 | The only jump out of the start place | From the leaf at (-4.5, 2.5) to the leaf at (-6.25, 1.5, 4.75), on the corner of a box 5 m wide. There is no other jump in that place, and no climb |
| 2 | The cost of that jump | 7.00 s: 1.70 s of its own and 5.30 s of the risk of 13.23, for a room of 1.22 m. The whole way to Home costs 26.47 s, and it still goes over that jump. The cost cannot send the body another way, as there is none |
| 3 | The landing on the PC | 5.05 m/s, 1.894 m from the edge in the way of its speed, with no button after it (`W03`). The speed fell at about 5.9 m/s a second, the rub of the floor, and the body was 0.046 m from the edge at 1.28 m/s. It went off the edge at 0.7 m/s |
| 4 | Why the speed is 5.05 | The jump holds `Run` and `Up` in the air (codes 23 and 25 of `Walk`), and the run-up is 0.15 m. The body was at 1.7 m/s at the start and 5 m/s 0.1 s later: the push of `Run` in the air makes the speed. The flight was 0.54 s for 2.7 m |
| 5 | The flight that a long hold gives | For a rise of 1.5 m, the time in the air is 0.35 s (the least hold) to 0.873 s (the full hold of 0.5616 s), by `JumpFlight` |
| 6 | The least speed of this jump | (2.9 m less `JUMP_RUN` 0.2 m) / 0.873 s = 3.1 m/s. The way to stop from 3.1 m/s is 1.0 m, and the room is 1.22 m (the plan) and 1.894 m (the PC). So the jump can be done with room to stop |

The wrong thing is the speed, not the jump. The master said that the jump is not to be forbidden. The plan has asked for the room as if every landing were at `HIGH_SPEED`, and the walk has made it so, as it pushes `Run` to the landing.

#### The rule of the speed at a landing

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The least speed of a jump | `Ways.LandSpeed(length, rise)` is (the length less `JUMP_RUN`) divided by `JumpFlight.AirTime(FULL_HOLD, rise)`: the speed of the longest flight. The jump is in the search only when `reach` is true, so this speed is one that a flight of that length can be made at |
| 2 | The room that is needed | `StopWay(LandSpeed)` plus `EDGE_ROOM`, in place of `StopWay(HIGH_SPEED)` plus `EDGE_ROOM` (13.23 row 2). `RiskCost` gets the speed: `RiskCost(room, speed)`. For the jump of row 1 above the needed room is 1.1 m, the room is 1.22 m, and the risk is 0 |
| 3 | The cap | For a jump the plan gives the walk a cap of the speed at the landing: `sqrt(2 * STOP_SLOW * (room - EDGE_ROOM))`, not over `HIGH_SPEED` and not under `LandSpeed`. With the room of `StopWay(HIGH_SPEED)` plus `EDGE_ROOM` or more it is `HIGH_SPEED`, as before. For the room of 1.22 m it is 3.28 m/s |
| 4 | The walk | In the air, from 0.05 s after the jump button, when the speed is at the cap or over it, the walk lets go of `Run` and holds `Up`. The wait is for the power of the jump: in `Human` the power of a jump is read from the buttons at the first step of the forces after the press, and a jump with `Run` let go has the power of a walk (4.8 m/s up, not 6). The 0.05 s is 2.5 steps of 0.02 s and is not measured on the PC A new code `W26` (speed at the cap). The rule of the hold of the jump stays: `b` is held till the body would come down at the target, by the speed that it has, so a body at a lower speed holds `b` longer |
| 5 | What is not known | What `Up` alone does to the speed in the air. A run on the PC is to read it: the speed in the 10 frames after the let go of `Run`. If the speed still rises, the walk lets go of `Up` too (row 4 is then changed, by the numbers) |
| 6 | The start of a move | The cap is a new argument of the call that starts a move of the walk, with `HIGH_SPEED` for no cap (the old calls keep their meaning). The place that reads the step and the room is the guide; the call is read in step 1 of the work |
| 7 | The log | The cap goes in the record of a move (a new field `P`, in `docs/npc_log_spec.md` 16; 0 when there is none), so that a landing is read with the speed it was asked for |
| 8 | Zero garbage | Floats only, as in 13.23 row 8 |
| 9 | The check on the desk | The guide tests of the levels 1 to 3 still reach Home, and a jump with short room lands at a speed under the cap plus 0.3 m/s in the desk model of the jump |
| 10 | The check on the PC | `Level_3`, 3 runs, with the log: no fall at the landing of a jump is the aim, and the speed at each `W22` is read against the cap of its record |

#### The tests of the speed at a landing

| No. | Case | Expected |
| --- | --- | --- |
| 1 | `LandSpeed` of a jump of 2.9 m up 1.5 m | 3.1 m/s, in 0.05 |
| 2 | `LandSpeed` of a jump on the same floor | Over 0 and under `HIGH_SPEED` |
| 3 | `RiskCost` with the room 1.22 m and the speed 3.1 m/s | 0 |
| 4 | `RiskCost` with the room 1.0 m and the speed 4.9 m/s | As in 13.23 row 3 of its tests |
| 5 | The cap for the room 1.22 m, 0.5 m, 3.5 m, and 0 m | 3.28 m/s, `LandSpeed` (the least), `HIGH_SPEED`, `LandSpeed` |
| 6 | The walk in the air at a speed under the cap, at the cap, and at the cap in the first 0.05 s | `Run` and `Up` held (`W23` or `W25`); then `Up` only (`W26`); and `Run` and `Up` held in the first 0.05 s |
| 7 | The walk with the cap of `HIGH_SPEED` | The same codes as before this section (every old test of `Walk` passes) |
| 8 | A jump of the desk model, with a cap of 3.3 m/s | The speed at the landing is under 3.6 m/s, and the body is on the target leaf |
| 9 | The way of the box of the log (the corner, room 1.22 m) | The search keeps the jump, at its own cost, with no risk |
| 10 | 100 calls of `LandSpeed` and of the cap | 0 bytes of garbage |
| 11 | Each new test | under 100 ms, with data made by the test |

### 13.25 Jumps made from the landing, not from the edge (2026-12-19)

The run of `Level_3` of 2026-12-19 with the cap of 13.24 fell again at the same jump. The master said that the plan of the jump itself is wrong: a man sees very many places to jump to, and the NPC has one, a jump over the corner of a box. The way is to be made again, not mended.

| No. | What was read | Number |
| --- | --- | --- |
| 1 | The jumps from the start place to the box | One: from the leaf at (-4.5, 2.5) to the corner leaf at (-6.25, 1.5, 4.75), in the direction of 322 degrees (not straight at the box) |
| 2 | Why there is one | `Ways.jump` makes a jump only when the floor of the same height ends in its way (`reach_out`). The ground is on, so no jump is made in a straight way. The one jump is a mistake of the leaves: the ground ends at x -5.25, which is not on a line of the leaves of 0.5 m, so the floor seems to end at x -5. The plan has no thought of going up to a higher top |
| 3 | How the plan chooses the landing | By the step count along one of 8 ways. The distance of the landing to the edges is not asked, except along the bearing (13.23) |
| 4 | How far the jump misses | The two jumps on the PC came down 0.25 m short of and 0.17 m past the target of the leaf: about 0.25 m |
| 5 | The jumps that a landing-first rule gives, found on the desk for the same place | 10 different pairs of a start leaf and a landing leaf, all within 15 degrees of straight at the box, the landing 0.75 to 0.88 m from the nearest edge, the room 3.8 m or more along the direction of the jump (the needed room is about 1.0 m). The corner jump is not among them: a straight jump of 2.8 m reaches the top of the box only about 0.75 m from its near edge |

The first count of row 5 gave 33, with each pair 4 times: the cause of the copies is not known. It is not used.

#### The rule of the candidates

| No. | Point | Rule |
| --- | --- | --- |
| 1 | What a candidate is | A pair: the leaf that is stood on and a floor leaf to land on. `Ways.Steps` lists every pair that holds rules 2 to 6, for the leaf that is stood on |
| 2 | Where the landing is | A floor leaf (a top that can be stood on) from `JUMP_LEAST` 1 m to `JUMP_MOST` 5 m away on the ground, with the rise of the top over the feet not over `JUMP_UP` (1.5 m) and the fall not over `DROP_MOST`. The leaves are taken by columns of the tree in a square round the leaf, and a column may have more than one top |
| 3 | What it need not be | The floor of the same height need not end in the way. The old test (`reach_out`), the eight ways and the step count (`JUMP_STEPS`) are taken out |
| 4 | When there is no jump | When the landing is joined to the start by a run, a climb or a drop that `Steps` already makes, there is no jump to it. Two floors of one height (the rise under 0.25 m) with a floor all along the line between them (read at the middle of the column of 0.5 m of each point, at the pitch of 0.25 m) are joined by runs: there is no jump between them |
| 5 | The reach | `reach(length, rise)` as now, with the length that of the two places to stand at |
| 6 | The flight is clear | The line from the start to the landing is walked in steps of 0.0625 m. At each step the column of the body (0.15 m out, from the feet of the flight to 0.8 m over them) holds no solid leaf. A box over the head, like the under side of a top, shuts the way. Which flights are walked is in 13.26 (changed on 2026-12-19: before, one flight at `LandSpeed` with the full hold) |
| 7 | The cost | `JUMP_BASE` plus `JUMP_PER` for each meter of the length, plus `RiskCost(room, LandSpeed)` of 13.23, plus `MarginCost(margin)`. The margin is the least distance from the place to stand at in the landing leaf to a place where there is no floor of the height, in 16 directions, at most 2 m. `MarginCost` is `FALL_COST` times the part of `MARGIN_WANT` that is short: 0 when the margin is `MARGIN_WANT` or more. `MARGIN_WANT` is 0.75 m, the miss of row 4 (0.25 m) three times. It is a cost, not a test: a jump with little margin is still in the search |
| 8 | The turn | No rule of the angle of approach. The cost of the turn of 13.22 makes a jump that needs a turn at rest dearer, and the room and the margin make a jump at a corner dearer |
| 9 | The count | At most `MOST_JUMPS` 64 for a leaf; when there are more, the 64 of least cost are kept. `MOST_STEPS` is 128 and has room for the runs, the climbs and the drops |
| 10 | The time | The cheap tests come first (the reach, then the join, then the margin and the flight), so that most pairs end at the reach. A call of `Steps` for a leaf takes under 1 ms on the desk in the world of `Level_3` (1000 calls in under 1 s). It is kept so by: the answers of `Tree.Floor` kept in a table that `Learn` empties; a quick test of the rise and the way before a leaf is looked at; a column on a floor of the height that runs reach is passed at once; the walks of the room and the margin stop where the cost no more changes (the room at the stop way plus 0.25 m, the margin at `MARGIN_WANT`); `Search` calls `Steps` for a leaf once in a search and keeps the answer for the other ways of facing from the leaf (`Ways.Calls` counts the calls, and a test holds it to one for each floor leaf). A plan in `Level_3` took 3.4 s and takes about 0.65 s |
| 11 | Zero garbage | No list and no new memory: arrays that `Ways` has, and floats |
| 12 | What is kept | The room of 13.23 (`Room`, `RiskCost`), the speed of 13.24 (`LandSpeed`, `Cap`, `CapFor` and the cap in `Walk`). The `+1.8 m/s` of the push at the start of a jump (log of 2026-12-19, the frame of `W23`) is not mended here: it is the next spec |

#### The tests of the candidates

| No. | Case | Expected |
| --- | --- | --- |
| 1 | The boxes of the log, the start leaf at (-4.5, 2.5) | At least 4 jumps up to the box. None of them has the corner leaf (-6.25, 1.5, 4.75) at a lower cost than the cheapest straight one. Every jump has a margin of 0.75 m or more or is dearer for it |
| 2 | A gap of 2 m and of 3 m between two floors of one height | The jumps over the gap are made, as before |
| 3 | A top of 1.5 m with the ground going on under and in front of it | A jump up to the top is made, with the floor of the same height going on |
| 4 | A top with its under side at 1 m, a start whose flight goes under it | No candidate whose flight is shut by the under side |
| 5 | A landing joined to the start by a run | No jump to it |
| 6 | A top 5.5 m away, and a top 1.5 m over by 1.5 m | No jump to the first (`JUMP_MOST`); the second is a jump |
| 7 | A landing 0.25 m from the edge, and one 0.75 m from it | The first costs `FALL_COST` times 2/3 more, the second nothing more |
| 8 | A world with more than 64 jumps from one leaf | 64 are given, and they are the cheapest |
| 9 | The levels 1 to 3 on the desk (the guide, every edge way, the habit) | Taken out on 2026-12-19 by the master: the desk runs of the guide got slow (10 to 67 s for a run) and were removed. The check of Home is the run on the PC. Faster tests in `GuideFastTests.cs` keep what they held: a way from the start to Home on each level, one call of `Steps` for each floor leaf, and a `Walk` of each jump of that way to its landing |
| 10 | 1000 calls of `Steps` in the world of `Level_3` | Under 1 s, and 0 bytes of garbage |
| 11 | Each new test | under 100 ms (except row 10), with data made by the test |

The check on the PC: `Level_3`, 3 runs, with the log. The aim is no fall at the landing of a jump and a jump in a bearing near straight at the box; each landing is read with its margin and its room.

### 13.26 The flight of a jump at the two speeds of a run (2026-12-19)

What was found (`docs/audit/evidence_2026-12-19.md`, parts 5 and 6):

| No. | Point | Fact |
| --- | --- | --- |
| 1 | The speed of a run | The body gets its speed by pushes. One push adds 1.8 m/s, and a push comes while the speed is under 3.25 m/s, on the ground and in the air. So a run is between 3.25 and 5.05 m/s, and which it is when the body goes up is not ruled by the walk |
| 2 | The log of the PC | Three jumps from a run went up at 3.247 m/s and were in the air at 5.047 m/s |
| 3 | The search before this | It walked one flight, at `LandSpeed` or at `LOW_SPEED` |
| 4 | Every jump of `Steps` on the three desk levels, walked on the desk body | 274 of 23857 did not get to the landing (236 different ones over the three levels). In 128 of the 236 the body came down on a top between the start and the landing |

The rule:

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The numbers | `Push.PUSH` 1.8, `Push.RUN_LIMIT` 3.25 and `Push.MOST` 5.05 (the two together), in `Scripts/Core/Route/Push.cs`. The desk body takes them from there |
| 2 | The two flights | A jump is given only when the body goes clear in the two: the flight at `LOW_SPEED` and the flight at `Push.MOST`. In each, `b` is held for the time that takes the body to the landing at that speed, as near as a hold may be (`JumpFlight.HoldFor`), and the body is taken along the line in the time of that flight |
| 3 | One flight | When the hold is the same in the two (within 0.001 s), one flight is walked |
| 4 | The room under the feet | Taken out (`FLIGHT_ROOM`). With it 66 of 17653 were bad, and with no room 74 of 20387: it took away 2734 jumps to stop 8 |
| 5 | What is not changed | The reach, the cost, the room, the margin and the cap of 13.23 to 13.25. `Ways.JUMP_RUN` stays 0.2 and `Walk.JUMP_RUN` stays 0.15 |

The tests:

| No. | Case | What is looked for |
| --- | --- | --- |
| 1 | A top of 1.5 m, the start 2.5 m from its wall | A jump up to the top |
| 2 | The same top, the start 1.5 m from its wall | No jump up: at 5.05 m/s the body is at the wall before it is up |
| 3 | `Push.AirSpeed` | 3.6 for 0, 5.047 for 3.247, 3.3 for 3.3 |
| 4 | Every jump of `Steps` on the three desk levels, walked on the desk body (`GuideLevelTests`, the group `Long`, not in the run of every time) | Each gets to its landing. Not yet: 74 of 20387 do not (it was 274 of 23857) |
| 5 | A leaf of `Level_3` with more jumps than 64 (row 8 of the tests of 13.25) | 64 are given; with room for one less, the dearest is the one left out |

Tried and not taken, with the numbers:

| No. | What | Result |
| --- | --- | --- |
| 1 | One number for the two `JUMP_RUN`, 0.15 | 79 of 19744 bad, and 3 tests of the cost changed. Not better |
| 2 | No jump to a landing with a margin under 0.6 m | `Level_3` has no way to Home |
| 3 | The pitch of the flight 0.125 m | 105 bad. The pitch stays 0.0625 m |

Still to do: the 74 (66 different ones: the body goes to the side of the line in 42, and past the landing on the line in 11); the walk does not rule the speed in the air, so the search has to take the two; the check on the PC.

### 13.27 Different ways to Home, by the seed of the run (2026-12-19)

The master asked on 2026-12-19 if the NPC goes to its goal by itself, by its own wish, by different ways. What was measured (`docs/audit/evidence_2026-12-19.md`, parts 14 to 16):

| No. | Question | Fact, before this part |
| --- | --- | --- |
| 1 | By itself | Yes. With only what the eye has seen, 24 runs of 24 got to Home on the desk (3 levels, 8 seeds), with no fall |
| 2 | By different ways | No. The levels give 140, 254 and 127 ways over the tops (9 moves or less). With all tops known, 24 seeds gave 1, 2 and 1 ways. The walks of `Level_3` took one way in 8 runs of 8 |
| 3 | Why, as read from the code | The chance of a run was put on each step of a leaf (`Search.BAND` 0.5, "a first guess, set and not measured"). A way is a great number of such steps, so the chance comes to almost the same sum for every way, and the tops of the way do not change |

The rule:

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The number of a top | `Tree.TopKey(leaf)`: a number made from the place of the box that the leaf stands on (its middle across and ahead and its top, in parts of 1/8 m). It is the same in every tree that holds the box, in any order; 0 when the leaf is on no top |
| 2 | The chance of a link | In `Search`, when the seed of the run is not 0, a step from one top to another costs more by `LINK_MOST` (30 s) times `Chance.Unit(seed, the two numbers of the tops, 0)`. The two numbers are put in one order, so the link costs the same in the two directions |
| 3 | What it gives | One run does not like some links between tops and takes others. It is the same for the whole run, so the NPC does not change its mind at every search |
| 4 | With no seed | Nothing changes: the cheapest way |
| 5 | Zero garbage | Whole numbers and floats only |
| 6 | Not changed | `BAND`, the doors of the mind, the habit, the turn cost, and every rule of the steps |

The tests:

| No. | Case | What is looked for |
| --- | --- | --- |
| 1 | Two leaves on one top; a leaf of another top; a leaf that is no floor; the boxes in another order | The same number; another number; 0; the same number |
| 2 | A world of a start top and a goal top with a straight top between them and a long way at the side, no seed | The straight way |
| 3 | The same world, 6 seeds | The straight way one time or more, and the long way one time or more |
| 4 | The same world, one seed, two searches | The same way |
| 5 | The same world, a search with a seed after the first | 0 bytes of garbage |
| 6 | The three desk levels, the guide with only what it has seen, 8 runs with 8 seeds (`GuideLevelTests`, the group `Long`, 4 minutes) | Every run gets to Home with no fall, and the runs of a level take 3 different ways over the tops or more |

The tests of rows 2 to 5 make a `Search` for a small world, and that takes some of 0.1 s the first time; they are 10 to 75 ms after it.

The result on the desk, 8 runs a level, the same seeds:

| No. | Reading | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | Runs at Home, before and after | 8 and 8 | 8 and 8 | 8 and 8 |
| 2 | Different ways over the tops, with `LINK_MOST` 0, 6 and 30 | 3, 4 and 6 | 3, 4 and 5 | 1, 1 and 4 |
| 3 | The mean seconds to Home, with 6 and with 30 | 23.3 and 23.1 | 21.5 and 26.2 | 30.4 and 30.4 |

What is not made here, and is the next part (the design is not yet agreed):

| No. | Point | Fact | The way |
| --- | --- | --- | --- |
| 1 | The time of one call of the guide | 0.2 to 6.1 s at the most in a run on the desk; the aim of a frame is 0.020 s | A map of the tops over the leaves: the way over the tops is found there, and the leaves are searched only from one top to the next |
| 2 | The room of a `Search` | 30 to 64 MB for each NPC | The same map, and one search for the scene |
| 3 | The walk and the search | 74 of 20387 jumps do not get to the landing on the desk body | The walk rules the speed in the air (13.26) |
| 4 | The desk and the PC | 24 of 24 on the desk; 4 of 9 on the PC on 2026-12-17, with the code of that day | The runs on the PC come first |

### 13.28 A search that is short and small: the steps are kept, and the guide thinks over frames (2026-12-19)

The next part of 13.27, with the GO of the master on 2026-12-19. What was measured first (`docs/audit/evidence_2026-12-19.md`, parts 17 and 18):

| No. | Point | Fact, before this part |
| --- | --- | --- |
| 1 | The longest call of `Guide.Next` in a run | 2.9, 6.1 and 5.2 s on the three desk levels |
| 2 | Where the time went | `Ways.Steps` was called 2356 to 7747 times in a run for 500 to 700 floor leaves: every search made the steps of every leaf again. The longest frame had 3 searches and 1900 calls |
| 3 | The search with no call of `Steps` | Still 47 to 125 ms: `Tree.Stand` was called for each step only to read the middle of a leaf, and it looks at every box |
| 4 | The room of a `Search` | 30.6, 63.5 and 59.5 MB: 6 tables with a place for each leaf number and each of 8 parts, when a search touches 3000 to 4700 states |

The rule:

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The steps are kept | `Kept` (`Scripts/Core/Route/Kept.cs`) keeps the steps of a leaf, with their base costs, from search to search. With each step it keeps the number of the top of its target (13.27), and with the leaf its own top. The line, the doors, the give and the seed are put on the costs in `Search.feel`, at each search |
| 2 | When the tree learns | The steps of a leaf are made again only when the tree has a new box whose sides are within `NEAR_BOX` (7 m: `JUMP_MOST` and 2 m) of the place of the leaf, across and ahead. The others stay |
| 3 | The room | 8192 leaves and 65536 steps. When one of the two is full, all is put out and made again (`Emptied` counts it) |
| 4 | The line | The targets of the steps that are made, and the leaves that a new box put out, go in a line. `Kept.Warm(leaf, most)` makes the steps of the leaf and then of the leaves of the line, `most` of them at the most |
| 5 | The guide makes steps in every frame | `Guide.Next` calls `Warm` for 1 leaf (`WARM`) in every frame, so the steps are made while the body walks |
| 6 | The guide thinks | When the body is on the ground with no step to walk, the guide calls `Warm` from the leaf of the body for 4 leaves more (`THINK`). While the line is not empty it gives no button, `Thinking` is true and the reason is `G11` with the count of the line. So every leaf that a search from the body may get to is kept before the search, and the search calls `Ways.Steps` no more |
| 7 | The note | The note of the call is not put out while the guide thinks, so the first note of a run is still there when the plan is made |
| 8 | The tables of the search | The states of a search have 32768 places, found by a number made from the state; a place is free when it was not taken in this search. A search that needs more than 24576 ends with no way and `Search.Full` is true. The size does not grow with the tree |
| 9 | The middle of a leaf | `Tree.Middle(leaf)` gives the middle from the number alone, and the search uses it in the place of `Tree.Stand` |
| 10 | Zero garbage | All the tables are made with the search. No call makes memory |
| 11 | Not changed | The ways that are found: the 1027 tests of before pass with no change in what they look for. The tests of one call in `GuideMindTests` and `GuideFastTests` now call till the guide does not think (`GuideCalls.Plan`), and one test has more frames (600 for 120) |

The tests (`KeptTests.cs`, 9 tests, 85 ms together):

| No. | Case | What is looked for |
| --- | --- | --- |
| 1 | The steps of a leaf, two times | The second time the ways are not called, and the steps and the costs are the same |
| 2 | The tops | The top of the leaf and of each target is `Tree.TopKey` of it |
| 3 | The tree learns a box 20 m away, then a box 1 m away | The steps stay; then they are made again and are those of the ways |
| 4 | A room of 24 steps | All is put out, and the steps are still those of the ways |
| 5 | `Warm` with 2 | 2 calls of the ways or less; when the line is empty a search calls the ways no more |
| 6 | The steps and `Warm` after all is kept | 0 bytes of garbage |
| 7 | A search two times | The second calls the ways no more, and gives the same way |
| 8 | A new `Search` for the tree of `Level_3` | Under 4 MB |
| 9 | The guide on two floors | It thinks with no button, then it gives a way; the line is empty |

The long tests (`GuideLevelTests`): on `Level_2` and `Level_3`, while the guide walks and the tree learns, each second every leaf that is kept is set against the ways (26967 and 41477 leaves, all the same); the 8 runs of each level of 13.27 still get to Home by 3 ways or more.

The result on the desk, 8 runs a level, the same seeds:

| No. | Reading | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | The longest call of `Guide.Next`, before and after | 2.9 s and 0.041 s | 6.1 s and 0.110 s | 5.2 s and 0.056 s |
| 2 | The frames with a call over 0.020 s, of all the frames of the 8 runs | 4 of 24051 | 43 of 30634 | 89 of 34599 |
| 3 | A new `Search`, before and after | 30.6 and 2.5 MB | 63.5 and 2.5 MB | 59.5 and 2.5 MB |
| 4 | A search to Home with all kept (it was 0.36, 0.58 and 0.68 s) | 6 ms | 20 ms | 15 ms |
| 5 | A search of the whole level with all kept | 31 ms | 62 ms | 49 ms |
| 6 | Runs at Home, and the different ways | 8, and 6 | 8, and 5 | 8, and 4 |
| 7 | The mean seconds to Home, before and after | 23.1 and 25.1 | 26.2 and 31.9 | 30.4 and 36.0 |

Row 7 is the cost: the body is at rest while the guide thinks, 2 to 6 s in a run.

Tried and not taken: 8 leaves in a thinking frame (36 to 50 ms a frame on `Level_2` and `Level_3`); 3 leaves (one run of `Level_3` was not at Home in 90 s).

Still to do, with the numbers:

| No. | Point | Fact | The way |
| --- | --- | --- | --- |
| 1 | `Ways.Steps` is slow | 2 to 5 ms for a leaf on `Level_2` and `Level_3`, so 5 leaves are a frame, and the guide thinks for seconds | Make `Steps` quicker (the jumps are the cost); then more leaves in a frame |
| 2 | Some frames are still over 0.020 s | Up to 0.110 s: 3 to 7 searches in one frame, each 15 to 60 ms | One search in a frame; or the map of the tops, so that a search is of two tops only |
| 3 | The PC | Nothing of 13.23 to 13.28 has been run there | The runs on the PC come first |

### 13.29 The tests are one run under a minute (2026-12-19)

The master said on 2026-12-19: the slow tests go out, the whole of the tests is within 1 minute, and what the tests held is still held. So there is no group `Long` any more. What 13.26 to 13.28 say of that group, of its 4 minutes and of its command is old; `GuideLongTests` is now `GuideLevelTests`, in the run of every time.

| No. | The long test that went out | Time | What holds it now | Time |
| --- | --- | --- | --- | --- |
| 1 | 8 runs of the guide on each level: every run at Home, no fall, 3 ways or more | 20, 58 and 64 s | `Find_OnEachDeskLevel_WithEachSeed_GivesAWayToHome_AndTheSeedsTakeDifferentWays`: with all tops known, 12 seeds each give a way to Home, and they take 3 ways or more. And `Next_OnEachDeskLevel_SeeingOnly_GetsToHome_AndTheKeptStepsAreThoseOfTheWays`: one run of the guide on each level, with only what it has seen, to Home with no fall | 1 s a level; 3, 8 and 9 s |
| 2 | Each second of a run on `Level_2` and `Level_3`, every kept leaf set against the ways | 55 and 79 s | In the same one run of each level: at each frame in which the tree got a new box, one kept leaf in 3 is set against the ways (434, 532 and 570 leaves, all the same) | In the run of row 1 |
| 3 | Every jump of `Steps` walked on the desk body, with 0 looked for (red with 74) | 1, 2 and 3 s | The same walk, in the run of every time: `Walk_EveryJumpOfSteps_GetsToItsLanding_ButForTheKnownOnes`. The count may not go over the known 3, 22 and 16 (13.38.12); the aim is still 0 (13.26) | The same |

What is held less than before, said plainly: the guide is walked to Home by one seed a level and not by 8, and the kept steps are checked at the frames of a new box and not each second.

The time of the whole, 3 runs: the core tests 37 s (1045 pass, 3 set off), the convention tests 5 s. With the link chance at 0 the test of the 12 seeds is red on the three levels (1, 2 and 1 ways).

### 13.30 The trial panels of the planes are taken out (2026-12-19)

The master said on 2026-12-19: no panels that fill the planes in `Level_1` and `Level_2`; the only panels are those of the search of the NPC.

| No. | Point | Fact |
| --- | --- | --- |
| 1 | What was seen on the PC | `Level_1` and `Level_2` were played with nothing added (ask `20261219-083207-ea17`). In the two, the object `/PlanePanelPocSquares` was in the scene, and the picture of the game showed its squares on every top: green of 1 m, with blue and orange squares of 0.5 m and 0.25 m at the edges and round the boxes |
| 2 | Where they came from | `Runtime/PlanePanelPoc.cs`, the trial of 13.14 and 13.15. It put itself in every scene that had no `UnseenTint`, with no object in the scene |
| 3 | What is done | `Runtime/PlanePanelPoc.cs` is taken out. What 13.14, 13.15 and 13.18 say of `PlanePanelPoc` is old |
| 4 | What stays | `PlaneCells` and `WallCells`, which the panels of the NPC are made of (`Panels`, `UnseenTint`, 13.18): yellow for a cell in view, pale yellow for a cell that is only kept in mind. They are in a scene only when `UnseenTint` is put on an object |
| 5 | The check | The same play of `Level_1` and `Level_2` on the PC: no object `/PlanePanelPocSquares`, and no error in the console |

### 13.31 Long jumps, room round every flight, and a quicker look at the columns (2026-12-19)

The master said on 2026-12-19 that the ways of the three runs on the PC were much the same, and that on `Level_3` a person has 10 ways or more: for one, over the block at the right and from its top to the floor of Home with a jump. He was right. The search took the far end of a jump from the low speed of a run (3.3 m for each second), because the walk did not rule the speed at which the body goes up. The body gets over a much longer way just after the push of a run.

#### 13.31.1 The numbers before

| No. | Level | Joins of two tops in the search | Joins that the body can make | Ways of 7 moves or less: search | Ways of 7 moves or less: body |
| --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 54 | 109 | 103 | 6481 |
| 2 | `Level_2` | 43 | 73 | 154 | 2602 |
| 3 | `Level_3` | 61 | 100 | 22 | 876 |

The jump of the master, from the top of the block at the right (2.0, 3.5, 19.3) to the floor of Home, has a gap of 2.8 m and goes up 1.5 m. No step of the search made it.

#### 13.31.2 The rules

| No. | Part | Rule | Value |
| --- | --- | --- | --- |
| 1 | `Ways.Fast` | A jump is a long one when the low speed of a run does not get the body over it in the longest air time | `(length - JUMP_RUN) / LOW_SPEED > longest - AIR_ROOM` |
| 2 | `Ways` | A long jump is made after a run-up from rest, at the speed just after the push of a run | `FAST_RUN` 0.33 m, `FAST_OFF` 4.84 m for each second |
| 3 | `Ways` | The far end of the reach of a jump is that of a long jump | `((longest - AIR_ROOM) * FAST_OFF) + FAST_RUN` |
| 4 | `Ways` | A long jump needs a floor under its run-up, asked by the columns of 0.5 m | `FAST_RUN + EDGE_ROOM` |
| 5 | `Ways` | The button must give the air time that the flight needs | within `FAST_AIR` 0.02 s |
| 6 | `Ways` | The flight of a long jump is made sure of 5 times: in the middle, and with `FAST_LOW` 0.12 m under the feet at `FAST_ROOM` 0.3 m to the back, to the front and to the two sides | The room under the feet is not taken under the feet of the start, and not under the landing while the body comes down |
| 7 | `Ways` | The flight of a jump that is not long is made sure of at the two sides too | `SIDE_ROOM` 0.25 m, with the hold of the most speed |
| 8 | `Walk` | A long jump starts from rest only, and the body goes up when its speed is `LONG_SPEED` 4.8 or more (or after `LONG_LAST` 0.7 m) | So the run-up is the one of the plan |
| 9 | `Walk` | When the body goes up, the hold of the button is fixed from the way left and the speed, and the button is held for that time; run and up are held to the landing | Reason `W27` (`docs/npc_log_spec.md`) |
| 10 | `Tree.BoxesIn`, `Tree.FitsAmong` | The boxes that a flight may meet are taken one time for each jump; with none, every flight of the jump is clear | At most `NEAR_BOXES` 32, or every box is asked |
| 11 | `Tree.TopUnder`, `Ways` | A floor is on the top of a box, so a column is looked at by the tops of its boxes, from the highest down | The leaves between the tops are not asked |

#### 13.31.3 Why each rule (measured on the desk body, every jump of every floor leaf of the three desk levels)

| No. | State of the code | Long jumps that did not get to the landing |
| --- | --- | --- |
| 1 | Only the far end at the high speed, and the jump started at 4.8 or more | 907 of 14440 |
| 2 | With rule 9 (before, the walk let go of the button early, and with no push in the air the flight was up to 0.4 m lower than the plan) | 503 of 15185 |
| 3 | With the room of 0.3 m at the back, the front and the sides (the plan went a small way from the corners of boxes) | 0 of 11034, but 13 of the jumps up 1.5 m landed early, so these were kept out |
| 4 | With the room of 0.12 m under the feet (the body is up to 0.07 m lower than the plan when it goes up) | 0 of 11406, with the jumps up 1.5 m |

Tried and not taken: room flights at a pitch of 0.125 m (4 long jumps fell again); one flight of a wider body in place of the flights at the sides (the jumps up to a box from near it were lost).

With rule 8 and rule 7 the run of `Level_2` that sees only (13.29) fell no more: its fall was a jump that is not long, which went by the side of a box.

#### 13.31.4 The numbers after (desk)

| No. | Point | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | Jumps of `Steps` that do not get to the landing: before | 30 | 23 | 21 |
| 2 | The same, after (none of them a long jump) | 1 | 3 | 16 |
| 3 | Joins of two tops in the search: before to after | 54 to 59 | 43 to 44 | 61 to 66 |
| 4 | How much the ways of 12 seeds are the same (the order of the tops: the common part over the longer one, 1 for the same order), mean: before to after | 0.64 to 0.67 | 0.76 to 0.65 | 0.95 to 0.71 |
| 5 | Pairs of seeds with the same order, of 66: before to after | 6 to 6 | 11 to 7 | 45 to 6 |
| 6 | Seeds of 12 that go over the block at the right to the floor of Home | | | 0 before, 2 or more after (the test) |

Of the 20 jumps that are left, 6 fall past a landing with little room and 14 come to rest away from the landing. None is a long jump.

Rule 11 gives the same steps as the look at every leaf of the column, for every floor leaf of the three desk levels (1842 leaves, 0 different), in 21 to 30 percent less time. With rules 10 and 11, a thousand calls of `Steps` at the start of `Level_3` take under a second, as the test of the time asks. With the long jumps and without the two rules the same calls took about a quarter more than before, and the test did not go through. The time before and after was not measured side by side with the last code.

#### 13.31.5 The aim for different ways (the word of the master on 2026-12-19: fix a number and go for it)

| No. | Measure, of 3 runs on the PC with 3 seeds, for each level | Aim |
| --- | --- | --- |
| 1 | How much the order of the tops is the same (loops out, the measure of 13.31.4 row 4), mean of the 3 pairs | 0.75 or less |
| 2 | Pairs with the same order | 0 |
| 3 | Home and falls | 3 of 3, and 0 |
| 4 | Mean seconds | within 1.3 times the quickest way |
| 5 | Jumps of `Steps` that do not get to the landing | not more than before |

Row 2 is not yet got on the desk (6 or 7 pairs of 66 are the same), and no row is yet measured on the PC with this code. No level is kept out of the aim.

#### 13.31.6 Tests

`LongJumpTests` (8: the 6 of the long jump, the room at the sides with a post near the flight, and the start from rest), `TreeReachTests` (5 new: `BoxesIn`, `FitsAmong` and `TopUnder`), `GuideLevelTests`: the known bad jumps are 1, 3 and 16 with no long one, and some of 12 seeds go over the block at the right of desk level 3 with a long jump to the floor of Home. `WaysTests`: a gap of five has no jump (a gap of four now has a long one). `WalkCapTests`: the jump of the cap tests is one that is not long.

Each of the three rules that had no test of its own at first (11, 7 and 8) now has one, and each test was seen to fail with its rule taken out: `TopUnder` that gives no top, `SIDE_ROOM` of 0, and no wait for rest.

One test is not as the rule of new tests asks (100 ms at most, and its own data): `Find_OnDeskLevelThree_WithSomeSeeds_GoesOverTheBlockAtTheRight_WithALongJumpToTheFloorOfHome` takes about a second and uses the boxes of desk level 3. It is kept so, as the level tests of 13.29 are: what it makes sure of is a thing of that level, the way that the master named.

#### 13.31.7 The runs on the PC (2026-12-19, modio `afd333e`, 3 runs for each of two levels)

| No. | Run | End | Seconds | Falls | Tops in order (named by place, loops out) | Long jumps |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `Level_3` 1 | clear | 48.5 | 0 | 3>6>9>11>12>15>21 | 4 |
| 2 | `Level_3` 2 | clear | 25.4 | 0 | 3>6>9>11>12>15>21 | 3 |
| 3 | `Level_3` 3 | clear | 28.9 | 0 | 3>1>6>9>11>12>15>21 | 5 |
| 4 | `Level_2` 1 | clear | 23.3 | 0 | 3>8>14>13>17>20 | 0 |
| 5 | `Level_2` 2 | clear | 47.6 | 0 | 3>6>11>10>13>17>20 (after 3>1>3) | 3 |
| 6 | `Level_2` 3 | clear | 44.4 | 0 | 3>8>14>13>17>20 (after 3>6>11>6>3) | 3 |

| No. | Measure of 13.31.5 | Aim | `Level_3` | `Level_2` |
| --- | --- | --- | --- | --- |
| 1 | How much the order is the same, mean | 0.75 or less | 0.92 (before 0.75): not got | 0.71 (before 0.89): got |
| 2 | Pairs with the same order | 0 | 1: not got | 1: not got |
| 3 | Home and falls | 3 of 3, and 0 | got | got |
| 4 | Mean seconds | within 1.3 times the quickest way | 34.3 (before 47.3): not judged | 38.4 (before 29.9): not judged |

What this says, and what it does not:

+ The long jumps are in use on the PC (reason `W27` is in every log but one) and no run fell.
+ The aim is not got. On `Level_3` the three runs went the same way but for one top, and the way over the block at the right to the floor of Home was not taken in these runs.
+ `Level_2` was slower because two runs went one way and came back.
+ Not done: `Level_1` on the PC; the quickest way for row 4; how many long jumps came to rest away from the landing; the speed and the run-up of a long jump on the PC against 4.84 and 0.33; why the seconds of the result (48.5) and the sum of the log (43.7) are not the same; more than 3 runs.
+ The cause that the master named on 2026-12-19: the way is the one of least price, so every NPC goes for the same one. The mind gives only a seed and two doors that start in the middle for every NPC (`Cost.Of`: fear for a jump and a drop, fatigue for a climb), and the mind on the PC is `SharedMind` of modio, not the mind of animo. The next spec is to be on this.

### 13.32 Why the ways are the same: the measures of 2026-12-19, and a trial of another head

After 13.31 the master said that the price itself is the cause: when the best way is known from the start, the NPC goes to it. He asked how the world does this, and how a person takes different ways. This part keeps what was measured. No code of the repository was changed for it; the trial code is not in the repository.

#### 13.32.1 The runs on the PC with `Level_1` (modio `d13c05e`, the same code as `afd333e` for the game)

| No. | Run | End | Seconds | Falls | Tops in order (named by place, loops out) | Long jumps |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` 1 | clear | 20.9 | 0 | 3>10>14>17>20 | 4 |
| 2 | `Level_1` 2 | clear | 42.1 | 0 | 3>6>9>13>16>17>20 | 1 |
| 3 | `Level_1` 3 | clear | 22.0 | 0 | 3>8>14>17>20 | 1 |

| No. | Measure of 13.31.5, 3 runs on the PC | Aim | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- | --- |
| 1 | How much the order is the same, mean | 0.75 or less | 0.55 | 0.71 | 0.92 |
| 2 | Pairs with the same order | 0 | 0 | 1 | 1 |
| 3 | Home and falls | 3 of 3, and 0 | got | got | got |
| 4 | Mean seconds of the log over those of the quickest of the 3 runs | 1.3 or less | 1.50 | 1.81 | 1.42 |

Row 4 uses the quickest of the 3 runs in place of the quickest way, which is not measured.

The long jumps on the PC: 21 in the 9 runs, with no fall. The speed when the body went up was 4.93 m for each second for 18 of them (the desk body: 4.84), and 4.81, 4.16 and 4.13 for the other 3. The run-up and the long jumps that came to rest away from the landing are still not measured.

#### 13.32.2 The present head on the desk, seeing only (12 seeds for each level; every run got to Home with no fall)

How much the order of the tops is the same, mean of 66 pairs (the second number: pairs with the same order):

| No. | State | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | No chance on the prices (the seed of the search is 0), doors of 4 kinds | 0.83 (22) | 0.89 (45) | 0.82 (19) |
| 2 | The chance on a step from one top to another up to 15 | 0.66 (7) | 0.77 (14) | 0.76 (7) |
| 3 | Up to 30: the code as it is | 0.58 (6) | 0.69 (5) | 0.77 (10) |
| 4 | Up to 60 | 0.57 (4) | 0.68 (3) | 0.75 (7) |
| 5 | Doors of 12 kinds, 3 times as strong (`Cost.MOST_RISE` 3), with the chance of row 3 | 0.61 (4) | 0.74 (7) | 0.74 (10) |
| 6 | As row 5, with no chance on the prices | 0.84 (24) | 0.80 (14) | 0.82 (17) |

The mean seconds in which the body was not waiting for the guide to think were 22 to 29 in rows 2 to 4.

What the table says:

+ Almost every difference between the ways comes from the chance on the prices (rows 1 and 3).
+ The doors of the mind (fear on every jump and drop, fatigue on every climb) do almost nothing, even with 12 kinds and 3 times the strength (rows 1 and 6): one factor on every jump does not change which way is the least.
+ More chance than now gives no more difference (rows 3 and 4). About 0.75 on `Level_3` is the end of what this head gives.

#### 13.32.3 A trial of another head: the choice of the next top at each place

The reading of the day said that a person does not work out the least way: most take a way that is near the best and not the best, a person on foot goes for the way that points at the goal, and the first part that goes straight is liked. So a head was tried that, each time the body is at rest on a top, takes every top that the steps of the leaves of that top go to, gives each a number (the angle to Home when Home is seen, the turn from the heading, the cost of the step, the rise, and how many times the top was stood on, each with a weight from the seed), and goes to the best. The legs were the present guide, sent to the landing. A second form gave each NPC its own liking for each top, from the seed.

| No. | Liking for a top, up to | `Level_1` | `Level_2` | `Level_3` | Home, of 36 | Falls |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | None | 0.94 | 0.83 | 0.89 | 35 | 0 |
| 2 | 4 | 0.84 | 0.67 | 0.88 | 34 | 0 |
| 3 | 8 | 0.86 | 0.69 | 0.89 | 34 | 1 |
| 4 | 16 | 0.88 | 0.68 | 0.88 | 31 | 3 |

The mean seconds of moving were 25 to 38.

How many tops the trial head had to take from at a choice (rows 3 and 4, 72 runs):

| No. | Level | Choices | Mean number of tops | Choices with one top or none | At the first top |
| --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 267 | 5.9 | 0 | 5 |
| 2 | `Level_2` | 282 | 6.6 | 0 | 5 |
| 3 | `Level_3` | 317 | 5.3 | 0 | 3 |

What this says:

+ There is more than one top to go to at every choice. But see 13.34.4: the tops of this table are parts of a floor, not boxes, so this does not say that the ground gives more than one way.
+ The trial head is under the present head at every strength: the ways are more the same, the runs take longer, and with a strong liking some runs fall or do not get to Home.
+ So these measures give no ground to make the head again for the sake of different ways.
+ One thing the trial head did: with no liking, 9 of its 12 runs of `Level_3` went by the way that the master named (the floor at the right, the block, the floor of Home). The present head took it in 2 of 12. The angle to Home sends the NPC that way.

What it does not say:

+ The trial was made in one night, with weights that were set one time and legs from the present guide. It is not a judge of every head of this kind.
+ Only the ways, the seconds, Home and the falls were measured. The time of thinking of the present head (4.6 to 13.7 seconds of a run on the PC) and how much the moves are like those of a person were not.

#### 13.32.4 The measure itself

The order is that of the boxes stood on. The floor of the start and the floor of Home are in every run, so two ways of 7 tops are 0.29 the same at the least; 0.75 is 5 tops or a little more of 7 in common. With 3 to 10 pairs of 66 the same on the desk, 3 runs have one pair the same quite often, so row 2 of 13.31.5 (no pair the same) is not an aim that this head gets to.

#### 13.32.5 What the master said, and what is open

The master said on 2026-12-19 to make the head of modio again, because a bad line does not get good by more work on it. The measures of 13.32.3 came after that word and do not back it for the sake of different ways. The plan is to be made with him on these numbers. Open: the time of thinking and the look of the moves as grounds for a new head; the aim of 13.31.5 (rows 2 and 4); the mind of animo in place of `SharedMind` on the PC; more than 3 runs for each level on the PC.

### 13.33 Two heads in one: the measures of the later part of 2026-12-19

After 13.32 the master asked for a mix of the two heads. He said no to a mix by the NPC (one head for some NPCs, the other head for the rest). Then he said that the head of a person thinks of many things. This part keeps what was measured for these. No code of the repository was changed for it; the trial code is not in the repository.

#### 13.33.1 The runs of 13.32 put together (no new run)

The 12 runs of the present head and the 12 runs of the trial head with no liking, by how much the order of the tops is the same:

| No. | Runs | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- |
| 1 | The present head, 12 | 0.58 | 0.69 | 0.77 |
| 2 | The trial head, 12 | 0.94 | 0.83 | 0.89 |
| 3 | One run of each head | 0.64 | 0.70 | 0.64 |
| 4 | 6 of each head | 0.70 | 0.69 | 0.72 |

Two runs with different heads are the least the same. This is the mix by the NPC, which the master does not take.

#### 13.33.2 The angle to Home in the price of the present head

A step from one top to another was made to cost more by a number times the angle between its line and the line to Home, over 180, when Home is seen. The number was the same for every NPC. 12 seeds for each level; every run got to Home with no fall.

| No. | The number | `Level_1` | `Level_2` | `Level_3` | Runs of `Level_3` by the way of the master, of 12 |
| --- | --- | --- | --- | --- | --- |
| 1 | 0 | 0.58 | 0.69 | 0.77 | 2 |
| 2 | 5 | 0.58 | 0.68 | 0.77 | 2 |
| 3 | 10 | 0.58 | 0.68 | 0.79 | 2 |
| 4 | 20 | 0.60 | 0.72 | 0.79 | 2 |

It does nothing: the ways are as much the same, and the 2 runs that go by the way of the master are those of the same 2 seeds at every number. So what the trial head did in 13.32.3 does not come from the angle by itself. It comes from the angle and the choice of only the next top at each place, the two together.

#### 13.33.3 One head that changes its way of thinking

A head was tried that, each time the body is at rest on a new top, takes one of three ways of thinking from the mind of the NPC (the stub mind: fear, fatigue and curiosity, which go up and down in a run):

| No. | Way of thinking | What it does | When it is taken more |
| --- | --- | --- | --- |
| 1 | To be quick | The present head: the way of least price | With more fatigue |
| 2 | To go for Home | The next top by the angle to Home (the trial head of 13.32.3) | When Home is seen, with less fear |
| 3 | To go and see | The next top that was not stood on, and a higher one | With more curiosity, and before Home is seen |

The numbers by which the mind takes one of the three were put in by hand, in two forms.

| No. | Head | `Level_1` | `Level_2` | `Level_3` | By the way of the master, of 12 | Falls | Not at Home |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | The present head | 0.58 | 0.69 | 0.77 | 2 | 0 | 0 |
| 2 | Form A, more to be quick | 0.63 | 0.68 | 0.84 | 0 | 3 | 2 |
| 3 | Form B, more to go for Home | 0.96 | 0.68 | 0.79 | 7 | 0 | 1 |

The mean seconds of moving: 23.0, 22.8 and 28.2 for the present head, and 33.4, 21.2 and 27.2 for form B.

What this says:

+ On `Level_3`, form B has the ways as different as the present head (0.79 and 0.77, 6 different ways), takes the way of the master in 7 of 12 runs, and has no fall. It is the first set of runs with the two things together.
+ On `Level_1`, form B has almost one way for all: to go for Home was taken 104 times of 184.
+ Form A took to be quick 100 times of 112 on `Level_3`, so it went as the present head does, and 3 of its runs fell.
+ So what makes the head good or bad is the rule by which a way of thinking is taken at each place. That rule was not designed here. It is the work of the mind, which is animo in a true game (`IMind.Behavior`, which the guide does not use now).

What it does not say:

+ No set of numbers is over the present head on all three levels.
+ Why form A fell 3 times, and why some runs did not get to Home, is not known. The trial makes new legs at each change, and that may be the cause.
+ The time of thinking was not measured.

#### 13.33.4 What comes next

The master said GO on 2026-12-19 to keep these measures. The next thing is a spec of how the mind takes a way of thinking, with the wants of animo, and a search on the desk for a rule that holds on all three levels: the order 0.75 or less the same, the way of the master taken, and no fall. No code is to be written before that spec is fixed by the master.

### 13.34 Where the ways are the same: the last measures of 2026-12-19, and the end of the work of the day

The master said to stop the use of animo for this and to get different ways with modio by itself, and then to stop and to keep what was made sure of. This part keeps it. The code of the repository is as it was at 13.31; no trial of 13.32 to 13.34 is in it.

#### 13.34.1 Home is seen late

The present head, seeing only, 12 seeds for each level:

| No. | Level | Home is first seen at (mean seconds) | Of a run of (mean seconds) | Part of the run | Boxes stood on before, of all of the run |
| --- | --- | --- | --- | --- | --- |
| 1 | `Level_1` | 13.6 | 25.0 | 51 percent | 2.2 of 5.8 |
| 2 | `Level_2` | 14.4 | 27.8 | 51 percent | 2.6 of 6.3 |
| 3 | `Level_3` | 20.8 | 34.4 | 56 percent | 2.8 of 5.9 |

Before Home is seen the NPC goes to edges to see more; a way to Home is only taken after. On `Level_3` all 12 runs go from the floor of the start to the same floor at the left (boxes 13 and 8 of the desk level), and in the first 12.5 seconds most of them are still on the floor of the start. So the first half of a run is the same for every NPC, and that is where the ways are the same.

#### 13.34.2 A way taken by the seed after Home is seen

A trial: when Home is seen, the ways over the boxes from the box of the body to the box of Home are listed (9 boxes at most), those of more than 1.5 times the least cost and those more than 0.8 the same as one that is kept are put out, one of the rest is taken by the seed, and the search is made to keep to its boxes.

| No. | Level | Ways in the list at the first choice | How much the order is the same | Home, of 12 |
| --- | --- | --- | --- | --- |
| 1 | `Level_1` | 1 | 0.92 | 12 |
| 2 | `Level_2` | 5 | 0.82 | 12 |
| 3 | `Level_3` | 8 | 0.85 | 12 |

On `Level_3` the 8 ways have the way of the master in them, and 3 of 12 runs took it. But the runs are more the same than with the present head (0.58, 0.69 and 0.77), because the trial has no chance on the prices and the first half is the same.

#### 13.34.3 A liking for a direction when an edge is taken

The master said to make it, not to measure first. It was made with tests first (4 tests; one of them was seen to fail on a stub): the score of an edge is the cost of the way to it and up to 10 seconds more by a chance from the seed and the part of the circle, of 8, that the edge is in from the body. All the core tests went through. Its effect was then measured:

| No. | Measure | Before | After |
| --- | --- | --- | --- |
| 1 | `Level_1` | 0.58 | 0.58 |
| 2 | `Level_2` | 0.69 | 0.70 |
| 3 | `Level_3` | 0.77 | 0.76 |
| 4 | Runs of `Level_3` by the way of the master, of 12 | 2 | 2 |

No effect, so it was not put in the repository. Two causes were seen. It is used only by an NPC whose habit for an edge is the nearest one, and the habit is one of 5 by the seed: 1 NPC of the 12. And on `Level_3` every NPC goes out of the floor of the start by the same floor, with any first move.

#### 13.34.4 A number that was wrong

In 13.32.3 the table of how many tops the trial head had to take from (5.9, 6.6 and 5.3) is in the numbers of `Tree.TopKey`. One floor has more than one of these numbers (the floor of Home of desk level 3 has 6 or more), so they are parts of a floor and not boxes. The table does not say that an NPC has 5 or 6 boxes to go to. The joins of two tops of 13.31.1 and 13.31.4 (54 to 59, 43 to 44 and 61 to 66) and the mix by parts of 13.33.1 were counted the same way; they are not put right here. The order of the tops that is the measure of the ways (13.31.4 row 4 and all the tables like it) is by boxes and is right.

#### 13.34.5 What is made sure of, and what is not

Made sure of:

+ The long jumps and the room round a flight (13.31) are good on the PC: 9 runs, no fall.
+ The differences of the ways come from the chance on the prices; more of it gives no more.
+ Nothing that was tried on the second half of a run made the ways more different on all three levels: the doors of the mind, a head that takes the next top at each place, the angle to Home in the price, a head that changes its way of thinking, a way taken by the seed.
+ The ways are the same in the first half of a run, before Home is seen.

Not made sure of:

+ Why no NPC goes out of the floor of the start of `Level_3` by the blocks at the right, which is the way the master named.
+ If the ways are different when Home is known from the start (a run of this was stopped before its end).
+ If the PC gives the numbers of the desk: the PC has 3 runs for each level.

### 13.35 The measures of the aim a second time on the PC, and the logs that are kept

The master said to play every level 3 times with the code as it is and to measure the aim of 13.31.5, and to keep the logs so that the measures are able to be made again. The code of the search and of the walk is that of 13.31 (`5b9ab6c`).

| No. | Measure of 13.31.5 | Aim | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- | --- |
| 1 | How much the order is the same, mean of the 3 pairs | 0.75 or less | 0.67 (the first time 0.55): got | 0.78 (0.71): not got | 0.90 (0.92): not got |
| 2 | Pairs with the same order | 0 | 0 (0): got | 0 (1): got | 1 (1): not got |
| 3 | Home and falls | 3 of 3, and 0 | got | got | got |
| 4 | Mean seconds over the quickest, by the sum of the log | 1.3 or less | 1.71 (1.50): not got | 1.36 (1.81): not got | 1.63 (1.42): not got |

What this says, and what it does not:

+ No level gets all the rows. With the same code the first row moves by about 0.1 from one group of 3 runs to the other, so 3 runs do not fix it; `Level_3` is far from the aim the two times.
+ On `Level_3` every run of the two groups goes from the floor of the start to the floor at the left. No run stood on the block at the right (box 14 by place), so the way that the master named was not taken in 6 runs.
+ On `Level_2` the last three boxes are the same in every run of the two groups.
+ A slow run is slow by the time at rest for thought and for looking (reasons `W06`, `W13` and `G11`), not by a longer way: 36 of the 44 seconds of the first run of `Level_1`.
+ 23 long jumps in the 9 runs, no fall.
+ Row 5 (the jumps of `Steps` that do not get to the landing) is a count of the desk and was not measured on the PC; the code is not changed, so it is 1, 3 and 16 as before.
+ In the first table of the first time (13.31.7) row 4 was not judged; the numbers here for it are made from the kept logs.

The logs are kept in the repository, with one page for each group that names the runs and how the numbers are made:

| No. | Place | What is in it |
| --- | --- | --- |
| 1 | `Measures~/2026-12-19_1/` | The 9 logs of the first time (13.31.7 and `Level_1` of the same day) |
| 2 | `Measures~/2026-12-19_2/` | The 9 logs of this time |

The name of the folder ends in `~` so that Unity does not take it in. A log is as the PC made it; each was sent with its SHA-256 and was the same here. The 18 logs are 13.6 MB. The master said they may be taken out later.

### 13.36 The panels under the way that was taken, in orange

The master said on 2026-12-19 that the seen panels are yellow, and that the panel that was taken and the panels of the way to it are to be orange. It is for the one who looks only; the NPC never reads it.

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The way | The way that the guide took last, all of it: the leaves of its steps. The last one is where the way ends (Home, or the edge that was taken). `Guide.WayPlaces` puts the middle of each leaf and the height of its floor into an array that is made once; with more leaves than room, the last ones are kept. Before a way is taken it gives 0. |
| 2 | The panels | `Panels.MarkWay` marks a top square when a place of the way is over its cell (the square and its margin) and the square is not more than 0.1 m over the floor of the place (`WAY_OVER`). A side square is never marked. A new mark takes the old ones off, and squares that are made again have no mark. `Panels.OnWay` reads the mark. |
| 3 | The view | `UnseenTint` draws the marked squares as a third set, orange (1, 0.45, 0) with 0.75 for the fourth number, after the two yellow ones. A marked square is not drawn in yellow. `CellWalkEdge.RefreshWay` makes the marks every 6 frames, after `RefreshView`. |
| 4 | Memory | No memory is taken by the two methods of the core (tests). The set of squares of the view is made as the two yellow ones are. |

Tests: `PanelsTests` (5 new: no place, a place over one cell, another height and a new mark, a side square and squares made again, no memory) and `GuideTests` (1 new: no place before a way, the places are on the floor and end at Home, no memory, the last ones when the room is small). Each rule of row 2 was taken out once and a test failed. `UnseenTint` has no desk test; it was read by the compiler on the desk with stand-ins for the parts of Unity, and it is to be seen on the PC.

Not yet seen on the PC: the build, and the look of the orange in a run.

### 13.37 What the master saw with the orange panels (2026-12-19)

The orange of 13.36 was seen by the master on the PC in a run of `Level_3`. The words of the master on what he saw:

+ The points that the way is made to are too far from the body.
+ So the NPC does not use what is near: for example, the top of a block that is near.

This is the word of the master on what he saw. It is not yet checked against the code and the logs; no cause is named here and nothing is changed for it. What is to be looked at when the master says: how far the places are that the search and the guide take as the end of a way (the leaf of the edge or of Home that is wanted), and if a near top is left out of the ways because of that.

### 13.38 Near tops as stops on the way: the design (no code yet)

The master said on 2026-12-19: put the top of a near box into the choice of the way as a stop on the way, design it first, look for what is made already, and keep the data of the measure so that the change can be judged against it. (That measure was made with the body on the desk, and is taken out; 11.6.)

#### 13.38.1 What the measure said

| No. | Stage | End of the way, the middle one | Near boxes that the way stands on |
| --- | --- | --- | --- |
| 1 | Before Home is seen | 1.5 to 1.9 m from the body | 0 to 3 percent |
| 2 | After Home is seen | 16 to 20 m from the body | 4 to 15 percent |

After Home is seen the end of the way is far, and a way is long (9 to 17 leaves), and the guide plans again only 1 or 2 times in a run (13.37 is right about this). Before Home is seen the end of the way is near, but it is a place of an edge on a floor, and the near boxes are not used. The near box in this measure is a measure of its own: from 3 m under to 1.5 m over the feet, so it holds low boxes that a way is not to go down to; the percents are low for that too.

#### 13.38.2 What is made already, and where the change would meet it

| No. | Part | What it does now | Meets the change |
| --- | --- | --- | --- |
| 1 | `Tops` (rule H, `docs/route_points_spec.md` Rule H) | The nearest seen top that is 0.5 m or more over the stand of the body, not stood in, and that the way to it has a climb step. The way to it takes the place of the way to Home (`Guide`, `Tops.Trip`) or is the edge to go to (`Edges.edgeFind`, `Tops.Find`). The guide plans again at its end. Only when Curiosity is more than Fatigue; a climb takes 0.25 off Curiosity and puts 0.1 on Fatigue. | The same thing: a near top as a stop, and a new plan at the stop. This is the part to use. |
| 2 | `Guide.tripToEdge` (rule G) | With a way to Home, the way to an edge takes its place, by the habit `GoalWay` of the seed, at most 2 times in a run (`GoalWay.MOST_TRIPS`). | A stop of another kind (an edge). Not to be changed. |
| 3 | `Edges.PickEdge`, `edgeFind` | Before Home is seen, the edge to go to, by the habit `EdgeWay` of the seed. A wanted top comes first. | The place where a top is taken before Home is seen already. |
| 4 | `Search.Nearest`, `Search.Best`, `IGoal`, `TopGoal` | The search for the least cost to a goal that is a set of leaves. | `TopGoal` is the goal to widen. No new search is needed. |

In the 18 logs kept in `Measures~/2026-12-19_1/` and `_2/` the wish of the guide was `top` in 90 of 665 changes of the wish (14 percent), `edge` in 158, `trip` in 119 and `home` in 274. So rule H is used. What it does not do is below.

#### 13.38.3 What rule H does not cover, in the words of what the master saw

| No. | Gap | Where in the code |
| --- | --- | --- |
| 1 | A top at the height of the stand, or lower, is never a goal: a top must be 0.5 m over it (`TopWay.CLIMB_VIEW`). | `TopGoal.IsGoal` |
| 2 | A top that is reached by a jump and not by a climb step is put out. | `Tops.Find`, the loop for `CellMove.Climb` |
| 3 | Only the nearest top by cost is taken: no choice, so the seed does not make two NPCs take two tops. | `Search.Nearest` in `Tops.Find` |
| 4 | The want ends soon: Curiosity is 0.3 to 0.7 at the start and falls by 0.25 for each climb. | `TopWay.Wants`, rule H row 4 |
| 5 | No range: the nearest top may be far; a near top that is lower in cost order is not put first by its being near. | `Tops.Find` |

Not checked yet, and to be measured before the numbers below are fixed: how many of the near boxes of the measure are 0.5 m or more over the stand (that rule H can take) and how many are level or lower; how many NPCs have the want at the start.

#### 13.38.4 The design: widen the goal of `Tops`, in two steps

One recommendation. No new class and no new search: the change is in `TopGoal` and in how `Tops.Find` takes a top, and the way is used as rule H uses it now (it takes the place of the way, the guide plans again at the stop).

Step 1, the goal. A near top is a floor leaf that is seen, not stood in, not done and not blocked (as now), and:

| No. | Rule | Value |
| --- | --- | --- |
| 1 | Near: across and ahead, from the body to the leaf | at most `NEAR_TOP` m: a first guess of 6 m, to be set against `Kept.NEAR_BOX` (a jump and 2 m; read what it is for before it is used) |
| 2 | Height | from `DROP_TOP` under to `CLIMB_TOP` over the stand of the body: the first guess is that a top is any near top that the search can reach with the steps it has (climb, jump, drop), so that no new limit is made; a top of the same top number as the body (`Tree.TopKey`) is not a stop |
| 3 | The step | the way to it may have any step; the rule of the climb step is taken out |
| 4 | The want | not changed in step 1: Curiosity more than Fatigue |

Step 2 (the master gave the go on 2026-12-19): the stop is not the nearest every time but one of the near tops, taken by the seed. The rule is in 13.38.8. Step 1 gave more stops but the same stop for every seed (13.38.8), so the pick is the root of the change.

#### 13.38.5 Decision table and edge cases (the tests to write first)

| No. | Case | Result |
| --- | --- | --- |
| 1 | No near top that is seen | `Find` is false; the guide goes on as now |
| 2 | One near top, level with the body, a jump away | it is the stop (today it is put out) |
| 3 | A near top that is lower, by a drop | it is a stop only when the search reaches it; no new drop limit is made |
| 4 | A near top that is the same top number as the body | not a stop |
| 5 | A top that was stood in, done or blocked | not a stop (as now) |
| 6 | The way to the top fails | the top leaf is blocked for the run (`Tops.Fail`, as now) |
| 7 | The want does not hold | no top is taken; the way to Home or to the edge as now |
| 8 | Home is seen and the way to Home is short and a near top is off the line | the top may be taken: a stop is not a way to Home; the guide plans again at the stop and Home is still the end. A limit of stops in a run is not made (as in rule H); the mind ends the want |
| 9 | A near top is far over the reach of the body | the search does not reach it; no stop |
| 10 | Same mind, same seed, same level | same stop (rule D of rule H row 9) |
| 11 | The memory | no memory is taken by `Find` (a test of the bytes) |

#### 13.38.6 How the change is judged

The measure of 13.31.5 (4 rows) on the PC with 3 runs for each level. The aims that were set on a measure with the body on the desk are taken out with it (11.6).

Not decided, for the master: the values of `NEAR_TOP` (6 m), and whether step 2 is to be made.

#### 13.38.7 The second measure

Taken out: it was made with a body on the desk (11.6).

#### 13.38.8 Step 2: the stop is taken by the seed

What step 1 gave (desk, 12 seeds, 2026-12-19): the plans after Home is seen went from 16 to 38 (`Level_1`) and from 24 to 54 (`Level_2`), but the plans whose way stands over a near box did not go up (Home not seen: 2, 2 and 5 percent; aims 48, 42 and 41). The cause: `Search.Nearest` stops at the first goal by cost, so the stop is a function of the map and the place of the body and not of the seed. A big floor next to the body is found before a block, in every run.

The change: collect the near tops, and take one by the seed.

| No. | Rule | Value |
| --- | --- | --- |
| 1 | Collect | A new way in `Search` (the name is made when the test is written) goes on after the first goal, by cost, until the cost is more than `BAND` times the cost of the first goal, and puts the first goal leaf of each top (by top number; the many leaves of one floor count once) in a fixed list of `NEAR_MOST` leaves; the rest are not taken |
| 2 | `BAND` | A first guess of 2; not judged on the PC |
| 3 | `NEAR_MOST` | 16, a fixed list made once, so that no garbage is made |
| 4 | Pick | `Chance.Unit(seed, leaf of the body, number of stops so far)` over the number of leaves in the list; the same weight for a floor and for a block |
| 5 | Way | The way to the leaf that is picked is made by `Search.Find` as now; `Trip` and `Edges` use it as now |
| 6 | No seed | The mind has no seed (seed 0): the first leaf of the list, which is the nearest, as step 1 |

The risk that is known: 13.34.2 took a way over boxes by the seed after Home was seen, and the runs were more the same (0.82 to 0.92), because the first half of the run did not change and the prices had no chance. Here the pick is on the tops before and after Home is seen, and it is made on the first stop too; the runs on the PC say if it holds.

#### 13.38.9 Decision table for step 2 (the tests to write first)

| No. | Case | Result |
| --- | --- | --- |
| 1 | One near top only (it may have many leaves) | it is the stop top for every seed |
| 2 | Two near tops, the cost of the second is within `BAND` times the first | two different seeds can give the two different stops; every top in the list is a stop for some seed |
| 3 | A near top whose cost is more than `BAND` times the first | it is never the stop |
| 4 | More near tops than `NEAR_MOST` | the first `NEAR_MOST` by cost are in the list; no error |
| 5 | The same seed, the same level, the same number of stops | the same stop |
| 6 | The same seed, the number of stops one more | the stop may differ (the pick moves with the number) |
| 7 | Seed 0 | the nearest top, as step 1 |
| 8 | A top stood in, done or blocked | not in the list (as step 1) |
| 9 | A top of the same top number as the body | not in the list (as step 1) |
| 10 | The way to the leaf that is picked fails | the leaf is blocked (`Tops.Fail`) and the next call can pick another |
| 11 | The memory | no memory is taken after the first calls (a test of the bytes) |

#### 13.38.10 The floor on small tops: the cut of the tree (found on 2026-12-19)

What was found. At the first way of a run, the blocks next to the start are not stops, though they are seen, because the tree has no floor leaf on the top of many of them. A test of 16 points on the top of a block of 1 m, `Level_1` box 16 (across -1.5 to -0.5): 0 of 16 points are on a floor leaf, in the known tree and in the true tree; the same block moved 0.5 m across (to -0.5) has 16 of 16; moved to -1.25 it has 0 of 16. Over all the boxes of the desk levels, the boxes with no floor leaf on the top are 5 of 22 (`Level_1`), 8 of 22 (`Level_2`) and 7 of 22 (`Level_3`), all of them small blocks (1 m or 0.5 m across).

Why. The tree is cut by the boxes (`Tree.cut`): a cell that a box meets is cut into 8 children, down to 3 levels (1 m, 0.5 m, 0.25 m). The air over the top of a box meets no box, so the leaf over a top is never cut. When the block is not on the lines of 1 m, that leaf is only partly on the top, and 13.2 asks that the area round the middle of a floor leaf is wholly on tops. So there is no floor and no way onto the block. A top that is less than 0.5 m across has no floor either, because of `INSET`.

The change (the master's word of 2026-12-19: a way must go on to the top of a cube of 0.25 m).

| No. | Rule | Value |
| --- | --- | --- |
| 1 | The layer over the top | When a box is put in, the leaves that touch its top face from above, over the size of the top, are cut as the leaves that the box meets are cut |
| 2 | The least leaf | 0.25 m (the `LEAST` of 13.2, which is already the step of the test of the floor); the layer is one leaf of 0.25 m high over the top, cut by the sides of each box |
| 3 | Where | Only for the leaves over the edge of a top that is not on the lines of 1 m of the leaf above it; a top that is on the lines of 1 m has the same leaves as now |
| 4 | The test of the floor | Not changed (13.2), with one exception that the master decided on 2026-12-19: for a top that is less than 0.5 m across (across or ahead), the rule `INSET` (the middle 0.25 m or more in from the edge of the top) is 0, and the body stands in the middle of the top; so a cube of 0.25 m has a floor. A top of 0.5 m or more keeps `INSET` |
| 5 | The memory | The pool of nodes (`most_nodes`) is used more: the number of nodes is measured for the 3 desk levels, and the pool is set from the number |
| 6 | Garbage | None, as now |

#### 13.38.11 Decision table for the cut (the tests to write first)

| No. | Case | Result |
| --- | --- | --- |
| 1 | A block of 1 m, not on the lines of 1 m (`Level_1` box 16) | its top is covered by floor leaves (16 of 16 points) |
| 2 | The same block moved 0.25 m off the lines | floor leaves on the top, from 0.25 m in from the edge, at least 2 leaves |
| 3 | A block of 1 m on the lines of 1 m | the leaves are the same as before the change (the same count) |
| 4 | A block of 0.5 m, not on the lines of 1 m (`Level_2` box 18) | floor leaves on its top |
| 5 | A block with its top at 0.25 or 0.75 over the base floor | a leaf whose bottom is on the top, and a floor there |
| 6 | A cube of 0.25 m | a floor leaf of 0.25 m on the top, with the place to stand in the middle of the top (row 4 of 13.38.10) |
| 6a | A top 0.5 m across and a top 0.75 m across | `INSET` keeps: the leaf of 0.25 m whose middle is less than 0.25 m in from the edge is no floor, as now; so the two blocks of 0.5 m off the lines (`Level_2` box 18, `Level_3` box 3) still have no floor (not decided: `INSET` 0 for tops of 0.5 m too) |
| 7 | Two boxes with one top that meet | one top, no edge at the join (13.2); the leaves over the join are floors |
| 8 | The top of a box that is under another box | no floor, as now |
| 9 | The true tree and the known tree | the same floor leaves for the same boxes, in whatever order the known tree learns them (the cut is per box face, so a leaf over a join is split into leaves of 0.25 m; tested) |
| 10 | The 3 desk levels | the boxes with no floor leaf on the top are 0, 1 and 1 of 22 (they were 5, 8 and 7): the two are the blocks of 0.5 m of row 6a |
| 11 | The pool | no level makes the pool full (16384): nodes 10524, 10641 and 10639, leaves 10801, 13552 and 13237 (they were 7070, 7394 and 7483 nodes) |
| 12 | The memory | the cut makes no garbage (the test that is there already) |

#### 13.38.12 What the cut brought: new jumps that do not land (2026-12-20)

With the floors on the small blocks (13.38.10), the walk of every jump of `Steps`, as it was then measured, has more jumps that do not get to the landing. The master chose on 2026-12-20 to take this and to keep it as its own issue.

| No. | Desk level | Bad jumps before | Bad jumps now | Long ones now |
| --- | --- | --- | --- | --- |
| 1 | `Level_1` | 1 | 3 | 2 |
| 2 | `Level_2` | 3 | 22 | 0 |
| 3 | `Level_3` | 16 | 16 | 0 |

What is seen: the new bad jumps are jumps from a small floor to a small low block that "fell away". Not yet known: why they do not land (the place to stand at, or the flight over the edge). The test keeps the counts as known; they may go down and not up.

A second sign of the same cause: on the rig of `TopsPickTests` the level top at 5 m is reached by one jump of 5 m (`JUMP_MOST`) at the cost 2.45, which is less than the block 1 m up at 2.63 (before, the level top cost 5.81).

#### 13.38.13 The run on the PC and the bug of the memory of tops (2026-12-20)

The run on the PC, modio `c7d0714` (3 runs for each level, with the editor of the PC; the logs are on the PC only):

| No. | Measure of 13.31.5 | Aim | `Level_1` | `Level_2` | `Level_3` |
| --- | --- | --- | --- | --- | --- |
| 1 | Runs that got to Home (before: 3, 3, 3) | 3 of 3 | 2 | 3 | 1 |
| 2 | How much the order is the same, mean (before 0.67, 0.78, 0.91) | 0.75 or less | 0.32 | 0.72 | 0.46 |
| 3 | Pairs with the same order | 0 | 0 | 0 | 0 |
| 4 | Mean seconds over the quickest (before 1.71, 1.36, 1.63) | 1.3 or less | 1.84 | 1.27 | 1.13 (2 runs were cut at 50 s) |
| 5 | Falls | 0 | 0 | 0 | 0 |

The three runs that did not get to Home ended at the limit of 50 s (`over`): `Level_1` run 2 and `Level_3` runs 1 and 2.

What the log of those runs shows (the places where the target changed):

+ `Level_3` runs 1 and 2 walked on the floor of the start for about 3000 frames (40 s), across -4.5 to 3.5 and ahead 0 to 7.5, and came back to the same targets again and again (one target 6 times, another 3 times in one run). They left the floor of the start for the higher level only at the end of the 50 s.
+ `Level_1` run 2 went to different places and was slow (19.5 s at rest with the reason `G11`).

The bug. The memory that stops a repeat (`Trail.Stood`, `Done`, `Blocked`) marks a leaf, not a top. `Tops` takes the nearest leaf of each top as the stop. When the body has stood on that leaf, the mark is on that leaf only; from another place, the nearest leaf of the same top is another leaf with no mark, so the same top is a stop again. Before step 1 the stop had to be a climb, so a top of the same level or a lower one was never a stop and the hole did not show; step 1 (13.38.4) made them stops. On the desk (a short test of 2026-12-20 that was not kept): with the first stop leaf 10001 marked as stood, the same search gives leaf 12921 of the same top (the same `TopKey`).

Not confirmed: that this hole is the whole cause of the 3 runs that were cut at 50 s. The runs with the many `G11` rests (`Level_1` run 2) are not explained by it.

The change that is planned (the spec is still to be written, and no code before the master says GO): remember the tops that were stood on by the key of the top (`TopKey`), and leave them out of the stops.

### 13.39 The NPC mode of the Tools menu (2026-12-20)

The master wants a mode in which he watches the NPC as long as he likes. It starts from the menu `Tools` of the editor of Unity, shows the panels of the way, and can keep the log in the repository (he pushes it by hand). This section is the spec of that mode, and it is to grow.

#### 13.39.1 Words

| No. | Word | Meaning |
| --- | --- | --- |
| 1 | Watch run | A play that the mode itself started: the menu choice `NPC play` is on, and the mode put the part `CellWalkEdge` on `Human` at the start. |
| 2 | Tool run | A play that the tools of Webio start. They put `CellWalkEdge` on `Human` before the play, and they set the limit, the panels and the log as they need. |
| 3 | Own part | A part that the mode put on `Human` in a watch run, and nothing that was there before. Only own parts are taken off. |

#### 13.39.2 Rules that hold for all of the mode

| No. | Rule |
| --- | --- |
| 1 | A tool run is never changed by the mode: not its limit, not its panels, not its log place, not its parts. The menu choices change a watch run only. |
| 2 | The move of the NPC is never touched. The mode only puts parts on, takes them off, sets the limit, and picks the place of the log. |
| 3 | The mode writes nothing into the scene. All is put on at the start of a play and is gone at its end. |
| 4 | With `NPC play` off the play is the play of the human with his own buttons, as it was before the mode. |
| 5 | `NPC log` and the place of the log are read once, at the start of a play. `NPC play` is read at the start, and in a watch run it is read again in each frame: taking its tick off ends the watch run at once (13.39.5 row 3). |

#### 13.39.3 The menu

| No. | Part | Rule |
| --- | --- | --- |
| 1 | `Tools/Modio/NPC play` | A choice with a tick when it is on. It is kept in `EditorPrefs` (key `Modio.Watch.Play`), so it stays when the editor is shut. Off at the very first time. |
| 2 | `Tools/Modio/NPC log` | The same, for the log (key `Modio.Watch.Log`). |
| 3 | The two choices are independent | `NPC log` has an effect only in a watch run (13.39.2 row 1). |

#### 13.39.4 The start of a play: the decision table

Conditions: C1 `NPC play` is on. C2 `Human` has `CellWalkEdge` before the play. C3 `NPC log` is on. The decision is made after the scene is loaded, because C2 is not known before.

| No. | C1 play | C2 there before | C3 log | Put `CellWalkEdge` | Watch run | Limit of seconds | Panels | The log goes to |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | off | no | off | no | no | as it is | none | `Logs` of the project |
| 2 | off | no | on | no | no | as it is | none | `Logs` of the project |
| 3 | off | yes | off | no | no | as it is | as the tool asks | `Logs` of the project |
| 4 | off | yes | on | no | no | as it is | as the tool asks | `Logs` of the project |
| 5 | on | no | off | yes | yes | none (0) | shown | `Logs` of the project |
| 6 | on | no | on | yes | yes | none (0) | shown | `Measures~/<day>_watch` of the repository |
| 7 | on | yes | off | no | no | as it is | as the tool asks | `Logs` of the project |
| 8 | on | yes | on | no | no | as it is | as the tool asks | `Logs` of the project |

Rows 3, 4, 7 and 8 are the rows that keep a tool run as it is.

#### 13.39.5 The end of a play

| No. | How the play ends | The log | Own parts | The limit | The panels | The buttons of `Human` |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Watch run: clear (`RunMark.End` is 1) | written when the NPC part is switched off, which is at the change of the scene | the NPC part is kept until the scene changes, so that it presses Start by itself as it always does (`StartPress.Due`; the game moves on with `signal_btn_start_pressed`); at most 5 s on the clock that time scale does not touch. Then the parts are taken off, once | put back to the value before | gone with the old scene | the buttons of the new scene are the human's; if the scene did not change in 5 s, `UseButtonSet(null)` is called as in row 2 |
| 2 | Watch run: fall or over (`RunMark.End` is 2 or 3) | written before the parts are taken off | taken off, once | put back to the value before | stay as they were at the end | `UseButtonSet(null)` on every `InputMapper`, before the part is taken off: the human plays with his own buttons (13.39.9 row 2) |
| 3 | Watch run: the tick of `NPC play` is taken off in the middle of the play | written before the parts are taken off (the part is switched off at the end of the frame) | taken off, once | put back to the value before | stay as they were at that time | `UseButtonSet(null)` on every `InputMapper`, before the part is taken off: the human plays with his own buttons at once |
| 4 | Watch run: stopped by hand | written when the part is switched off (`OnDisable`) | gone with the play | put back to the value before | gone with the play | the next play is a play of the human |
| 5 | Not a watch run | as it is | not touched | not touched | not touched | not touched |

The limit is put back only when the mode set it to 0 and nobody changed it since.

#### 13.39.6 The place of the log

The folder is `Measures~/<year>-<month>-<day>_watch` of the repository of modio. The repository is found from the package of the code, not from a fixed path of a machine. The day is the local day of the master. The file name is the same as now: `modio_move_<day>_<time>.log`. The folder is made when the log is written. A day has one folder, and a new run adds a new file in it. The master adds and pushes the files by hand; nothing here sends them to the remote.

| No. | Case | Answer |
| --- | --- | --- |
| 1 | The clock is 2026-12-20 | `Measures~/2026-12-20_watch` |
| 2 | The clock is 2026-01-05 | `Measures~/2026-01-05_watch` (month and day of 2 digits) |
| 3 | Two clocks of the same day | the same folder |
| 4 | Two clocks of two days | a name for each day |
| 5 | The repository is not found from the package | the file goes to `Logs` of the project, and one line is told to the console |
| 6 | The folder cannot be made or written | the play goes on, and one line of error is told to the console |

#### 13.39.7 Edge cases

The column "Seen" says how each row is known: "code" is read in the code of 2026-12-20; "Unity" is to be seen on the PC.

| No. | Case | Answer | Seen |
| --- | --- | --- | --- |
| 1 | The scene has no object named `Human` | nothing is put on, and one line of warning is told to the console | code (`GameObject.Find` is used in the same way for `Home`) |
| 2 | `Ended` of a play before is still true | not so: `RunResult.OnEnable` calls `RunMark.Reset()` at each start | code |
| 3 | `Ended` is told twice | the parts are taken off once | to test |
| 4 | `ContactEdge` and `Sight` were on `Human` before | they are not taken off (own parts only); `CellWalkEdge.Awake` puts them on only when they are missing, so the mode remembers which were there | code |
| 5 | The log is written twice in one play (the end of the guide, and the switch off) | the file name is made once for a play (`MoveLogs.Take`), so the second write is on the same file | code |
| 6 | The panels (`UnseenTint`) after `CellWalkEdge` is gone | no error is made (`_edge != null` is read in the Unity way); the panels stop at the last state | code, then Unity |
| 7 | A tool puts `CellWalkEdge` on in the middle of a watch run | two NPC parts; not handled, since the tools put it on before the play | not handled |
| 8 | Two plays one after the other, or the domain is not loaded again | no state of the play before is left (limit, marks, list of own parts) | to test |
| 9 | The mode is asked 1000 times | no memory is taken in the decision (`WatchPlan` is a value) | to test |
| 10 | The play runs over 50 s with no limit | it ends by a clear or a fall, or by the hand; no end by time | Unity |
| 11 | The tick of `NPC play` is taken off and put on again in the same play | the NPC is not put on again; the next play does it | to test |
| 12 | The decision to end (`WatchPlan.Over(ended, end, play, part_gone, waited)`) | it is true when the tick is off, or the NPC part is gone, or the run ended with a fall or over; a clear waits until the scene changes (the part is gone) and at most `WatchPlan.WAIT` (5 s) | tested here |
| 13 | The clear comes, but the game does not move on (for example `is_beat` is not true, so Start does nothing) | after 5 s the watch run ends as in 13.39.5 row 2; the human has the buttons | to test |
| 14 | The watch part lives on over the change of the scene (it is made with `HideAndDontSave`) | it must end by itself: when the NPC part is gone with the old scene, or after 5 s | Unity |
| 15 | The log is written twice at a clear (the end of the guide, and the switch off at the change of the scene) | the second write is on the same file and holds the final values of 13.39.11 | to test |
| 16 | The NPC part is gone before any end (for example the game loads another scene by the Select button) | the watch run ends at once, and the log says `stopped` | to test |

#### 13.39.8 The parts of the code

| No. | Part | Place | What it does |
| --- | --- | --- | --- |
| 1 | `WatchPlan` | `Scripts/Core/WatchPlan.cs` | The decision of 13.39.4 (`Of(play, log, present)`), the end of 13.39.5 (`Over`), `None`, `WAIT`, and the folder name of 13.39.6. No Unity, tested here. |
| 2 | `WatchSetting` | `Runtime/WatchSetting.cs` | The two choices in `EditorPrefs`, `Decide(present)` and `Run` (the plan of this play, kept until the next play), and the repository folder of the log (`LogFolder`). Editor only. |
| 3 | `WatchMenu` | `Editor/WatchMenu.cs` | The two menu items with ticks. |
| 4 | `WatchRun` | `Runtime/WatchRun.cs` | Editor only. Starts after the scene is loaded (`Boot`), finds `Human`, asks `WatchSetting.Decide`. In a watch run it puts `CellWalkEdge` on `Human` (and `UnseenTint`), takes the limit away, reads `RunMark.Ended` and, once in 15 frames, the tick of `NPC play`; at the end it calls `UseButtonSet(null)` on every `InputMapper`, takes off the parts that it put on, and puts the limit back. `CellWalkEdge` no longer asks the choices (the panels and the limit were taken out of it). |
| 5 | `PushList` | `Scripts/Core/PushList.cs` | From the lines of `git status --porcelain` it gives the new files under `Measures~/` that are not `.meta` files (13.39.12). No Unity, tested here. |
| 6 | `WatchPushWindow` | `Editor/WatchPushWindow.cs` | The window of 13.39.12 and the menu item `Tools/Modio/Push new logs...`. Editor only; tested on the PC. |
| 7 | `RunWord` | `Scripts/Core/RunWord.cs` | The word `result` of the head of the log (13.39.11) from the end number and the tick. No Unity, tested here. |

#### 13.39.9 Not decided and not done

| No. | Point | State |
| --- | --- | --- |
| 1 | The master said that taking off the tick of `NPC play` brings back the play of the human with his own buttons. At the next play this holds (13.39.2 row 4). The tick taken off in the middle of a watch run ends the NPC at once (13.39.5 row 3). | decided (2026-12-20) |
| 2 | Giving the buttons back to the human at the end of a watch run. `CellWalkEdge.Start` gives its `ButtonSet` to every `InputMapper` of the scene, and taking the part off does not give it back: the last buttons of the NPC would stay. The source of `InputMapper` was read on the PC (2026-12-20, `germio/Scripts/InputMapper.cs`): `UseButtonSet(null)` points the 19 fields at the devices again, and `mapGamepad()` reads the devices again from then on. So the watch part calls `UseButtonSet(null)` on every `InputMapper` of the scene before it takes `CellWalkEdge` off. | decided: the way is known |
| 3 | The ring of the log holds 12000 records, about 96 s of one NPC; in a long watch the first records are lost (the log of a play is written at its end). A longer ring or a log written in parts is not part of this. | later |
| 4 | Ticks or a note on the screen that tell that a watch run is going. | later |
| 5 | The NPC keeps watching in the next level after a clear (a chain of levels). The start hook runs once for a play, and `RunMark`, the log and `RunResult` are made for one level, so this is a bigger work. | later |
| 6 | Whether `git push` from the editor of Unity gets the same sign-in as the command prompt. | tried on 2026-12-20: it does (`5badb90`) |

#### 13.39.10 State and checks

| No. | Item | State |
| --- | --- | --- |
| 1 | Built and pushed (`9ba3189`, `bf8ccd3`): the choices, the menu, the folder, the limit, the panels | the code compiles in Unity (0 errors) |
| 2 | The menu on the PC (2026-12-20) | seen: `Tools/Modio` with `NPC play` and `NPC log`, both with a tick |
| 3 | A play of `Level_1` with `NPC play` on (first change) | the NPC did not start: the first change did not put `CellWalkEdge` on `Human`. Repaired by `WatchRun` (written 2026-12-20, to be seen on the PC). |
| 4 | The first change also let the choices act on a tool run (the limit was taken off in `Begin` before the scene is loaded, and the panels and the log place read the choices) | repaired: `Begin` is gone, the panels and the limit are set by `WatchRun` for a watch run only, and the log place reads `WatchSetting.Run` (13.39.4 rows 3, 4, 7, 8; tested in `WatchPlanTests`). |
| 5 | The repair on the PC (2026-12-20, `97cf30a` and before) | seen by the master: the NPC walks in `Level_1` with the panels, no end at 50 s (the run took 57.4 s and cleared); the clear goes on to `Level_2` by itself; in `Level_2` he moves `Human` with his own buttons; the window `Push new logs...` pushed one log file as `5badb90` (so `git push` from the editor gets a sign-in); the head of the new log has `level=Level_1 result=clear seconds=57.4 falls=0`; the code compiles with 0 errors |
| 6 | Not yet seen on the PC | the end by a fall and by over (`result=fell`, `result=over`); the tick taken off in the middle of a run (`result=tick-off`, the buttons come back at once); a stop by hand (`result=stopped`); `Cancel` and a failure of the push (the window must show it and not wait); `NPC log` off (the log goes to `Logs` of the project); a tool run with the two ticks on (it must be as before: the limit of 50 s, no panels, the log in `Logs`); no red line in the console during these |

#### 13.39.11 The log carries its end

The log of a play is kept as it is (docs/npc_log_spec.md 7), and the first line gets four more words, so the way it ended is in the file. The readers skip the first line (`Tools~/Measure/RunLog.cs`), and the last line `end records <number> lines <number>` does not change.

| No. | Word | Meaning |
| --- | --- | --- |
| 1 | `level=<scene>` | The name of the scene, for example `Level_1`. |
| 2 | `result=<word>` | `clear`, `fell` or `over` (the number `RunMark.End` of 1, 2 or 3), `tick-off` (the tick of `NPC play` was taken off), or `stopped` (the play was stopped by hand, or no end was marked). |
| 3 | `seconds=<number>` | The seconds of the run (`RunMark.Seconds`; 1 place after the point). When the run has no end mark (a stop by hand, the tick off) it is the seconds from the start of the NPC part. |
| 4 | `falls=<number>` | The falls of the run (`RunMark.Falls`). |

The words are filled when the file is written. A log that is written twice in a play (13.39.7 row 15) is written again with the last values. A play that was not a watch run gets the same words. The decision of the word `result` is a part with no Unity and is tested here.

#### 13.39.12 The push window

The master pushes the new logs of the watch runs by hand. The window makes this one action in the editor, with the files and the message in front of his eyes.

| No. | Part | Rule |
| --- | --- | --- |
| 1 | The menu | `Tools/Modio/Push new logs...` opens the window. |
| 2 | The files | The new files under `Measures~/` of the repository (not tracked yet, and not `.meta` files), from `git status --porcelain -uall -- Measures~`. They are shown in a list. Nothing else is listed or touched. |
| 3 | The message | One line to write, with a first text that fits the rules of the hook of the repository, the number of its characters, and the answer of the hook after a try. The master may write it again. |
| 4 | The buttons | `Cancel` closes the window and changes nothing. `Go push` does the next row. |
| 5 | What `Go push` does | `git add` of the listed files, then `git commit -m <message> -- <the same files>` (so that only those files are in the commit), then `git push`. Each step shows its output in the window. A step that fails stops the rest, and the window says which. |
| 6 | The sign-in | The push runs with no question put to the person (`GIT_TERMINAL_PROMPT=0`). When it cannot sign in, the window shows the failure and does not wait. Tried on the PC on 2026-12-20: the push of `5badb90` went through. A failure of the sign-in is not yet seen. |
| 7 | No new files | The list is empty and `Go push` cannot be pressed. |
| 8 | A file that is open or half written | A log is written at the end of a play; while a play goes on its file may not be there yet. The list is read when the window opens and again with a button `Read again`. |
| 9 | The time of the work | The window works when the button is pressed; it does nothing in a frame of a play. The part `PushList` makes strings; this is not a path of the frame. |

### 13.40 The sense of forward before Home is seen (2026-12-20)

The master said that a human knows a level is something to go ahead through, and that the NPC must have it too, clearly. He forbids a going back that has no sense. This part writes the rule. No code is written before the master says GO on this part.

#### 13.40.1 What was seen

| No. | Point | Fact |
| --- | --- | --- |
| 1 | The levels | `Level_1`, `Level_2` and `Level_3` have the start at (0, 0) and Home 28.75 ahead, at across 0. In the log of the PC the heading at the start is 0 degrees. |
| 2 | The runs of 2026-12-19 | In 8 of 18 runs the body went back more than 1 m in the first 25 s from the place of most progress that it had been at. In 7 of the 8 the target was at ahead 2.5 to 3.5 while the body was at ahead 4.4 to 10.3. |
| 3 | One run | `Level_1` run 2 (`modio_move_20261219_100448.log`): about 6 s of turns and steps within 0.5 m of the start; then round the 1 m box at (2.5, 4): to its far side, to its east side, and back from ahead 4.6 to 2.5 at 11.6 s; then west to the next box. |
| 4 | The rule that is there | Before Home is seen the body goes to edges to see more (13.34.1). The edge is taken by a habit of the seed (`Edges.cs`, ways 0 to 4). The way "nearest to Home" is put out when Home is not known. The only way that reads a direction is "the least turn from the heading of the body". No way reads the direction of the level. |
| 5 | Not found yet | Whether a top on a box ahead was a candidate in the run and lost, or was not a candidate. |

#### 13.40.2 Words

| No. | Word | Meaning |
| --- | --- | --- |
| 1 | Forward | The heading of the body at its first call of the guide, kept for the run. |
| 2 | Progress | How far a place is along forward from the start, in m: across and ahead are turned by the heading, and the part along forward is taken. |
| 3 | Back limit `M` | How far behind the highest ahead place (in progress) a goal may be. The first value is 1 m. |
| 4 | Goal | An edge or a top that the guide takes to go to. The way to it is not the goal. |
| 5 | Highest ahead place | The most progress the body has been at in the run, kept at each call of the guide (13.40.10). |

#### 13.40.3 The rules

| No. | Rule |
| --- | --- |
| 1 | Forward is read once, at the first call of the guide, and does not change in the run. |
| 2 | Before Home is seen, a goal whose progress is less than the highest ahead place of the body (or the progress of the body now, if that is more) less `M` is not taken. |
| 3 | A goal that is ahead, at the side, or behind by `M` or less, is taken as it is today: the habit of the seed decides among them. |
| 4 | A top on a box (a climb or a jump up) is a goal like an edge, and counts as forward when its progress is not behind by more than `M`. |
| 5 | The rule is on the goal, not on the way. A way to a goal ahead may turn back for a while (to a floor to run up from). |
| 6 | When no goal passes row 2, the guide takes the goal that is the least behind, and writes the note `back;` so that the log shows it. |
| 7 | When Home is seen and a way to it is known, the way to Home is taken as it is (13.34.2), and the rule is on for the trips to a top or an edge that are made before it (13.40.12). When Home is seen and no way to it is known, the rule stays on for the edges and tops that are sought (13.40.11). |
| 8 | The rule is in the NPC part only. The buttons of a human, and the tool runs of Webio, are not changed by it. |

#### 13.40.4 Decision table

C1 is Home seen, C2 is the place of the goal against the highest ahead place of the body, C3 is that a goal passes row 2 of 13.40.3.

| No. | C1 | C2 | C3 | Action |
| --- | --- | --- | --- | --- |
| 1 | no | ahead, side, or behind by `M` or less | yes | Take it, by the habit of the seed. |
| 2 | no | behind by more than `M` | yes | Do not take it. |
| 3 | no | behind by more than `M`, and no goal passes | no | Take the least behind and write `back;`. |
| 4 | no | a top ahead or at the side | yes | Take it as a goal (it was not a candidate before this rule when the edge came first; to be read in 13.40.1 row 5). |
| 5 | yes, with a way to Home | goal of a trip: behind by more than `M` | yes | The trip is not taken, and the way to Home is kept. |
| 6 | yes, with a way to Home | the way to Home itself | any | The rule is not looked at. |
| 7 | yes, with no way to Home | behind by more than `M` | yes | Do not take it (as rows 2 and 3). |

#### 13.40.5 Edge cases

| No. | Case | What is done |
| --- | --- | --- |
| 1 | The body is moved to another place | Its progress is that of the place it stands on now, and the rule looks at the more of that and the highest ahead place. |
| 2 | The way goes first to the side (the floor at the left of `Level_3`) | The side is not behind, so it is not stopped. |
| 3 | No goal ahead, at the side, or behind by `M` or less | Row 3 of 13.40.4. |
| 4 | A top on a box ahead can be climbed only from a floor behind the body | The goal is ahead, so it is taken. The way may go through the floor behind. |
| 5 | A goal exactly `M` behind | Taken (the rule stops only goals that are more than `M` behind). |
| 6 | The start heading is not 0 | Forward is the heading at the start, so the rule holds the same. |
| 7 | The play is a human play, or a tool run with the rule not asked for | Nothing is changed. |
| 8 | The guide is called before it has a heading | Forward is read at the first call that has one, and no goal is held back before that. |
| 9 | The body went back a step (to 6.45 m from 7.5 m) | The next goal is still measured from 7.5 m, so it may not be below 6.5 m: the steps back do not add up (13.40.10). |
| 10 | The body falls and is put back at the start | The highest ahead place is kept, so the goals near the start are behind it: row 3 of 13.40.4 (the least behind, with the note `back;`) is taken until the body passes it. Not seen: no fall was in the runs of 2026-12-20. |

#### 13.40.6 The parts of the code (not written yet)

+ A small part in `Scripts/Core`, with no Unity: it keeps forward, gives the progress of a place, and says if a goal is allowed. No heap in a call (ZeroGC). The name is to be decided with the master.
+ `Edges` (the pick of an edge) and `Tops` (the stops) leave out the goals that the part does not allow. The note `back;` is written by the guide.
+ Tests first (RED), then the code, then the proof that a change of the code makes the tests fail. Every new test takes 100 ms at the most, and the whole set stays under a minute.
+ The tests use plain numbers for the places. The desk run of the guide on the levels is frozen by the master (2026-12-20) and is not used as a proof.

#### 13.40.7 Checks

+ A reader in `Tools~/Measure` (C#, with the tests of the conventions) counts, in a move log, the goes back of more than 1 m in the first 25 s. It is not written yet; the first count (8 of 18) was made with a one-off script.
+ On the PC: 3 runs on each level with the rule. The aim is 0 goes back of more than `M` that the rule stops, 0 falls, and no more seconds than before.
+ The values of the three runs of each level are written in this part after the runs.

#### 13.40.8 Not decided

| No. | Point | State |
| --- | --- | --- |
| 1 | The value of `M` | 1 m is the first value (the height of the boxes of the start). The PC runs decide it. |
| 2 | Only to stop, or also to prefer forward | This part only stops the goals behind. To prefer the goals that are more ahead is another change. |
| 3 | The memory of tops by `TopKey` (13.38.13) | Not changed by this part. It is still a task of its own. |

#### 13.40.9 State and checks (2026-12-20)

| No. | Point | State |
| --- | --- | --- |
| 1 | The code | `Scripts/Core/Mind/Forward.cs` (the part), `Trail.Forward`, the first call in `Guide.Next`, the pick in `Edges.PickEdge` (with the pick of the least behind and the note `back;`) and the stops in `Tops` (`TopGoal.IsGoal`). Written with tests first. |
| 2 | The tests | `ForwardTests` (39): the part, the pick of an edge, the stops on tops and the first call of the guide. The whole set of the core is green (1243 passed, 3 skipped, 44 s) and the convention tests are green (111). Every change of the code that was tried (11) makes a test fail. |
| 3 | The first change that no test caught | `Allows` with no kept forward: it was true by the zero progress as well, so the check of `Has` was taken out as extra. |
| 4 | Not seen on the PC | The runs on the PC (3 for each level) have not been made. The count of goes back of more than 1 m in the first 25 s must be made again with the new logs; before the rule it was 8 of 18. |
| 5 | Not done | The reader of the count in `Tools~/Measure`; the value of `M`; the rule that prefers goals more ahead (13.40.8). |

#### 13.40.10 The highest ahead place (2026-12-20)

| No. | Point | State |
| --- | --- | --- |
| 1 | What was seen | In the run `modio_move_20261220_030126.log` (`Level_1`, run 3) the body was at ahead 7.5 m, then went to a goal at ahead 6.5 m (reason `W10`), 1.1 m back. The rule of 13.40.3 row 2 measured `M` from the body now, so each step back opened the way for the next one. |
| 2 | The change | `Forward.Reach` keeps the most progress the body has been at (called in `Guide.Next` after `Forward.Set`); `Forward.Allows` measures `M` from the more of that and the progress of the body now. |
| 3 | The tests | 8 new tests of `ForwardTests`; 6 changes of the code (no `Reach` call, `Reach` taking a lower place, only `Reached`, only the body, no check of `Has`, no `BACK`) each made tests fail. |
| 4 | Not seen | That the goes back on the PC are gone: the runs are to be made again and counted with the reader in `Tools~/Measure` (`BackMost`, `BackRuns`). Only one step back was seen in the logs; the turn in place at the start of run 3 (heading 226 degrees at 0.5 s of the log) is not explained by this change. |

#### 13.40.11 Home seen with no way to it (2026-12-20)

| No. | Point | State |
| --- | --- | --- |
| 1 | What was seen | In the run `modio_move_20261220_080233.log` (`Level_1`, run 2) the body stood on a low floor at ahead 13 m, with Home 16 m ahead. The goals that it took were tops (wish 4) 4.4 m and 9.5 m behind, and it went back about 12 s. The rule was off then: it is read that Home was seen (the log has no line that says it), and the guide, with no way to Home, sought an edge or a top with the rule of 13.40.3 row 7 off. |
| 2 | The change | `Trail.NoHomeWay` is set by `Guide` when the search for a way to Home fails, and dropped when it is found. `Trail.ForwardOn` is true when forward is kept and Home is not known, or Home is known with no way to it. `Edges` and `Tops` use `ForwardOn`. |
| 3 | The tests | 4 new tests of `ForwardTests` (edge, top, flag set and dropped, a way found later); 5 changes of the code each made tests fail. |
| 4 | Not seen | The runs on the PC with this change; that Home was known at the time of the go back (read from the code and the goals, not from a line of the log). |

#### 13.40.12 Trips with a way to Home (2026-12-20)

| No. | Point | State |
| --- | --- | --- |
| 1 | What was seen | In the run `modio_move_20261220_083421.log` (`Level_1`, run 1, 43.7 s) the body went from ahead 18.6 m to 14.0 m and 13.5 m at 29 s to 31 s, with the wish 3 (a trip). A trip is made when a way to Home is known, so the rule of 13.40.11 did not look at it. |
| 2 | The change | While the guide plans a trip to a top or to an edge, the rule is on whenever forward is kept (`Trail.OnTrip` is true). A top or an edge that is behind the highest ahead place by more than `M` is not a trip goal. |
| 3 | No back goal | A trip has no least behind goal: when no goal passes, no trip is made and the way to Home is kept. The note `back;` is not written for a trip. |
| 4 | Not changed | The way to Home is not checked by the rule. The seeking of an edge when there is no way to Home is as in 13.40.11. |
| 5 | The tests | 4 new tests of `ForwardTests` (a top behind on a trip, an edge ahead on a trip, only edges behind on a trip with no note `back;`, the flag dropped by the guide); 6 changes of the code each made tests fail. |
| 6 | Not seen | The runs on the PC with this change; that the trip at 29 s of the run was to a place behind (read from the wish 3 and the ahead going down, not from the target of the trip). |

### 13.41 The memory of the tops that were stood on (2026-12-20)

This is the spec of TASK-139 (the facts are in 13.38.13). On the PC the run of `Level_1` that was cut at 50 s (`modio_move_20261220_081855.log`) took the same targets again and again: the target (0.875, 12.375) at 12 s, 23 s and 43 s, and a target near (3.5, 9.5) at 16 s, 22 s and 26 s, with the body between ahead 3.6 m and 16 m. The memory of the stand (`Trail.Stood`) marks a leaf, and a top has many leaves.

#### 13.41.1 Words

| No. | Word | Meaning |
| --- | --- | --- |
| 1 | Top key | The number that `Tree.TopKey` gives for the top that a floor leaf is on (13.27); 0 when the leaf is on no top. |
| 2 | Kept tops | The top keys of the places that the body has stood on in the run, in `Trail.StoodTops`. |
| 3 | Stop | A leaf that `Tops` takes as a goal (a place to climb or jump to). |

#### 13.41.2 The rules

| No. | Rule |
| --- | --- |
| 1 | At each call of the guide with the body on a floor leaf, the top key of that leaf is kept. A key of 0 is not kept. |
| 2 | A leaf whose top key is kept is not a stop, whatever leaf of that top it is. |
| 3 | The kept tops hold 64 keys at most. When they are full, the keys that are kept stay and a new key is not kept. |
| 4 | A key is kept once; keeping it again changes nothing. |
| 5 | The kept tops live with the `Trail`, so they start empty in each run and are not cleared in a run. |
| 6 | `Stood`, `Done`, `Looked` and `Blocked` (the marks of leaves) are not changed. |
| 7 | The rule is for the tops in the NPC part only; the buttons of a human and the tool runs are not changed. |
| 8 | No garbage after the start: the keys are in a fixed array. |

#### 13.41.3 Decision table

C1 is that the top key of the leaf is kept, C2 is that the leaf passes the other checks of `TopGoal.IsGoal` (a seen floor, not done, not blocked, near, forward rule of 13.40).

| No. | C1 | C2 | Action |
| --- | --- | --- | --- |
| 1 | no | yes | The leaf is a stop, as it is today. |
| 2 | yes | yes | The leaf is not a stop. |
| 3 | no | no | The leaf is not a stop. |
| 4 | yes | no | The leaf is not a stop. |

#### 13.41.4 Edge cases

| No. | Case | What is done |
| --- | --- | --- |
| 1 | The body stands on the floor of the start | Its top key is kept at the first call. That top was never a stop (it is the top of the body), so nothing changes. |
| 2 | The body falls to a lower top and stands on it | The key of the lower top is kept; the lower top is not a stop again from another leaf. |
| 3 | A top has the same height as the one the body is on | The key has the place of the box, so two tops of the same height give two keys. |
| 4 | The body is in the air | No key is kept (the call returns before the stand, as for `Stood`). |
| 5 | A leaf of a top with the key 0 | It is on no top, so it is not a stop already; nothing to keep. |
| 6 | A level with more than 64 tops | The first 64 keys stay; the rest are not kept (the memory is less, as before this rule). The levels of the game have 22 boxes. |
| 7 | A top that was stood on is the only way on | It is not a stop; the edge ways of `Edges` and the way to Home are not changed by this rule. Not seen on the PC. |

#### 13.41.5 The parts of the code

| No. | Part | Work |
| --- | --- | --- |
| 1 | `Scripts/Core/Mind/TopSet.cs` (new) | The fixed array of 64 keys: `Has`, `Set`, `Count`. |
| 2 | `Trail.StoodTops` | A `TopSet`. |
| 3 | `Guide.Next` | Keeps the key at the place where `Stood.Set` is called. `Guide.StoodTops` shows it. |
| 4 | `Tops.TopGoal.IsGoal` | Leaves out a leaf whose key is kept. |

#### 13.41.6 Checks

| No. | Check |
| --- | --- |
| 1 | Tests first (`StoodTopsTests`): the set (keep, twice, 0, full), a top that was stood on is not found by `Tops.Find`, a top that was not stood on is, and the first call of the guide keeps one key and a second call at the same place keeps one. |
| 2 | The whole set of the core is under 1 minute; the new tests are 100 ms or less each; `ZeroGarbageGuideTests` passes. |
| 3 | After GREEN, changes of the code (no keep at the guide, no check in `IsGoal`, key 0 kept, full set takes new) each make a test fail. |
| 4 | On the PC: 3 runs of `Level_1`, and the logs are read for the same target taken again (13.41.7). |

#### 13.41.7 State (2026-12-20)

| No. | Point | State |
| --- | --- | --- |
| 1 | Spec | Written (this section). The master said GO for the code. |
| 2 | Not known | That this is the whole cause of the go backs on the PC. The route that goes back for a run up (13.40.3 row 5) is by design and is not changed. |

### 13.42 The note of the tops that were left out (2026-12-20)

This is the spec of TASK-142. In the run `modio_move_20261220_085747.log` (`Level_1`) the body stood 0.2 m from a block of 0.75 m high for 9 s (17 s to 26 s), with a plan to a top that cost 22.8 s and went away from the block. The block top was not a goal of `Tops.Find`, and no line says why.

#### 13.42.1 The change

| No. | Point | What is done |
| --- | --- | --- |
| 1 | The count | `TopGoal.IsGoal` counts the floor leaves that the search asks about (asked), and the ones that it says false for, by the first reason that holds: marked (stood in, done or blocked), behind by the forward rule, far (more than `NEAR_TOP`), and a top number that is the body's or one that was stood on (13.41). The leaves that the search does not reach are not asked about. |
| 2 | When it is reset | The counts are set to 0 at the start of each `Tops.Find`. The search is made again with a wider give, so the counts add up over those passes; only the relation of the counts is read. |
| 3 | The note | When a way to a top is taken, the note is `top; asked N marked N forward N far N key N;` (N is a whole number). |
| 4 | Not changed | Which leaves are goals, and the way that is picked, are the same as before. |

#### 13.42.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | A top behind with forward kept | The count of forward is more than 0. |
| 2 | A top whose number was stood on | The count of key is more than 0. |
| 3 | A leaf that is done | The count of marked is more than 0 at the next find. |
| 4 | Floors that the search reaches | The count of asked is more than 0. |
| 5 | A way to a top is taken | The note has `top; asked`. |
| 6 | The counts are set to 0 | A find after a find gives counts of that find alone. |
| 7 | A top far from the body | The count of far is more than 0. |

Each count, the set to 0, and the two places of the note were taken out once, and a test failed each time.

### 13.43 The way to a top leaf, not to a point (2026-12-20)

This is the spec of TASK-143. On the desk, with the boxes of `Level_1` near the place where the body stood still in the run `modio_move_20261220_085747.log` (a block of 1 m high at the edge of a floor, the body 0.8 m from it): `Search.Find` to the point of the block top (across -5.75, ahead 9.75) gave a way of 0 steps, because a floor leaf of a lower floor holds that point seen from above. `Tops.Find` takes a way of 0 steps as no way, so the block top was left out, and a top that is more than a step away (a way of 22.8 s) was taken. To the point (-5.75, 9.9) the same search gave 2 steps, a run and a climb, 2.49 s.

#### 13.43.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | `Search.FindLeaf(leaf, goal_leaf, way)` | The way from the floor leaf to the floor leaf `goal_leaf` itself. The point of the middle of the goal leaf is used only to order the search. True when there is a way, or when the start is the goal. |
| 2 | `Tops.Find` | The way to the top that is picked is made with `FindLeaf` to the top leaf. |
| 3 | Not changed | The way to Home keeps the point (Home has no leaf of its own). `Search.Find` is as before. The tops and the edges that are picked, and the notes, are the same. |
| 4 | The ways to an edge | They keep the point too: the body is at the edge when its leaf holds the point (the code G10). When they were changed to `FindLeaf`, 2 desk tests failed (the run `Next_OnEachDeskLevel_SeeingOnly_GetsToHome` with seed 1 fell away, and the G10 test saw no G10), so they were not changed. An edge leaf above another floor may have the same hole as the tops; it is not seen in a run. |

#### 13.43.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | A block of 1 m on a floor, `FindLeaf` to the block top | A way of 2 steps that begins with a `Climb` and ends at the block top leaf |
| 2 | `FindLeaf` to the leaf of the start | True with 0 steps |
| 3 | `FindLeaf` to a leaf that cannot be reached | False |
| 4 | `Tops.Find` with the block top as the only top | True, with a way that has a step, and the goal is the block top |
| 5 | `Tops.Find` with a floor that is the same top as the body | False, as before |
| 6 | `FindLeaf` with no way, and with a list that is not empty | False, and the list is empty |
| 7 | `FindLeaf` with no way after a way | The cost is 0 |
| 8 | `FindLeaf` to no leaf | False, and the list is empty |

8 tests in `LeafWayTests.cs`; the whole set passes (1271). The point goal of `FindLeaf`, the use in `Tops.Find`, the clearing of the list and the cost were each taken out once, and a test failed each time. Not seen: the runs on the PC with this change.

### 13.44 A climb is a move of its real time (2026-12-20)

This is the spec of TASK-144. The master: a block is a way, and to go over it in a straight line is good; to go round it is bad. In the three runs of `8d53e92` (`Level_1`) the body climbed 6.0 s, 0 s and 1.3 s of 28.8 s, 50.0 s and 40.5 s (the code `W16`), and in the run of 50.0 s never. The cause that is seen in the code: a climb costs `CLIMB_COST` 1.6 s whatever the rise, up to a rise of 1 m, while a run costs `RUN_COST` 0.28 s for each 1 m. So a way round that is up to 5.7 m longer was taken in place of the climb. The real climb goes up at `CLIMB_SPEED` 1.5 m a second (5.7, "The climb, by the RayBox"), so a rise of 1 m takes 0.67 s, less than half of 1.6 s.

Three blocks of `Level_1` are within 4 m of the start (the desk boxes, as reference only): 1 m high at (-1.0, 2.5) and (2.5, 4.0), and 0.5 m high at (2.75, 3.25). Each is a climb of a rise that the real body can do.

#### 13.44.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The cost of a climb (`Ways`) | `CLIMB_LEAD` + the rise over `CLIMB_SPEED`. The constants `CLIMB_FLAT` and `CLIMB_COST` are taken away. |
| 2 | `CLIMB_LEAD` | `0.2` s: the time to face the side and for the `RayBox` to go into the piece. This value is not measured; it is to be checked on the PC (rule 6). |
| 3 | The costs that follow | A rise of 0.5 m costs 0.53 s (the same as a run of 1.9 m), a rise of 1 m costs 0.87 s (a run of 3.1 m). A way round that is more than 3.1 m longer than a block of 1 m loses to the climb. |
| 4 | The most rise | A climb is made only when the rise is no more than `CLIMB_MOST` (1 m) and `NEAR`. Over that, the side is a wall (5.7 row 4) and there is no climb step. Before this, `Ways` had no most rise: a wall of 3 m was a climb of 2.2 s in the plan. With the cost of rule 1 that would be bad, so the most rise is part of this change. |
| 5 | Not changed | `Walk` (the buttons of a climb), the jump that takes hold (5.7), the tops, the edges and the forward rule. |
| 6 | To check on the PC | The time of each stretch of `W16` in the move log, against the rise over `CLIMB_SPEED`. If the stretch is longer, `CLIMB_LEAD` is made to fit it. Not done yet. |

#### 13.44.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | A floor, a block of 1 m across the way, a goal beyond it, and a way round that is 4.9 m longer | The way begins with a `Climb` (the old cost took the way round) |
| 2 | The same, with a way round that is 2.8 m longer | The way goes round, with no `Climb` |
| 3 | A wall of 1.5 m across the way, with no way round | No way over it, and no `Climb` step in any way (the old search climbed it) |
| 4 | The cost of the climb of a rise of 0.5 m and of 1 m | The first is less, by 0.5 m over `CLIMB_SPEED`; the old cost was the same for both |
| 5 | The cost of the climb of a rise of 1 m | Equal to `CLIMB_LEAD` and 1 m over `CLIMB_SPEED` |

#### 13.44.3 The tests that were changed

| No. | Test | Change |
| --- | --- | --- |
| 1 | `WaysTests`: wall of 1 m, wall of a quarter | The cost is `CLIMB_LEAD` and the rise over `CLIMB_SPEED` (it was 1.6) |
| 2 | `WaysTests`: wall of 2 m, wall of 3 m | No climb (it was a climb of 2.27 s and 2.93 s) |
| 3 | `TopsPickTests`: two near tops of a like cost | The block is at (1.5, 4.0) and the level top is 8.0 away (it was (1.5, 3.5) and 8.5): the climb is cheaper now, and the ratio of the costs must stay over 1.5 and under 2.0 |

`CellWay` (the older search) and its tests are not changed.

5 tests in `ClimbCostTests.cs`; the whole set passes (1276). The cost without the rise, the cost without the lead, the cost that does not change with the rise, and the missing most rise were each put in once, and a test failed each time. Not seen: the runs on the PC with this change, and the real time of a climb against `CLIMB_LEAD` (rule 6).

### 13.45 A block on the way is climbed, not jumped over (2026-12-20)

This is the spec of TASK-145. The master: do not jump over a block that is on the way; run into it and climb it. In the runs of `ea7bfc8` the climbs were few (3 steps seen in the first run, none seen in the other two). The cause that is seen in the code: `Ways.tryJump` puts a jump over a block, or onto its top, from the floor in front of it, and a jump costs about 1.2 s and 0.25 s for each 1 m, less than the climb, the run over the top and the drop that follow it.

#### 13.45.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | A block on the way | Along the line from the take-off to the landing, in steps of `LINE_STEP`, the first column whose leaf at the height of the feet over `LEVEL` is solid is the face of a piece. It is a block on the way when the column before it is ground at the height of the feet (the body can stand there), and the top of the piece (`topOver`) is no more than `CLIMB_MOST` over the feet. |
| 2 | The jump | `tryJump` puts no jump that has a block on the way. This takes in a jump over the block and a jump onto the top of it. |
| 3 | The way over a block | The only way over a block of rise `CLIMB_MOST` or less is the climb (13.44), then the run over the top, then the drop or the run on. |
| 4 | Not changed | A jump over a gap with no ground before it; a jump onto a piece over `CLIMB_MOST` (up to `JUMP_UP`); the drops; the climbs; `Walk`; the cost of a climb (13.44). |
| 5 | Not seen | A block that cannot be climbed because of a roof over it or no room (the climb is not made): then no way over it is made either, and the body goes round. |

#### 13.45.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | A floor, a block of 1 m across the way, a goal behind it | The way has a `Climb`, and no `Jump` before it (a jump from the top of the block is allowed) |
| 2 | The same, with a block of 0.5 m | The same |
| 3 | The steps from 1.5 m before a block of 1 m | There is a `Climb` and no `Jump` |
| 4 | The steps from 1.5 m before a block of 0.5 m | There is a `Climb` and no `Jump` |
| 5 | The steps from 2 m before a wall of 1.5 m | There is a jump up to the wall still (a rise over `CLIMB_MOST`) |
| 6 | Two floors with a gap of 2 m between them, and no block | The jump over the gap is still a step |
| 7 | The same, with the far floor 0.5 m higher | The jump over the gap is still a step (there is no ground before the higher floor) |

7 tests in `BlockJumpTests.cs`. The block on the way, the ground before it, and the most rise were each taken out once, and a test failed each time. Not seen: the runs on the PC with this change.

### 13.46 The costs of the ways are the times of the body, and the faces of the way are orange (2026-12-20)

This is the spec of TASK-146. The master: a block of 1 m or less on the path is climbed and not walked round, and a side face that is orange is a place the NPC goes to. A check of the first spec found that a side face as a stop is used only when Home is known and the mind wants a top (Guide, Tops.Trip), and that it does not change the ways to Home and to the edges, where the blocks are walked round and not climbed. So the cause is in the costs of the search, and this change is for all the ways: the costs are the times that the body takes, and the way that goes over a face is shown in orange.

#### 13.46.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The order | First the times are measured (row 2), then the costs are set to them (row 3), then the faces are shown (rows 4 and 5). No cost is set before the measure. |
| 2 | The measure | From the move logs of the runs: the seconds of each climb (the stretches of W16) with its rise, the seconds of each run (W13) with its length, and the seconds of a turn. The numbers go in 13.46.3 with the names of the logs. A number that is not measured is written as not measured. |
| 3 | The costs | `CLIMB_LEAD`, `CLIMB_SPEED`, `RUN_COST` and the cost of a turn in `Ways` and `Search` are set to the measured times. A cost that the measure does not support is left as it is, and the reason is written in 13.46.3. |
| 4 | `Guide.WayFaces(into)` | Puts 6 numbers for each `Climb` or `Drop` step of the way that is taken: the stand point of the start (across, ahead), the stand point of the end (across, ahead), the lower height and the higher height. It gives how many faces, and 0 before a way. The array is made once, and no memory is taken. With more faces than room, the last ones are kept. |
| 5 | `Panels.MarkWay(places, count, faces, face_count)` | The top squares are marked as in 13.36. A side square that is seen is marked when its plane is between the two stand points of a face and no more than 0.6 m from the start point, the line from the start point to the end point meets the plane inside the length of the square (with its margin), and its height is over the lower height and under the higher height of the face. A face that is not seen has no square and no mark. `Panels.WaySides` gives how many marked squares are sides. `UnseenTint` draws them in the orange of 13.36, and `CellWalkEdge.RefreshWay` gives the faces. |
| 6 | Not changed | The jumps (13.45), the forward rule (13.40), the rejection counts (13.42) and the tops (13.38): there is no stop on a face. |
| 7 | The counts | The climbs in a run (now 0) and the side squares that are orange (now 0). The aim is 3 climbs or more in each of 3 runs of Level_1. |
| 8 | Not seen | The PC runs after the costs are set; the time of a run with the new costs (more climbs can make a run longer); the climb of the body from a run at speed, which is not checked here. If the measure shows that the way round the same place costs more than the climb now, the cause is not in the costs: the work stops and the finding is reported. |

#### 13.46.2 The tests

This change has rows 4 and 5 of 13.46.1 (the faces and the orange). The tests of the costs (rows 1 to 3 of 13.46.1) are not written: the costs are not changed (13.46.3). The new tests are in `Tests~/CoreTests/WayFacesTests.cs`.

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | `WayFaces` after a way over a wall of 1 m | At least 1 face, with the lower height 1 and the higher height 2, the start before the wall and the end on it |
| 2 | `WayFaces` after a way of runs only, before a way, and with room for no face | 0 |
| 3 | `WayFaces` called 100 times | No memory is taken |
| 4 | `MarkWay` with a face across the block | Only the squares of the face are marked, and `WaySides` is their number |
| 5 | `MarkWay` with a face ahead of the block | Only the squares of that face are marked |
| 6 | `MarkWay` with the heights over the block, or a start 2 m from the plane | 0 marked |
| 7 | `MarkWay` with both stands past the plane, or a line that meets the plane beside the block | 0 marked |
| 8 | `MarkWay` with no face | A side square is never marked, as in 13.36 |
| 9 | A new mark takes the old ones off, side squares too, and marking 100 times takes no memory | 0 marked, 0 bytes |

#### 13.46.3 The measure

Read from the move logs of the PoC of 13.44 (the commit `ea7bfc8`; the runs of 39.6, 37.1 and 22.6 seconds). The seconds are the lines of the code W16 times the mean seconds of a line, so they are not exact.

| No. | Log | Climbs (W16) | Seconds of the run (W13) |
| --- | --- | --- | --- |
| 1 | 095426 | 3: 0.79, 1.12 and 1.91 seconds | 9.8 |
| 2 | 095517 | 0 | 9.1 |
| 3 | 095606 | 0 | 5.2 |

1. The rises of the first two climbs are about 0.25 m and 1.0 m (the height of the body in the line before and after each). The formula of 13.44 gives 0.37 and 0.87 seconds for them, and the log gives 0.79 and 1.12 seconds: the climb takes longer than its cost. The third climb (1.91 seconds, about 0.9 m) comes after a jump and is not a clean measure.
2. So the costs are not lower than the times of the body, and a way that goes round a block costs less than the climb. The costs are not changed by this change: to make the NPC climb a block that it can go round, a cost that is lower than the time is needed, and that is a decision of the master (it is a wish and not a time).
3. Not measured: the seconds of a run for each 1 m, and the seconds of a turn.

### 13.47 A block of 1 m or less on the way is climbed: the want to climb is in the cost (2026-12-20)

This is the spec of TASK-147. The master: a block of 1 m or less on the way is climbed, and not jumped over or walked round. The measure of 13.46.3 shows that the cost of a climb (13.44) is already not lower than the time of a climb, and a way round a block costs less, so the search walks round. To have the NPC climb, the cost of a climb has to be lower than its time. This is a want of the master and not a time, so it has a name of its own, and it is the only place where a cost is not a time.

#### 13.47.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The constant | `Ways.CLIMB_LIKE` = 0.25. It is the part of its time that a climb costs in the search. The time of a climb (`CLIMB_LEAD` + the rise over `CLIMB_SPEED`, 13.44) is not changed. |
| 2 | The cost | The cost of a `Climb` step is `CLIMB_LIKE` times (`CLIMB_LEAD` + the rise over `CLIMB_SPEED`): 0.22 seconds for a rise of 1 m, and 0.09 seconds for a rise of 0.25 m. A run costs `RUN_COST` for each 1 m, 0.28 seconds, so a climb of 1 m costs less than a run of 1 m. |
| 3 | The limit | The rise of a climb is at most `CLIMB_MOST` (13.44), and a jump over a block on the way is not made (13.45): both are as they are. |
| 4 | What is the same | The steps, the other costs, the forward rule (13.40), the tops (13.38) and the faces of the way (13.46). The way to a goal, with the new cost, is the way that goes over a face and is shown in orange. |
| 5 | The counts | The climbs in a run (now 0 in two of three runs): the aim is 3 or more in each of 3 runs of Level_1, with no fall and a time that is not more than 50 seconds. |
| 6 | Not seen | The PC runs with the new cost. The time of the runs (a climb takes about 0.8 to 1.1 seconds, and more climbs can make a run longer). The effect on the tops: a block top costs less, so more block tops are in the band of 13.38.8, and the pick of a top can change. The effect on MindReport, which sets the seconds of a step against its cost, is not read. The value 0.25 is a first value and is set by the tests of rows 1 to 3 of 13.47.2. |
| 7 | If it is not enough | If the runs still have no climb, the cause is not in the cost of a climb, and the work stops and the finding is reported. |

#### 13.47.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | A block 1 m across and 1 m high on the line to the goal, with the free way round it | The way has a `Climb` and no run round the block |
| 2 | The same with a block 4 m across | The way has a `Climb` |
| 3 | The same with a block of 1.5 m | No `Climb`, as in 13.44 |
| 4 | A block 3 m to the side of the line | The way runs and has no `Climb` |
| 5 | The cost of a `Climb` of 1 m and of 0.25 m | `CLIMB_LIKE` times (`CLIMB_LEAD` + the rise over `CLIMB_SPEED`) |
| 6 | `TopsPickTests` and `WaysTests` | Changed for the new cost (the table of the changed tests is made in the change) |

#### 13.47.3 The tests that were changed

| No. | Test | Change |
| --- | --- | --- |
| 1 | `WaysTests` (a wall of 1 m, a wall of a quarter) | The cost is `CLIMB_LIKE` times the cost of 13.44 |
| 2 | `ClimbCostTests` (the rise of 1 m, the rise of 0.5 m) | The same; the test of a block with a way round of 3 m now has a climb |
| 3 | `TopsPickTests` (two near tops of a like cost) | The block is at 5.75 ahead (0.25 m past the edge of the start), because the cheaper climb broke the premise that the cost of the level top is 1.5 to 2 times the cost of the block (it is 1.80 now) |

With `CLIMB_LIKE` at 1 (the cost of 13.44) 3 tests fail, at 0.6 2 tests fail, and at 0.1 2 tests fail (the tops). The whole set is 1298 passed, 3 skipped, 50 seconds.

### 13.48 The climb of a block, by itself and not by the search (2026-12-20)

This is the spec of TASK-148. The master: the search has not made the NPC climb a block (the PoC of 13.47 had no climb), so the climb of a block is made by a part of its own, that is not the search: when a block of 1 m or less is on the line ahead of the body, the body goes straight at it with the button B held, hits it and climbs. The part is only for this, and the log has its own code so that what the body does can be read.

#### 13.48.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | `Ways.BlockAhead` | True when, on the line along the heading from the body, the first solid column is a block that can be climbed (13.45: the column before it is ground, and the floor over it is at most `CLIMB_MOST` over the feet), the floor is all the way to it (no gap on the line), and it is at most `Climb.AHEAD` (3 m) away. It gives the height of the top and the distance to the face. The check of 13.45 and this one are one piece of code. |
| 2 | `Climb` | A part of the mind with no search and no way. When the body is on the ground, `BlockAhead` is true, and the pause is over, it begins: it keeps the heading of that time. |
| 3 | The buttons | While it is on: when the heading is more than 8 degrees from the kept heading, the turn buttons (left or right) alone; if not, B and up (`Run` and `Up`). |
| 4 | The end | It ends when the feet are within 0.1 m of the top (a climb that is done, counted in `Climbs`), or after 4 seconds (counted in `Failures`, and a pause of 2 seconds before it begins again). |
| 5 | The guide | `Guide.Next` asks the `Climb` first, before the walk of a step and before any plan. When it gives buttons, those are the buttons of the call, with the code `G12` and the height of the top as the value; a way that was walked is let go, and a new way is planned when the climb ends. It is not asked in a jump, a climb or a drop that is walked. |
| 6 | The log | `G12` is a new row of the table of the guide in `docs/npc_log_spec.md` 5.1. |
| 7 | Not changed | The search, the costs, the jumps (13.45), the faces of the way (13.46) and the cost of 13.47. |
| 8 | The switch | `Guide.BlockClimb` is true at the start. The tests of the search on the desk levels (`GuideLevelTests` for the way to Home, and the G10 test of `GuideMindTests`) put it off, because they are about the search and the desk body is not the real body. |
| 9 | Not seen | The PC runs. What the body does at the top (it plans again from there). A block that is not on the line of the heading is not climbed by this part. Whether the climb of a block makes the body fall in a level (the desk run that fell, level 1, run 4, was not looked into: it was put off). The rule that the part is not asked in a jump, a climb or a drop that is walked has no test. |

#### 13.48.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | `BlockAhead` with a block of 1 m 2 m ahead | True, the top at the height of the block, the distance of the face |
| 2 | `BlockAhead` with a block of 1.5 m, a block 4 m ahead, a block behind, a block to the side, and a floor only | False |
| 3 | `Climb` with a block ahead, on the ground | Gives `Run` and `Up`, and is on |
| 4 | `Climb` in the air, or in the pause | Does not begin |
| 5 | `Climb` when the heading is 20 degrees from the kept heading | Gives a turn button alone |
| 6 | `Climb` when the feet are at the top | Ends, `Climbs` is 1 |
| 7 | `Climb` after 4 seconds | Ends, `Failures` is 1, and no new climb for 2 seconds |
| 8 | `Climb` called 100 times | No memory is taken |
| 9 | `BlockAhead` with a gap of 1 m before the block, and with floor all the way | False, and true |
| 10 | `Guide` with a block 2 m ahead and Home to the side | The call gives `Run` and `Up`, and `Climbing` is true |
| 11 | `Guide` with no block ahead, and with `BlockClimb` put off | The part does not climb |

The tests are in `Tests~/CoreTests/ClimbTests.cs`. Changes of the code that make a test fail: no turn button, no end by time, no pause, a climb that begins in the air, an end by a wrong room, no call from the guide, no floor all the way. The whole set is 1312 passed, 3 skipped, 52 seconds.

### 13.49 With Home not known, a block is faced head-on and climbed (2026-12-20)

This is the spec of TASK-149. The master: while Home is not known the body goes at a block face on, with B held (the part of 13.48 only looked along the heading, so a block beside the start was not climbed). The part now looks in a fan, goes to the place from where a block is straight ahead of a face, turns to the face, and climbs.

#### 13.49.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The switch | `Climb.Next` has the argument `seek`. The guide gives `seek` true while Home is not known (`HomeKnown` is false), and false when it is known. With `seek` false the part is the part of 13.48, not changed. |
| 2 | Facing | The faces of the blocks lie square to the world, so a head-on heading is 0, 90, 180 or 270 degrees. With `seek` true the part looks along each of these four that is at most 100 degrees from the heading of the body. |
| 3 | The shift | For each such direction it also looks from places that are shifted across it by 0, 0.5, 1, 1.5 m on both sides (`SHIFT`, `SHIFT_MOST`). A look is `Ways.BlockAhead` (13.48 rule 1, at most `AHEAD`, with floor all the way). |
| 4 | The pick | The look that has the lowest value of: the shift in m, plus half the distance of the face in m, plus the turn from the body in degrees over 90. The look is made at most once in 6 calls while the part is not on (`LOOK_EVERY`). |
| 5 | The phases | With a shift over 0.2 m the part first goes to the place of the shift: the turn button alone when the heading is more than 8 degrees from the direction of that place, if not B and up (B alone does not move the body). It is there at 0.25 m. Then it turns to the head-on heading with the turn buttons alone, and with B and up goes at the face. When the shift is 0.2 m or less the first phase is not made. |
| 6 | The end | As 13.48 rule 4: done when the feet are within 0.1 m of the top; 4 seconds for the phase that goes at the face (the time starts with that phase), and a time of 4 seconds for the phase that goes to the place; if it is not done, `Failures` and the pause of 2 seconds. |
| 7 | The guide | `Guide.Next` asks the part as in 13.48 rule 5, and the log code is `G12` in all the phases. |
| 8 | Not changed | The search, the costs, and what is done when Home is known. |
| 9 | Not seen | The PC runs. Whether the place of the shift is free to walk to (the floor is looked at from the place of the shift, not along the way to it). A block whose face is not square to the world. What is done when no block is in view (the edge search of 13.22 goes on). |

#### 13.49.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | `seek` true, a block straight ahead | `Run` and `Up`, as with `seek` false |
| 2 | `seek` true, the body 40 degrees from the head-on heading | The turn button alone, to the head-on heading |
| 3 | `seek` true, a block 1 m aside | Turn button alone toward the place, then B and up, then the turn to the face, then B and up |
| 4 | `seek` true, a block behind, a block of 1.5 m | The part does not begin |
| 5 | `seek` false, a block 1 m aside | The part does not begin |
| 6 | `seek` true, called 100 times | No memory is taken |
| 7 | `Guide` with Home not known and a block 1 m aside | `Climbing` is true, and with Home known it is not |

The tests are in `Tests~/CoreTests/ClimbTests.cs`.

Changes of the code that make a test fail: a fan of 300 degrees (a block behind is climbed), no shift (a block aside is not found), the guide that gives `seek` false, B and up on the way to the place of the shift, and a place that is never reached. The tests of the search on the desk level that wants a top (`GuideMindTests`) put `BlockClimb` off, as in 13.48 rule 8. The whole set is 1319 passed, 3 skipped, 52 seconds.

### 13.50 The middle of a block, the try again with a step back, and the fall (2026-12-20)

This is the spec of TASK-150. The PoC of 13.49 (3 runs of level 1: 50.0 s over, 31.6 s fell, 14.5 s fell) read from the log: of 17 climbs (`G12`) only 4 rose (and 9 went 4 s with no rise at all), and 2 falls were in a climb. The master: a block is climbed only when the body is straight on the middle of its face; the side of a floor need not be the middle; when a try fails the body goes back one step with the button back, with no turn, and tries again.

#### 13.50.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | `Ways.BlockSide` | For the face that `BlockAhead` met, it looks across the face from a point 0.1 m past it, every 0.125 m up to 1.25 m each side, while the column is solid. True with the middle of that run (across the line, right is positive) when the run is 1 m wide or less: a block (1 m or 0.5 m). False when it is wider: the side of a floor. |
| 2 | The place to stand | With `seek` on, the part stands at the middle of a block: the place of the shift is moved across by that middle, so the body is straight on the middle of the face (the turn to the head-on direction is as 13.49). For the side of a floor there is no move: the body faces it where it is. |
| 3 | A try | A try is the phase at the face (B and up). It is over when the feet are within 0.1 m of the top (done), or after `TRY` (2 s), or after `STALL` (1 s) with the feet less than `RISE_LEAST` (0.1 m) over the feet at the start of the try. |
| 4 | Back | When a try is over and the body has gone back less than `RETRIES` (2) times, it goes back: the button `Down` alone (no turn button, no B), until it is `BACK` (0.5 m) from where the going back began, or after `BACK_TIME` (1 s). Then a new try begins (the turn to the face if the heading is more than 8 degrees off, if not B and up). |
| 5 | Give up | When a try is over and the body has gone back 2 times, or all the tries take more than `TIME` (8 s): the climb is given up, `Failures` is counted and the pause of 2 s begins (it was 4 s for one climb in 13.48). |
| 6 | The fall | When the feet are more than `FALL` (0.5 m) under the feet at the start, the climb is given up (rule 5). |
| 7 | The rule for `seek` false | The tries, the going back and the fall (rules 3 to 6) are the same for the line of 13.48. The middle (rules 1 and 2) is only with `seek` on. |
| 8 | Not changed | The search, the costs, the guide, the log code `G12`. |
| 9 | Not seen | The PC runs, and whether `Down` alone makes the real body walk back. The edge of a floor in the walk to the place of the shift (no check of floor there). The face of a block that is not 1 m or 0.5 m. How wide the face is, is read at the height of the feet, with a look every 0.125 m, so the middle is right to about 0.06 m. |

#### 13.50.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | `BlockSide` for a block of 1 m and one of 0.5 m | True, and the middle across the line |
| 2 | `BlockSide` for a face 3 m wide | False |
| 3 | `seek` on, a face 3 m wide, the body off its middle | Faces it where it is: B and up |
| 4 | `seek` on, a block of 1 m, the body 0.3 m off its middle | Goes to the middle first (turn button) |
| 5 | `seek` on, a block of 0.5 m aside | Goes to its middle, and turns to the face there |
| 6 | A try with no rise for 1 s | `Down` alone, no turn, until 0.5 m back, then it turns to the face again |
| 7 | A try that rises slowly | Goes on until 2 s, then goes back |
| 8 | Two times back and a third failed try | Gives up, `Failures` is 1, and the pause |
| 9 | The feet 0.6 m under the start | Ends as a failure |
| 10 | The changed tests of 13.48 and 13.49 | The limit of all the tries is 8 s (it was 4 s); the body that goes to the place of a 1 m block arrives at its middle |

The tests are in `Tests~/CoreTests/ClimbTests.cs`.

Changes of the code that make a test fail: no limit for a try with no rise, no going back, going back with B held, no check of the fall, a middle that is always 0, a wide face taken as a block, no limit of 2 s for a try, and a going back of 0 m. The whole set is 1328 passed, 3 skipped, 50 seconds.

#### 13.50.3 A mistake found in the PoC of 13.50

The log of the PoC (3 runs of level 1, all 50.0 s over, no fall) showed 12 of 13 climbs with the body at the same place for 8 s: the button held was B alone, and B alone does not move the body (the speed was 0). The walk to the place of the shift (13.49 rule 5) now holds B and up. Two tests (a block 1 m aside, a block 0.5 m aside) held B alone as the expected value, and now hold B and up. The whole set is 1328 passed, 3 skipped, 51 seconds.

### 13.51 The climb ends on the top, and the body is sent back only when it has failed (2026-12-20)

This is the spec of TASK-151. The PoC of 13.50 after the fix of B and up (3 runs of level 1, all 50.0 s over, no fall) read from the log: the body went to the face and rose 0.5 to 0.9 m, then the buttons were none (the code `G03`, in the air) and it fell. In 1 log the button back (`Down`) was held when the body was at 0.65 m from the start and the face was 1.83 m away. The master: the climb is not done, B and up were not held enough (do not stop at 1 m), and the body must not go back when the climb has not failed.

#### 13.51.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The end of a climb | The climb is done when the feet are within `ROOM` (0.1 m) of the top and the body is on the ground (it was: in the air too). In the air the part goes on holding B and up. |
| 2 | A try that has failed | A try has failed when, for `STALL` (1 s), the feet did not rise more than `RISE_LEAST` (0.1 m) and the body did not move more than `MOVED` (0.1 m). A rise of 0.1 m or a move of 0.1 m puts the mark (place, feet, time) at the body again, so a body that runs to the face, or goes up, is not sent back. |
| 3 | The mark | The mark is put at the start of every try: when the body is at the place of the shift, when a climb begins, and when it has gone back. |
| 4 | The limit of 2 s | The limit of 2 s for a try (13.50 rule 3) is not made. The limits that stay are the 8 s for all the tries (`TIME`), the fall (`FALL`) and the 2 going back (`RETRIES`). |
| 5 | Not changed | The going back (rule 4 of 13.50), the middle of a block, the fall, the log code `G12`. |
| 6 | Not seen | The PC runs. The height of the block of the start of level 1 is not in the log, so it is not known if the early end of the climb (rule 1) is the only cause of the fall. A body that is held by a wall and moves 0.1 m by itself is taken as one that goes on. |

#### 13.51.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | The feet at the top, in the air | The part goes on with B and up, `Climbs` is 0; on the ground the climb ends, `Climbs` is 1 |
| 2 | A body that moves to the face for 3 s | Never sent back |
| 3 | A body that keeps rising for 3 s | Never sent back |
| 4 | A body that stands still with no rise for 1 s | Sent back with `Down` alone (as 13.50) |
| 5 | Two times back and a third failed try | Gives up (as 13.50, with the places that the new rule needs) |

The test of the limit of 2 s (13.50 test 7) is taken out. The tests are in `Tests~/CoreTests/ClimbTests.cs`.

Changes of the code that make a test fail: an end of the climb in the air, a move that does not put the mark again, a rise that does not put the mark again, no limit of 1 s, and a move of 9 m. The whole set is 1330 passed, 3 skipped, 49 seconds.

### 13.52 The climb is done over the top, and a run that goes too far is given up (2026-12-20)

This is the spec of TASK-152. The PoC of 13.51 (one run came back: 14.4 s, fell) read from the log: the body rose to the height of the top of the block (0.987 and 1.016) but stayed at the wall (z 1.83 to 1.85), the buttons were none, and it fell down the wall. Then in the next climb the body ran 8 m straight on (z from 1.83 to 10.0, 6 s of B and up) with nothing in front of it, because a body that moves was taken as one that goes on (13.51 rule 2), and it ran off the edge of the floor.

#### 13.52.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The end of a climb | The climb is done when the body is on the ground, the feet are within `ROOM` (0.1 m) of the top, and a floor of that height is under the body and under a point `TOP_AHEAD` (0.15 m) ahead of it along the aim (`Ways.OnTop`). A body that is at the wall at the height of the top is not done: B and up are held. |
| 2 | A run that goes too far | When the body is more than `TRY_MOST` (4 m) from the place where the try began, the climb is given up (`Failures` is counted and the pause of 2 s begins). The face is at most 3 m (`AHEAD`) from the place, so 4 m is a run past it. |
| 3 | Not changed | The going back, the fall, the middle of a block, the log code `G12`. |
| 4 | Not seen | The PC runs. The log has no count of the climbs that were done, so it is not known if the end of the climb at the wall was the only cause. How far from the edge of the block the body stands when the floor is under it (the margin is 0.15 m). |

#### 13.52.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | The feet at the top, on the ground, at the wall | The part goes on with B and up, `Climbs` is 0; over the top the climb is done |
| 2 | A run of 3.5 m from the start of the try | The part goes on |
| 3 | A run of 4.5 m from the start of the try | Given up, `Failures` is 1 |

The tests are in `Tests~/CoreTests/ClimbTests.cs`.

Changes of the code that make a test fail: no check that the body is over the top, a limit of 99 m, a limit of 1 m, and a point 5 m ahead. The whole set is 1332 passed, 3 skipped, 50 seconds.

### 13.53 A go that is held at a wall becomes a try (2026-12-20)

This is the spec of TASK-153. The PoC of 13.52 (3 runs of level 1: over 50.0, over 50.0, clear 48.4, no fall) read from the log: the going back (`bdown`) was in no line of the 3 logs, and the longest stretches of `G12` (about 7 s) show the body at the same place with B and up held and the speed 0: in the first run at x −1.670 on the floor (feet 0.055), in the second run on a floor of 1.555 at z 9.330. The cause is in `Climb.Next`: the check for a body that stands still (13.51 rule 2) is made only in the try; the going to the place of the shift (the phase `GO`) ends only when the body is within `THERE` (0.25 m) of the place, so a body that is held at a wall on the way is never checked and holds B and up till the limit of `TIME` (8 s).

#### 13.53.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The mark in the going | The mark (13.51 rule 3) is put when the going begins, at every call that gives a turn button, and when the feet rise more than `RISE_LEAST` or the body moves more than `MOVED` from the mark |
| 2 | A going that is held | When B and up are held and for `STALL` (1 s) from the mark the feet did not rise and the body did not move, the going ends and a try begins at the place of the body (the mark of the try is put again). The going back of 13.50 then works as before after 1 s more |
| 3 | A turn is not a hold | The time of a turn is not counted: the mark is put at every call that gives a turn button |
| 4 | Not changed | The try, the going back, `TIME`, `FALL`, `TRY_MOST`, the middle of a block, the log code `G12` |
| 5 | Not seen | The PC runs after this part. Whether the try at that place climbs is not known: it depends on the face that the body is at |

#### 13.53.2 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | A going held at a wall, 0.9 s and 1.2 s | At 0.9 s B and up; at 1.2 s the try turns to the face; 1.3 s more: `Down` alone; `Failures` is 0 |
| 2 | A going that turns for 3 s | Left every time; 0.5 s after the last turn it is not held |
| 3 | A going that moves 0.15 m every 0.5 s | B and up every time, never a try |

The tests are in `Tests~/CoreTests/ClimbTests.cs`.

Changes of the code that make a test fail: no limit of 1 s in the going, a turn that does not put the mark, and a move that does not put the mark. The mark at the start of the going has its test from 2026-12-22: it is needed only for a second going from the same place, since a body that is far from the old mark puts a new one by itself. The whole set is 1335 passed, 3 skipped, 49 seconds.

### 13.54 The guide stops to think only when it needs a new way (2026-12-22)

The spec of the stop `G11`. It was not made: 13.60 takes away the cause, and the stop with it.

#### 13.54.1 What was measured

The move logs of 12 runs on the PC (2026-12-19 and 2026-12-20) have 122 stops, 93.7 s in all, 7.8 s in a run.

| No. | Point | Fact |
| --- | --- | --- |
| 1 | Stops with no need | In 34.8 s of the 93.7 s the body was on the leaf it wanted, with steps of its way still to walk. After the stop it went on with the same way |
| 2 | The other stops | The way was at its end or had failed, so a new way was needed, and the steps of the leaves near a box that was just seen were not made yet |
| 3 | The time of a frame | 13.4 ms in a frame that thinks (5 leaves), 10.4 ms in the others (1 leaf): 0.74 ms for a leaf |
| 4 | The size of a stop | 57 frames, 286 leaves in the mean; 262 frames (4.9 s), 1310 leaves at the most |

The plan of before (`HANDOFF.md`: with Home not known, do not stop) is not taken. The search would then make all the leaves that wait in one frame: 286 leaves are 0.2 s and 1310 leaves are 1 s in which the whole game stands still.

#### 13.54.2 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | A way is still held | When there is a way, a step of it is left, the body is on the leaf it wants and no turn to look is being made, the guide does not think. It begins the next step in the same call |
| 2 | A new way is needed | As before: it gives no button till the line of the leaves is empty (13.28 rule 6) |
| 3 | A turn to look | As before: it thinks first, since the turn asks the search if a way is in view |
| 4 | More leaves while it walks | `WARM` goes from 1 to 3 leaves in a frame, so that not so many are left when the body stops. `THINK` stays 4 |
| 5 | Not changed | The search, the costs, the ways, the climb of a block (`G12`), the look, zero garbage |

#### 13.54.3 Decision table

| No. | A way with a step left | On the leaf it wants | A turn to look | Leaves wait | What the guide does |
| --- | --- | --- | --- | --- | --- |
| 1 | yes | yes | no | yes | walks on (new) |
| 2 | yes | yes | yes | yes | thinks |
| 3 | yes | no | any | yes | thinks |
| 4 | no | any | any | yes | thinks |
| 5 | any | any | any | no | as before |

#### 13.54.4 The tests

| No. | Test | What it shows |
| --- | --- | --- |
| 1 | The tree learns a box near while a step is walked, and the step ends on the leaf it wants | The next call gives buttons, `Thinking` is false |
| 2 | The same, and the body is on another leaf | It thinks, with no button |
| 3 | The same, and the way has no step left | It thinks, with no button |
| 4 | The same, and a turn to look is on | It thinks, with no button |
| 5 | A step that failed | It thinks before the new way |
| 6 | A frame of a walk | 3 leaves are made at the most |
| 7 | 100 calls of case 1 | 0 bytes of garbage |

#### 13.54.5 What to look for on the PC

From the same 12 logs the stops go from 7.8 s to near 2.7 s in a run. This is worked out from the logs and not seen. The cost is near 1.5 ms more in a frame of a walk (10.4 to 11.9 ms).

1. The seconds of `G11` in 3 runs of `Level_1`: under 4 s in each (6.0, 9.7 and 9.2 s in the last 3 runs of 2026-12-20).
2. No new fall, and no new stop at a wall: the body may walk on for a short time before the leaves near a new box are made. Before this part it went on with the same way too, only later.
3. The longest frame is not longer than before.

### 13.55 The checks that need no engine (2026-12-22)

The sandbox has no Unity. Three checks still hold the code to the C# 9 of Unity 6000.3.

| No. | Check | What it shows | What it does not show |
| --- | --- | --- | --- |
| 1 | `dotnet build Scripts/Modio.csproj`: every file of `Scripts`, as C# 9 | The code of `Scripts` builds | That Unity builds it |
| 2 | `BuildConventionTests`: the project file holds no list of files and says C# 9 | A new script can not be left out of check 1 | |
| 3 | `BuildConventionTests`: `Runtime` and `Editor` are read as C# 9, with the Unity names of `#if` set; only mistakes of form and of version are kept | No mistake in the form of the code, and no newer form of C# that the reader can see with no engine | A wrong type or call; how it runs |

A wrong type or call in `Runtime` and `Editor`, and how the body moves, are seen only on the PC.

### 13.56 Where the turns on the spot come from (2026-12-22)

This is a measure, and no rule is changed. It says how much of `W06` is needed.

What was read: 12 logs of the PC with a clear (`Measures~/2026-12-19_2`, `Measures~/2026-12-20_watch`, and one run of `Level_1` of 2026-12-20 at 12:04). The turns that `Climb` makes (`G12`) are in none of them: the full logs of those runs are not kept here.

| No. | Point | Read |
| --- | --- | --- |
| 1 | Turns, and their time | 317 turns, 16496 degrees, 11.5 s a run |
| 2 | The speed of a turn | The time is the degrees over 120 a second. Nothing is lost there |
| 3 | A turn that goes past its end and comes back | 0.1 s in all the runs. Nothing to put right |
| 4 | Turns of 120 degrees or more (the body goes back) | 32 turns, 3.4 s a run (30 in 100) |
| 5 | Turns of 60 to 120 degrees | 60 turns, 3.5 s a run (31 in 100) |
| 6 | Turns under 60 degrees | 225 turns, 4.5 s a run (39 in 100) |
| 7 | The first step of a new way to an edge or a top | 91 turns, 4.6 s a run (40 in 100). They hold 26 of the 46 turns of 90 degrees or more |

What it says:

1. The way a turn is made is right. The time comes from how many degrees the ways ask for, so a change of `Walk` would not make it less.
2. The most in one run was 22.9 s (`Level_1`, 57.4 s). In it the body went from the top at (2.2, 3.2) back to the edge at (1.5, 3.5) again and again: 8.2 s of turns were at a place where it had turned before. This log is from before the rule of forward (13.40) and the memory of tops (13.41), which were made for this.
3. The one log after the first form of 13.40 has 3.4 s of turns in 20.1 s. One run does not show that the fault is gone.

So no spec is written for `W06` now. The next step is on the PC: 3 runs of each level with the code of now, and the same reading. If the turns of row 4 are still 3 s a run or more, the pick of the goal (`Edges`, `Tops`) is looked at, and not the turn.

### 13.57 One place for each rule of the goals and the climb (2026-12-22)

This is the spec of TASK-154, step 1 of the work that puts the blocks in the way. The master: look for the same work done in two places first, and do not add by chance. This step changes nothing that the body does.

#### 13.57.1 What was made two times

| No. | The work | Where it was | Where it is now |
| --- | --- | --- | --- |
| 1 | A leaf that is done or blocked is no goal | `Tops`, `Edges`, `EdgeNotes` | `Trail.Closed` |
| 2 | The way that was tried takes the place of the way that is taken | `Tops.Trip`, `Guide` (the trip to an edge) | `Trail.TakeView` |
| 3 | The height of the body over its feet | `Guide.FEET`, `Walk.FEET` | `Walk.FEET`; `Guide.FEET` reads it |
| 4 | A heading made into the parts across and ahead | `Ways` (2), `Climb` (2), `Forward` | `Flat.Ray` |

#### 13.57.2 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | `Trail.Closed(leaf)` | True when the leaf is in `Done` or in `Blocked`. No other test is put in it: `Tops` and `Edges` ask different things of the stand, the seen leaves and the distance |
| 2 | `Trail.TakeView(way)` | The list given is emptied, and the steps of `ViewWay` are put in it in their order. `ViewWay` is not changed |
| 3 | `Flat.Ray(heading, out across, out ahead)` | The part to the right and the part ahead of a line of 1 m along the heading, from the same sum as before, so that every number stays the same to the last bit |
| 4 | Memory | No garbage |

#### 13.57.3 The tests that were not there

Each place of 13.57.1 was broken once (16 breaks). 9 breaks were seen by no test: the line of `BlockAhead` to the side, `BlockSide` to the side, the shift of `Climb` along the ahead line, `Climb` at the top (2), a blocked edge, and the two ways that are put in place of another. The last of them is the count of `EdgeNotes`, which was found while the change was made. 8 tests were written for them, and each break makes a test fail now.

#### 13.57.4 What is left for the steps after this

| No. | Point | State |
| --- | --- | --- |
| 1 | Two parts climb (`Climb`, and the climb of `Walk`) and two parts pick what to climb (`Tops`, and the look of `Climb`) | Step 2. It changes what the body does, so it is judged on the PC |
| 2 | The body that stands still is found in two ways (`Walk` 0.03 m and 0.6 s, `Climb` 0.1 m and 1 s) | Step 2 |
| 3 | `Climb` goes to its place with no look at the floor on the way | Step 2 |
| 4 | A climb that is given up is not told to `Tops`, and a climb that is done is not told to the mind | Step 2 |
| 5 | `Tops` does not know a block from a wide floor, and works only when the mind wants a top | Step 3 |
| 6 | The older crossing by pieces (`Crossing`, `Pieces`, `PieceCrossing`, `CrossingEdge`; 2305 lines) | To be taken out when it is seen on the PC that no game uses it. `ContactEdge` and `Touch` stay: `CellWalkEdge` uses them |

### 13.58 The blocks are in the way: one part picks, one part climbs (2026-12-22)

This is the spec of TASK-154, steps 2 and 3. The master: put the blocks in the way, and climb them; the part for the climb is there already, so do not make it again. Steps 2 and 3 are made at one time, since a `Climb` that does not look for a block by itself climbs less till `Tops` takes the blocks.

#### 13.58.1 Who does what

| No. | Work | Part | What is ended |
| --- | --- | --- | --- |
| 1 | Pick the block | `Tops.FindBlock`, asked by `Edges.PickEdge` | The look for a block in `Climb` (13.49 rules 1 to 4), and its wait after a climb that was given up |
| 2 | Go to the place before the block | `Walk` | |
| 3 | Climb | `Climb`, for every `Climb` step of a way | The climb in `Walk` (`W14`, `W15`, `W16`), and `Guide.BlockClimb` |

#### 13.58.2 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | When a block is picked | While Home is not known, at each pick of a goal, before the edges and before the tops that the mind wants. The mind is not asked |
| 2 | What a block is | A top that is `Ways.BLOCK_WIDE` (1 m) or less both ways (`Tree.SmallTop`), that the search gets to by a `Climb` (so a rise of 1 m or less, 13.44), at most `Tops.NEAR_TOP` (6 m) from the body, seen, and not behind by the rule of forward (13.40) |
| 3 | What is left out | A top that the body stood on (`Trail.StoodTops`), and one that was given up (`Trail.FailedTops`) |
| 4 | No look with no cause | When no box that is known can be such a block, no search is made |
| 5 | Which one | As 13.38.8: by the seed among those of a like cost |
| 6 | No block | As before: the top that the mind wants, or an edge |
| 7 | The way to it | The way that the pick has found is taken as it is. It ends with a `Climb`; if not, the pick is not taken |
| 8 | The place before the block | `Climb.Place`: on the line of the middle of the face, with 0.5 m or more to the face, with floor all the way to it. A run that is followed by a `Climb` ends there. With no such place the run ends at its leaf |
| 9 | The start of a climb | `Climb.Begin` is given the direction of the step (one of the four sides) and the height of the top. A body that is more than `SHIFT_LEAST` off the middle goes to the place of rule 8 first. A body with its face at the block goes back once, when there is floor behind it, since the real body takes hold only when it comes to a face |
| 10 | The climb | As 13.50 to 13.53: the turn, B and up, the end on the top, the two times back, the fall, the 8 s. New: the time of a turn is not a hold in the try, as it was not in the going (13.53 rule 3) |
| 11 | A climb that is done | The way is kept. When the body is on the top in another leaf than the one of the step: a leaf on the runs that follow is gone on from; on a block the body runs to the last leaf of the way on that top; on a wider floor a new plan is made. The mind is told (`MindReport`) |
| 13 | The log | `G12` for every call of a climb, with the kind 3. `W14`, `W15` and `W16` are not given any more |
| 14 | Memory | No garbage |

#### 13.58.3 The pick of a goal, as a table

| No. | Home known | A block of rules 2 and 3 | The mind wants a top | The goal |
| --- | --- | --- | --- | --- |
| 1 | no | yes | any | the block |
| 2 | no | no | yes | the near top, or an edge when there is none |
| 3 | no | no | no | an edge |
| 4 | yes | any | any | as before (13.38, 13.40.12) |

#### 13.58.4 Edge cases

| No. | Case | What is done |
| --- | --- | --- |
| 1 | The block is wider than 1 m one way | It is a floor and not a block |
| 2 | A block that is got to only by a jump or a drop | Not picked as a block |
| 3 | The way over the block of the pick is at its end | The body is on the top, the top is kept as stood on, and the next goal is picked there |
| 4 | The body falls in the climb | Given up (rule 12) |
| 5 | Home is seen in a climb | The climb is ended first; the way to Home is made after it |
| 6 | No floor to the middle of the face | The body climbs from where it is |
| 7 | A way to Home that has a `Climb` which fails again and again | Not changed: the search does not leave out a top that was given up. To be read in the logs |

#### 13.58.5 The tests

The tests are in `Tests~/CoreTests/BlockWayTests.cs` (the pick, the place, the steps of the guide) and `ClimbTests.cs` (the climb, which now begins by `Begin`). The first of them were seen to fail before the code was made; the later ones were added where a rule could be broken with no test that failed. Then each new rule was changed in the code, one at a time, and a test failed for each, but for one: the look at the floor on the line from the start of the run to the place before the block (`Guide.placeBefore`). It is kept, since it is there to stop a fall.

The time of the look for a block, here, from every 1 m of the floors of the three desk levels: 3 to 9 ms in the middle, and 19 to 69 ms at the most, when a block is near and no way climbs it. That is of the size of a look for an edge that finds none (42 to 77 ms).

#### 13.58.6 Not seen

The runs on the PC. That the body goes back by `Down` alone (`bdown` is in no log yet). A block whose sides are not on a line of the cells of 0.5 m: the search climbs it from some places only (13.44), so the way may go round to another side first.

### 13.59 The climb is done as soon as the body is over the top (2026-12-22)

This is the spec of TASK-154, the mend after the first runs of 13.58. The master: mend this first, then run it again on the PC. In the third run (`modio_move_20261222_131810.log`, 24.0 to 24.7 s) the body came up on a block with its middle at (-5.752, 10.0) and its top at 2.5. It was on the ground on that top, at x -5.27 to -5.35 and again at -5.86 to -6.40, and the climb did not end. The body ran on with B and up, went off the far side, and came down on a floor 1 m lower.

The cause: the end of a climb (13.52 rule 1) asked for a leaf that a body can stand in, under the body and 0.15 m ahead of it. A block whose sides are not on the lines of the cells has such leaves only in its middle: on this block from x -5.6 to -6.0. With the 0.15 m ahead only 0.35 m is left, and the body goes through it in less than 0.1 s, a part of it in the air.

#### 13.59.1 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The end of a climb | In place of 13.52 rule 1: the body is on the ground, the feet are within `ROOM` (0.1 m) of the top, and the middle of the body is over the top of a box of that height (`Tree.OverTop`). The leaves are not asked, and no point ahead |
| 2 | At the wall | The middle of the body is not over the top, so the climb goes on, as in 13.52 |
| 3 | Not changed | The turn, the try, the going back, the fall, the 4 m and the 8 s; the pick of a block (13.58); what the mind does to the pick |

#### 13.59.2 The place of the body, as a table

| No. | On the ground | Feet at the top | The middle of the body | The climb |
| --- | --- | --- | --- | --- |
| 1 | yes | yes | over the top, from the near side to the far side | done |
| 2 | yes | yes | before the near side (at the wall) | goes on |
| 3 | yes | yes | past the far side | goes on, till the fall or the 4 m |
| 4 | no | yes | over the top | goes on |
| 5 | yes | no | over the top | goes on |

#### 13.59.3 Why the near side is enough

Two climbs of the same run ended with the middle of the body 0.02 and 0.03 m in from the near side, and the body stayed on the top.

#### 13.59.4 The tests

`ClimbTests.cs`: seven places over the top of a block off the lines (five failed before the mend, and the two in the middle did not, as on the PC), and the four places of the rows 2 to 5. `BlockWayTests.cs`: from five places on such a top the guide has a floor under the body and goes on. Changes of the code that make a test fail: no look at the top, no look at the ground, no look at the height of the feet, and the look at the leaf as before.

### 13.60 One world, the ways made once, and flags for what is seen (2026-12-22)

This is the spec of TASK-155. The master: the body stops to think for too long; do not mend a part of it, change the ground it stands on. A thing such as Home is found only when the thing itself is seen: with something in the way it is not seen.

#### 13.60.1 The cause

| No. | Fact | Number |
| --- | --- | --- |
| 1 | The world does not move | 22 boxes in each level (5.7) |
| 2 | The NPC built a second world (`Known.Map`) from the parts of the boxes that the eye had seen | 36 to 50 parts for the 22 boxes, on the paths of 4 runs |
| 3 | Each new part put out the steps of every leaf in 7 m of it, and they were made again | 3990 to 9926 leaves made in a run, 6 to 10 times for each leaf |
| 4 | While leaves waited to be made the body stood still (`G11`) | 7.0 to 16.3 s in a run, 11.1 s in the mean of 6 runs, 36 percent of the time |

#### 13.60.2 The rules

| No. | Point | Rule |
| --- | --- | --- |
| 1 | One world | There is one tree, the true one. `Known.Map`, the parts, and `Tree.Learn` go out |
| 2 | The ways are made once | `StepTable` makes the steps of every floor leaf when the level starts, and never again. More than one NPC can read one table |
| 3 | What the NPC has of its own | The flags of the leaves that it has seen (`Seen`) |
| 4 | Which steps can be used | A step whose target leaf is seen. The leaf under the body may be one that is not seen |
| 5 | The answers of the tree | The tree does not change, so the answers of `Solid` and `Floor` are kept for each leaf the first time they are asked |
| 6 | No stop to think | `Kept`, `Guide.Thinking` and `G11` go out: there is nothing to wait for |
| 7 | A box that was not seen | A jump that a box is in the way of is not in the table, seen or not. No place that is not seen is gone to |
| 8 | A thing is found | When the middle of the thing is in reach and in the cone of the eye, and no box is on the straight line from the eye to it (`Known.SeesPlace`). The place over it or under it does not count, and a thing whose middle is hidden is not found, even when a side of it is in the open |
| 9 | A thing that was found | Its place is kept, also when it is hidden later |
| 10 | Home | Its middle is the middle of its collider. Only Home uses rule 8 now |
| 11 | Boxes that move | Not in this part (TASK-120). Then the steps of the leaves near the box that moved are made again, and no others |
| 12 | Memory | No garbage after the start of the level |

#### 13.60.3 Is the thing found: a table

| No. | In reach | In the cone | A box on the line to the middle | Found |
| --- | --- | --- | --- | --- |
| 1 | yes | yes | no | yes |
| 2 | yes | yes | yes | no |
| 3 | yes | no | no | no |
| 4 | no | yes | no | no |

#### 13.60.4 The measures of success

| No. | Measure | Before | Goal | Where it is read |
| --- | --- | --- | --- | --- |
| 1 | The seconds on the ground at rest with no button, for any reason | 11.1 in the mean (7.0 to 16.3) | 0.2 or less in each of 3 runs | the move log |
| 2 | The leaves whose steps are made | 3990 to 9926 in a run | each floor leaf once | the tests, and the head of the log |
| 3 | The time to make them at the start | not measured | 1 s or less | the head of the log |
| 4 | The longest frame, by the clock that has no upper limit | near 0.13 s | not longer | the move log |
| 5 | Garbage | 0 | 0 | the tests |
| 6 | Home found while it is hidden | not measured | never | the tests, and the head of the log |

The count of the climbs, the seconds to Home and the falls are told, but they are no goal here: the first two change with the mind, and the fall that was seen has another cause (two floors side by side).

#### 13.60.5 The log and the tool

| No. | Where | What |
| --- | --- | --- |
| 1 | Each record | `D` and the seconds of the frame by the clock with no upper limit. `K` is now the count of the leaves that are seen |
| 2 | A line `marks` after the head | the leaves of the table and the seconds to make it; the middle of Home; and, once Home is found, the place of the eye, the heading and the reach |
| 3 | `Tools~/Measure` | the seconds at rest with no button, the longest frame, the leaves and the seconds of the table, and whether Home can be seen from the place where it was found, by the boxes of the log |

#### 13.60.6 Edge cases

| No. | Case | What is done |
| --- | --- | --- |
| 1 | The body stands on a leaf that is not seen | Its steps to the leaves that are seen can be used |
| 2 | A floor that is seen at two ends and not between | Not walked over till the middle is seen (before, it was taken as one floor) |
| 3 | A level with no box | The table is empty, and there is no way |
| 4 | The line to the thing only touches a side of a box | Not hidden |
| 5 | The thing is in a box | Hidden |
| 6 | The scene has no Home | Nothing is looked for |
