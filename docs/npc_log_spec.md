# The log of the NPC (the full record of what an NPC does and why)

> Looked at again on 2026-12-23: the log is made, and every run on the PC is read by it. Steps 1 to 3, 5 and 6 of section 12 are done, and the file came back whole. Still open: the time of a frame with the log off (section 6, row 3). Ended codes: `G11`, `W14`, `W15` and `W16`.
>
> Made 2026-12-18; the master said GO the same day, and steps 1 to 3 of section 12 are written (see `TASKLIST.md` TASK-124). The master said that this log is to be written by itself, because it is to serve every check that is made from now on, and that a true NPC (an enemy, a person of a town) does not go to a goal: many NPCs of many roles are in one level at one time, and each acts by its own wish. So this log must not know any goal, and it must hold more than one NPC.

## 1. What it is for

The NPC is code, so what it does and why it does it can be known in full. The log writes that, frame by frame, with no guess. It is a tool for checks, not a part of the game: it can be taken off at once (section 8) and the game is the same.

The older log (`docs/modio_spec.md` 13.17, `MoveLog`) writes one line for 5 frames, has no number of the frame, no state of `Walk`, and does not say why a button was given. The log of 2026-12-17 showed the body still for 0.6 seconds with the run button held (far 0.67, speed 0), and the line could not say which rule held it. This log takes the place of it (the work is in 12).

## 2. The ground it stands on

| No. | Point | Rule |
| --- | --- | --- |
| 1 | Many NPCs | A level may have many NPCs at one time, of different roles (an enemy, a person of the town, the NPC that seeks `Home` that the checks use now). The log holds the frames of each NPC with its own number (`npc`) and its role number (`role`). |
| 2 | No goal | The log has no field called goal or `Home`. What an NPC wants is its own: it gives an wish (section 4), and the log keeps it as it is given. |
| 3 | Watched NPCs | Only an NPC that is set as watched is recorded. A level may have many NPCs and the check watches the one or two that it is about. An NPC that is not watched costs nothing but one test of a flag. |
| 4 | The parts that give buttons | Each part that gives buttons (`Walk` now, and the parts of other roles later) has a letter and a table of codes of its own (section 5). The log does not know the codes; it keeps the number. |

## 3. The record of one frame

One frame of one watched NPC is one value type of numbers only (no text, no reference, no string):

| No. | Part | Content |
| --- | --- | --- |
| 1 | The time | The number of the frame, `dt`, and the `npc` and `role` numbers. |
| 2 | The body | The place (3 numbers), the heading, the speed and the speed up, each with 3 places after the point; the ground (1 or 0). |
| 3 | The buttons | The buttons that the NPC gave, and the buttons that the body took (the words of 13.17: up, down, left, right, run, jump). |
| 4 | The part that gave them | The letter of the part (`W` for `Walk`), the state of that part as a number, the code of the place that gave the buttons, and the two numbers `a` and `b` (the value that was read and the limit that it was set against; 0 and 0 when there is none). |
| 5 | The move | The kind of the step (`Run`, `Jump`, `Climb`, `Drop`, or none), the number of the step, the number of steps in the way, and the clock of the part that tells a stop (the seconds since the body last moved) and the way gone from the start of the step. |
| 6 | The place it is going to | The target (across and ahead), its leaf number, how far it is and the degrees to turn to it. When there is no target the part says so with a flag, and the numbers are 0. |
| 7 | The wish | The wish of the NPC (section 4): a number, and the two numbers `a` and `b` that go with it. |

## 4. The wish

The wish is what the NPC wants now, such as to seek a place, to follow a person, to keep away, to stand and wait. It is not the log's: each role has its own table of wishes, in its own spec, and puts a number and two values into the record. The log keeps them and does not read them. A role that has no table yet gives wish 0.

