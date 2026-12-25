# The Test Bed

What says, in Unity and with no hand on the buttons, if a game plays as it has to. Written on 2026-12-25. The word of the master: Modio is the player that tests by itself, all that is for tests goes in Modio, and `germio` is a framework and nothing more.

---

## 1. The parts

| No. | Part | What it is | Where |
| --- | --- | --- | --- |
| 1 | The cat | The body that is played. It may be any body that goes by the rules of section 2 | The game |
| 2 | The course | The level, and a table of steps in text | The game |
| 3 | The measure | What presses the buttons, reads the body and the memory, and writes the report | `TestBed` |
| 4 | The line to pass | The numbers of sections 2 and 5 | This page |

There are three who play, and each has one thing to say.

| No. | Who plays | What it says |
| --- | --- | --- |
| 1 | The fixed steps | If each move is right, and what memory it makes. The same buttons at the same time, in each round |
| 2 | The player of Modio | If the level can be played to its end |
| 3 | The master | If it is good to play |

```mermaid
flowchart TD
    G["The game<br/>its level, its table, its events"] --> F["IGameFacing"]
    F --> D["MeasureDriver<br/>one step after the other"]
    D --> B["ButtonSet of germio"]
    B --> C["The cat"]
    C --> M["MoveFacts<br/>where it is, how fast"]
    M --> R["Logs/measure.txt<br/>OK or NG"]
    P["The memory<br/>Profiler of Unity"] --> R
    classDef game fill:#cfe8ff,stroke:#5b9bd5,color:#222
    classDef modio fill:#d5f0d5,stroke:#6aa86a,color:#222
    classDef base fill:#fff2cc,stroke:#d6b656,color:#222
    class G,C game
    class F,D,M,R modio
    class B,P base
```

The memory and the moves are measured in the same round, since the part that reads the moves makes no memory.

---

## 2. The rules of the cat

Two bodies that go by these are the same to a level. All places are from the floor under the feet. The numbers of the leap and the run are those that were measured in `stemic`.

| No. | Rule | Number | How near |
| --- | --- | --- | --- |
| 1 | The round form of the body, which runs against things | 0.80 `m` high, 0.15 `m` from its middle to its side | 0 |
| 2 | The `RayBox`: where a hand takes hold | 0.40 `m` high, and it gets 0.29 `m` out from the middle | 0 |
| 3 | A run | 3.2 to 5.05 `m` in a second | In it |
| 4 | A leap, straight up | 1.77 `m` | 0.05 `m` |
| 5 | A climb | Up 1.0 and to the side 0.8 `m` in a second | Near 0.2 till 3 rounds were played, and then set |
| 6 | A push | One block goes 1 `m` in 1 second | The same |
| 7 | In the water | 1.0 on the top and 1.5 `m` in a second under it | The same |
| 8 | The names | 181 motions and 19 bones, by the same names | 0 |

Rows 1, 2 and 8 are read from the body at the start of the first round, with no button. Rows 3 to 7 come out of the steps. What is not right makes the report `NG`.

The `RayBox` of `stemic` and Tropika ends 0.47 `m` over the floor and not 0.40. Which one is right is seen when Tropika comes to the same parts.

---

## 3. A step

One line of text is one step. The level is made new for each.

`name | x y z yaw | seconds | buttons | events | moves | start`

| No. | Part | What it is | If it is empty |
| --- | --- | --- | --- |
| 1 | Name | Not the same as any other | An error |
| 2 | Place | Where the feet are at the start, and which way the cat looks | An error |
| 3 | Seconds | How long it goes on | An error |
| 4 | Buttons | A name of `ButtonSet`, and from when to when: `b 0.2-1.2, up 1-5` | Nothing is pressed |
| 5 | Events | What has to be done: names of the events of the game. With `!` before it, what is **not** to be done: `Grabbed !Climbed` | Nothing is asked |
| 6 | Moves | How far the body has to go: `rise 1-2, far 0-0.5` | Nothing is asked |
| 7 | Start | The state in which the level begins, by a word of the game | The level as it is, with nothing that does harm to the cat |

The words of SN2 for the start:

| No. | Word | What |
| --- | --- | --- |
| 1 | `danger` | What fires on the cat does so, and the enemies go about |
| 2 | `last` | All pieces but one were taken |
| 3 | `key` | All pieces were taken, so the key and the enemies are there. The key is put before the cat |

The moves are these. Each is the most that was seen in the step, but for `look`, which is all the turns of the camera put together.

