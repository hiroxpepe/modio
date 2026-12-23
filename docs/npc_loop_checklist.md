# NPC through animo and modio — every real thing still owed

> Made 2026-09-22, and set against the code again on 2026-12-23. It holds
> every real thing still owed between a want of `animo` and a body that moves
> in a game, so "the design is done" is never taken as "the game runs."

---

## What stands today

| No. | Link | State |
| --- | --- | --- |
| 1 | A want asks for a deed (`Store.DeedRequested` of `germio`) | The event is there. No code hears it |
| 2 | A deed is carried out (`TASK-039`, `DeedRunner`) | Not started. It comes after the way of the NPC (the word of the master, 2026-12-22) |
| 3 | A thing is sought by its kind (`SeekResolver.Nearest`, `TASK-038`) | Built, with 5 tests, for a deed with no `condition` |
| 4 | A direction is turned into the buttons | Built: `Guide`, `Walk` and `Climb` give the buttons, and an NPC goes to Home by them in `stemic` |
| 5 | The body takes buttons from code (`TASK-070` of `germio`) | Done: `InputMapper.UseButtonSet` |
| 6 | The mind behind it | `StubMind`, a stand-in. The true `Engine` of `animo` is not joined |

---

## Still owed

+ [ ] `TASK-039` here, and `TASK-071` to `TASK-075` in `germio`: designed,
      with a Red test plan for each, and not one line of code
+ [ ] `Guide` goes to Home only. A deed asks for a place or a thing of any
      kind, so the goal of `Guide` has to be given from outside
+ [ ] `SeekResolver.Nearest` covers a deed with an empty `condition` alone.
      `rule_explore` (`Tests~/ModelTests/TestData/deed_rule.json`, in
      `germio`) holds a true, given `condition`
      (`history.time_since(kind=met, target_id=$target) > 60`)
+ [ ] The running game gives no history to the `condition` of a Rule
      (`TASK-075` of `germio`), so such a Rule never fires in a game today
+ [ ] Many NPCs at once. One NPC makes 0 bytes in the tests. The table of the
      ways can be read by many (`StepTable`), but no level has been run with
      more than one
+ [ ] The buttons go to every `InputMapper` of the scene, and so to the player
      too (`TASK-066`)
+ [ ] The kind-wide shared memory idea (`germio`'s own `TASK-074`) — held as
      an idea alone
+ [ ] The items still open in `docs/npc_input_compat_checklist.md` of `germio`
+ [ ] The narrow, given window where `DeedRunner` might still run one
      tick against a Node already truly gone, during an async scene
      change — held as a known, narrow risk, not yet given its own
      real check