The role of the NPC that the checks use now (it seeks `Home`) has the wishes in the spec of `Guide` and gives them from its notes (`way`, `trip`, `top`, `no way`, `done`, `failed`). With `TASK-156` the wish becomes the number of the row of 13.4.5 (`docs/modio_spec.md`) that the move was picked from, `a` how many tops were in that row, and `b` the leaf to come to; the codes `G06`, `G08`, `G09` and `G10` are then set again. The notes stay as lines of their own with the number of the frame, so that a change of the way can be read on the line of its frame.

## 5. The codes of the parts

A code is a letter for the part and a number. The place in the code that gives the buttons sets the code and the two numbers when it gives them (`Walk` keeps the last code in `Why`, `WhyValue` and `WhyLimit`, read-only, with no new class and no garbage). A new part has a new letter and a table made in its own spec; no code of one part is used by another.

The codes of `Walk` (the letter `W`; each is one place where `Walk` gives buttons):

| No. | Code | Place | `a` | `b` |
| --- | --- | --- | --- | --- |
| 1 | `W01` | the step is done or has failed: no button | 0 | 0 |
| 2 | `W02` | the step has taken over `STEP_TIME`: it fails | time of the step | `STEP_TIME` |
| 3 | `W03` | at `Rest`: no button, till the speed is under `REST_SPEED` | speed | `REST_SPEED` |
| 4 | `W04` | at `Back`: `Down` for `BACK_TIME` | time at `Back` | `BACK_TIME` |
| 5 | `W05` | at `Turn`: no button, while the body still moves | speed | `REST_SPEED` |
| 6 | `W06` | at `Turn`: left or right | the turn | the room of the turn (`TURN_ROOM`, `RUN_OFF` or `JUMP_TURN`) |
| 7 | `W07` | a run that goes on, with a line of no length: done | line length | 0.01 |
| 8 | `W08` | a run that goes on, off the line: let go and turn | degrees off the line | `RUN_OFF` |
| 9 | `W09` | a run that goes on: run | degrees off the line | `RUN_OFF` |
| 10 | `W10` | a run: the target is reached or passed, so rest | far | `STOP_NEAR` |
| 11 | `W11` | a run: off the way to the target, so let go and turn | the turn | `RUN_OFF` |
| 12 | `W12` | a run: stopped, so go back | time since the body moved | `STOPPED_TIME` |
| 13 | `W13` | a run: run | far | `TURN_NEAR` |
| 14 | `W14` | ended (`docs/modio_spec.md` 13.58): `Walk` does not climb | | |
| 15 | `W15` | ended, as `W14` | | |
| 16 | `W16` | ended, as `W14`: a climb is `G12` | | |
| 17 | `W17` | a drop in the air: no button | rise gone down | `DROP_DONE` |
| 18 | `W18` | a drop: the body has gone down, so it is in the air | rise gone down | `DROP_START` |
| 19 | `W19` | a drop: up (a walk to the edge) | rise gone down | `DROP_START` |
| 20 | `W20` | a jump: the run-up is made, so jump | way gone | `JUMP_RUN` |
| 21 | `W21` | a jump: the run-up | way gone | `JUMP_RUN` |
| 22 | `W22` | a jump: landed, so rest | time in the air | `JUMP_LAND` |
| 23 | `W23` | a jump: the jump button is held | the place the body lands (way) | the way left |
| 24 | `W24` | a jump: the jump button is let go, run only (too far) | the place the body lands | the way left plus `PAST_ROOM` |
| 25 | `W25` | a jump: the jump button is let go, run and up | the place the body lands | the way left plus `PAST_ROOM` |
| 26 | `W26` | a jump: the speed is at the cap of the landing, so run is let go and up is held (up and the jump button, before the jump button is let go) | the speed | the cap |
| 27 | `W27` | a long jump: the jump button is held for the planned time, then let go, with run and up | time in the air | the planned hold |

### 5.1 The codes of the guide (the letter `G`)

> Added 2026-12-19, the master said GO. Why: in the first run of `Level_2` with the cost of a turn (2026-12-19) the body stood still from 3.3 s to 46.9 s: `Walk` gave nothing (state 4), the wish stayed 2, and no new way was made. The log did not say why, because `Guide.Next` has places where it returns with no button and no code. So that no frame is left with no reason, each of them gets a code.

