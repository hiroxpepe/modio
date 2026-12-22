# TASKLIST

Work items still open for this repository. Any person may put in a new
item; the person who does the work marks it done (`+ [x]`) and puts the
change in as a commit.

Tasks that are over are in `docs/done/TASKLIST.md`. A new task takes the number
after the greatest one of the two files.

<!-- format: v1 | fields: status, id, title, phase -->

+ [ ] TASK-015 [PHASE-06]: Join Modio to stemic, and check it by real play
+ [ ] TASK-020 [PHASE-XX]: Hold real, given classic console-era AI patterns, for seeking to check against
+ [ ] TASK-022 [PHASE-XX]: Add the Unity Tag edge (`GameObject.CompareTag`) for `TargetMarkLogic`
+ [ ] TASK-026 [PHASE-02]: The thin Unity edge, reading Sight's five numbers from germio (built; the real check is open)
+ [ ] TASK-027 [PHASE-02]: The thin Unity edge, reading transform.forward (built; the real check is open)
+ [ ] TASK-028 [PHASE-02]: The thin Unity edge, the broad sphere call alone (built; the real check is open)
+ [ ] TASK-029 [PHASE-02]: The name interface, asking germio for a kind and an id (built; the real check is open)
+ [ ] TASK-030 [PHASE-02]: The thin Unity edge, one ray call alone (built; the real check is open)
+ [ ] TASK-031 [PHASE-02]: Prove zero garbage across a whole tick, by a real Play Mode test
+ [ ] TASK-039 [PHASE-XX]: Add DeedRunner, one per NPC, driving its own deed each tick
+ [ ] TASK-040 [PHASE-XX]: Check that the Tag list of `stemic` holds one entry for each named item
+ [ ] TASK-041 [PHASE-XX]: Carry the Tag text through `Found` and `TargetMark` to `update_inventory.key`
+ [ ] TASK-065 [PHASE-06]: Make the map only from what the eye of the NPC has seen
+ [ ] TASK-066 [PHASE-06]: Give the buttons to the body of the NPC only, not to the player
+ [ ] TASK-067 [PHASE-06]: Make the NPC press Start in the right order, from Title to Ending
+ [ ] TASK-069 [PHASE-06]: Let the map of cells take one box at a time
+ [ ] TASK-070 [PHASE-06]: Tell which cells the eye sees
+ [ ] TASK-071 [PHASE-06]: Know Home only after it has been seen
+ [ ] TASK-072 [PHASE-06]: Go to the edge of the known when Home is not seen
+ [ ] TASK-074 [PHASE-06]: Show the cells that are not seen, for the one who looks
+ [ ] TASK-075 [PHASE-06]: Give the mind two doors and let fear and sense of direction show
+ [ ] TASK-076 [PHASE-06]: Press Start at Title and Ending by a part of the scene
+ [ ] TASK-077 [PHASE-06]: Reach Home with only what is seen, with no turn of the body yet
+ [ ] TASK-078 [PHASE-06]: Keep the way and the guide at zero garbage
+ [ ] TASK-088 [PHASE-06]: Pick the way of Goal, Edge and Look by the seed of the run
+ [ ] TASK-089 [PHASE-06]: Make each run reach Home for every seed
+ [ ] TASK-090 [PHASE-06]: Use one height of the body (0.8 m) for every question of room
+ [ ] TASK-091 [PHASE-06]: Give a climb only where the RayBox touches the piece
+ [ ] TASK-092 [PHASE-06]: End a step as done only at its target, else as failed
+ [ ] TASK-100 [PHASE-06]: Find why the guide ends with no way after it comes down to a lower floor
+ [ ] TASK-104 [PHASE-06]: Put the panels on the side of a wall that is climbed, as bright when in view and pale when seen
+ [ ] TASK-113 [PHASE-06]: Switch CellWalkEdge to the cell tree and judge it by 13.10 on the PC
+ [ ] TASK-114 [PHASE-06]: End the old cell code and its tests (D7 of 13.9)
+ [ ] TASK-120 [PHASE-06]: Make the tree, the route and the panels work with boxes that move
+ [ ] TASK-122 [PHASE-06]: Make the body turn only at rest, with a guard in the code (13.19)
+ [ ] TASK-124 [PHASE-06]: Write the full log of an NPC frame by frame, with the reason of each button (`docs/npc_log_spec.md`)
+ [ ] TASK-125 [PHASE-06]: Put the cost of a turn in the search, so that the body turns less at rest (13.22)
+ [ ] TASK-126 [PHASE-06]: Ask for room to stop after a landing before a jump is put in the search (13.23)
+ [ ] TASK-127 [PHASE-06]: Hold the speed at a landing under a cap from the room, and ask for the room at the least speed (13.24)
+ [ ] TASK-132 [PHASE-06]: Make `Ways.Steps` quicker and keep every frame of the guide under 0.020 s (13.28, still to do)
+ [ ] TASK-134 [PHASE-06]: Give the search the long jumps of the body, and room round every flight, for different ways (13.31)
+ [ ] TASK-136 [PHASE-06]: Make the near tops stops on the way, by widening the goal of `Tops` (13.38, steps 1 and 2 and the cut of the tree made on the desk, not yet seen on the PC)
+ [ ] TASK-138 [PHASE-06]: Find why the new jumps from small floors to small low blocks do not land (13.38.12)
+ [ ] TASK-140 [PHASE-06]: The mode to watch the NPC in the menu Tools of the editor: NPC play and NPC log (13.39; the part with no Unity is made with tests; the repair with WatchRun is not yet seen on the PC)
+ [ ] TASK-139 [PHASE-06]: Bug: the memory of tops marks a leaf and not a top, so the same top is a stop again (13.38.13; spec 13.41, made with tests, not yet seen on the PC)
+ [ ] TASK-141 [PHASE-06]: The sense of forward before Home is seen: no goal behind the body by more than 1 m (13.40; made with tests, not yet seen on the PC)

## Detail

### TASK-015

Put Modio into `stemic`, driving `place_curious` and
`company_seeking`, and check by real play that each truly seeks,
remembers, and acts on both.

**Checked live, this same session: three of four things owed here
now stand, not "not yet written" as this whole task once read:**

| Owed by                   | What                                                                                                                                                                                 | State                                                                      |
| ------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------------------------------------------------------- |
| `animo`                   | the two personas — checked live, `examples/poc_pair.json` names both `place_curious` and `company_seeking` outright (its own TASK-013, closed).                                      | Done                                                                       |
| `germio`                  | `Rule.actor`, `request_deed`, `update_need` (its own TASK-016 to TASK-039).                                                                                                          | Done — every one closed `[x]`, or dropped `[xx]` for a real, given reason. |
| Modio                     | everything in PHASE-02 to PHASE-05 here.                                                                                                                                             | Done                                                                       |
| Bridge                    | a real, given `IMind` wired to `animo.Engine` — no such wiring exists yet at all (see TASK-021 below). Without it, all three of the above stand apart, never joined.                 | Not started — the one true, real gap left                                  |
| `Runtime/`                | asking Unity's own real `Physics`, filling the seek list each tick (`docs/modio_spec.md` §3.7, §3.7.3). Now its own task, TASK-024, standing on TASK-023 and `germio`'s TASK-067.    | Not started — this whole task's own second real gap                        |
| `stemic`, not code at all | two given models, an Animator Controller, both `germio` Rule sets, two given prefabs, placed in a real level, checked to play — its own TASK-018 to TASK-026, every one `[ ]` still. | Not started                                                                |

**So this whole task's own true block is never `animo`, `germio`, or
Modio's own build alone — three real, given gaps stand together:
the `EngineMind` bridge (TASK-021, below), `Runtime/` (`Physics`
itself, never yet built), and `stemic`'s own whole given set of
real assets (TASK-018 to TASK-026, not one line of code among
them). Real play still needs a real Windows Unity open for the
last two, but `EngineMind` is buildable on this whole machine right
now, `dotnet test` and all.**

### TASK-020

**A real, given memo, held here for real testing to check against once
`stemic` play begins (TASK-015).** Fifteen real, given AI patterns,
each one drawn from a real, named classic console-era game, each written as
one whole real Rule, the same true shape as `germio`'s own
`deed_rule.json` fixture — `actor` names a real `animo` Persona,
`request_deed` is `Modio`'s own true domain, and the inner `command`'s
own `update_need` spends (or, once, raises) that same real Persona's
own Need, closing the whole real loop in one, given JSON shape:

**1. Ghost gives chase once seen (Pac-Man).**

```json
{
    "id": "rule_chase",
    "actor": "ghost_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Player",
                "reach": 8.0,
                "spread": 360.0
            },
            "motion": "walk",
            "until": {
                "meets": "$target"
            },
            "command": {
                "update_need": [
                    {
                        "key": "hunger",
                        "delta": -30.0
                    }
                ]
            }
        }
    }
}
```

**2. A hint given once, never twice (The Legend of Zelda).**

```json
{
    "id": "rule_hint",
    "actor": "oldman_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Player",
                "reach": 3.0
            },
            "condition": "history.count(kind=told, target_id=$target) == 0",
            "act": "give_hint",
            "command": {
                "update_need": [
                    {
                        "key": "duty",
                        "delta": -40.0
                    }
                ],
                "record_event": {
                    "kind": "told",
                    "target_id": "$target"
                }
            }
        }
    }
}
```

**3. A merchant's own true sale, once a real day (Dragon Quest).**

```json
{
    "id": "rule_sale",
    "actor": "merchant_01",
    "command": {
        "request_deed": {
            "condition": "history.time_since(kind=discounted) > 86400",
            "act": "sell_discount",
            "command": {
                "update_need": [
                    {
                        "key": "generosity",
                        "delta": -20.0
                    }
                ],
                "record_event": {
                    "kind": "discounted"
                }
            }
        }
    }
}
```

**4. A guard's own true alert (Metal Gear).**

```json
{
    "id": "rule_alert",
    "actor": "guard_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Player",
                "reach": 20.0,
                "spread": 60.0
            },
            "act": "alert",
            "command": {
                "update_need": [
                    {
                        "key": "vigilance",
                        "delta": -25.0
                    }
                ],
                "set_flag": {
                    "key": "spotted_player",
                    "value": true
                }
            }
        }
    }
}
```

**5. Turn at a wall, back and forth (Super Mario Bros.).**

```json
{
    "id": "rule_patrol",
    "actor": "goomba_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Wall",
                "reach": 1.0
            },
            "motion": "walk",
            "until": {
                "meets": "$target"
            },
            "act": "turn_around",
            "command": {
                "update_need": [
                    {
                        "key": "wander",
                        "delta": -10.0
                    }
                ]
            }
        }
    }
}
```

**6. Never step the same floor twice running (Ice Climb).**

```json
{
    "id": "rule_wander",
    "actor": "topi_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Floor",
                "reach": 5.0
            },
            "condition": "history.time_since(kind=stepped, target_id=$target) > 5",
            "motion": "walk",
            "command": {
                "update_need": [
                    {
                        "key": "curiosity",
                        "delta": -15.0
                    }
                ],
                "record_event": {
                    "kind": "stepped",
                    "target_id": "$target"
                }
            }
        }
    }
}
```

**7. Flee once `animo`'s own `fear` sits past its true threshold (Kirby).**

```json
{
    "id": "rule_flee",
    "actor": "enemy_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Escape_Point",
                "reach": 50.0
            },
            "motion": "run",
            "command": {
                "update_need": [
                    {
                        "key": "fear",
                        "delta": -50.0
                    }
                ]
            }
        }
    }
}
```

**8. A fixed turret, given a true line of sight (Contra).**

```json
{
    "id": "rule_shoot",
    "actor": "turret_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Player",
                "reach": 15.0,
                "spread": 30.0
            },
            "act": "shoot",
            "command": {
                "update_need": [
                    {
                        "key": "aggression",
                        "delta": -35.0
                    }
                ]
            }
        }
    }
}
```

**9. Climb the one true ladder not yet climbed a real, given while (Donkey Kong).**

```json
{
    "id": "rule_climb",
    "actor": "kong_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Ladder",
                "reach": 10.0
            },
            "condition": "history.time_since(kind=climbed, target_id=$target) > 10",
            "motion": "climb",
            "command": {
                "update_need": [
                    {
                        "key": "caution",
                        "delta": -20.0
                    }
                ],
                "record_event": {
                    "kind": "climbed",
                    "target_id": "$target"
                }
            }
        }
    }
}
```

**10. A field monster's own true wander, never the same ground twice running (Dragon Quest).**

```json
{
    "id": "rule_roam",
    "actor": "slime_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Ground"
            },
            "motion": "walk",
            "condition": "history.time_since(kind=visited, target_id=$target) > 5",
            "command": {
                "update_need": [
                    {
                        "key": "territorial",
                        "delta": -15.0
                    }
                ],
                "record_event": {
                    "kind": "visited",
                    "target_id": "$target"
                }
            }
        }
    }
}
```

**11. Never fought twice, `germio`'s own true `once` flag alone (Adventures of Lolo).**

```json
{
    "id": "rule_guard",
    "actor": "guardian_01",
    "command": {
        "request_deed": {
            "act": "attack_pattern_A",
            "command": {
                "update_need": [
                    {
                        "key": "duty",
                        "delta": -60.0
                    }
                ]
            }
        }
    },
    "once": true
}
```

**12. An erratic, given approach, wide of reach (Castlevania).**

```json
{
    "id": "rule_swoop",
    "actor": "bat_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Player",
                "reach": 100.0,
                "spread": 180.0
            },
            "motion": "fly",
            "act": "erratic_approach",
            "command": {
                "update_need": [
                    {
                        "key": "hunger",
                        "delta": -25.0
                    }
                ]
            }
        }
    }
}
```

**13. Follow once a real, given trigger starts it, staying near (an escort event).**

```json
{
    "id": "rule_escort",
    "trigger": "sig_escort_started",
    "actor": "companion_01",
    "command": {
        "request_deed": {
            "target": {
                "kind": "Player"
            },
            "motion": "walk",
            "until": {
                "near": 3.0
            },
            "command": {
                "update_need": [
                    {
                        "key": "loneliness",
                        "delta": -40.0
                    }
                ]
            }
        }
    }
}
```

**14. A boss's own true pattern, switched past half health (Mega Man).**

```json
{
    "id": "rule_enrage",
    "actor": "boss_01",
    "command": {
        "request_deed": {
            "condition": "self.hp_ratio < 0.5",
            "act": "attack_pattern_phase2",
            "command": {
                "update_need": [
                    {
                        "key": "desperation",
                        "delta": 40.0
                    }
                ]
            }
        }
    }
}
```

**15. Laugh once, the one true round every shot missed (Duck Hunt).**

```json
{
    "id": "rule_laugh",
    "actor": "dog_01",
    "command": {
        "request_deed": {
            "condition": "history.count(kind=laughed) == 0 && round.hits == 0",
            "act": "laugh",
            "command": {
                "update_need": [
                    {
                        "key": "mockery",
                        "delta": -30.0
                    }
                ],
                "record_event": {
                    "kind": "laughed"
                }
            }
        }
    }
}
```

**The same true shape carries all fifteen**: `actor` is a real,
given `animo` Persona's own name; `request_deed` alone is `Modio`'s
own true domain (a real Seek, a real Deed); the inner `update_need`
is `animo` again, spending or raising the very Need that, in real
play, would have crossed its own true threshold to fire this whole
real Rule in the first place.

**A real, given catch, found live against `animo`'s own true
`Engine.Affect`**: every one of these fifteen Need names (`hunger`,
`duty`, `generosity`, and the rest) must be held, whole, in the
real Persona data `stemic` gives that agent — `Engine.Affect` reads
an unlisted Need name as a quiet no-op (a real, given warning
logged, nothing else truly happens). None of these fifteen have
been checked against a real, given `stemic` Persona file yet.

**Three more real, given gaps, checked live, none yet closed:**

| Real gap                                                                               | What is still unknown                                                                                                                                                       |
| -------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Every `Kind` value (`Ground`, `Floor`, `Ladder`, `Escape_Point`, `Wall`, and the rest) | `Seek.Kind` holds a bare, given string, no real fixed list at all — whether `stemic` truly names its own real objects this same way is never checked here                   |
| The `$target` mark, used inside `record_event`'s own `target_id`                       | Copied whole from one real, given fixture (`deed_rule.json`); whether `germio`'s own true parser resolves it correctly in every real spot it appears here is never once run |
| All fifteen, as a whole                                                                | Checked only on paper — never truly loaded into a real `Modio`/`germio` engine and run; a real, given static check, never a real, given proof it plays                      |

