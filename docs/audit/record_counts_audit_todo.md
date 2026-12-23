# The handoff gives an old count of the tests

> A point to make better, found on 2026-12-10 at commit `bd65bfb`.
> Nothing in the repository was changed. The master decides.
>
> Looked at again on 2026-12-23: over. `HANDOFF.md` holds no count of the tests.

## What stands

`HANDOFF.md` was last changed on 2026-12-05. Its state part says
"State on 2026-11-07, checked against the code."

| No. | Place in `HANDOFF.md` | It says | One run on 2026-12-10 |
| --- | --- | --- | --- |
| 1 | State, row 3 | 199 tests in `Tests~/CoreTests` | 204, all pass |
| 2 | State, row 3 | 106 tests in `Tests~/ConventionTests` | 106, all pass |

The other rows were set against the code and the records, and they
agree: the phases, the 12 open tasks by number, and the four files of
`Runtime/`.

## Why it is a problem

It is small. But the next chat takes 199 as the number that the run
has to give, and 204 then looks like a change that someone made.

## A way to put it right

Put 204 in row 3, and the date of the check in the line over the
table. To keep it right, the count can come out of the handoff: the
line can say "all pass" and the date, with no number.

## Near tasks

None is open for this.

## How it was measured

`dotnet test` on the two test projects, one time each, and a reading
of `HANDOFF.md` against `TASKLIST.md`.