| No. | Name | What |
| --- | --- | --- |
| 1 | `rise` | `m` over the place of the start |
| 2 | `drop` | `m` under it |
| 3 | `far` | `m` from it on the floor |
| 4 | `speed` | `m` in a second on the floor |
| 5 | `look` | How far the camera turned, in degrees |

When a step is good, and when it is not:

| No. | All events done | All moves in their numbers | The body is there at the end | The step |
| --- | --- | --- | --- | --- |
| 1 | Yes, and none that is not to be done | Yes | Yes | Good |
| 2 | No | Any | Any | Not good |
| 3 | Any | No | Any | Not good |
| 4 | Any | Any | No | Not good |

The report is `OK` when all steps are good, no memory was made, and there was no error of Unity. In all other events it is `NG`, and it says why.

At the edges:

| No. | What | Then |
| --- | --- | --- |
| 1 | A line that is not a step | The measure does not start, and says which line and why |
| 2 | An event, a button or a start that is not there, or one event with and with no `!` | The same |
| 3 | A step that asks for no event and no move | A test of the game does not let it in |
| 4 | A step that is good in one round and not in the next | It is not good: "not the same in all rounds" |
| 5 | The level ends or starts again in the middle of a step | The events that came before are kept, but the body is gone, so the step is not good |
| 6 | The choice `NPC play` of the editor is on | No NPC is put on the body while the game is measured |
| 7 | The console of the editor is set to stop the play at each error | The measure writes the error down and lets the play go on |
| 8 | An error that has only code of the editor in it | It is not an error of the game, so it is not in the report |
| 9 | The build that is sold | It has nothing of this in it: no part of it is put together there |

---

## 4. What a game gives

One class of the kind `IGameFacing`. It says which level it is, gives the table and the names of the events, and says what was done. It also makes chance the same in each round. A game with no such class is not measured.

| No. | How to start it | What it does |
| --- | --- | --- |
| 1 | `Tools/Modio/Measure this game` | One round |
| 2 | `Tools/Modio/Measure this game three times` | Three, to see if they are the same |
| 3 | `Modio.TestBed.Editor.MemoryCheck.MeasureAndClose` | Row 1 by a command, and Unity closes after it |
| 4 | `Modio.TestBed.Editor.MemoryCheck.MeasureFullAndClose` | Row 2 by a command |

The game goes at the number of frames in a second that `germio` sets, as when it is played. The report is `Logs/measure.txt` in the folder of the game. For each thing that was made in memory it gives the call of the script that it was made in, and the line of the code. For each step it gives the place where the body was at the end, and `Logs/measure/<number>_<name>.jpg` is a small picture of that time. It has the slowest frame of each step too. That is told only: what is to be reached is set after 3 rounds. Its first line is `OK` or `NG`.

---

## 5. The numbers to reach

"Now" is the state on 2026-12-25, after the first round of SN2 in Unity.

| No. | What | Now | To reach |
| --- | --- | --- | --- |
| 1 | Rules of the cat that were seen to be right in Unity | 0 of 8 | 8 of 8 |
| 2 | Steps of SN2 that are able to be not good | 26 of 26 | 26 of 26 |
| 3 | Steps of SN2 that are good | 22 of 26 | 26 of 26 |
| 4 | Three rounds are the same | Not known | 3 of 3 |
| 5 | Memory made with no button pressed | 193232 bytes in one round | 0 |
| 6 | Memory made when a button is pressed | 518778 bytes in one round | 0 |
| 7 | Errors of Unity | 0 | 0 |
| 8 | Time of one round | 108 seconds of play, and the loading | 3 minutes |
| 9 | Moves that the player of Modio is able to make: run, climb, drop, leap, hold, push, ladder, shoot, swim | 4 of 9 | 9 of 9 |
| 10 | Parts of the play of SN2 that the player of Modio gets through | 0 of 7 | 7 of 7 |
| 11 | Lines of test code in `germio` | 925 | 0 |

The change of the body is tested with the cat of Tropika that there is today, and with the 6 motions that the two have in common.

---

## 6. The order

| No. | Step | State |
| --- | --- | --- |
| 1 | This page | Made |
| 2 | The measure comes out of SN2 and is made here, with tests first | Made. Unity read it on 2026-12-25 with no error |
| 3 | One round of SN2 at the PC with Unity | Made. The second try gave a report. The first one stood still: the console of the editor stops the play at an error, and the editor itself had one |
| 4 | The 17 files of tests go out of `germio`. `ButtonSet` and `UseButtonSet` stay, since they are a part of the framework | After step 3 is good, on the word of the master |
| 5 | The player of Modio gets the 5 moves that it does not have | After it, on the word of the master |