**One real, given piece of this whole claim now stands checked live,
not on paper alone — and checked twice, the second real run closing a
real gap the first one left open.** The first real run skipped
`Modio`'s own true `Seek`/`StageGate` step outright, feeding `Deed` a
hand-made `Found` directly — so a second, given run was made,
`StageGate.Worth` truly called against three real, given candidates
(a `Wall`, wrong kind; a `Player` past real reach; a `Player` truly
inside both reach and kind), and only the one real match came back:

```text
StageGate.Worth(near=[Wall,Player(dist=12),Player(dist=5)], seek) -> [Player(dist=5)]
Hand.Begin -> PlainMind.Lock(soft=True)
Deed.Tick(distance=5) -> Deed.End = Running
Deed.Tick(distance=1.5) -> Deed.End = Done
Hand.Landed -> PlainMind.Affect(hunger, -30)
```

**This checks `Modio`'s own real whole loop — Seek, Deed, and Hand
together — not `Deed`/`Hand` alone.**
`germio`'s own true half — parsing this whole JSON shape, reading
`condition`, and truly building a real `Modio.Deed` from it — was
never once run at the time this whole memo was written: `germio`'s
own Scripts held no real `.csproj` at all then, a real Unity-only
`.asmdef` in its place. **Checked live again, this same day: `germio`
now holds a real `Tests~/CoreTests/CoreTests.csproj` (germio
TASK-065), so a real run against `germio`'s own true parsing is no
longer blocked this same way — it stands as real, given open work,
never a wall any more.** The other fourteen patterns stay exactly
where they stood: checked only on paper.

**A real, given piece still missing outright, found this same day,
never once named here before:** the check above fed `StageGate.Worth`
a hand-made, given list of three candidates directly — `Runtime/`
itself (TASK-006's own true "what is left for PHASE-02": asking Unity's
own real `Physics` and filling that same list, tick by tick) has
never once been built. `docs/modio_spec.md` §3.7 already gives its
whole real shape (a wide, cheap check every tick, a straight line
thrown only where that finds something, real sums checked against
`stemic`'s own `Level_1`) — but not one line of it stands as real,
given code yet. Without `Runtime/`, `Modio`'s own whole loop can only
ever be checked against a hand-made list, never a real, given running
game.

### TASK-022

**`TargetMarkLogic` itself done, 2026-09-21, 2 tests. Real, given
work still owed:** the Unity Tag edge (`GameObject.CompareTag`) and
the real, given checks against `stemic`'s own Tag list — both still
need a real Windows Unity open.

**Found true, checked live, this same session — a real, given gap:
picking up one named item (a given key, not a plain given block) asks
for more than `kind` alone. `kind`'s own true eleven marks (`germio`'s
own `Env.cs`) tell what class of thing stands there, never which
particular one — and `germio`'s own true rule, held here whole,
never bends: one way, no exceptions.**

**Two real, given paths were weighed, checked against real, given
counted fact:**

+ The object's own real name — already tried, already dropped, kept
  whole in `docs/modio_spec.md` §3.3.1: counted 2026-08-21,
  `Level_1`'s own 24 pieces held three real, given names twice over.
  Never one to a piece.
+ A field added by hand, read at runtime, given a whole new mark
  through `Found` and `TargetMark` both — real, given work, but no
  small one.

**A third real, given path, drafted here, never yet checked live:**
Unity's own real Tag. Set once, from the Inspector, on one given
`GameObject` alone — no new mark added to `germio`'s own `Env.cs`, no
new field carried through `Found`, no `MonoBehaviour` chain added
either (`Common`'s own real cost, already weighed and dropped once,
stays dropped). `Runtime` reads it with `GameObject.CompareTag`, a
plain, given Unity call, the same true shape `Like()` already holds
for `kind` — never the object's own real name, so the same real
counting gap does not open again.

**Real, given work still owed, none of it started:** a real check
that `stemic`'s own given Tag list truly holds one entry per named
item, never two given items sharing one; how `Found` (and
`TargetMark` behind it) carries this Tag's own real text through to
`update_inventory.key`, so a `Rule` may write `"$target"` and get
back the item's own true name, not a plain `g_1042`; and whether this
whole real shape holds once checked live, in a real Windows Unity
open.

**Held, 2026-09-20 — a real, given clash in the two paragraphs
above, closed.** The first says outright: no new field carried
through `Found`. The second then asks how `Found` carries the Tag's
own text through. Both cannot be true at once. **Closed: `Found`
never carries a Tag at all — not now, not later.** A pickup's own
`Tag` is read once, straight, at the one true moment a pickup `Deed`
truly lands (`Enact`, never `Perceive`) — through `TASK-036`'s own
`ITagSource`, keyed by the `Choice.ID` that `Deed.Holding` (`Choice`,
`TASK-019`, already built) already holds at that same true moment.
No tick before that moment ever reads a Tag at all — the hot path
(`Perceive`, every tick, every character) never touches a string.

```text
readonly struct TargetMark {
    public readonly string Tag;  // never null (ITagSource's own
                                  // rule, TASK-036); read once, at
                                  // Enact, keyed by Choice.ID
}
```

`update_inventory.key` reads `TargetMark.Tag` in place of a plain
`g_1042` id string — the whole real point of this task.

**"One entry per named item," made plain.** This never meant one
`GameObject` to one Tag — the strength below turns that around on
purpose. It means the Tag **list itself** (Unity's own Project
rules page, the catalog of names a Tag may hold) never holds two
different given ways of writing the one true kind of key (`"GoldenKey"` and
`"Golden_Key"` both standing for the same true thing) — a build-time
check, the same true shape as `germio`'s own `V036` (§ above), fed
the Tag list and every `Rule`'s own `condition` strings, checked
once, never on the hot path at all.

**How to check the logic — write these Red first (no Unity, once
`TASK-036` stands):**

1. a `Deed.Holding` truly taken, its own `Choice.ID` handed to a
   stand-in `ITagSource` answering `"GoldenKey"`, gives back a
   `TargetMark` whose `Tag` reads `"GoldenKey"`, whole
2. `update_inventory.key`, built from that `TargetMark`, reads
   `"GoldenKey"` — never the plain id string `g_1042`
3. this whole turn runs once, at `Enact` alone — never called from
   inside `Perceive`'s own loop (checked by a test double counting
   its own calls, held at `1` across a whole tick with many things
   found)

**A real, given strength found this same session, weighed hard
against, and not once broken:** where the object's own real name was
dropped for holding two given pieces to one name, a Tag turns that
same real fact around outright. More than one given key may share
one real Tag (`GoldenKey`), so any one picked up opens the same real
door — a whole real pattern (a locked gate needing only one key of a
matching set) `kind` alone could never once tell apart.

**Checked hard against, this whole real shape, three rounds run:**

+ "Pick up any one of three" reads as `condition:
  "inventory.GoldenKey >= 1"` alone — `germio`'s own `Evaluator`
  already reads such a line true (`EvaluatorTests.cs`).
+ Seeking more than one at once is no real, given trouble:
  `Perceive.Choose` already takes an `IReadOnlyList<Found>`, never
  one alone.
+ "Never pick up a spent key again" reads as `condition:
  "inventory.GoldenKey == 0"` on the pickup `Rule` itself —
  `EvaluatorTests.cs` already holds this same real line
  (`inventory.nonexistent == 0`), checked true.

No real crack was found in three rounds of hard checking. This whole
real shape stands ready, once `Runtime` and the Tag-reading piece of
it are truly built.

**The title was changed on 2026-11-14.** `TargetMarkLogic` is done (code and 2 tests found). This task now holds the Unity Tag edge only; the two other pieces that were still owed are `TASK-040` and `TASK-041`. The edge needs a real Windows Unity open.

### TASK-026

**The thin Unity edge alone — one call, reading germio's own
`Sight`.** No logic of its own stands here: it reads `reach`,
`halfYaw`, `halfPitch` and `eyeHeight` from germio's own `Sight`
component, once at start, through the new `ISightSource` interface
below. **No separate logic task stands behind this one** (`TASK-033`
was dropped, held there for why) — a plain copy of four numbers,
with no branch in it, is this task's own Play Mode test, not a
second task.

```text
interface ISightSource {
    float Reach { get; }      // > 0, meters (Unity's own unit)
    float HalfYaw { get; }    // > 0 and <= 180, degrees
    float HalfPitch { get; }  // > 0 and <= 180, degrees
    float EyeHeight { get; }  // meters, above the body's own root
}
```

**Contract:** every value is held true by germio's own `Sight`
Inspector fields (`[Range]` there, not checked again here) — Runtime
trusts them, never throws on them, never branches on them at all.
**Held, 2026-09-20: this trust rests on germio's own `TASK-069`
truly holding `[Range]` on every one of the four fields — not yet
checked, since `TASK-069`'s own words are changed but its code is
not yet built.** `TASK-026`'s own Play Mode test only proves the
four numbers read back whole; it does not, and cannot, prove germio
truly holds them inside a given range. This trust stays open across
the two repository roots until `TASK-069` stands built and its own test
runs. What happens if germio's own `Sight` is destroyed mid-play,
once `TASK-026` already cached it at `Awake`, is not yet closed —
held open, out of scope for this split.

A real `Sight` (in germio) implements this; nothing past the
interface's own four lines may be Unity-shaped. **How to check it:**
a Play Mode test, one prefab holding a real `Sight`, checking the
four numbers read back whole.

**Now (2026-11-07).** Built: `Runtime/SightEdge.cs` (commit `a1e3ca5`, 2026-09-22) stands, and its window `ISightSource` stands in `Scripts/Core`. It has not been run in a real Unity yet; the check is by eye, in `TASK-031`.

### TASK-027

**The thin Unity edge alone — one call, `transform.forward`.** Turns
a body's own forward line into a plain `Vector3`, handed to
`IHeadingSource` below (`TASK-032` holds the logic that turns it
into `Self.Heading`, a `float`).

```text
interface IHeadingSource {
    Vector3 Forward { get; }  // a unit vector, never zero — Unity's
                               // own Transform.forward is always
                               // unit length by its own contract
}
```

**How to check it:** a Play Mode test, turning a prefab and checking
`Forward` reads back what the prefab truly holds. The turn from
`Vector3` into one `float` of heading is `TASK-032`'s own work, and
needs no Unity at all.

**Now (2026-11-07).** Built: `Runtime/HeadingEdge.cs` (commit `a1e3ca5`, 2026-09-22) stands, and its window `IHeadingSource` stands in `Scripts/Core`. It has not been run in a real Unity yet; the check is by eye, in `TASK-031`.

### TASK-028

**The thin Unity edge alone — one call,
`Physics.OverlapSphereNonAlloc`.** Fills a `Collider[16]`, then hands
each hit through `IBroadPhaseSource` below as a plain record — never
a real `Collider` past this one line. `TASK-034` holds every piece
of logic once held here: the buffer cut-off, trigger drop, the wide
collider's own `ClosestPoint`, and the hand-off into the wedge check
(`TASK-024`).

```text
readonly struct RawHit {
    public readonly int Id;      // GetInstanceID()
    public readonly Vector3 ClosestPoint;
}
interface IBroadPhaseSource {
    // origin: where the sphere's own center stands (the eyes, per Sight).
    // radius: how wide the sphere reaches — held true 2026-09-21, found
    // missing here on the first real try at writing the true edge.
    // buffer: allocated once by the caller (TASK-034), fixed at 16,
    // never null, never zero-length — a rule the caller must hold, not a
    // case Find itself must guard.
    // returns: the count truly found, always in [0, buffer.Length].
    // Indices at or past the count are left unspecified (stale) —
    // callers read only [0, count). No order is promised among the
    // filled slots.
    int Find(Vector3 origin, float radius, RawHit[] buffer);
}
```

**Settled 2026-09-19, kept here as true against a real scene, moved
from the old `TASK-025`: stage one passes
`QueryTriggerInteraction.Ignore`.** Counted in `stemic`'s own
`Level_1`: of every collider there, only three are triggers —
`Despawn`, `RayBox`, `MainCamera`. `Ground` and `Block`, what a seek
is truly after, are plain colliders. Dropping triggers loses nothing
sought. **Watched:** `germio` holds `Home` as a kind, `poc_pair.json`
holds `GoHome` as an act, but no `Home` stands in `Level_1` today —
check whether one, once put down, is a trigger.

**How to check the edge alone:** a Play Mode test, a held scene,
checking `RawHit[]` reads back what the scene truly holds — real
ids, real closest points, and never past the true count. `TASK-034`
reads this same `IBroadPhaseSource`, and needs no Unity at all.

**Now (2026-11-07).** Built: `Runtime/BroadPhaseEdge.cs` (commit `a1e3ca5`, 2026-09-22) stands, and its window `IBroadPhaseSource` stands in `Scripts/Core`. It has not been run in a real Unity yet; the check is by eye, in `TASK-031`.

### TASK-029

**The name interface — Modio asks, germio answers.** One call, an
`int` id in (`GetInstanceID()`, no boxing), a kind and an id string
out. Modio holds the interface; germio's own world table (`TASK-067`)
answers it — the same shape `IMind` already holds toward `animo`
(`TASK-021`). Already shaped this way; no change owed here.

**Held, 2026-09-20: an id germio's own table has never held.** Reads
back an empty `kind` and an empty id string — the same, standing
shape `Choice.None()` already holds for "nothing found" — never
`null`, never thrown. `TASK-024`'s own wedge check already drops a
`Found` whose kind reads empty, so this same empty-string answer
falls straight into ground already proven true.

**How to check it — write these Red first:**

1. a known id answers with its own true kind and id string, whole
2. an id the stand-in has never held answers with an empty kind and
   an empty id string — never `null`

**How to check it:** **this piece alone may be proved by a plain
`dotnet test`**, unlike every other Unity-edge piece here — the
interface itself asks nothing of Unity. Write a stand-in answering a
known id with a known kind and string; check Modio's own calling
code reads it back whole. A second, Play Mode test then checks
germio's own table gives the same answer for real.

**Now (2026-11-07).** Built: `INameSource` (`Scripts/Core/INameSource.cs`) and `NameSourceAdapter` (`Scripts/Core/NameSourceAdapter.cs`) stand, and `NameSourceAdapterTests.NameOf_ReadsBackWhatTheTableAnswers` (`Tests~/CoreTests`) checks both cases named above: an id the table holds answers its kind and id string, and an id it never held answers an empty pair; it passes. What stays open is the check against `germio`'s own world table (`WorldNames`; `germio` `TASK-067`, in part) in a real Unity.

### TASK-030

**The thin Unity edge alone — one call, `Physics.Raycast`.** A
single ray from the eyes toward one thing stage one already held
worth it, handed through `IRaySource` below as a plain record.
`TASK-035` holds the logic reading what came back.

```text
readonly struct RawRay {
    public readonly bool Hit;
    public readonly int Id;      // meaningful only when Hit; 0 when not
}
interface IRaySource {
    // direction: a unit vector, the ray's own line — never a point
    // to reach toward (renamed from "toward" to hold this plain).
    // reach: > 0, the ray's own most far reach in meters.
    RawRay Cast(Vector3 from, Vector3 direction, float reach);
}
```

**Contract:** `direction` is always a unit vector handed in by the
caller (`TASK-035`'s own logic, itself reading `Choice`/`Found`'s own
`Angle`, already a settled direction — never a raw point). A zero or
non-unit `direction`, or a `reach <= 0`, breaks a rule the caller
must hold, not a case `Cast` itself must answer for. **Held,
2026-09-20: a thing at the exact edge, at `reach`'s own true
distance, is held true (`<=`, not a strict `<`)** — matching Unity's
own `Physics.Raycast`, which asks for `maxDistance` under this same
rule.

**How to check it:** a Play Mode test — a wall between the eyes and
a thing; `Hit` reads false, or `Id` reads the wall's own id, never
the thing past it. A clear line; `Id` reads the true thing's own id.
A thing set at `reach` less a hair still reads true; past `reach`
by a hair reads false — the edge itself, matched close as a real
scene allows.

**Now (2026-11-07).** Built: `Runtime/RayEdge.cs` (commit `a1e3ca5`, 2026-09-22) stands, and its window `IRaySource` stands in `Scripts/Core`. It has not been run in a real Unity yet; the check is by eye, in `TASK-031`.

### TASK-031

**Held, 2026-09-21 — set right, after being held wrong.** This task
once called for a real, running Unity test (`[UnityTest]`, Unity's
own Test Runner) to prove zero garbage across a whole tick. **Checked
against the whole of this family's own true history: no repository
here has ever once run a test inside Unity itself.** Every
`EditModeTests` folder, in every repository, runs through a plain
`dotnet test` alone — the name never meant a real Unity Editor ran
it. Building a real Unity Test Runner piece for this task alone
would have been the first of its kind, never once asked for, and is set aside
outright.