The rule: each call of `Guide.Next` ends at exactly one place. If it ends at one of the places of the table, the record is `G` with the code of that place (even when `Walk` was called earlier in the same call, for example to end a step: the guide then went on and returned with no button, and that is the reason to read). If it ends with the buttons of `Walk` (a step that goes on, a new step, the touch of Home), the record is `W` with the code of `Walk`, as now. So `Part` is never empty while the NPC is watched. `Guide` keeps the last code in a field (no new class, no garbage), and `Guide.Fill` writes it. The codes (each is one place where `Guide.Next` returns):

| No. | Code | Place | Buttons | `a` | `b` |
| --- | --- | --- | --- | --- | --- |
| 1 | `G01` | the guide has ended already (`Ended`) | none | 0 | 0 |
| 2 | `G02` | the touch of Home is done: the guide ends at home | none | 0 | 0 |
| 3 | `G03` | the body is not on the ground, and no step is walked | none | 0 | 0 |
| 4 | `G04` | no floor leaf near the feet (`Joins.NearFloor` gives none) | none | the height of the feet | 0 |
| 5 | `G05` | the look round of `Edges.Turn` (aim on) | left or right | 0 | 0 |
| 6 | `G06` | no way: the guide ends (`endNoWay`) | none | 0 | 0 |
| 7 | `G07` | the look round of `Edges.SeekEdge` | left or right | 0 | 0 |
| 8 | `G08` | no edge to go to: it waits (the note says it once) | none | 0 | 0 |
| 9 | `G09` | no way to the edge leaf: the leaf is blocked | none | the number of the edge leaf | 0 |
| 10 | `G10` | the body is at the edge leaf already: the way has no step, the leaf is done | none | the number of the edge leaf | 0 |
| 11 | `G11` | ended (`docs/modio_spec.md` 13.60): the steps are made once, at the start of the level, so there is nothing to wait for | | | |
| 12 | `G12` | a climb of the way, made by `Climb` (`docs/modio_spec.md` 13.58); the kind of the step is 3 | B and up, left or right alone to turn to the block, or down to go back | the height of the top of the block | 0 |

Not codes of the guide: a call that ends with the buttons of `Walk` (a new way that begins a step, the touch of Home, and a step that goes on) is `W`, as now. The old part `Fill` gave for a call in the air (no part, no code) becomes `G03`.

The tests (written 2026-12-19): `G01`, `G02`, `G03`, `G04`, `G06` and `G10` each have a case; the rule that a call never ends with no part is tested on the first 120 frames of a desk level; 100 calls after the first make 0 bytes of garbage. `G05`, `G07`, `G08` and `G09` have no case on the desk: no scene that the tests can make reaches them (a floor always has an edge in view, and the desk levels know Home at once), so they are first read in a log from the PC. The test of `Fill` for a call in the air is changed to part `G`, code 3.

## 6. How it is kept

| No. | Point | Rule |
| --- | --- | --- |
| 1 | Numbers only in the run | During the run each frame of a watched NPC is written into a ring of memory that is made once at the start (12000 records, about 3 MB). No text is made, no string is touched, no call goes to the console or to a file. When the ring is full the first records are lost. |
| 2 | The text is made at the end | At the end of a run (clear, fall or over), when the component is turned off, and on a call from a tool, the text is made once and written to the file of section 7. Nothing goes to the console, except one line that says where the file is. |
| 3 | The load | One write of about 40 numbers for each frame of each watched NPC. Not measured yet: the first run on the PC reads the time of a frame with the log on and with it off, and the result is written here. About 125 frames a second for one NPC; the ring of 12000 holds about 96 seconds of one watched NPC, or about 48 seconds of two. |

## 7. The file, and how it comes here

The file is `Logs/modio_move.log` of the Unity project (a new file for each run), read by a `run` ask of Webio (`docs/webio_bridge.md` 21): `type C:\Users\hiroxpepe\Projects\stemic\game\Logs\modio_move.log`. The answer holds the output as `files/output.log` and it comes back with the answer. The limits of 21.3 and 21.4 (the last 400 lines at most; a line is kept whole however long it is; an empty line is not kept; a line with a secret word is taken out; at most 4194304 bytes are read) make the shape of the file:

| No. | Point | Rule |
| --- | --- | --- |
| 1 | The head | The first line: the number of records, the size of the ring, the number of watched NPCs, the roles, and the symbol that was set; then the level, the result, the seconds and the falls of the run (`docs/modio_spec.md` 13.39.11). |
| 2 | The marks | The line after the head: `marks leaves=<the leaves of the table> seconds=<the time to make it> home=<the middle of Home> found=<the eye that found it: across, up, ahead, heading, reach>`; `none` for one that is not there (`docs/modio_spec.md` 13.60.5). |
| 3 | The body | Each line holds as many records as are needed to keep the file under 380 lines (the records divided by 378, and one more if there is a rest: 26 to a line for 9500 records, 32 for 12000), joined by ` ; `. A record starts with `npc` and the number of the frame. No empty line. A record has numbers and codes only, and no word of the list of secret words. |
| 4 | The end | The last line is `end records <number> lines <number>`; the number of lines is the lines of the body. |
| 5 | Whole or not | The answer is read against the file: `output_lines` is the number on the last line plus 2; `output_taken_out` is 0; the last line `end ...` is in the text. If one of these does not hold, the log is not used and the cause is written first. |
| 6 | The size | A full ring is about 3 MB of text, under 4194304 bytes. |
| 7 | Seen on the PC | The file came back whole, with 3 runs in one answer (2026-12-22: 2246, 1824 and 3378 records). |

## 8. To take it off

One compile symbol `MODIO_MOVE_LOG`. The call that records a frame has `[Conditional("MODIO_MOVE_LOG")]`, so with the symbol not set the call, its arguments and the ring are not in the build at all: no cost and no code. The log is in the files `MoveLog.cs`, `MoveLogs.cs`, `MoveMarks.cs`, `MoveRecord.cs` and `MoveWorld.cs` and in one line in `CellWalkEdge.Update` (the call) and one in `OnDisable` (the writing out). To drop it for good, those files and the two lines are all that goes. The symbol is set by the file `Runtime/csc.rsp` (one line, `-define:MODIO_MOVE_LOG`; the master chose this on 2026-12-18). To put the log off, delete that file and its `.meta`.

## 9. The tests

`MoveLogTests` (data made by the test, each under 100 ms):

1. A frame that is recorded comes out as a record with every part of section 3 in order.
2. A full ring comes out as 380 lines at most, with the head first, the line `end` last, no empty line and no word of the list of secret words.
3. The ring keeps the last 12000 records, with more than one watched NPC (each with its own `npc` and `role`).
4. An NPC that is not watched makes no record.
5. A frame with no reason has code 0 and a target with a flag of none has 0 in its numbers.
6. The recording of 10000 frames takes 0 bytes of memory (read with `GC.GetAllocatedBytesForCurrentThread`).
7. With the symbol not set the call is not in the code (a test of the build with the symbol not set).

`WalkTests`: for each code of `Walk`, one body and one target that give it, and the code and the two numbers are read; no code is given twice for two different rules.

## 10. What the log cannot show

What the game does with the buttons inside its own frame (it is seen only by the buttons taken and the change of the place), and why a role chose its wish (it is seen by the wish and the notes of the role, if the role gives them).

## 11. The first uses

The log is read first on the PC, to find the cause of the turn that is not smooth (`TASK-118`), of the stop with the run button held, and of the turn to the back at the start of a level (`HANDOFF.md`, "The first things on the PC").

## 12. The work