**Held true instead, matching this family's own real practice:**
proving zero garbage across a whole tick — `Runtime`, whole, once
`TASK-026` through `TASK-030` (the thin edges) stand — is checked
**by eye, in a real Windows Unity open, with the Profiler's own GC
Alloc column held at zero through a whole round.** The same true
words the old `TASK-025` already held. `TASK-032` through `TASK-036`
(the logic behind each edge) already carry their own real,
`dotnet test`-checked zero-garbage proof; this task is only the
whole, put together, checked the one way this family truly checks
Unity-true things.

**Held, 2026-09-21, checked live: a real hole in "zero garbage",
found and closed once already, held open here as a true warning.**
`BroadPhaseLogic.Gather` and `WedgeCheck.Worth` both take a
`List<T>` the caller holds — but a `List<T>` still at its own
starting size of 0 makes new, once, the first time anything is ever
added to it (checked live: 72 bytes, one `Add` on an empty list).
**`Runtime` must give each list a true starting size
(`new List<Place>(16)`, `new List<Found>(16)`) once, at
`Awake` — never a fresh, empty list, tick after tick.** This one
line, missed, would fail this whole task's own bar on its first real
run.

### TASK-039

**Found true, checked live 2026-09-22 — no whole piece drives a
single NPC's own deed at all, and `animo`'s own `Agent` gave the true
answer, already standing, to who should.** `Agent` (a `MonoBehaviour`,
one held per body) already calls its own `_engine.Live(delta_time)`
every tick — the same true shape a deed's own check belongs to, one
per body, not one piece minding every body at once.

**`DeedRunner`** — a `MonoBehaviour`, one held beside `Agent` on the
same true body, in `Modio`'s own `Runtime/` (given `Modio` already
depends on `germio`, never the other way; `SeekResolver` is
`Modio`'s own, `UntilLogic` is `germio`'s own, and this piece calls
both):

+ at `Awake`, reads its own `agent_id` off the held `Agent`, and
  listens for `Store.DeedRequested` (its own new, given `actor`,
  `germio`'s own `TASK-074`)
+ on that event, where the given `actor` is not its own, does
  nothing at all — the deed is not truly its own to run
+ where it is its own: calls `BroadPhaseEdge`/`BroadPhaseLogic`
  (already standing), turns the `RequestDeed`'s own `target` into a
  `Seek` (a plain, given field copy), and calls `SeekResolver.Nearest`
  (`TASK-038`) against what came back
+ **given nothing at all comes back:** the deed ends `Failed` at
  once — `Modio`'s own `DeedEnd.Failed` already holds these same true
  words: "Nothing was found, what was found left, or the time ran
  out." No `command` fires; nothing is held along
+ **given a real `Found`:** writes its own id (`TargetMark.WriteID`),
  calls `TargetMark.PutInPlaceOnDeed` (`germio`'s own `TASK-073`)
  on the whole `RequestDeed`, and holds the deed, its own found id,
  and `now` as its own start time
+ every tick past that, while a deed is held: calls
  `BroadPhaseEdge`/`BroadPhaseLogic` again, the same true way, and
  reads back the one `Found` whose own `ID` matches the held id (not
  found this tick where it moved out of reach — held as `Running`
  still, not `Failed`, so long as time has not run out); hands its
  own real distance, a real touch flag, and `now` to `germio`'s own
  `UntilLogic`
+ **`UntilLogic` reads `Done`:** calls `germio`'s own
  `Executor.Execute` on the deed's own `command`, given its own
  `agent_id` as the `actor` (`germio`'s own `TASK-074` extension to
  `Execute`); clears the held deed
+ **`UntilLogic` reads `Failed`:** clears the held deed; no `command`
  fires at all — the same true shape `DeedEnd.Failed` already holds.
  **Held true, found on walking through given plays, one after another: a real,
  given second-try cost, held on `DeedRunner` itself, not thrown away.**
  `animo`'s own `Engine` fires a signal only where its own Behavior
  truly changed (`onBehaviorChanged`, checked against `Engine.cs`) —
  a `Failed` deed, its own Need left untouched, would see the same
  Behavior picked again, with no new signal ever fired to try once more.
  So `DeedRunner` holds the `RequestDeed` it was given even past
  `Failed`, and a plain, given given wait (a `[SerializeField] float`,
  held on `DeedRunner` itself) says when it may make the whole seek whole
  again, on its own, with no new event needed at all
+ **Held true, a second real, given cost found the same way: `near`
  alone, with the target truly lost for good, would hold `Running`
  forever.** `Until` truly allows one of its own four words alone
  (`near`, `meets`, `elapsed`, `@while`) — a rule built on `near`
  alone has no true given time bound written into it at all.
  `DeedRunner` itself holds a second, plain, given ceiling (a
  `[SerializeField] float`, apart from `Until` outright) — past it,
  the deed reads `Failed`, whatever `UntilLogic` itself would still
  say
+ **Held true, a third found the same way: a Behavior truly changed,
  mid-deed, is never once noticed.** `DeedEnd.Dropped` already holds
  the true words for this ("another Behavior came, or the Node
  changed") — `DeedRunner` needs no new event for the first true
  half of it: at its own deed's own true start, it reads
  `Agent.Behavior` once, and holds it; every tick past, if
  `Agent.Behavior` no longer matches, the deed ends `Dropped` at
  once — no `command` fires, the same true way `Failed` does not.
  **The Node-changed half, found true and checked live: `germio`'s
  own `Executor.cs` says it outright, in its own written words: a
  scene change lets go of the whole scene it moves away from. So a Node
  truly changing is one and the same real event as this whole body's
  own Unity scene being let go — `DeedRunner`'s own `GameObject` is
  thrown away with it, the same way `germio`'s own `WorldNames`
  already is (`TASK-067`). No new code is owed for this half at all;
  nothing is left standing to drop.** Held true, still, as a real,
  narrow, given edge not yet closed: Unity's own scene unload runs
  apart from the main thread's own tick, over more than one frame in
  general — a real, given window where `DeedRunner` might still run
  one tick against a Node already truly gone. Held here as a known,
  narrow risk, not yet given its own real check

**How to check the second try, the ceiling, and `Dropped` — write
these Red first, no Unity needed at all:**

1. a deed `Failed` once, given `now` at less than the given wait past
   that: no new true try is made
2. the same deed, given `now` at or past the given wait: a new true
   try is made — `SeekResolver.Nearest` called once more
3. a deed held `Running`, given `now` at or past its own ceiling:
   reads `Failed`, whatever a real distance or touch flag would
   otherwise say
4. a deed held, given `Agent.Behavior` still reads the same one it
   started with: still holds `Running`, changed in no way
5. a deed held, given `Agent.Behavior` now reads some other true
   word: ends `Dropped` at once — no `command` call at all

**Not yet settled, held here so it is not lost:**

+ [ ] Real movement itself — turning "the held target sits this way,
      this far off" into a true walk toward it — waits on `germio`'s
      own `TASK-070` (`Human` fitting-together work)
+ [ ] A `condition` that is not empty on the `RequestDeed` itself —
      `SeekResolver.Nearest` alone is called here; the `Evaluator`-
      driven pick (`TASK-038`'s own split-apart question) still
      needs its own design before `DeedRunner` may use it
+ [ ] Whether re-running `BroadPhaseEdge`/`BroadPhaseLogic` every
      tick, for every NPC holding a deed, holds zero garbage true at
      real scale (many bodies at once) — `BroadPhaseLogic` itself is
      already proven so (`TASK-034`); a real, running check across
      many `DeedRunner`s at once is not yet made

**How to check it — write these Red first, no Unity needed at all
for the parts held apart from `BroadPhaseEdge`/`Agent` themselves:**

1. an event for an `actor` that is not this runner's own `agent_id`:
   nothing held, nothing done
2. an event for this runner's own `agent_id`, given `SeekResolver.Nearest`
   reads back nothing at all: the deed reads `Failed` at once, no
   `command` called
3. an event for this runner's own `agent_id`, given a real `Found`:
   the deed is held, its own id put in place through the whole
   `RequestDeed` (checked through `TargetMark`'s own true call)
4. a held deed, checked once more, `UntilLogic` reading `Running`: the deed
   is still held after
5. a held deed, checked once more, `UntilLogic` reading `Done`: `Executor.Execute`
   is called once, with this runner's own `agent_id` as `actor`; the
   deed is cleared after
6. a held deed, checked once more, `UntilLogic` reading `Failed`: no
   `command` call at all; the deed is cleared after

### TASK-040

Cut out of TASK-022 on 2026-11-14, so that each task is 8 hours or less. A check that the given Tag list of `stemic` holds one entry for each named item, never two given items that share one. **Done, once**: the check is run on the real Tag list, and the answer is written here.

### TASK-041

Cut out of TASK-022 on 2026-11-14. How `Found` (and `TargetMark` behind it) carries the real text of the Tag through to `update_inventory.key`, so that a `Rule` may write `"$target"` and get back the true name of the item, not a plain `g_1042`. **Done, once**: a Red test first, then the carry is built, and the test passes.

### TASK-065

Put in on 2026-12-12 (§11.6), at the GO of the master. The detail is in §11.7 and is cut in the tasks `TASK-068` to `TASK-074`. The map is made only from the boxes the eye has found, and kept in memory; the NPC is never given the whole level. (`TASK-050` was dropped; the box of a found thing is now cut by `TASK-068`.) This task is done when `TASK-068` to `TASK-074` are done and the check on the PC below passes.

The check on the PC, when the tasks are done: (1) the log at the start gives 0 boxes known, and the number grows as the body walks, and is not the whole level at the start; (2) `CellWalkEdge` holds no call of `FindObjectsByType<Collider>` (a search of the file); (3) the three levels are cleared with a body of no fear and a sense of direction of 1, by the way of `TASK-067`; (4) the log of looking shows no place looked at twice, and no more than 360 degrees turned in one place; (5) three pictures from `capture.game_view` (at the start, half way, at Home) show the dark grey going from the cells as they are seen.

### TASK-066

Put in on 2026-12-12 (§11.6), at the GO of the master. The detail is written here when `TASK-065` is done. The buttons go to the body of the NPC only. Today `CellWalkEdge` gives them to every `InputMapper`, so it takes the body of the player.

Check on 2026-12-12: not done. `CellWalkEdge.Start` still gives the set of buttons to every `InputMapper` of the scene, so it also takes the body of the player. The check of the whole game passed only because the scene holds one body. Left: give the set only to the `InputMapper` of the body that holds `CellWalkEdge`.

### TASK-067

Put in on 2026-12-12, at the GO of the master (TDD). The game moves on the presses in `germio.json`. The NPC must make the same presses. The order is:

1. Title: press Start. Rule `rule_title_to_level_1` (no condition).
2. Level 1: the body reaches Home and the clear signal `vol_home` runs. Then press Start. Rule `rule_level_1_to_level_2` needs `flags.player_at_home && flags.is_beat`.
3. Level 2: the same, after the clear. Rule `rule_level_2_to_level_3`.
4. Level 3: the same, after the clear. Rule `rule_level_3_to_ending`.
5. Ending: press Start (`rule_ending_to_title`) to go back to Title.

So the plan has 5 presses, in this order: title, level_1, level_2, level_3, ending. All of them use `signal_btn_start_pressed`.

A fall (`sig_despawn`) or Select sends the level back to its start. This task does not change those rules.

The first RED test, in `Tests~/CoreTests/PressOrderTests.cs`:

+ Name: `Start_AtTitle_ChoosesLevelOne`.
+ Make a press plan from the list of the 5 steps above, with the names of the signals as text.
+ Assert the plan has 5 steps in that order, and the 1st is `signal_btn_start_pressed` at scene `title`.
+ Time limit: 100 ms. No file, no Unity, no real time.

Done when the RED test builds and fails, then the next RED tests are written one step at a time (TASK-067 only covers the plan). The NPC play on the PC is a separate task after this.

Step for TASK-066 (RED written on 2026-12-12). The rule is `StartPress.Due(atHome, beaten)`: true only when `atHome` and `beaten` are both true. The test is in `Tests~/CoreTests/StartPressTests.cs`. It fails now, because `Due` returns false. The body wiring (giving Start to the NPC body) is not done yet and is the next GREEN step.

Step for TASK-066 (2026-12-12). `CellGuide.ReachedHome` is true only when the walk to Home ends and did not fail. The test is `Tests~/CoreTests/CellGuideHomeTests.cs` and it passes. The 10 CellGuide tests pass. Not done yet: reading `flags.is_beat` in the Unity edge, and giving Start to the NPC body.

Fix for TASK-066 (2026-12-12). The check on the PC (Level 1, no key by hand) showed the NPC cleared Level 1 but never pressed Start. The game stops time at the clear (`timeScale=0`), so the last walk of the guide never ends and `ReachedHome` never comes. The edge now reads `GameSystem.Home` (the flag `flags.player_at_home`, set before time stops) in place of `ReachedHome`. `ReachedHome` stays in `CellGuide` and its test stays. The rule `StartPress.Due` is not changed. The next check is on the PC: Level 1 must go to Level 2 by the press of Start.

Check on the PC, the whole game in one play (2026-12-12). It passed. From Title to Ending, in one play of the Unity Editor, with no key by hand and no change to the code (modio at the commit "fix: Update the start press to use the home flag of the game"). The record is here so that the check can be made again.

What it needs:

+ modio at that commit or later, on the PC, and the Unity Editor open on the game project (`stemic/game`) with no compile error.
+ Webio running, and the Unity MCP tools allowed in `docs/webio_allow.json`: `editor.status`, `editor.playmode.start`, `editor.playmode.stop`, `scene.open`, `component.add`, `gameobject.set_transform`, `runtime.simulate_key`, `console.status`, `console.get`, `capture.game_view`.
+ The scenes `Title`, `Level_1`, `Level_2`, `Level_3` and `Ending` in the build list. At the start of each level the body is at (0.00, 0.05, 0.00).

The steps, as one group ask (139 calls). A call of `editor.status` is a pause of about 0.6 s; the table counts them.

| No. | Step | Call | Pause after it |
| --- | --- | --- | --- |
| 1 | Stop any play | `editor.playmode.stop` | 2 status calls |
| 2 | Open Title and drop any change | `scene.open` with path `Scenes/Title`, `additive` false, `save` false, `discard` true | 2 status calls |
| 3 | Read the error list | `console.status`, `console.get` (tail 20, level error) | none |
| 4 | Start play | `editor.playmode.start` | 9 status calls |
| 5 | Press Start at Title | `runtime.simulate_key` with key `V` and action `press` (V is the Start key of the InputMapper) | 3 status calls |
| 6 | Level 1: put the NPC on | `component.add` with target `/Human` and type `Modio.Runtime.CellWalkEdge` | none |
| 7 | Level 1: wake the body | `gameobject.set_transform` with target `/Human` and position [0, 0.10, 0] | 28 status calls, then `console.get` (tail 400, level log), then 1 status call |
| 8 | Level 2: steps 6 and 7 again | the same two calls | 22 status calls, then `console.get`, then 1 status call |
| 9 | Level 3: steps 6 and 7 again | the same two calls | 29 status calls, then `console.get`, then 1 status call |
| 10 | Press Start at Ending | `runtime.simulate_key` with key `V` | 8 status calls |
| 11 | Read the end | `console.status`, `console.get` (tail 30, level error), `console.get` (tail 400, level log), `capture.game_view` | 1 status call |
| 12 | Clean up | `editor.playmode.stop`, 3 status calls, `scene.open` with path `Scenes/Level_1` and `discard` true, 2 status calls, `console.status`, `console.get` (tail 20, level error) | 1 status call |

Why the wake in step 7 is needed. The guide gives no first step until the body is on the ground (`if (!grounded) return`). The ground is known only from the touch calls `OnCollisionEnter` and `OnCollisionStay` of `ContactEdge`. When the NPC is put on during the play, the body is already at rest and gets no touch call, so the NPC did not move at all (the first try, 2026-12-12, 13:42 UTC, had no `way` line in 14 s). Lifting the body by 0.05 m makes it fall and touch the ground again, and then the NPC walks. That the body was still is not proved; the fix works. When the NPC is put on before the play (as the single-level checks did), this is not needed.

What the log showed (UTC, 2026-12-12, 13:46 to 13:47):

| No. | Part | From | To | What ended it |
| --- | --- | --- | --- | --- |
| 1 | Title | 46:26.7 `OnTitle invoked` | 46:31.9 | the key V: `LoadScene('Level_1')` |
| 2 | Level 1 | 46:34.8 `start boxes=22` | 46:49.0 `Home.Returned fired` | `press start`, then `LoadScene('Level_2')` in the same frame |
| 3 | Level 2 | 46:54.1 | 47:06.3 | `press start`, then `LoadScene('Level_3')` |
| 4 | Level 3 | 47:09.9 | 47:26.0 | `press start`, then `LoadScene('Ending')` |
| 5 | Ending | 47:26.2 `OnEnding invoked` | 47:29.7 | the key V: `LoadScene('Title')` |

The clear takes about 14 s, 12 s and 16 s. The jumps made were 1 (Level 1), 2 (Level 2) and 4 (Level 3). The console had 0 errors, the compile had no failure, and after the clean up the play was stopped and the scene had no change.

Limits of this check:

+ The putting on of the NPC at each level, and the key V at Title and at Ending, are made by the Webio calls, not by the game or by modio. Title and Ending have no Human, so the NPC cannot act there.
+ The gaps between levels are counted in pauses, not in a signal. They held with room to spare this time: the next `component.add` came 2 s to 4 s after the clear. If a clear is later than about 18 s (Level 1), 15 s (Level 2) or 19 s (Level 3), the next NPC would be put on the old level, so read the log before you trust a run.
+ One run only. The run was not made again.

Left in this task, after the check on 2026-12-12. It is open, not done:

1. The press at Title and at Ending is made by the Webio call `runtime.simulate_key`, not by the NPC.
2. `PressOrder.Plan` is not called by any code that runs in a scene. The three presses in the levels come from `StartPress.Due` in `CellWalkEdge`.
3. The task for the NPC play on the PC, named above as a separate task, is not yet put in this list.

Detail of 2026-12-13 for `TASK-066` (§11.7.1 row 9). Today `CellWalkEdge.Start` gives the set of buttons to every `InputMapper` of the scene. Change it to give the set to the `InputMapper` of the body that holds the part (found on the same object or its parent), and to none other. This cannot be tested in the core, since it is a call of the engine. The check is on the PC: make a scene with two bodies, the part on one only; the other body must not move while the first walks to Home. The log gives the name of the body that was given the buttons.

Detail of 2026-12-13 for `TASK-067`: the press at Home is done (`StartPress.Due`). What is left is the press at Title and at Ending, by a part of the scene (`TASK-076`).

### TASK-069

Put in on 2026-12-13, at the GO of the master (§11.7.4). The map takes a box only when it is given.

Files: `Scripts/Core/CellMap.cs` and `Tests~/CoreTests/CellMapLearnTests.cs`.

What is made: a second constructor `CellMap(int low_across, int high_across, int low_up, int high_up, int low_ahead, int high_ahead)` that makes an empty block of cells; `public void Learn(float[] box)` that takes one box (the row of `TASK-068`) and clears the tops kept for the cells that box covers, and for no other; and `public void MarkSeen(int i, int k, int j)` with `public bool IsSeen(int i, int k, int j)`. The first constructor stays. The block must hold every box of the three levels (across -9.8 to 4.8, up -5.5 to 8.0, ahead -1.2 to 32.5, from the start at 0 and 0.05 and 0); a proposal is across -32 to 32, up -16 to 16, ahead -16 to 80, set when the first test is written.

First RED, in `CellMapLearnTests` (the numbers of the cell are checked against `StandHeight` when the test is written):

+ `Learn_GivesAStandOnlyAfterTheFloorIsGiven`: a block as in the proposal; the floor `{0f, -1f, 10f, 4f, 1f, 20f}`. Before `Learn`, `StandHeight(0, 0, 10)` is null; after it, it is 0 to 0.01.
+ `Learn_DoesNotChangeACellThatTheBoxDoesNotCover`: the cell `(20, 0, 10)` has no stand before and after the same `Learn`.
+ `MarkSeen_IsKeptForThatCellOnly`: after `MarkSeen(0, 0, 3)`, `IsSeen(0, 0, 3)` is true and `IsSeen(0, 0, 4)` is false.

Then `CellWalkEdge` gives each box found by the eye, cut by `SeenBox.Clip`, to `Learn`, and the call that reads every `Collider` of the scene goes. A change in the log: the number of boxes known, at the start and at each new box.

Progress of 2026-12-13: the part in the core is done. The three tests were made first; two failed with a shell that did nothing (the third passed by chance, since a cell far from the floor has no stand either way). Then `Learn`, `MarkSeen` and `IsSeen` were written, and all 311 tests of the core pass. The block of the proposal holds the three levels. The map keeps room for 512 boxes and takes no box past that, so the caller must give a box only when it is new or cut in another way: the same thing seen twice must not use up the room. What is left is the join in `CellWalkEdge`, an engine call that is checked on the PC. This task stays open until that join is done.

### TASK-070

Put in on 2026-12-13, at the GO of the master (§11.7.3). Which cells the eye sees.

Files: `Scripts/Core/SeenCells.cs` and `Tests~/CoreTests/SeenCellsTests.cs`.

What is made: `public static bool Contains(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, int cell_i, int cell_k, int cell_j)`. The middle of a cell is `(i + 0.5, k + 0.5, j + 0.5)`. A heading of 0 is ahead (the positive z), and a turn to the right (the positive x) is a positive angle. True when the middle is within `reach` of the eye, within `half_yaw` of the heading across, and within `half_pitch` up or down.

First RED, in `SeenCellsTests`: the eye at 0.5, 1.6, 0.5, heading 0, reach 5, `half_yaw` 60, `half_pitch` 45:

+ `Contains_SaysYesForACellAhead`: the cell `(0, 0, 3)` is true.
+ `Contains_SaysNoForACellBehind`: `(0, 0, -3)` is false.
+ `Contains_SaysNoForACellPastTheReach`: `(0, 0, 7)` is false.
+ `Contains_SaysNoForACellTooFarToTheSide`: `(4, 0, 2)` is false (63 degrees across).

The next RED tests, one at a time: a solid box in the way hides the cell behind it (the stepping of 11.7.3), and a cell that is seen and has no box is marked seen in the map.

Detail of the next two tests, put in on 2026-12-13 (the names and the numbers of the first RED). In `SeenCells`:

+ `public static bool Sees(CellMap map, float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, int cell_i, int cell_k, int cell_j)`. True when `Contains` is true for the cell and the straight line from the eye to the middle of the cell, stepped cell by cell, goes through no solid cell of `map` (`CellMap.Solid`) between the cell of the eye and the cell itself. The cell itself may be solid: the face of a box is seen, and only what is past it is hidden.
+ `public static void Mark(CellMap map, float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch)`. For each cell in the cube of side `2 * reach` round the eye, calls `map.MarkSeen` when `Sees` is true. It makes nothing new (zero garbage).

The tests, in `SeenCellsTests`: the eye at 0.5, 1.6, 0.5, heading 0, reach 10, half_yaw 60, half_pitch 45; the map is `new CellMap(-32, 32, -16, 16, -16, 80)`, and the wall is the box `{0.5f, 0f, 3.5f, 3f, 3f, 1f}` given with `Learn` (across -1 to 2, up 0 to 3, ahead 3 to 4).

+ `Sees_SaysYesWhenNothingIsInTheWay`: no wall; the cell `(0, 1, 6)` is true.
+ `Sees_SaysNoForACellBehindASolidBox`: with the wall; the cell `(0, 1, 6)` is false.
+ `Sees_SaysYesForTheFaceOfTheBox`: with the wall; the cell `(0, 1, 3)` is true.
+ `Mark_MarksACellThatIsSeenAndHasNoBox`: no wall; after `Mark`, `IsSeen(0, 0, 3)` is true.
+ `Mark_MarksNothingBehindTheWallOrOutOfSight`: with the wall; after `Mark`, `IsSeen(0, 1, 3)` is true, `IsSeen(0, 1, 6)` is false, and `IsSeen(0, 0, -3)` is false.

Progress of 2026-12-13: the part in the core is done. `Contains` with the range and the two angles came first (four tests, one failed with a shell that gave false). Then `Sees` (the line from the eye, stepped cell by cell) and `Mark` were made: five more tests, four failed with a shell, and the last one (a cell behind the wall is not seen) passed by chance. All 320 tests of the core pass, and each of the nine tests of this task takes 12 ms or less. What is left is the join in `CellWalkEdge`: it calls `Mark` at each tick, and the cost of `Mark` at the reach of the real body (30 m: about 216 thousand cells in the cube) is measured on the PC, as 11.7.3 says. If it is too high, the cube is cut to the cone before the cells are tried. This task stays open until that is done.

### TASK-071

Put in on 2026-12-13, at the GO of the master (§11.7.5). Home is known only after it has been seen.

Files: `Scripts/Core/CellGuide.cs` and `Tests~/CoreTests/CellGuideHomeSeenTests.cs`.

What is made: a constructor `CellGuide(CellMap map)` with no Home; `public bool HomeKnown { get; }`; and `public void SeeHome(float home_x, float home_z)` that sets the goal cell as the constructor of today does. The constructor of today stays for the tests that are made.

First RED: `HomeKnown_IsFalseAtTheStart` (the map is empty), and `HomeKnown_IsTrueAfterSeeHome` (`SeeHome(0f, 28.75f)`). Then `CellWalkEdge` calls `SeeHome` when a box named `Home` is among the boxes the eye found (by `Tag` and `INameSource`), and no longer calls `GameObject.Find("Home")`.

Added on 2026-12-13, since the first RED said nothing of what `Next` does while Home is not known, nor that `SeeHome` acts as the old constructor. While `HomeKnown` is false, `Next` gives `WalkButtons.None` and `Ended` stays false (the way to the edge of the known is `TASK-072`). Two more tests, in `CellGuideHomeSeenTests`, with the desk body of `DeskHuman` and `DeskLevel.Of(number: 1)`:

+ `Next_GivesNoButtonWhileHomeIsNotKnown`: the boxes of level 1, `new CellGuide(new CellMap(boxes))`, and the state at its start (x 0, y `CellGuide.FEET`, z 0). For 30 frames `Next` gives `WalkButtons.None` and `Ended` is false.
+ `SeeHome_ActsAsTheOldConstructor`: two bodies at the same start, one guide made as of today with `(boxes, home_x, home_z)`, and one made with `new CellGuide(new CellMap(boxes))` and then `SeeHome(level.HomeX, level.HomeZ)`. For 300 frames, the buttons of the two guides are the same at each frame, and at the end the two bodies are at the same place (each number within 0.001).

Progress of 2026-12-13: the part in the core is done. The five tests were made first and three failed with a shell (`SeeHome` did nothing, and `Next` walked to the cell 0, 0 as its goal). Then `SeeHome` and the rule that `Next` gives no button while Home is not known were written, and all 325 tests of the core pass; each of the five takes 45 ms or less. What is left is the join in `CellWalkEdge` (checked on the PC): it calls `SeeHome` when a box named `Home` is among the boxes the eye found. This task stays open until that is done.

### TASK-072

Put in on 2026-12-13, at the GO of the master (§11.7.5). The edge of the known.

Files: `Scripts/Core/CellFrontier.cs` and `Tests~/CoreTests/CellFrontierTests.cs`.

What is made: `public static bool Nearest(CellMap map, int from_i, int from_k, int from_j, out int goal_i, out int goal_j)`. An edge cell is a cell that can be stood on and is seen, and has at least one cell next to it, in the 8 directions at its own level, that is not seen. The answer is the nearest by the cost of `CellWay`; false when there is none.

First RED: `Nearest_GivesFalseWhenNothingIsSeen` (an empty map), and `Nearest_GivesTheCellThatTouchesAnUnseenCell` (one cell that can be stood on, marked seen, with the cells next to it not seen: the answer is that cell). Then the way of `CellGuide` goes to the cell of `Nearest` when `HomeKnown` is false.

Added on 2026-12-13, since the cost of `CellWay` is kept inside that class. The search of the least cost is made there as `public static bool Nearest(CellMap map, int i, int k, int j, System.Func<int, int, int, bool> is_goal, out int goal_i, out int goal_j)`: it is the search of `Find` with no goal cell, and it stops at the first cell, in the order of cost, for which `is_goal` is true (the start may be that cell). It gives false when there is none. It makes garbage, as `Find` does, but it is called only when a new way is wanted, never at each tick. `CellFrontier.Nearest` calls it with the test of an edge cell. The tests, in `CellFrontierTests`, use the map `new CellMap(-32, 32, -16, 16, -16, 80)` with the floor `{0f, -1f, 10f, 4f, 1f, 20f}` given with `Learn`, and the start `(0, 0, 5)`:

+ `Nearest_GivesFalseWhenNothingIsSeen`: the map has no floor and no cell is marked; the answer is false.
+ `Nearest_GivesTheCellThatTouchesAnUnseenCell`: with the floor; only the cell `(0, 0, 8)` is marked seen; the answer is true, with the goal `(0, 8)`.
+ `Nearest_SkipsACellWhoseCellsNextToItAreAllSeen`: with the floor; the cells `(-1..1, 0, 7..9)` are marked seen (nine cells); the answer is true, with the goal `(0, 7)`: the middle cell `(0, 0, 8)` has no cell next to it that is not seen, and `(0, 0, 7)` is the nearest of those that have.

Progress of 2026-12-13: the search is done. The three tests were made first; two failed with a shell that gave false (the first passed by chance, since false is the right answer there). Then `CellWay.Nearest` and `CellFrontier.Nearest` were written, and all 328 tests of the core pass; each of the three takes 21 ms or less. What is left is the last sentence of the task: the way of `CellGuide` goes to the cell of `Nearest` when `HomeKnown` is false. It needs a rule for what the guide does when the body is already at an edge cell, and that is the look around of `TASK-073`, so it is written with that task. This task stays open until then.

### TASK-074

Put in on 2026-12-13, at the GO of the master (§11.7.8). A view of what is not seen, for the one who looks.

Files: `Runtime/UnseenTint.cs` (a part, for the editor and a development build only), and `Tests~/CoreTests/DebugViewKeptOutTests.cs`.

What is made: the part gives a dark grey, with `MaterialPropertyBlock` on `_Color` and `_BaseColor`, to each thing drawn in the scene that holds a box not yet in the map, and takes it off when that box is taken. On the floor it puts a thin mark of 1 m on each seen cell. When play stops, and when the part is taken away, every colour and mark is taken off. No shared material and no file is changed.

First RED, in the core: `NoFileOfCoreNamesTheTint`: no file under `Scripts/Core` holds the word `UnseenTint`. The rest is checked on the PC, with three pictures of `capture.game_view` (see `TASK-065`), and with a look at the changes kept in `stemic` after play (there must be none).

Needs `TASK-069` (the map that says what is seen).

### TASK-075

Put in on 2026-12-13, at the GO of the master (§11.7.7). The mind gets two doors, and the nature shows in the way.

Files: `Scripts/Core/IMind.cs`, `Runtime/EngineMind.cs`, `Scripts/Core/SightLimit.cs` and `Tests~/CoreTests/SightLimitTests.cs`.

What is made: in `IMind`, `float SenseOfDirection { get; }` (0 to 1) and `float Need(string need)`; `EngineMind` fills them from `animo`; and `public static float Reach(float reach, float fear)` in `SightLimit`, with `fear` from 0 to 1 (`Runtime` changes the scale of `animo` to this).

First RED, in `SightLimitTests`:

+ `Reach_IsWholeWhenThereIsNoFear`: `Reach(30f, 0f)` is 30 to 0.001.
+ `Reach_NeverGrowsWithFear`: for `fear` 0, 0.25, 0.5, 0.75 and 1 the answers never go up.
+ `Reach_IsNeverNothing`: `Reach(30f, 1f)` is over 0.

The form of the rule, and the use of the sense of direction in the map, are made after the first tests, and the numbers are measured on the PC.

Blocked until `animo` holds the sense of direction (not found in the code on 2026-12-13). Put it first in the list of `animo`.

The route points (the places in the rules where the nature may change the route) are kept in `docs/route_points_spec.md`. That file is the source: it holds the names, the candidates and what is not checked. The tables are not copied here, so that there is one source only.

Done in part on 2026-12-13 (the part of Sight-1). `SightLimit.Reach(reach, fear)` is the reach times `1 - MOST_SHRINK * fear`, with `MOST_SHRINK` 0.5 (a first guess, set and not measured) and a fear outside 0 to 1 taken as the end. The 3 first tests and 4 tests of the form pass (`Reach_AtFullFear_IsHalfTheReach`, `Reach_AtHalfFear_IsThreeQuartersOfTheReach`, `Reach_TakesFearOutsideZeroToOneAsTheEnd` and `Reach_GrowsInStepWithTheReach`). In `Runtime/CellWalkEdge.cs` the reach given to the eye is `SightLimit.Reach(reach: _sight.Reach, fear: _guide.Mind.Fear)` when there is a mind (it needs Unity, so it is seen on the PC). The name stays `SightLimit` and does not take the name `Sight`, since `Germio` has a `Sight` too and the two would meet in `CellWalkEdge.cs`. Still open: `SenseOfDirection` and `Need` in `IMind` and `EngineMind`, which wait for `animo`, so the task stays open.

### TASK-076

Put in on 2026-12-13, at the GO of the master (§11.7.1 row 10). The press of Start at Title and at Ending by a part of the scene.

Today these two presses are made by Webio, with `runtime.simulate_key`. A part of the scene (`Runtime`) must press Start there, by the same rule table of germio.json. How a part reads that table at run time is not known yet: first read it in `germio` (a reading only, no code), and write the answer in this task. Then the first RED is written.

### TASK-077

Put in on 2026-12-13, on the word of the master: first make grey what is not seen, show again what is seen, then reach the goal; the turn of the body comes later. It joins `TASK-069` to `TASK-072` and `TASK-074` in one road, with no turn of the body.

Files: `Scripts/Core/CellEye.cs`, `Tests~/CoreTests/CellEyeTests.cs`, `Tests~/CoreTests/CellGuideSeekTests.cs`, `Scripts/Core/CellGuide.cs`; then, checked on the PC, `Runtime/CellWalkEdge.cs` and `Runtime/UnseenTint.cs` (`TASK-074`).

What is made, in the core:

1. `public sealed class CellEye` with `public CellEye(CellMap map, float[,] world)`. The map is empty (the block of `TASK-069`). `world` is the table of every box of the scene; only the eye reads it, and the guide never does.
2. `public void Look(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch)`. When the cell of the eye (the floor of x and of z) is not the cell of the last call, each box of `world` is cut by `SeenBox.Clip` to the square round the middle of that cell. It is given to `Learn` when the cut differs from the cut last given for the same box, and not when it does not touch the square. Then, when the cell changed, or the heading turned 30 degrees or more since the last mark, `SeenCells.Mark` is called.
3. `public int Learned { get; }`: the number of boxes given to `Learn`.
4. `public bool SeesColumn(float x, float z)`: true when a cell of the column over that place, from `LowUp` to `HighUp`, is marked as seen in the map. The edge uses it to call `SeeHome`.

What is changed in `CellGuide` (items 2, 3, 4 and 6 of the rule in `TASK-073`, and item 5 with no turn). When `HomeKnown` is false, at a call with the body on the ground in the cell `c`:

1. The goal is `CellFrontier.Nearest` from `c`, leaving out the cells that are done.
2. If there is no goal, the answer is `WalkButtons.None` and `Ended` stays false. The note `no edge to go to` is given once, when the waiting begins.
3. If the goal is another cell, the body walks the way to it, as it walks to Home.
4. If the goal is `c` itself, `c` is put in the cells that are done and the search is made again at once. The look round with a turn is `TASK-073`, and it comes later.

First RED: the four tests of `CellEyeTests` (a floor in reach is given to the map; a floor out of reach is not; a cell ahead is marked seen and a cell behind is not; the same eye cell twice gives the same `Learned`), and in `CellGuideSeekTests` one test for each level of the three: `Next_KnowingOnlyWhatItSaw_GetsToHome`. Each frame calls `Look` (with the heading of the body, the defaults of `Sight`: reach 30, half yaw 90, half pitch 45, and the eye 1.6 over the feet), then `SeeHome` when `SeesColumn` is true at Home, then `Next`. The body must meet Home within 90 seconds of game time, and `Learned` after the first call must be less than the number of boxes of the level. A level where the body has to look back to see Home may fail here; that would show that the turn is needed.

Not known yet: the cost of `Look`. `Mark` reads a cube of 216000 cells at a reach of 30 m. If a test takes more than 0.1 second, the loop is cut first to the cells near the wedge of the eye, with the same answers.

This task stays open until, on the PC, the NPC meets Home in the three levels while the cells that are not seen are grey.

Progress of 2026-12-13: the part in the core is done, and the 343 tests of the core pass.

1. `CellEye` was made with the four tests of `CellEyeTests`. A first shell that did nothing failed all four, and then the code was written.
2. The seek rule was put in `CellGuide` (items 1 to 4 above). The three tests of `CellGuideSeekTests` failed first, and now pass: the body gets to Home in each level with only what it saw. The reach of these runs is 20 m, since at 16 m the body walks off an edge it has not seen in the third level (found, not yet put right). A run takes 0.15 to 0.22 second, which is more than the 0.1 second of the rule; the cost is `SeenCells.Mark`.
3. `SeenCells.Mark` was made faster with the same answers: it skips a cell that is already seen, and it reads only the cells in the wedge of the eye. The tests of `SeenCells` pass as before. The turn that makes a new mark is 30 degrees (it was 10 in the first text of this task), since 10 and 30 give the same walk and 30 costs half as much.
4. `Runtime/CellWalkEdge.cs` was joined to it: the map is empty at the start, the eye gives it what is in reach each frame, and `SeeHome` is called when `SeesColumn` is true at Home. `Runtime/UnseenTint.cs` was written for `TASK-074`, with the test `NoFileOfCoreNamesTheTint` (it passes from the start, since nothing of the core names `UnseenTint`).
5. Built and run on the PC on 2026-12-13. A `Vector3` clash in `UnseenTint.cs` was found and put right. In Level_1 the body got to Home, the level was cleared, Start was pressed and Level_2 was loaded, with no console error. But a box was known when it was in reach, and not when it was seen (see the fix below), so this run did not test the check of seeing.

Fix of 2026-12-13, on the word of the master (a box behind, above, below or hidden must not be known):

1. `CellEye` keeps a private `CellMap` of the real boxes. It is used to decide what is seen, and it is never given to the guide.
2. `SeenCells.Mark` gets a second form that takes the map of the real boxes, the map that grows, and a call back for each cell newly seen. The first form stays and calls the second with the same map twice.
3. `CellEye.Look` keeps, for each box, the span of the seen cells (low and high across and ahead) that touch it or lie against one of its faces (a floor is shown by the seen cell over it, since a line to the middle of a floor cell passes through the floor cells before it), and gives the map the box cut to that span (the height is not cut) when the span has grown. The cut to the reach square is no more used there. `SeenBox.Clip` stays as it was.
4. `CellMap` can learn 4096 boxes (it was 512).
5. First RED: four tests in `CellEyeTests`: a floor behind the eye is not given; a floor behind a wall is not given while the wall is; a box far under the eye is not given; a long floor is given only where it is seen. Then the three tests of `CellGuideSeekTests` must pass again with the new rule; if the body cannot reach Home, the cause is read before anything else is changed.
6. Found when the three tests of `CellGuideSeekTests` were run with this rule: in Level_2 the body reached a platform, saw Home, and the guide ended with `no way from (4,0,9)`, since the platforms between were not yet seen. On the word of the master (GO of 2026-12-13) the rule of 11.7.5 got one line: when Home is seen but no way to it is known, the guide goes to the nearest edge as before, makes the plan again at each step, and ends only when it has no way to Home and no edge. RED first: `Next_HomeSeenButNoWayKnown_WalksToAnEdgeAndDoesNotEnd` in `CellGuideHomeSeenTests`; then the code in `CellGuide.Next`.
7. Result in the core on 2026-12-13: the four new tests of `CellEyeTests` and the one of `CellGuideHomeSeenTests` pass, and the three tests of `CellGuideSeekTests` pass again with the new rule (the reach of those runs is still 20 m). All 348 tests of the core pass in about 3 seconds. Not yet built or run on the PC: the first thing to read there is the log of `known boxes` and `home seen at` in Level_1, 2 and 3, and whether the grey view now hides what is behind, above and below.

On the PC, Level_2 stopped once (`no way from (2,-2,14)`) and passed on a second run, so the result depends on the timing of the marks. The root of it: the guide ended when the map showed no way and no edge, but a map shows only what is in the wedge of the eye, and "not seen" is not "not there". The look around of `TASK-073` is put before the end, on the word of the master:

1. `CellGuide` gets a `LookAround` and a property `LookHalfYaw` (90 by default; the edge sets it from `Sight`). When no way to Home is known (Home not known, or no way found), the guide goes to the nearest edge. If that edge is under its feet, or there is no edge, it looks around at the cell it stands in: `Cover` with the heading, then `Next(heading, false, false)`; a turn gives the button of that side (`Right` for a positive angle), held until the heading is within 4 degrees of the aim; each turn gives the note `turn <angle> no_edge_in_view`. When the place is done (all 8 directions seen) the cell is put in the done cells, and the search is made again. With nothing found, the body waits when Home is not known (it does not end) and ends when Home is seen and no way is known. A place that is done is not looked at again.
2. The test `Next_GivesNoButtonWhileHomeIsNotKnown` of `TASK-071` said that the guide waits with no button. With this rule the guide turns when there is no edge, so the test is changed to: only turn buttons (`Left` or `Right`) or none are given, never a button to walk, and `Ended` stays false.
3. First RED, in a new `CellGuideLookTests`: with the floor all seen round it (no edge), the guide turns the body and gives the note with the reason, and the body is turned by about 135 degrees; when Home is not known the guide then waits and does not end; when Home is seen and no way is known the guide ends only after the turn.
4. Result in the core on 2026-12-13: the three tests above went from RED to GREEN, and all 351 tests pass. The turn is held until the heading is within 4 degrees of the aim, with a look for an edge or a way every 12 calls. The test of `TASK-071` that walks to an edge now runs 900 frames, because with no eye in it every cell it reaches is looked round again. Not yet run on the PC: whether the look round stops the end of Level_2 there (the run is to be made several times, as the first fail was one of the two runs).
5. Result on the PC on 2026-12-13, with the look round (`e0447f0`), every run by the NPC alone with the console at no error and the play stopped at the end: Level_1 once, cleared (Home seen at the first look, so it did not turn). Level_2 three times in a row, cleared each time: the body turned 9 times (about -93 and -138 degrees) at the same 6 places in the same order, jumped and dropped, touched Home and pressed Start; the first fail of the day (`no way from (2,-2,14)`) did not come back. Level_3 once, cleared, with the same 9 turns, 4 jumps and the move to `Ending`. Not yet run: the run from Title to Ending in one play (`TASK-067`), and Level_2 more than three times.

### TASK-078

Put in on 2026-12-13, on the word of the master (he was out: "zero garbage is to be held, fix it"). A count of the bytes of the run of the three levels found that the guide makes garbage: a call of `CellWay.Find` made about 138 KB, a call of `CellFrontier.Nearest` about 50 KB, and the frame with the most garbage 277 KB. The eye (`CellEye.Look`, `SeenCells.Mark`, `CellMap.Learn`) made nothing in steady use. The rule is in the new §11.7.10.

Files: `Scripts/Core/CellSearch.cs`, `Scripts/Core/ICellGoal.cs`, `Scripts/Core/CellWay.cs`, `Scripts/Core/CellFrontier.cs`, `Scripts/Core/CellGuide.cs`, `Runtime/CellWalkEdge.cs`, `Runtime/UnseenTint.cs`, `Tests~/CoreTests/CellSearchTests.cs`, `Tests~/CoreTests/ZeroGarbageGuideTests.cs`.

What is made:

1. `CellSearch` (made once for a map) does the search of `CellWay.Find` and `CellWay.Nearest` with flat arrays and a heap that it keeps, and gives the same answer. `CellWay.Find` and `CellWay.Nearest` stay for the older tests.
2. `ICellGoal` is the door for the goal of `Nearest`, so that no function is made on each call.
3. `CellGuide` keeps its way in a list that is kept, the cells that are done, looked round or blocked in flat arrays, and its note in a `StringBuilder` that is kept. `Note` makes the string when it is read; `NoteLength` tells if there is one.
4. `CellWalkEdge` asks `NoteLength` and reads `Note` only when it writes a line. `UnseenTint` keeps its two lists and clears them.

First RED, in `CellSearchTests`: the way and the nearest edge of `CellSearch` are the same as those of `CellWay`, on the three levels; and 3 calls of each, after one call, make 0 bytes. In `ZeroGarbageGuideTests`: the calls of `Next` make 0 bytes after one run before (120 frames, while the body looks round, and 120 frames, while it walks the way); the calls of `Look` make 0 bytes, even when a box is seen for the first time; and `Note` still gives the same text.

Result of the count before the fix (Level_1 and Level_2 and Level_3, one run each): the guide made 143 KB, 4.9 MB and 4.7 MB; the eye made about 800 bytes on 14 to 20 frames. After the fix, a count of the same three runs (a second run, after one run before) finds 0 bytes for every call of `Look` and of `Next`, on all 1642, 2612 and 2703 frames. The run in Unity (the profiler of `TASK-031`) is not done: the text of `Debug.Log` in `CellWalkEdge` and the marks of `UnseenTint` there are not counted by these tests.

Added on 2026-12-13, on the word of the master ("all of it"): three holes were left.

1. A start outside the block of the search. `CellSearch` gave it to `CellWay`, which makes garbage. Now `CellSearch` looks at the steps from that start itself and puts the cells in the block that they reach in the heap, with the start kept outside; the answer is the same as that of `CellWay`. RED, in `CellSearchTests`: with a floor that goes past the block, the way and the nearest cell from a start outside the block are the same as those of `CellWay`, and 3 calls make 0 bytes.
2. The text of `Debug.Log` in `CellWalkEdge`. A string cannot be given to `Debug.Log` with no garbage, so the lines are written only in the editor or in a development build (`UNITY_EDITOR` or `DEVELOPMENT_BUILD`), and a player of the game makes none. Not a test of `CoreTests`.
3. The count in Unity: after the new version is in the `stemic` project, the three levels are run with the `diagnostics` tools of Webio, and the bytes of each frame are put here. This stays the place of `TASK-031`.

### TASK-088

Put in on 2026-12-13, at the GO of the master (`docs/route_points_spec.md` rule G). The habit of a run: the seed picks one way for each of Goal, Edge and Look, so that the route is not the same each time. A seed of 0 gives the way that the code has now, so the tests that are there stay as they are.

Files: `Scripts/Core/Habit.cs` (new), `Scripts/Core/GoalWay.cs` (new), `Scripts/Core/CellSearch.cs`, `Scripts/Core/Look.cs`, `Scripts/Core/CellGuide.cs`, and the tests `HabitTests.cs`, `GoalWayTests.cs`, `CellSearchBestTests.cs`, `LookHabitTests.cs` (new) and `CellGuideHabitTests.cs` (new).

What is made:

+ `Habit`, a `static class` in `Modio.Core`: constants `GOAL` 1, `EDGE` 2 and `LOOK` 3 (the points), `GOAL_WAYS` 3, `EDGE_WAYS` 5 and `LOOK_WAYS` 4. `public static int Of(uint seed, int point, int ways)` gives 0 when the seed is 0 or `ways` is 1 or less; if not, `(int)(Chance.Unit(seed, -3, point) * ways)`, kept at `ways - 1` at most.
+ `GoalWay`, a `static class`: constants `NEAR_EDGE` 0.5, `MANY_JUMPS` 2 and `MOST_TRIPS` 2. `public static bool TakesTrip(int way, int home_steps, int home_jumps, int edge_steps, int trips)` is true when `trips` is under `MOST_TRIPS` and: way 1 and `edge_steps` is under `NEAR_EDGE` times `home_steps`; or way 2 and `home_jumps` is `MANY_JUMPS` or more. For way 0 it is false.
+ `ICellScore` (in `CellSearch.cs`, next to the goal interface): `double Of(int i, int k, int j, double cost)`. `CellSearch.Best(int i, int k, int j, ICellGoal goal, ICellScore score, out int goal_i, out int goal_j)` looks at all the cells that are reached (with the line and the seed as in `Nearest`) and gives the goal cell with the least score, and the least cost on a tie; false when there is none. It makes no garbage.
+ `Look.LeftOnTie` (a `bool`, false at the start): when true the left side is taken on a tie. `Look.Next` has a fourth argument `float? toward`, null by default: when it is not null, the direction not seen that is nearest to `toward` (not to the heading) is taken, and the turn is counted from the heading.
+ In `CellGuide`: the read-only `GoalWay`, `EdgeWay` and `LookWay` (taken by `Habit.Of` from the seed of the mind at each call, 0 with no mind); the first note gives them after the seed as `habit 1 2 0;` (and a space). Edge ways in `pickEdge`: 0 `Nearest`; 1 `Best` with the score of the cost turned the other way round; 2 `Best` with the square of the line to Home (when Home is known, if not the same as way 0); 3 `Best` with the turn from the heading; 4 `Best` with the number of the 8 cells turned the other way round next to it that are not seen. Look ways: `LeftOnTie` for way 1; for way 2 `seekEdge` looks round the place first and then picks the edge; for way 3 the first turn of a place has `toward` the bearing of Home when Home is known. Goal ways in `Next`: when a way to Home is found and `GoalWay.TakesTrip` is true for an edge that `pickEdge` gives, the guide goes to that edge, and the trip is one of the `trips`.

RED first:

+ `HabitTests`: `Of_WithNoSeed_GivesTheFirstWay` (seed 0, each point, gives 0); `Of_StaysInTheWays` (seeds 1 to 50, each point, between 0 and ways less 1); `Of_GivesTheSameWayForTheSameSeed`; `Of_GivesEachWayForSomeSeed` (seeds 1 to 60 give every way of each point at least once); `Of_MakesNoGarbage` (1000 calls make 0 bytes).
+ `GoalWayTests`: way 0 is never true; way 1 is true for 3 edge steps and 10 home steps, and false for 5 and 10; way 2 is true for 2 home jumps and false for 1; with `trips` 2 all are false.
+ `CellSearchBestTests`: on a flat floor of 1 by 7 cells with the start at one end and the goal true for each cell: a score of the cost gives the start cell, and a score of the cost turned the other way round gives the far end; a score that is equal for all gives the nearest (the tie goes to the least cost); no goal cell gives false; 1000 calls make 0 bytes.
+ `LookHabitTests`: `Next_WithLeftOnTie_TakesTheLeftSide` (a heading of 0 and the directions at 45 and -45 not seen: the answer is -45, and +45 when `LeftOnTie` is false); `Next_WithToward_TakesTheDirectionNearestToIt` (all the directions not seen, `toward` 90: the turn is 90); `Next_WithNoToward_IsAsBefore`.
+ `CellGuideHabitTests`: the first note with the seed 12345 holds `habit g e l;` with the 3 numbers from `Habit.Of`; with no seed it holds `habit 0 0 0;`; `GoalWay`, `EdgeWay` and `LookWay` give those numbers; a call with a seed makes no garbage after the first.

The pick of the edge for each way, on the maps of the levels, and the effect on the routes, are seen on the PC: how many routes differ in 10 runs, and that each run reaches Home.

Done in part (code and tests): `Habit`, `GoalWay` (`TakesTrip`, `NEAR_EDGE` 0.5, `MANY_JUMPS` 2, `MOST_TRIPS` 2), `ICellScore`, `CellSearch.Best`, `Look.LeftOnTie` and the `toward` argument, and in `CellGuide` the three ways, the note `habit g e l;`, the edge ways 1 to 4, the look ways 1 to 3 and the trip to an edge (Goal-2 and Goal-3). 499 tests in the Core tests and 106 in the Convention tests pass. The first note holds `habit g e l;` after the seed. Look-5 is not built, and Goal-4 is what the guide did before. The numbers (0.5, 2, 2) are first guesses.

The run of the guide on the three levels with the seeds 0 to 40 found that the routes do change, but not every run reaches Home: see TASK-089. The task stays open until the PC check of the routes (how many differ in 10 runs, and that each reaches Home).

### TASK-089

Make each run reach Home for every seed. The master wants the body to take a different way each run and to reach the goal every time.

Found with a run of the guide on the three levels (the way of CellGuideSeekTests, a seed from 0 to 40 for each level, 123 runs): 106 reach Home, 17 do not. Level 1: 32 of 41 reach Home (7 fall, 2 stay). Level 2: 36 of 41 (1 falls, 4 stay). Level 3: 38 of 41 (3 fall). The seed 0, which is the way before TASK-088, reaches Home on all three levels. The fails are in every way of every point (Goal 0, 1 and 2: 4 of 36, 10 of 48 and 3 of 39), and a change of one way alone is enough (the habit 0 0 1, the left side on a tie, fails on Level 2). So the cause is not one of the new ways: a way that is not the usual one shows two faults of the walk and the plan, which were there before.

+ Fault 1, the body falls. The body runs to a cell whose place to stand is near the end of a floor and goes past it. Example, Level 1, seed 2: the run to the cell (2,0,8) ends at (2.20, 8.83); the first floor ends at z 8.75 and the floor on the right starts at x 2.25, so the body is over nothing and falls. A run of 4 m a second does not stop at the place of its cell.
+ Fault 2, the body stays. After a jump the body lands at a height that is not the height of the cell that was planned (Level 2, seed 25: the plan was the cell (-1,-5,22) and the body stood at y -3.44). The guide does not find the cell of the body, gives no button, and gives no note for the rest of the run.

To decide with the master before the code (not written yet): a felt cost for a cell that has no floor round it, so that a way keeps away from the end of a floor (the point Cost); a stop that is sure at the end of a run to a cell that is near the end of a floor; and a way to find the cell of the body after a landing at another height. The first test to write is a run over the seeds 0 to 40 on the three levels that must reach Home every time. The code of the run that found this is not kept in the repository, and the run takes 46 seconds, so it is a check and not a unit test.

### TASK-090

Put in on 2026-12-13, at the word of the owner ("GO", after "fix the root, not only the sign"). The real runs on the PC (`Level_2` and `Level_3`, five runs each) showed an NPC that stops with no button and no note. Two stops on `Level_3` are at the same place, `(-2.58, 5.06, 24.47)` and `(-2.43, 5.06, 24.48)`: a floor at `5.0` under a box of 1 m with its bottom at `6.0`. A map with every box of the level (a test that was taken out after) gave: the cell of the body, `(-3, 5, 24)`, is not a cell to stand in (the cell over it is solid), and the places of the eight cells round it are `0.92` to `1.08` m off, past `PLACE_ROOM` (`0.9`), so `CellGuide.find` finds none and the guide gives nothing.

**The cause.** The map takes the body as 2 m high: a cell can be stood in only when the cell and the cell over it are free (`CellMap.StandPlace`, and `CellWay` in `clear`). The body is `0.8` high (11.1.1). A gap of 1 m under a box is a place the body can be in, and the NPC lands there, but the map says no. The same rule shows in the yellow panels: the cell has no panel (11.1.1).

**What is done:** see 11.1.1 of `docs/modio_spec.md` for the rules. The order is: spec, this list, RED, code.

Files: `Scripts/Core/CellMap.cs` (`BODY_HIGH` and `BODY_WIDE` public, new `Meets` and `Fits`, `StandPlace` asks `Meets`), `Scripts/Core/CellWay.cs` (a drop and the sides of a corner ask `Fits`; `clear`, with the column of three cells, stays for the jump), new `Tests~/CoreTests/BodyRoomTests.cs` and the line in `Tests~/CoreTests/CoreTests.csproj`.

**Tests (all in `BodyRoomTests`, `namespace Modio.Tests.Core`, each in 0.1 second, the boxes made in the test):**

+ A floor `{0.5f, 0f, 0.5f, 6f, 1f, 6f}` and a box over it `{0.5f, 2f, 0.5f, 2f, 1f, 2f}`: `new CellMap(boxes).StandPlace(i: 0, k: 1, j: 0, ...)` is `1.0f` (within `0.001f`). The old rule gives null.
+ The same with the box at `{0.5f, 1.7f, 0.5f, 2f, 1f, 2f}`: `StandPlace` is null (a gap of 0.7).
+ A floor `{0.5f, 0f, 0.5f, 6f, 1.25f, 6f}` and a box `{0.5f, 2.1f, 0.5f, 2f, 1f, 2f}`: `StandPlace(i: 0, k: 1, j: 0, ...)` is `1.25f`.
+ `Meets(x: 0.5f, z: 0.5f, feet: 1f)` is false with the box at 2.0, true with it at 1.7, and false for the floor itself (a top at the feet).
+ `Fits(i: 0, k: 1, j: 0)` is true under the box at 2.0, false under the box at 1.7, true in the open, and false for a solid cell.
+ `CellWay.Steps` from `(i: -1, k: 1, j: 0)` (a floor that goes on to the cell under the box at 2.0) has a `Run` to `(0, 1, 0)`.
+ `Level_3` (`DeskLevel.Of(number: 3)`) with `new CellMap(level.Boxes)`: `StandPlace(i: -3, k: 5, j: 24, ...)` is `5.0f`.
+ `CellGuide` on that map, with Home seen at `(0, 28.75)`, grounded at `(-2.58f, 5.06f, 24.47f)`: `Next` gives a button other than none in the first 20 calls.
+ No garbage: `Meets`, `StandPlace` and `Fits`, 1000 calls each, after one call before, make 0 bytes (`GC.GetAllocatedBytesForCurrentThread`).
+ The existing tests stay green, and the check of the three levels (seeds 0 to 40, 123 runs, TASK-089) gives no run that stays under a box.

Not made in this task: the fall at the end of a floor (TASK-089, cause 1), and a check of the other stops (`Level_2` run 1, `Level_3` run 1), which may have another cause. After the code: five runs of `Level_2` and `Level_3` on the PC.

### TASK-091

Put in on 2026-12-13, at the word of the owner ("OK", to the plan after the one test that fell in `TASK-090`). With the new rule of `TASK-090` the way goes under boxes and reaches a climb that the old way never took, in `Level_3`: from the floor `{-6.5f, 1f, 12f, 5f, 0.5f, 5f}` (top `1.5`) to the platform `{-2.75f, 2f, 16.25f, 5f, 0.5f, 5f}` (bottom `2.0`, top `2.5`), the step `Climb from (-6,2,14) to (-5,3,14)`. The test `Next_KnowingOnlyWhatItSaw_GetsToHome(3, 5f)` shows the body at the side of the platform, sliding along it to the end of the floor, and falling (y `-5.16`).

**The cause.** The map gives a climb when the top of the piece is at most `1.0` over the feet and the two cells over the start are free (`CellWay.Steps`). The body climbs only when the `RayBox` (from `0.0425` to `0.4675` over the feet) goes into the piece (`DeskHuman.rayIn`, §5.7). The bottom of the platform is `2.0`, and the `RayBox` ends at `1.9675`: it is `0.03` short, so the climb never starts. The map says "climb" where the body cannot.

**What is done:** see 11.1.2 of `docs/modio_spec.md`. The order is: spec, this list, RED, code.

Files: `Scripts/Core/CellMap.cs` (public `RAY_HIGH`, new `RayReaches`), `Scripts/Core/CellWay.cs` (the climb asks `RayReaches`), new `Tests~/CoreTests/ClimbReachTests.cs` and the line in `Tests~/CoreTests/CoreTests.csproj`.

**Tests (all in `ClimbReachTests`, `namespace Modio.Tests.Core`, each in 0.1 second, the boxes made in the test):** a floor `{0.5f, 0f, 0.5f, 6f, 1f, 6f}` (top `1.0`) and a piece at `x` `3.5f` (cells 2 to 4), `z` `0.5f`, `2f` across, `2f` ahead:

+ The piece with its bottom at `1.0f` and its top at `2.0f` (size 1): `CellWay.Steps` from `(i: 1, k: 1, j: 0)` has a `Climb` to `(2, 2, 0)`.
+ The piece with its bottom at `1.45f` and its top at `1.95f` (size `0.5f`): the same climb is there.
+ The piece with its bottom at `1.5f` and its top at `2.0f` (size `0.5f`): no `Climb` in the steps.
+ `RayReaches(i: 2, j: 0, feet: 1f, top: 2f)` is true, true and false for the three pieces.
+ `Level_3` with `new CellMap(DeskLevel.Of(number: 3).Boxes)`: `CellWay.Steps` from `(i: -6, k: 2, j: 14)` has no `Climb` to `(-5, 3, 14)`.
+ No garbage: `RayReaches`, 1000 calls, after one call before, makes 0 bytes (`GC.GetAllocatedBytesForCurrentThread`).
+ The existing tests stay green (the three levels reach Home, `Next_KnowingOnlyWhatItSaw_GetsToHome` for the three levels).

**The check (2026-12-13, a run of seeds 0 to 40, not kept on the three levels, 123 runs, the guide with `StubMind`):** 114 reach Home (106 before `TASK-090` and `TASK-091`). `Level_1` 37 of 41 (4 falls), `Level_2` 37 of 41 (1 fall, 3 that did not end in the time), `Level_3` 40 of 41 (1 fall). The falls are the end of a floor (`TASK-089`, cause 1).

Not made in this task: a climb from the air or from a jump, and the check of the other stops (`Level_2` run 1, `Level_3` run 1), which may have another cause. After the code: one push with `TASK-090`, then five runs of `Level_2` and `Level_3` on the PC.

### TASK-092

A part of `TASK-089` (a fault found later, on 2026-12-13, at the word of the owner: "the NPC turns, goes, turns and comes back, for ever; a person learns"). The five runs of `Level_2` on the PC (the master had stopped two of them) showed a run that does not end: the same jump of 4 cells, 4 times in 18 seconds (11.2.1 of `docs/modio_spec.md`).

**The cause.** `CellWalk` ends a step when its motion is over, not when the body is at the target: a jump is done `JUMP_LAND` after it lands, a run when it is at rest, a drop when it is down. A jump that lands `1.6` short is reported as done, so the mind gets no `Fall`, the cost does not change, and the same plan comes again.

**What is done:** see 11.2.1. The order is: spec, this list, RED, code.

Files: `Scripts/Core/CellWalk.cs` (two new constants `ARRIVE_NEAR` and `ARRIVE_UP`; at rest the step is `Done` at the target and `Failed` anywhere else; `drop` gets `x` and `z`), new `Tests~/CoreTests/StepArrivalTests.cs` and the line in `Tests~/CoreTests/CoreTests.csproj`.

**Tests (all in `StepArrivalTests`, `namespace Modio.Tests.Core`, each in 0.1 second, the walk begun as in `CellWalkTests.begin`: from the middle of the cell `(0, 0, 0)`, to the cell `(0, k, j)`, the target `(0.5, j + 0.5)`):**

+ A jump of 3 cells (`k: 0`, `j: 3`, `stand: 0f`): the buttons as in `CellWalkTests.Next_Jump_LetsGoWhenItWouldComeDownAtTheTarget`, then the body on the ground at `z` `3.45f`, once at speed `3f` (time `0.5`) and once at rest (time `0.6`): `Done` is true and `Failed` is false.
+ The same jump with the body on the ground at `z` `1.9f`: `Failed` is true and `Done` is false.
+ A drop (`k: -1`, `j: 1`, `stand: -1f`) as in `CellWalkTests.Next_Drop_WalksOffThenLetsGo`, ending at `y` `-0.945f`: `Done` is true; ending at `y` `-0.445f` (feet `0.5` over the floor): `Failed` is true and `Done` is false.
+ A run (`k: 0`, `j: 1`, `stand: 0f`) that ends at rest at `z` `1.45f`: `Done` is true; ended at `z` `2.3f` after being let go past the target (`0.8` away): `Failed` is true.
+ No garbage: 1000 calls of `Next` on a walk at rest at the target make 0 bytes (`GC.GetAllocatedBytesForCurrentThread`).
+ The existing tests stay green, and the check of the three levels (seeds 0 to 40, 123 runs) does not give more runs that stay than the 9 of `TASK-091`.

Not made in this task: the run-up of a jump (the next task, `TASK-094`), and the places where the guide cannot find the cell of the body after a landing (`TASK-089`, fault 2).

### TASK-100

A run on the PC on 2026-12-14 ended before Home. This task is to find the cause. It is not a change of the code: no spec is made yet.

What the log says (Level_2, run 1 of 3, ask `webio-ask-20261214-143253-b74f`):

+ The doors at the start: `fear 30 fatigue 60; seed 846427504; habit 2 0 0; curiosity 70`
+ The guide climbed to a top at (-1,1,2), came down, saw Home at 41.4 s, ran on, and made a jump of 5 cells from (2,0,9) to (2,-2,14), which was done
+ At (1.56, -2.45, 14.52) it turned twice (`turn -95 no_edge_in_view unseen 0 ... edges 15 fresh 15`, then `turn -138 no_edge_in_view unseen 0 ...`) and ended with `no way from (1,-2,14) known 61474 edges 37 done 0 blocked 0 home (0,28)`
+ The floor that it stands on (`B1F/grounds/Ground_5.0x0.5x5.0_Blue_2`, top at y -2.5) goes on to z 18.75, so there is a way on in the level
+ No step had failed in the run and no cell was marked blocked

What is not known:

+ Why the guide has no way to Home and no edge to go to from this cell, with 37 edges known
+ Whether it is the same in the versions before rule H. The 13 runs before it did not end so, and a run on the desk with the same seed did not take this jump, so it did not end so
+ Whether the cause is in the map (cells not seen on the floor), in the search, or in the order of the turns and the end (TASK-095, TASK-096, TASK-097)

First steps (the facts to get before a spec is made):

+ Run Level_2 on the PC with other seeds until a run ends with `no way from` again, and keep the log of each
+ In the note of the end, add the counts that tell why: the cells that are known and seen round the body, and the edges that were put out
+ On the desk, build the map of the cells that the log of the PC knew at the end, and ask the search for a way to Home

Not made in this task: any change of the guide, until the cause is known and the master has set the spec.

### TASK-104

Section 11.7.17 of `docs/modio_spec.md`: the panels on the side of a wall that is climbed. The rule of the climb is `CellWay.Climbs` of `TASK-103` (it must be done first). The corners of a panel are made by a pure function in `Core`; the part that builds the marks is in `Runtime`.

Files: `Scripts/Core/CellMap.cs`, `Scripts/Core/WallFace.cs`, `Tests~/CoreTests/CellFaceTests.cs`, `Tests~/CoreTests/WallFaceTests.cs`, `Tests~/CoreTests/CoreTests.csproj` (a `Compile Include` for the new test file `CellFaceTests.cs`), `Runtime/UnseenTint.cs`.

**Step 1, on the PC, before any code (a read ask, no code).** In `Level_2`, a list of `IsSeen` and `StandHeight` for the tops that are climbed, after one run of 10 seconds. This tells whether the gap of 11.7.3 is why some tops have no panel, and whether a solid cell gets the seen mark from its face (11.7.17, "Not checked"). The answer is written in the step note of this task, and if the seen mark of a solid cell is missing, the rule 3 of 11.7.17 is put right in the spec first.

**The code.**

+ `CellMap.Face` (`Scripts/Core/CellMap.cs`, a public method after `RayReaches`): `public bool Face(int i, int k, int j, int from_i, int from_j, float half, float margin, out float plane, out float low_along, out float high_along, out float low_up, out float high_up)`. It gives the real face of the wall cell `(i, k, j)` that looks at the cell `(from_i, from_j)` at the same height. It is false when the cell is not solid, or when `(from_i, from_j)` is not the next cell across or ahead (both differ, or none differs). The boxes that make the cell solid are those that `topFrom` takes with `stand` false (the cover of the cell up is at least `COVER`, and the middle of the cell is in the sides of the box with `EDGE` to spare). Among them, when `from_i < i` the `plane` is the least of the low sides across, `from_i > i` the greatest of the high sides across, `from_j < j` the least of the low sides ahead, `from_j > j` the greatest of the high sides ahead; the box that gives the plane gives the rest. `low_up` is `max(k, bottom) + margin` and `high_up` is `min(k + 1, top) - margin`. When the face is across (`from_j == j`) the numbers along are across the cell ahead: `low_along = max(j + 0.5 - half, box low ahead)` and `high_along = min(j + 0.5 + half, box high ahead)`; when it is ahead they are `max(i + 0.5 - half, box low across)` and `min(i + 0.5 + half, box high across)`. It makes no garbage.
+ `WallFace` (`Scripts/Core/WallFace.cs`): `public static class WallFace` with `public static void Corners(int i, int j, int from_i, int from_j, float plane, float low_along, float high_along, float low_up, float high_up, float lift, float[] corners)`. It writes 12 numbers, the 4 corners (`x, y, z` each) of a square on the plane. When `from_j == j` and `from_i < i`: `x = plane - lift` and the corners are `(x, low_up, low_along)`, `(x, low_up, high_along)`, `(x, high_up, high_along)`, `(x, high_up, low_along)`; when `from_i > i`: `x = plane + lift`, the same corners. When `from_i == i` and `from_j < j`: `z = plane - lift` and the corners are `(low_along, low_up, z)`, `(high_along, low_up, z)`, `(high_along, high_up, z)`, `(low_along, high_up, z)`; when `from_j > j`: `z = plane + lift`, the same corners. In any other case (both differ, or none differs) all 12 are `float.NaN`. It makes no garbage.
+ `Runtime/UnseenTint.cs`, in `buildMarks`, after the loop of the floor panels (not run on the desk): as it is now (the loop over the 4 straight ways with `CellWay.Climbs`, the seen test of the wall cell, the view test and the cap), except that the corners are made so: when `map.Face(i: next_i, k: wall, j: next_j, from_i: i, from_j: j, half: half, margin: FACE_MARGIN, out float plane, out float low_along, out float high_along, out float low_up, out float high_up)` is false, the wall cell is passed over; else `WallFace.Corners(i: next_i, j: next_j, from_i: i, from_j: j, plane: plane, low_along: low_along, high_along: high_along, low_up: low_up, high_up: high_up, lift: (in view ? VIEW_LIFT : MARK_LIFT), corners: _corners)`. `FACE_MARGIN` is `0.05f` (a constant of the class).

**Tests** (each in 0.1 second, `namespace Modio.Tests.Core`, `[TestFixture]`, named arguments, each number within `0.0001`).

`CellFaceTests` (`Tests~/CoreTests/CellFaceTests.cs`), with `half` `0.3f` and `margin` `0.05f`, on `new CellMap(boxes: new float[,] { { -1f, 0f, 2.5f, 1f, 1f, 1f } })` (the block of 1 m of `Level_1`, its sides at `-1.5`, `-0.5` across and `2.0`, `3.0` ahead; it makes the cells `-2` and `-1` across solid, and `2` ahead) unless said:

+ `Face_FromTheLowAcrossSide_IsTheLowSideOfTheBox`: wall `(-2, 0, 2)` from `(-3, 2)`: true, `plane` `-1.5`, `low_along` `2.2`, `high_along` `2.8`, `low_up` `0.05`, `high_up` `0.95`
+ `Face_FromTheHighAcrossSide_IsTheHighSideOfTheBox`: wall `(-1, 0, 2)` from `(0, 2)`: true, `plane` `-0.5`, along `2.2` to `2.8`, up `0.05` to `0.95`
+ `Face_FromTheLowAheadSide_IsCutToTheBox`: wall `(-2, 0, 2)` from `(-2, 1)`: true, `plane` `2.0`, `low_along` `-1.5` (the middle of the cell `-1.5` less `0.3` is `-1.8`, cut to the side of the box), `high_along` `-1.2`
+ `Face_FromTheHighAheadSide_IsTheHighSideOfTheBox`: wall `(-1, 0, 2)` from `(-1, 3)`: true, `plane` `3.0`, `low_along` `-0.8`, `high_along` `-0.5` (cut at the high side of the box)
+ `Face_OnABoxWithATopOver1_UsesTheTopOfTheBox`: the box `{ 0.5f, 0.25f, 0.5f, 1f, 1f, 1f }` (from `0.25` to `1.25`): wall `(0, 0, 0)` from `(-1, 0)`: true, `low_up` `0.3`, `high_up` `0.95`; and the wall `(0, 1, 0)` from `(-1, 0)` is false (the cover is `0.25`)
+ `Face_FromACellThatIsNotNext_IsFalse`: wall `(-2, 0, 2)` from `(-3, 1)` (a corner), and from `(-2, 2)` (the same cell): false both
+ `Face_OfACellThatIsNotSolid_IsFalse`: wall `(5, 0, 5)` from `(4, 5)`: false
+ `Face_ManyCalls_MakeNoGarbage`: after one call, 1000 calls make 0 bytes

`WallFaceTests` (`Tests~/CoreTests/WallFaceTests.cs`, the 7 tests of the first version are written again for the new signature), with `lift` `0.03f`, `low_along` `2.2f`, `high_along` `2.8f`, `low_up` `0.05f`, `high_up` `0.95f`:

+ `Corners_FromTheLowAcrossSide_IsOnThePlaneUnderThePlane`: `i` `-2`, `j` `2`, `from_i` `-3`, `from_j` `2`, `plane` `-1.5f`: `-1.53, 0.05, 2.2, -1.53, 0.05, 2.8, -1.53, 0.95, 2.8, -1.53, 0.95, 2.2`
+ `Corners_FromTheHighAcrossSide_IsOnThePlaneOverThePlane`: `i` `-1`, `j` `2`, `from_i` `0`, `from_j` `2`, `plane` `-0.5f`: the same with `x` `-0.47`
+ `Corners_FromTheLowAheadSide_IsOnThePlaneUnderThePlane`: `i` `-2`, `j` `2`, `from_i` `-2`, `from_j` `1`, `plane` `2.0f`, `low_along` `-1.5f`, `high_along` `-1.2f`: `-1.5, 0.05, 1.97, -1.2, 0.05, 1.97, -1.2, 0.95, 1.97, -1.5, 0.95, 1.97`
+ `Corners_FromTheHighAheadSide_IsOnThePlaneOverThePlane`: `i` `-1`, `j` `2`, `from_i` `-1`, `from_j` `3`, `plane` `3.0f`, `low_along` `-0.8f`, `high_along` `-0.5f`: the same with `z` `3.03`
+ `Corners_FromACorner_IsAllNaN`: `from_i` `i - 1`, `from_j` `j - 1`: all 12 are `NaN`
+ `Corners_FromTheSameCell_IsAllNaN`: all 12 are `NaN`
+ `Corners_ManyCalls_MakeNoGarbage`: after one call, 1000 calls make 0 bytes
+ The tests that are green stay green.

**The order of the work.** The RED is `WallFace.cs` whose `Corners` writes 12 numbers of `0`, the test file and the `csproj` lines: it builds, and the tests with real numbers fail. Then the GREEN is the rule above, and the loop is put in `UnseenTint.cs` (not built on the desk).

**On the PC (after the code).** `Level_2`, one run, `capture.game_view` at about 2 and 8 seconds, and the same on a wall of 1 m and a wall of 2 m from `TASK-103`: a panel stands on each wall cell that is seen, bright in view and pale when only seen, and none on a wall cell that is not seen. The frame time is not more than twice the frame time without the panels (as 11.7.15).

Not made in this task: a panel on the face from two start cells at two heights is made twice (the same colour; not checked how it looks).

Step for TASK-104 (2026-12-15). The RED was written and failed as it should (6 of the 7 tests of `WallFaceTests`; the test of garbage passed on the empty body), then `WallFace.Corners` was written and the 7 tests pass, and the loop of the side panels was put in `UnseenTint.buildMarks` (not run on the desk). The core tests are 627 and the convention tests are 106, all green; one name rule asked for plain words, so the middles are `mid_x`, `mid_y` and `mid_z`. Not done: Step 1 (the read ask of `IsSeen` and `StandHeight`) and the check on the PC. The loop is as the plan says, so if the seen mark of a solid cell is missing on the PC, rule 3 of 11.7.17 is put right in the spec first.

Step for TASK-104, the second part (2026-12-15). The first panels (`6c5a20d`) were put on the edge of the cell, and on the PC they stood off the blocks (a block of 1 m with its middle at `x = -1.0` makes two cells solid, whose edges are `0.5` m from its real sides). The spec was put right first (11.7.17, row 9), then the task, then the RED (11 of the 15 tests failed on the empty bodies of `CellMap.Face` and `WallFace.Corners`; the 4 that passed are the two tests of a false answer and the two of garbage), then the GREEN. The core tests are 635 and the convention tests are 106. The loop in `UnseenTint.buildMarks` now asks `map.Face` and `WallFace.Corners` for the real face (not run on the desk). One thing that is not from this task: a full run of the core tests fails now and then on one or more of the tests of garbage (`Next_WhileWalkingTheWay_MakesNoGarbage` 6624 bytes, `Find_WithASeed_MakesNoGarbage`, `FromAStartOutsideTheBlock_MakesNoGarbage`, `Next_WhenItTurns_MakesNoGarbage`), and each passes alone; it happened too on `6c5a20d` without this change (1 run in 4), so it is older. The cause is not known (not checked). Not done: the check on the PC.

### Step for TASK-113a (2026-12-17)

`LeafWorld` is made in `Scripts/Core/LeafWorld.cs`, with 10 tests in `LeafWorldTests`. It makes the true tree and the known tree over a range of roots that comes from the boxes, the guide over what is known, and the panels; `FeetNeeded` is `FeetLook` on the leaves; `View` makes the view and then the squares; `FullToTell` is true one time. The RED had 9 of 10 tests failing on real numbers (the test in the air passes with an empty class). Each test is under 0.1 second (the longest is 72 ms, the zero-garbage one; the rest are under 35 ms). The whole run of `Core` is 823 tests: 822 passed, and the old zero-garbage test `Find_WithFearAtTheTop_MakesNoGarbage` of `LeafSearch` failed in the full run and passed alone, as the old ones did before; its cause is not known. The 106 convention tests pass.

+ I decided this myself: `ROUND` is 2, `AIR` is 3, `POOL` is 65536 and `PANEL_ROOM` is 4096. These numbers are not measured on a level.
+ I decided this myself: `FeetNeeded` looks at the nine root cells round the body, at 0.1 m under the feet, and says true one time for each root cell (across, ahead and the whole m of the height under the feet), as `FeetLook` did.
+ I decided this myself: the test of many calls is on a short floor and has 10 calls (after 3 calls to warm up), because it was 400 ms with a floor of 40 m and 100 calls, and 118 ms with 20 calls and `SeesBounds`.
+ Seen while making it: `LeafPanels.Build` goes over all the roots at each call, so on a floor of 40 m one call took about 3 ms. If `UnseenTint` calls it at each frame, the frame time (row 9 of 13.10) may show it on the PC. It is not changed in this task.
+ Not covered by a test: a world with no box (the range is then one root), a world that needs more nodes than `POOL`, and all of `Runtime`.

### Step for TASK-113b-1 (2026-12-17)

Push 1 of part B is made. In `Core`: `LeafWorld.SeesBounds` (true when a leaf that is seen is in a root cell in the box or within 0.5 m of it; the loops are cut to the range of the trees; no garbage) and the constant `FEET_NOTE`, with 4 new tests in `LeafWorldTests` (14 in all). The RED had the test of a floor that was looked at failing on the real value (the three tests of false pass with an empty method). In `Runtime`: `CellWalkEdge` makes a `LeafWorld` from the boxes of the scene and uses `Know.Look`, `Know.SeesColumn`, `FeetNeeded`, `Guide.Next` and `Guide.SeeHome`; `SeenMap` is now `World`; `RefreshView` calls `World.View` and writes `FULL_NOTE` one time. `UnseenTint` paints grey by `SeesBounds` and fills its two `Mesh` objects from `Panels`, with the same names and 4 points for each square, so `PanelAudit` is not changed. The whole run of `Core` is 827 tests and passes (in the first full run one old zero-garbage test, `Solid_AndFloor_ManyCalls_MakeNoGarbage`, failed; alone it passes twice, and the next full run is green; it is of the same kind as the ones that sometimes fail, and its cause is not known). The 106 convention tests pass. The longest of the new tests is 60 ms (118 ms in the run right after a build).

+ I decided this myself: the grey of a thing is by `SeesBounds` with the 0.5 m round the box that `anySeen` had, so a thing is grey only when no leaf that is seen is near it.
+ I decided this myself: the number of squares that `UnseenTint` draws is cut at `MARKS_MOST` (6000) for each of the two `Mesh` objects, as before; `PANEL_ROOM` is 4096, so the cut is not reached.
+ Not covered by a test, and not tried at all: `CellWalkEdge` and `UnseenTint` (they are `Runtime`; the first look is the compile on the PC). The comment of `PanelAudit` that says "in the rows of CellMap" is left, and goes with `TASK-114`.
+ Push 2 is next: the PC takes this push, Unity reads it again, the compile errors are read and mended, and the nine rows of 13.10 are read.

### TASK-113

State on 2026-12-19: the switch is done (`Runtime/CellWalkEdge.cs` makes a `LeafWorld`). The task stays open for the judge of 13.10. What is known, from the run of 2026-12-17 on the PC (in `TASK-119`):

| No. | Row of 13.10 | The aim | Read on 2026-12-17 |
| --- | --- | --- | --- |
| 1 | 3, seen tops covered | `0.80` or more | `0.80`, `0.80`, `0.73` (level 3 is under the aim) |
| 2 | 4, seen sides covered | Read only | `0.68`, `0.65`, `0.67` |
| 3 | 9, the mean frame time | `0.020` or less | `0.009` to `0.012` |
| 4 | 6, the clears in 3 | Not less than `3`, `2`, `3` | `1`, `2`, `1` in 9 runs, before 13.19 to 13.26 |
| 5 | 1, 2, 5, 7, 8 | | Not read yet |

Chapter 13, 13.10 and 13.12: `CellWalkEdge` goes over to the cell tree; the log line for `Full`; the reading of chapter 12 and the runs of `docs/base_cell_version_2026-12-15.md` are made again on the PC and set against the aims of 13.10. This task is made in two parts, and each part is one push.

**Part A: the class that Runtime uses (TASK-113a).** `Scripts/Core/LeafWorld.cs` and `Tests~/CoreTests/LeafWorldTests.cs`, with a `Compile Include` for each in `Tests~/CoreTests/CoreTests.csproj`. The rules are the rows 1 to 6 of 13.12.

+ Tests (each under 0.1 second, each makes its own small world of one floor box): the parts are made and nothing is known at the start; the range of the trees holds the boxes; `FeetNeeded` is true on a floor where nothing is seen, false in the air, false after the floor under the feet has been looked at, and true only one time in a root cell; `View` makes the squares; `FullToTell` is true one time with a room of 1 square; 10 calls of `FeetNeeded`, `View`, `FullToTell` and `SeesBounds` make no garbage (on a short floor, so that the test is under 0.1 second).

**Part B: Runtime and the PC (TASK-113b).** Made in two pushes.

+ Push 1, with the rows 7 and 8 of 13.12. In `Core`: `LeafWorld.SeesBounds` and its tests in `LeafWorldTests` (false before any look; true for the floor that was looked at; false for a place far from what was seen; false outside the range; no garbage in the test of many calls). In `Runtime`: `CellWalkEdge` makes a `LeafWorld` from the boxes of the scene (the same table as now) and uses `Know.Look`, `Know.SeesColumn`, `FeetNeeded`, `Guide.Next` and `Guide.SeeHome`; `SeenMap` becomes `World`; `RefreshView` calls `World.View`; the line of `FULL_NOTE` is written once with the mark of the other lines of that class (`MARK`) when `FullToTell` is true. `UnseenTint` paints grey by `SeesBounds`, and fills its two `Mesh` objects from `Panels` (4 points for each square, in view or not by `InView`), with the same names, so `PanelAudit` is not changed. `Runtime` is not tried in the cloud: the convention tests are the check, and the compile is read on the PC.
+ Push 2, on the PC: the push is taken by a run ask (Yes), Unity reads it again, and the compile errors are read; each error is mended and pushed. Then each of the three levels is run three times by the Unity asks, and the panels, the clears, the seconds, the routes and the frame time are read against the nine rows of 13.10. The result is written in this task as a table, and what is off the aims is written with its numbers.
+ Not changed: `PanelAudit` (it reads the `Mesh` objects), `CellMap` and the other old classes (they stay until `TASK-114`).

### TASK-114

Chapter 13, D7 of 13.9: the old cell code (`CellMap`, `CellWay`, `CellSearch`, `CellGuide`, `CellEye`, `SeenCells` and the tests of them that the new cells take the place of) is ended after `TASK-113` is judged. Written in detail when `TASK-113` is done.

### TASK-120

No spec yet (2026-12-19).

Spec: `docs/modio_spec.md` 13.18 (point 7). The master said that boxes, walls and floors that move will come (2026-12-17). Not started.

To do: the tree and the route search must be made again for boxes that move; a box that moves is cut again from its row; the cells of a plane must be able to change when a box moves.

### TASK-122

Spec: `docs/modio_spec.md` 13.19. The master said that a turn is made only at rest, and that the code is to hold it (2026-12-18).

Why: the log of the moves of 2026-12-17 (`TASK-118`) shows 22 turns at rest in 20 seconds, and the turn with a move up to 30 degrees was not the rule the master wants.

To do: a guard in `Walk.Next` that never gives the left or the right button with up, run or jump; the turn at rest for every turn over `TURN_ROOM`; no turn in a run, in a step that goes on and before a jump; a run that is over `RUN_OFF` off lets go and turns. Then read the three levels on the PC. The cut of the goals of one direction in one is a later task (to be specified).

Step (2026-12-18). With RUN_OFF at 10 degrees, 3 old cell guide tests fall off a box edge (two Level 1 cases of CellGuideTests and CellGuideHomeTests ReachedHome). The master said GO to set them off with Ignore until TASK-114 ends the old cell code. Core 877 passed 3 skipped, Convention 106 passed.

### TASK-124

Spec: `docs/npc_log_spec.md`. Written on 2026-12-18 at the order of the master (a log that is exact, with no load, taken off at once, brought here in the answer of a `run` ask, and for every check from now on). The master said GO on 2026-12-18 (he was home), so the spec stands and steps 1 to 3 of section 12 are written.

Why: the log of 2026-12-17 (13.17) writes one line for 5 frames and does not say why a button was given, so the stop with the run button held (0.6 seconds), the turn to the back at the start of `Level_2`, and the turn that is not smooth cannot be read to their cause.

Done on the desk (all tests pass): `MoveRecord`, the ring and the text in `MoveLog` (13 tests), the 25 codes in `Walk` (`WalkWhyTests`, 28 cases), `Guide.Fill` (2 tests), and the call and the file in `CellWalkEdge` (it builds with and without the symbol `MODIO_MOVE_LOG`, and the ring is made only with the symbol).

The symbol is set by `Runtime/csc.rsp` (the master chose it). Done on the PC on 2026-12-18: the first run of `Level_2` (3301 records, 369 lines in the answer, no line taken out). To do: the time of a frame with the log off, to put beside 9.0 ms with it on. The buttons of the look round that `Edges` gives, and every place where `Guide.Next` returns with no button, get the codes `G01` to `G10` (`docs/npc_log_spec.md` 5.1, specified 2026-12-19 after the first run of `Level_2` with the cost of a turn: the body stood still from 3.3 s to 46.9 s and the log did not say why). The code is written (2026-12-19, step 5): the tests cover `G01`, `G02`, `G03`, `G04`, `G06` and `G10`, the rule of no empty part, and 0 bytes of garbage; `G05`, `G07`, `G08` and `G09` are read first in the log of the PC (step 6).

The log of a whole play (`docs/npc_log_spec.md` 14; the master said GO zeroGC on 2026-12-19, after the log of `Level_3` kept only 91 records of a fall at 12.4 seconds): `MoveLogs` keeps one log from the start of the play, the NPC has one number in every life, the file has the time in its name, and each record has the speed across and ahead, the piece stood on, the pieces against, and a mark for a fall. The tests are `MoveLogsTests` (5) and the line of `MoveLogTests`; the build is made with and without the symbol. To do on the PC: a run of `Level_3` that falls, and the file read to its end.

The place of the body to the level (`docs/npc_log_spec.md` 15; GO zeroGC on 2026-12-19 after the fall of `Level_3` at 9.55 seconds, which the log could not tie to a box): `MoveWorld` gives the box under the body, the four edges and the way to the edge; the head of the file lists every box with its id; each record has the known boxes and the floor leaf near the feet. The tests are `MoveWorldTests` (8) and the line of `MoveLogTests`. The fall itself was read from the log of 2026-12-19: the body landed from a jump with a speed of 4.9 on a top and went off its edge 1.4 on, with `W03` (no button) the whole time.

### TASK-125

Spec: `docs/modio_spec.md` 13.22. Written on 2026-12-18 after the first real run with the log of TASK-124. The master said GO for the spec, and that the work is to make no garbage. The code was written on 2026-12-19 (the master said "all the recommended, in one go").

Done on the desk: `Search` has the states (a leaf and a part of 45 degrees), `Search.Heading`, `Search.Turn` (the cost of a turn, with `Walk.RUN_OFF` and `Walk.TURN_SPEED` made public) and `Search.WayCost` (the cost of the way found); `Guide.Next` gives the heading to the search; `Guide.Fill` gives the wish (1 to 5, the steps and the cost). `SearchTurnTests` has 18 cases and `GuideMindTests` 6 more; the old tests pass with no change, and the tests of the garbage read 0 bytes.

Why: in `Level_2` the body spent 14.09 of 29.7 seconds (47%) at rest to turn, and 6.3 seconds in 5 turns of 130 degrees or more. The search does not know that a turn costs time.

To do: the same run on the PC (`Level_2` and `Level_3`, three runs each) with the numbers beside the old ones: 14.09 s (47%) at rest to turn and 5 turns of 130 degrees or more (6.3 s).

### TASK-126

Room to stop after a landing (`docs/modio_spec.md` 13.23). The spec was settled by the master on 2026-12-19 in the form of a cost (the first form, a test that took the jump out, lost the way to Home on `Level_2` and `Level_3`, and he turned it down: not to forbid the jump, and not to make the NPC one that never fails). Two falls of `Level_3` were read in the log: the body landed from a jump at 4.8 m/s with 1.4 m of room and went off the edge.

Done on the desk: `Ways.Room`, `Ways.StopWay`, `Ways.RiskCost` (10 s a fall, by the part of the room that is short), and the cost of a jump in `Ways.jump`. 993 tests of the core pass.

To do on the PC: 3 runs of `Level_3` and 3 of `Level_2` with the log, and the falls read at the landing of a jump; the run that measures `Down` after a landing (13.23 row 7).

### TASK-127

The speed at a landing that has short room (`docs/modio_spec.md` 13.24). The run of `Level_3` of 2026-12-19 with the cost of TASK-126 fell again at the same jump: it is the only way up out of the start place, so a cost cannot move it. The body landed at 5.05 m/s with 1.894 m of room, because the walk pushes `Run` in the air. A long hold gives a flight of 0.873 s and a landing near 3.1 m/s, which can be stopped in 1.0 m.

Spec written 2026-12-19; the master said GO zeroGC TDD the same day. Done on the desk: `Ways.LandSpeed`, `Ways.Cap`, `Ways.CapFor`, `RiskCost(room, speed)`, the jump cost at the least speed, `Walk` with a cap (code `W26`, run kept for the first 0.05 s so the jump has its power), the cap given by `Guide` and written in the log as `P`, `Flat.Root`. To do on the PC: the speed in the air after `Run` is let go (13.24 row 5), and 3 runs of `Level_3` with the log.

### TASK-132

Still to do of 13.28: `Ways.Steps` takes 2 to 5 ms for a leaf on `Level_2` and `Level_3`, so the guide thinks for seconds; 4, 43 and 89 frames of 8 runs are over 0.020 s (up to 0.110 s, 3 to 7 searches in a frame). No spec yet; not started.

### TASK-134

Long jumps, room round every flight and a quicker look at the columns (`docs/modio_spec.md` 13.31), by the word of the master on 2026-12-19: the ways on the PC were much the same, and a person has 10 ways or more on `Level_3`.

Made on 2026-12-19, on the desk: `Ways.Fast` and the long jump in `Ways` and `Walk` (reason `W27`), the room at the sides of the other jumps, `Tree.BoxesIn`, `Tree.FitsAmong` and `Tree.TopUnder`. The jumps of `Steps` that do not get to the landing went from 30, 23 and 21 to 1, 3 and 16. The measure of how much the ways of 12 seeds are the same went from 0.95 to 0.71 on desk level 3.

Still to do:

+ The runs on the PC were made on 2026-12-19 for `Level_2` and `Level_3` (13.31.7): no fall in 6 runs, but the aim for different ways is not got (0.92 on `Level_3`, and one pair with the same order on each level). `Level_1` is not yet run.
+ The things not done of 13.31.7: the quickest way, the long jumps that came to rest away from the landing, the speed and the run-up on the PC, the seconds that are not the same, more runs.
+ `Level_1` was run on the PC on 2026-12-19 (13.32.1): no fall, and the ways of its 3 runs were different (0.55).
+ The cause was measured on the desk (13.32.2): almost every difference comes from the chance on the prices, the doors of the mind do almost nothing, and more chance gives no more difference.
+ A head that takes the next top at each place was tried (13.32.3): it was under the present head.
+ A mix was measured (13.33): the angle to Home in the price does nothing; one head that changes its way of thinking (to be quick, to go for Home, to go and see) took the way of the master in 7 of 12 runs of desk level 3 with no fall, but no set of numbers is over the present head on all three levels.
+ The master stopped the use of animo for this on 2026-12-19: different ways are to come from modio by itself first.
+ The last measures (13.34): Home is seen only after half of a run, and the first half is the same for every NPC; a way taken by the seed after Home is seen, and a liking for a direction of an edge, gave no more difference. The work was stopped there by the master.
+ The aim was measured a second time on the PC with the same code (13.35): no level gets all the rows; the logs of the two times are kept in `Measures~/`.
+ Next, when the master says: why no NPC goes out of the floor of the start of desk level 3 by the blocks at the right.
+ Row 2 of 13.31.5 (no two runs with the same order): the pick of the way over the tops by the seed.
+ The 20 jumps that are left: 6 fall past a landing with little room, 14 come to rest away from the landing.
+ `Ways.cs` is now 776 lines, `Walk.cs` 504 and `Tree.cs` 669: to be cut in parts.

### TASK-136

Near tops as stops on the way (`docs/modio_spec.md` 13.38), by the word of the master on 2026-12-19: the points that the way is made to are too far, so the near tops are not used.

Made on 2026-12-19: the measure on the desk (kept in `Measures~/2026-12-19_3/`) and the design (13.38): `Tops` (rule H) is there already, so the design widens its goal and does not make a new part.

Still to do:

+ The master fixes the design, and says GO for the code. Tests first (the table of 13.38.5).
+ The measure of how many near boxes are 0.5 m or more over the stand, and how many NPCs want tops at the start, is done (13.38.7); the aims of the change are set with the master, with numbers (13.38.6).
+ Step 1, then the measure of 13.38.6; step 2 only if the ways are not more different.

Made on 2026-12-20: step 1 (the goal of `Tops` is wide), step 2 (the stop is taken by the seed) and the cut of the tree (13.38.10), with tests first; the whole set of the core is green. Still to do: the real-machine run on the PC (3 runs per level, 13.31.5) and the aims of 13.38.6 set again with the numbers of that run.

### TASK-140

The mode to watch the NPC (`docs/modio_spec.md` 13.39). Made on 2026-12-20: `Scripts/Core/WatchPlan.cs` (20 tests; 6 changes of the code each make a test fail), `Runtime/WatchSetting.cs`, `Runtime/WatchRun.cs`, `Editor/WatchMenu.cs` with `Editor/Modio.Editor.asmdef`.

The first change did not start the NPC on a play of `Level_1` (the part was not put on `Human`) and let the choices act on a tool run. The spec was written again (tables and edge cases), the way to give the buttons back was read on the PC (`InputMapper.UseButtonSet(null)`), and the repair is `WatchRun`. The same day: the clear waits for the scene to change (the NPC presses Start by itself), the head of the move log has `level` `result` `seconds` `falls`, and the window `Tools/Modio/Push new logs...` pushes only the new logs (13.39.11, 13.39.12; `RunWord`, `PushList` with tests).

Seen on the PC (2026-12-20): the clear in a watch run goes on to the next level, the buttons come back to the human, the push window pushed one log (`5badb90`), the head of the log has the four words, no end at 50 s (57.4 s).

Still to do:

+ On the PC, the cases of 13.39.10 row 6: the end by a fall and by over, the tick taken off in the middle, a stop by hand, a failed push and Cancel, NPC log off, and a tool run with the two ticks on (it must be as before); no red line in the console. The result goes to 13.39.10.
+ A longer log for a long watch (the ring holds about 96 s).

### TASK-139

A bug found on the PC on 2026-12-20 (`docs/modio_spec.md` 13.38.13). The run on the PC (`c7d0714`) got to Home in 2 of 3 runs of `Level_1`, 3 of 3 of `Level_2` and 1 of 3 of `Level_3` (it was 3, 3, 3); the order is more different (0.32, 0.72, 0.46). `Level_3` runs 1 and 2 walked on the floor of the start for about 40 s and went to the same targets again and again. The cause that is known: `Stood`, `Done` and `Blocked` mark a leaf, and `Tops` takes the nearest leaf of a top, so a top that was stood on is a stop again by another leaf (shown on the desk).

Still to do:

+ The spec of the memory by the key of the top (what is kept, how many, when it is cleared, no garbage), with the decision table (13.38.13 has the facts).
+ The master says GO; tests first (the table of the spec), then the code; the desk test of 13.38.13 becomes a test that is kept.
+ The run on the PC again (3 runs for each level), and the aims of 13.38.6 are set again with the numbers.

### TASK-138

The new jumps from small floors to small low blocks that do not land (`docs/modio_spec.md` 13.38.12). Bad jumps of `Steps` on the desk: `Level_1` 1 to 3, `Level_2` 3 to 22, `Level_3` 16 to 16.

Still to do:

+ Find why they do not land, with numbers from the walk (the place to stand at, the flight, the edge).
+ Fix the cause, tests first; the known counts of the test go down.

### TASK-141

The sense of forward before Home is seen (`docs/modio_spec.md` 13.40). The master saw the NPC go round the boxes of the start and back; the logs of 2026-12-19 show a go back of more than 1 m in the first 25 s in 8 of 18 runs. Made on 2026-12-20, tests first: `Scripts/Core/Mind/Forward.cs`, `Trail.Forward`, `Guide.Next` (the heading of the first call is forward), `Edges.PickEdge` and `Tops` (a goal behind the body by more than 1 m is left out before Home is seen; with no goal left the edge that is the least behind is taken and the note has `back;`). `ForwardTests` 27; 11 changes of the code each make a test fail.

Still to do:

+ On the PC, 3 runs for each level; count the goes back of more than 1 m in the first 25 s (a reader in `Tools~/Measure`); set the value of `M` from the numbers.
+ The rule that prefers the goals that are more ahead (13.40.8 row 2), if the runs show that it is needed.