| No. | Step | Done when |
| --- | --- | --- |
| 1 | The tests of section 9 (RED), then `MoveRecord` and the ring in `MoveLog` (GREEN). | the tests pass |
| 2 | The codes in `Walk` (25 places) and the tests of the codes. | the tests pass |
| 3 | The call in `CellWalkEdge`, the file, the symbol. | the build is made with and without the symbol |
| 4 | The first run on the PC: the time of a frame with and without the log, and the file in the answer. | the numbers are written in section 6, row 3, and in section 7, row 6 |
| 5 | The codes of the guide (5.1): the tests (RED), the field and the codes in `Guide.Next`, and `Fill` (GREEN). | the tests pass, and the build is made with and without the symbol |
| 6 | The same run of `Level_2` on the PC, and the file: the reason of the stop is read from the `G` codes. | the reason is written in the task list |

## 13. Not decided

How an NPC is set as watched: the first way is a field of `CellWalkEdge` that is set in the scene (it is on at the start); a call from a tool may come later. The buttons that `Edges` gives for the look round have the codes `G05` and `G07` (5.1). The roles and their wishes (each in its own spec, when the NPCs of those roles are made). Whether one file is made for each NPC, if the line limit of Webio is raised.

## 14. The log of a whole play

The master ordered on 2026-12-19: take the log for the whole play. Before this, the log was made again when `CellWalkEdge` was made again (after a fall, say), and its file was written over, so the run of `Level_3` kept 91 records of a fall at 12.4 seconds.

1. One log for each play (`MoveLogs`): it is made at the first call, and every later life of the NPC goes on in it. It is forgotten at the start of the next play.
2. The NPC has the same number in every life, so the 16 places for watched NPCs are not used up by the lives.
3. The file is `Logs/modio_move_<date>_<time>.log` of the first call, written when the NPC is put out of use and when the guide ends; each write holds all the records, and another play has another file.
4. New values in each record: `y` the speed across and ahead (the speed up is `u`), `z` the id of the piece stood on and how many pieces the body is against, `j` the event (1 when a fall was counted in that frame).

## 15. The place of the body to the level

The master asked on 2026-12-19: is the place of the body to the objects of the level in the log? It was not (only the id of the piece stood on). The fall of `Level_3` at 9.55 seconds could be read only as the body going off a top that the log did not describe.

1. The head of the file has a second line, `boxes`, with the count and every box of the level as `id:x,y,z,sx,sy,sz` (the base and the size, the same as the boxes of `Start`), joined by ` ; `. The `id` is the id of the piece, the same as `z` of a record. The body of the file has one line less for it.
2. Each record has the box under the body: the box stood on (by its id), or in the air the box with the highest top not over the feet, within 0.3. `q` is its id and how far the feet are over its top. `m` is the distance of the body to its four edges (low across, high across, low ahead, high ahead; a number under 0 is off the top) and then the way that the body goes on the top in the way of its speed before the edge (-1 when it does not move, 0 when it is off the top).
3. `K` is how many leaves the NPC has seen, and `L` is the floor leaf near the feet (-1 when there is none) and 1 or 0 for whether the leaf under the feet is seen.
4. `D` is the seconds of the frame by the clock that has no upper limit (`dt` is never over 0.33).
5. The distance to stop is not in the record: it is the speed squared over twice the slowing, and the slowing is not known to the log. It is read from the speeds of the frames.
6. The code is in `MoveWorld` (no Unity, no garbage in `Fill`), with the tests of `MoveWorldTests` and of `MoveLogTests`.

## 16. The cap of the speed at a landing

Added 2026-12-19 for `docs/modio_spec.md` 13.24.

1. A record has `P`, the cap of the speed at the landing of the jump that is walked now, in m/s. It is 0 when the step is not a jump, or when the jump has no cap (the room is enough for the high speed).
2. The code `W26` is a frame of a jump in which the speed was at the cap, so `Run` was let go: its value is the speed and its limit is the cap.
3. Read a landing with it: the speed at the first `W22` against the `P` of the jump before it.
