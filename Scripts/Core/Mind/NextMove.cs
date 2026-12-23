// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The pick of the next place (docs/modio_spec.md 13.4): what can be gone to from here in one move, and one of it by chance. No way is
    /// searched, and nothing is said to be better for being near. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class NextMove {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>What is known of a top at a pick: never gone to, stood on, small as a block, higher than the body, and the top of Home.</summary>
        const byte NEVER = 1, STOOD = 2, SMALL = 4, UP = 8, OF_HOME = 16;

        /// <summary>The marks of a line that was asked in a pick: clear, or not.</summary>
        const byte CLEAR = 1, SHUT = 2;

        /// <summary>A rank is two times the row, and one more for a move with no room. This is the rank of a step that is in no row.</summary>
        const int NO_RANK = int.MaxValue;

        /// <summary>How many places that were walked to are kept, and how many leaves that are not in a clear line are tried for a place.</summary>
        const int WALKED_ROOM = 256, HIDDEN_TRIES = 8;

        /// <summary>How many draws a pick may take: each has a number of its own in the chance.</summary>
        const int DRAWS = 16;

        /// <summary>How many kinds of steps there are.</summary>
        const int KINDS = 4;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The rows of 13.4.5.</summary>
        public const int HOME = 1, HOME_TOP = 2, BLOCK = 3, HIGHER = 4, TOP = 5, PLACE = 7, TIGHT = 8, NOT_FORWARD = 9, BACK = 10, NOTHING = 11;

        /// <summary>How far a near block may be from the body, and how far a new place is from the ones that were walked to, in m.</summary>
        public const float NEAR_BLOCK = 6f, PLACE_APART = 1f;

        /// <summary>The tickets of a kind of step that no door of the mind takes from, and the least of one that is in the pick (13.4.6.1).</summary>
        public const float TICKETS = 10f, TICKETS_LEAST = 1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Trail _trail;
        readonly Tree _tree;
        readonly StepTable _table;
        readonly Ways _ways;

        /// <summary>For each top of the table: its box, what is known of it at this pick, and its tickets.</summary>
        readonly int[] _box;

        readonly byte[] _known;
        readonly float[] _tickets;

        /// <summary>The tops that a place was walked to on, before they were left (docs/route_sim_spec.md 11.2 row 6).</summary>
        readonly TopSet _placed = new TopSet();

        /// <summary>For each row of the table: if the line from the body to its leaf is clear, asked one time in a pick.</summary>
        readonly byte[] _line;

        /// <summary>The places that were walked to, across and ahead, with the top of each, and how many.</summary>
        readonly float[] _walked_x = new float[WALKED_ROOM], _walked_z = new float[WALKED_ROOM];

        readonly int[] _walked_top = new int[WALKED_ROOM];
        int _walked;

        /// <summary>The leaf and the top of the body at this pick, its place, its feet, and the give of the line of no.</summary>
        int _leaf, _top, _give, _draw;

        /// <summary>The rank that the last pick was made from.</summary>
        int _rank;

        float _x, _z, _feet;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the pick for a guide.</summary>
        public NextMove(Trail trail, Tree tree, StepTable table, Ways ways) {
            _trail = trail;
            _tree = tree;
            _table = table;
            _ways = ways;
            _box = new int[table.Tops];
            _known = new byte[table.Tops];
            _tickets = new float[table.Tops];
            _line = new byte[table.Leaves];
            for (int top = 0; top < table.Tops; top++) {
                _box[top] = -1;
                for (int box = 0; box < tree.Boxes && _box[top] < 0; box++) {
                    _box[top] = tree.BoxKey(box: box) == table.KeyOf(top: top) ? box : -1;
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Enums [noun]

        /// <summary>Why a top is not in a pick (docs/route_sim_spec.md 11.1); the later one holds, when more than one step goes to it.</summary>
        public enum Cut { None, Used, Door, Unseen, Blocked, Stood, Behind, Room, Later, Start, Line, Picked }

        /// <summary>The rules that the route simulator can take off (docs/route_sim_spec.md 11.2). The game takes none off.</summary>
        [System.Flags]
        public enum Rules { None = 0, Rows = 1, Forward = 2, Room = 4, Early = 8, Doors = 16, Straight = 32 }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The doors of the mind.</summary>
        public RouteDoors Doors { get; set; } = RouteDoors.Middle;

        /// <summary>The seed of the run.</summary>
        public uint Seed { get; set; }

        /// <summary>True when the mind wants to climb (rule H).</summary>
        public bool Wants { get; set; }

        /// <summary>The rules that are off: none in the game.</summary>
        public Rules Off { get; set; }

        /// <summary>The row of the last pick; 0 when there was none.</summary>
        public int Row { get; private set; }

        /// <summary>How many tops were in the row of the last pick.</summary>
        public int Tops { get; private set; }

        /// <summary>How many picks were made.</summary>
        public int Picks { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The tickets of a kind of step (13.4.6.1): Fear takes from a jump and a drop, Fatigue from a climb, and nothing from a run.</summary>
        public static float TicketsOf(CellMove move, RouteDoors doors) {
            float door = move == CellMove.Run ? 0f : move == CellMove.Climb ? doors.Fatigue : doors.Fear;
            float tickets = TICKETS * (1f - door);
            return tickets < TICKETS_LEAST ? TICKETS_LEAST : tickets;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Rows 1 to 5: puts the move in the list, the run to the leaf to leave from and the crossing; the list is empty when Home is on this
        /// top and is walked to. False when there is no such move.
        /// </summary>
        public bool Find(int leaf, int give, List<Step> way) {
            if (!begin(leaf: leaf, give: give, way: way)) {
                return false;
            }
            if (isOff(rule: Rules.Straight) && pickAnyPlace(way: way)) {
                return true;
            }
            if (_trail.HomeKnown && homeInLine()) {
                Row = HOME;
                Tops = 1;
                Picks++;
                return true;
            }
            return pick(first: HOME_TOP * 2, last: (TOP * 2) + 1, way: way);
        }

        /// <summary>True when the rows 1 to 5 have a move from the leaf. Nothing is picked.</summary>
        public bool Has(int leaf) {
            return start(leaf: leaf, give: 0) && ((_trail.HomeKnown && homeInLine()) || bestRank(first: HOME_TOP * 2, last: (TOP * 2) + 1) != NO_RANK);
        }

        /// <summary>
        /// Rows 7 to 10, for a place that was looked round: a place on this top, a move with little room, one that is not forward, and the
        /// going back, which uses up the top that is left. False when there is nothing.
        /// </summary>
        public bool FindLater(int leaf, int give, List<Step> way) {
            if (!begin(leaf: leaf, give: give, way: way)) {
                return false;
            }
            keepWalked(x: _x, z: _z);
            if (pickPlace(way: way)) {
                return true;
            }
            if (!pick(first: TIGHT * 2, last: (BACK * 2) + 1, way: way)) {
                return false;
            }
            if (Row == BACK) {
                _trail.UsedTops.Set(key: _table.KeyOf(top: _top));
            }
            return true;
        }

        /// <summary>Why the top is not in the last pick: the last class that one of the steps to it comes to; None for the top of the body, and for a top with no step to it.</summary>
        public Cut CutOf(int top) {
            Cut last = Cut.None;
            for (int row = _table.FirstRow(top: _top); row >= 0 && top != _top; row = _table.NextRow(row: row)) {
                for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                    if (_table.TopAt(at: at) == top) {
                        Cut cut = cutAt(at: at, row: row);
                        last = cut > last ? cut : last;
                    }
                }
            }
            return last;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Begins a pick: the list and what the last pick said are made empty.</summary>
        bool begin(int leaf, int give, List<Step> way) {
            way.Clear();
            Row = 0;
            Tops = 0;
            _rank = NO_RANK;
            _draw = 0;
            return start(leaf: leaf, give: give);
        }

        /// <summary>Keeps the place of the body, and what is known of each top now. False when the leaf is not in the table.</summary>
        bool start(int leaf, int give) {
            int row = _table.RowOf(leaf: leaf);
            if (row < 0 || !_tree.Stand(leaf: leaf, x: out _x, z: out _z)) {
                return false;
            }
            _leaf = leaf;
            _give = give;
            _top = _table.TopOfRow(row: row);
            _feet = _tree.LowUp(leaf: leaf);
            int home = _trail.HomeKnown ? _table.RowOf(leaf: _trail.HomeLeaf) : -1;
            int home_top = home < 0 ? -1 : _table.TopOfRow(row: home);
            int under = underBlock();
            for (int top = 0; top < _table.Tops; top++) {
                int key = _table.KeyOf(top: top);
                bool used = _trail.UsedTops.Has(key: key);
                byte known = 0;
                if (top == _top || _trail.FailedTops.Has(key: key) || (used && top != under)) {
                    known |= NEVER;
                }
                if (top == under ? used : _trail.StoodTops.Has(key: key)) {
                    known |= STOOD;
                }
                if (_box[top] >= 0 && _tree.SmallBox(box: _box[top], most: Ways.BLOCK_WIDE)) {
                    known |= SMALL;
                }
                if (_box[top] >= 0 && _tree.TopOf(box: _box[top]) >= _feet + TopWay.CLIMB_VIEW) {
                    known |= UP;
                }
                if (top == home_top) {
                    known |= OF_HOME;
                }
                _known[top] = known;
            }
            for (int row_at = _table.FirstRow(top: _top); row_at >= 0; row_at = _table.NextRow(row: row_at)) {
                _line[row_at] = 0;
            }
            return true;
        }

        /// <summary>The top that the block of the body stands on, or -1 when the body is not on a block (13.4.5): the highest one under the middle of the block, at most one climb lower.</summary>
        int underBlock() {
            int block = _box[_top];
            if (block < 0 || !_tree.SmallBox(box: block, most: Ways.BLOCK_WIDE)) {
                return -1;
            }
            middleOf(box: block, x: out float x, z: out float z);
            float high = _tree.TopOf(box: block);
            int best = -1;
            for (int top = 0; top < _table.Tops; top++) {
                if (top == _top || _box[top] < 0) {
                    continue;
                }
                float height = _tree.TopOf(box: _box[top]);
                _tree.Sides(box: _box[top], low_x: out float low_x, high_x: out float high_x, low_z: out float low_z, high_z: out float high_z);
                if (height < high && high - height <= Ways.CLIMB_MOST + Tree.SNAP && x >= low_x && x <= high_x && z >= low_z && z <= high_z
                    && (best < 0 || height > _tree.TopOf(box: _box[best]))) {
                    best = top;
                }
            }
            return best;
        }

        /// <summary>The middle of a box, across and ahead.</summary>
        void middleOf(int box, out float x, out float z) {
            _tree.Sides(box: box, low_x: out float low_x, high_x: out float high_x, low_z: out float low_z, high_z: out float high_z);
            x = (low_x + high_x) / 2f;
            z = (low_z + high_z) / 2f;
        }

        /// <summary>True when Home is on the top of the body, and the line to it is clear (row 1).</summary>
        bool homeInLine() {
            int row = _table.RowOf(leaf: _trail.HomeLeaf);
            return row >= 0 && _table.TopOfRow(row: row) == _top && inLine(row: row);
        }

        /// <summary>True when the body can walk straight to the leaf of the row, which is on its top (13.4.4 row 2). It is asked one time in a pick.</summary>
        bool inLine(int row) {
            if (_line[row] == 0) {
                int leaf = _table.LeafOfRow(row: row);
                _line[row] = leaf == _leaf || (seen(leaf: leaf) && !_trail.Blocked.Has(leaf: leaf) && clear(from_x: _x, from_z: _z, leaf: leaf)) ? CLEAR : SHUT;
            }
            return _line[row] == CLEAR;
        }

        /// <summary>True when the line from the place to the leaf, on the top of the body, is clear.</summary>
        bool clear(float from_x, float from_z, int leaf) {
            _tree.Middle(leaf: leaf, x: out float x, z: out float z);
            return _ways.ClearLine(from_x: from_x, from_z: from_z, to_x: x, to_z: z, feet: _feet);
        }

        /// <summary>True when the leaf is seen; with nothing that is known, every leaf is.</summary>
        bool seen(int leaf) {
            return _trail.Known is null || _trail.SeenMiddle(leaf: leaf);
        }

        /// <summary>The sense of forward (13.4.4 row 6): not behind the highest ahead place till Home is seen, and on the side of Home after it.</summary>
        bool isForward(int leaf) {
            _tree.Middle(leaf: leaf, x: out float x, z: out float z);
            if (_trail.HomeKnown) {
                return ((x - _x) * (_trail.HomeX - _x)) + ((z - _z) * (_trail.HomeZ - _z)) >= 0f;
            }
            return _trail.Forward.Allows(body_x: _x, body_z: _z, goal_x: x, goal_z: z);
        }

        /// <summary>True when the rule is off.</summary>
        bool isOff(Rules rule) {
            return (Off & rule) != 0;
        }

        /// <summary>True when the mind lets the kind of step be in the pick (13.4.4 row 3).</summary>
        bool lets(CellMove move) {
            return isOff(rule: Rules.Doors) || Line.Lets(move: move, doors: Doors, give: _give);
        }

        /// <summary>The rank of the step at the place of the table: the first row of 13.4.5 that it is in, two times, and one more with no room.</summary>
        int rankOf(int at) {
            byte known = _known[_table.TopAt(at: at)];
            if ((known & NEVER) != 0) {
                return NO_RANK;
            }
            Step step = _table.StepAt(at: at);
            if (!lets(move: step.Move) || !seen(leaf: step.Leaf) || _trail.Blocked.Has(leaf: step.Leaf)) {
                return NO_RANK;
            }
            int tight = _table.RoomAt(at: at) || isOff(rule: Rules.Room) ? 0 : 1;
            if ((known & OF_HOME) != 0) {
                return tight == 0 ? HOME_TOP * 2 : (TIGHT * 2) + 1;
            }
            if ((known & STOOD) != 0) {
                return (BACK * 2) + tight;
            }
            if (!isOff(rule: Rules.Forward) && !isForward(leaf: step.Leaf)) {
                return (NOT_FORWARD * 2) + tight;
            }
            if (tight != 0) {
                return (TIGHT * 2) + 1;
            }
            if (isOff(rule: Rules.Rows)) {
                return TOP * 2;
            }
            if (!_trail.HomeKnown && step.Move == CellMove.Climb && (known & SMALL) != 0 && isNear(leaf: step.Leaf)) {
                return BLOCK * 2;
            }
            return Wants && (known & UP) != 0 ? HIGHER * 2 : TOP * 2;
        }

        /// <summary>Why the step at the place of the table, from the leaf of the row, is not in the last pick.</summary>
        Cut cutAt(int at, int row) {
            int rank = rankOf(at: at);
            if (rank == NO_RANK) {
                Step step = _table.StepAt(at: at);
                return (_known[_table.TopAt(at: at)] & NEVER) != 0 ? Cut.Used
                    : !lets(move: step.Move) ? Cut.Door
                    : !seen(leaf: step.Leaf) ? Cut.Unseen : Cut.Blocked;
            }
            if (rank == _rank) {
                return inLine(row: row) ? Cut.Picked : shutLine(row: row);
            }
            return (rank / 2) switch {
                BACK => Cut.Stood,
                NOT_FORWARD => Cut.Behind,
                TIGHT => Cut.Room,
                _ => inLine(row: row) ? Cut.Later : shutLine(row: row),
            };
        }

        /// <summary>Why the body can not walk straight to the leaf of the row.</summary>
        Cut shutLine(int row) {
            return seen(leaf: _table.LeafOfRow(row: row)) ? Cut.Line : Cut.Start;
        }

        /// <summary>True when the leaf is near enough for a block (13.58).</summary>
        bool isNear(int leaf) {
            _tree.Middle(leaf: leaf, x: out float x, z: out float z);
            return Flat.Distance(from_x: _x, from_z: _z, to_x: x, to_z: z) <= NEAR_BLOCK;
        }

        /// <summary>The least rank, from first to last, of the steps that the body can get to.</summary>
        int bestRank(int first, int last) {
            int best = NO_RANK;
            for (int row = _table.FirstRow(top: _top); row >= 0 && best != first; row = _table.NextRow(row: row)) {
                for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                    int rank = rankOf(at: at);
                    if (rank < first || rank > last || rank >= best) {
                        continue;
                    }
                    if (!inLine(row: row)) {
                        break;
                    }
                    best = rank;
                }
            }
            return best;
        }

        /// <summary>Picks a move of the first row that has one (13.4.6): the top, the kind, the leaf to leave from, and the leaf to come to.</summary>
        bool pick(int first, int last, List<Step> way) {
            int rank = bestRank(first: first, last: last);
            if (rank == NO_RANK) {
                return false;
            }
            _rank = rank;
            int top = pickTop(rank: rank);
            CellMove move = pickKind(rank: rank, top: top);
            int row = pickRow(rank: rank, top: top, move: move);
            Step step = _table.StepAt(at: pickStep(rank: rank, top: top, move: move, row: row));
            int from = _table.LeafOfRow(row: row);
            if (from != _leaf) {
                way.Add(new Step(move: CellMove.Run, leaf: from, length: 0f));
            }
            way.Add(step);
            Row = rank / 2;
            Picks++;
            return true;
        }

        /// <summary>A number from 0 up to the most, for the next draw of this pick.</summary>
        float draw(float most) {
            return (float)(Chance.Unit(seed: Seed, cell: _leaf, step: (Picks * DRAWS) + _draw++) * most);
        }

        /// <summary>The top, by the tickets: a top has those of the kind that has the most, if one step goes to it or 50.</summary>
        int pickTop(int rank) {
            System.Array.Clear(_tickets, 0, _tickets.Length);
            for (int row = _table.FirstRow(top: _top); row >= 0; row = _table.NextRow(row: row)) {
                for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                    int top = _table.TopAt(at: at);
                    float tickets = TicketsOf(move: _table.StepAt(at: at).Move, doors: Doors);
                    if (tickets > _tickets[top] && rankOf(at: at) == rank && inLine(row: row)) {
                        _tickets[top] = tickets;
                    }
                }
            }
            float all = 0f;
            int last = -1;
            for (int top = 0; top < _tickets.Length; top++) {
                all += _tickets[top];
                Tops += _tickets[top] > 0f ? 1 : 0;
            }
            float left = draw(most: all);
            for (int top = 0; top < _tickets.Length; top++) {
                if (_tickets[top] <= 0f) {
                    continue;
                }
                last = top;
                left -= _tickets[top];
                if (left < 0f) {
                    break;
                }
            }
            return last;
        }

        /// <summary>The kind of the step, by the tickets, among the kinds that go to the top.</summary>
        CellMove pickKind(int rank, int top) {
            int kinds = 0;
            for (int row = _table.FirstRow(top: _top); row >= 0; row = _table.NextRow(row: row)) {
                for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                    int kind = 1 << (int)_table.StepAt(at: at).Move;
                    if ((kinds & kind) == 0 && _table.TopAt(at: at) == top && rankOf(at: at) == rank && inLine(row: row)) {
                        kinds |= kind;
                    }
                }
            }
            float all = 0f;
            for (int kind = 0; kind < KINDS; kind++) {
                all += (kinds & (1 << kind)) != 0 ? TicketsOf(move: (CellMove)kind, doors: Doors) : 0f;
            }
            float left = draw(most: all);
            CellMove last = CellMove.Run;
            for (int kind = 0; kind < KINDS && left >= 0f; kind++) {
                if ((kinds & (1 << kind)) != 0) {
                    last = (CellMove)kind;
                    left -= TicketsOf(move: last, doors: Doors);
                }
            }
            return last;
        }

        /// <summary>The row of the leaf to leave from, by its area.</summary>
        int pickRow(int rank, int top, CellMove move) {
            float all = 0f;
            for (int row = _table.FirstRow(top: _top); row >= 0; row = _table.NextRow(row: row)) {
                all += leaves(row: row, rank: rank, top: top, move: move) ? areaOf(leaf: _table.LeafOfRow(row: row)) : 0f;
            }
            float left = draw(most: all);
            int last = -1;
            for (int row = _table.FirstRow(top: _top); row >= 0 && left >= 0f; row = _table.NextRow(row: row)) {
                if (leaves(row: row, rank: rank, top: top, move: move)) {
                    last = row;
                    left -= areaOf(leaf: _table.LeafOfRow(row: row));
                }
            }
            return last;
        }

        /// <summary>The place in the table of the step from the row, by the area of the leaf that it comes to.</summary>
        int pickStep(int rank, int top, CellMove move, int row) {
            float all = 0f;
            for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                all += fits(at: at, rank: rank, top: top, move: move) ? areaOf(leaf: _table.StepAt(at: at).Leaf) : 0f;
            }
            float left = draw(most: all);
            int last = -1;
            for (int at = _table.From(row: row); at < _table.From(row: row + 1) && left >= 0f; at++) {
                if (fits(at: at, rank: rank, top: top, move: move)) {
                    last = at;
                    left -= areaOf(leaf: _table.StepAt(at: at).Leaf);
                }
            }
            return last;
        }

        /// <summary>True when the leaf of the row can be got to and has a step of the pick.</summary>
        bool leaves(int row, int rank, int top, CellMove move) {
            for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                if (fits(at: at, rank: rank, top: top, move: move)) {
                    return inLine(row: row);
                }
            }
            return false;
        }

        /// <summary>True when the step is one of the pick.</summary>
        bool fits(int at, int rank, int top, CellMove move) {
            return _table.TopAt(at: at) == top && _table.StepAt(at: at).Move == move && rankOf(at: at) == rank;
        }

        /// <summary>The area of a leaf.</summary>
        float areaOf(int leaf) {
            float size = _tree.Size(leaf: leaf);
            return size * size;
        }

        /// <summary>
        /// A place on this top that gives something new (13.4.2 row 6), by its area: a leaf with one beside it that is not seen, or one with a
        /// clear line to Home or to a leaf to leave from that the body has no clear line to. Such a leaf is drawn first; when no place gives a line
        /// to it, another is drawn, HIDDEN_TRIES times at the most.
        /// With Home on this top and no such place, any place that was not walked to is one: the top of Home is not left for a box in the way.
        /// </summary>
        bool pickPlace(List<Step> way) {
            if (_walked == WALKED_ROOM) {
                return false;
            }
            int home = _trail.HomeKnown ? _table.RowOf(leaf: _trail.HomeLeaf) : -1;
            int hidden = home >= 0 && _table.TopOfRow(row: home) == _top ? home : -1;
            bool here = hidden >= 0;
            for (int tries = 0; tries < HIDDEN_TRIES; tries++) {
                bool any = here && tries > 0;
                hidden = here || hidden >= 0 ? hidden : drawHidden();
                float all = 0f;
                for (int row = _table.FirstRow(top: _top); row >= 0; row = _table.NextRow(row: row)) {
                    all += isPlace(row: row, hidden: hidden, any: any) ? areaOf(leaf: _table.LeafOfRow(row: row)) : 0f;
                }
                if (all > 0f) {
                    float left = draw(most: all);
                    int last = -1;
                    for (int row = _table.FirstRow(top: _top); row >= 0 && left >= 0f; row = _table.NextRow(row: row)) {
                        if (isPlace(row: row, hidden: hidden, any: any)) {
                            last = _table.LeafOfRow(row: row);
                            left -= areaOf(leaf: last);
                        }
                    }
                    _tree.Middle(leaf: last, x: out float x, z: out float z);
                    keepWalked(x: x, z: z);
                    way.Add(new Step(move: CellMove.Run, leaf: last, length: 0f));
                    Row = PLACE;
                    Picks++;
                    return true;
                }
                if (hidden < 0 || any) {
                    return false;
                }
                hidden = here ? hidden : -1;
            }
            return false;
        }

        /// <summary>A place of the top by the area of its leaf, one time on each top (docs/route_sim_spec.md 11.2 row 6).</summary>
        bool pickAnyPlace(List<Step> way) {
            int key = _table.KeyOf(top: _top);
            if (_placed.Has(key: key)) {
                return false;
            }
            _placed.Set(key: key);
            float all = 0f;
            for (int row = _table.FirstRow(top: _top); row >= 0; row = _table.NextRow(row: row)) {
                all += isAnyPlace(row: row) ? areaOf(leaf: _table.LeafOfRow(row: row)) : 0f;
            }
            if (all <= 0f) {
                return false;
            }
            float left = draw(most: all);
            int last = -1;
            for (int row = _table.FirstRow(top: _top); row >= 0 && left >= 0f; row = _table.NextRow(row: row)) {
                if (isAnyPlace(row: row)) {
                    last = _table.LeafOfRow(row: row);
                    left -= areaOf(leaf: last);
                }
            }
            way.Add(new Step(move: CellMove.Run, leaf: last, length: 0f));
            _rank = PLACE * 2;
            Row = PLACE;
            Picks++;
            return true;
        }

        /// <summary>True when the leaf of the row is forward, in a clear line, and more than PLACE_APART from the body.</summary>
        bool isAnyPlace(int row) {
            int leaf = _table.LeafOfRow(row: row);
            _tree.Middle(leaf: leaf, x: out float x, z: out float z);
            return Flat.Distance(from_x: _x, from_z: _z, to_x: x, to_z: z) > PLACE_APART && isForward(leaf: leaf) && inLine(row: row);
        }

        /// <summary>The row of a leaf to leave from, to a top that was not stood on, that the body has no clear line to: one of them by its area, or -1.</summary>
        int drawHidden() {
            float all = 0f;
            for (int row = _table.FirstRow(top: _top); row >= 0; row = _table.NextRow(row: row)) {
                all += isHidden(row: row) ? areaOf(leaf: _table.LeafOfRow(row: row)) : 0f;
            }
            if (all <= 0f) {
                return -1;
            }
            float left = draw(most: all);
            int last = -1;
            for (int row = _table.FirstRow(top: _top); row >= 0 && left >= 0f; row = _table.NextRow(row: row)) {
                if (isHidden(row: row)) {
                    last = row;
                    left -= areaOf(leaf: _table.LeafOfRow(row: row));
                }
            }
            return last;
        }

        /// <summary>True when the leaf of the row is seen and has a step to a top that was not stood on, and the body has no clear line to it.</summary>
        bool isHidden(int row) {
            int leaf = _table.LeafOfRow(row: row);
            if (!seen(leaf: leaf) || _trail.Blocked.Has(leaf: leaf)) {
                return false;
            }
            for (int at = _table.From(row: row); at < _table.From(row: row + 1); at++) {
                if (rankOf(at: at) < BACK * 2) {
                    return !inLine(row: row);
                }
            }
            return false;
        }

        /// <summary>True when the leaf of the row is a place to go to, for what is not seen beside it or for the line to the hidden leaf (-1 for none); with any, each leaf that is not near a place that was walked to is one.</summary>
        bool isPlace(int row, int hidden, bool any) {
            int leaf = _table.LeafOfRow(row: row);
            if (leaf == _leaf || !seen(leaf: leaf)) {
                return false;
            }
            _tree.Middle(leaf: leaf, x: out float x, z: out float z);
            if (wasWalked(x: x, z: z) || (!any && !isForward(leaf: leaf)) || !inLine(row: row)) {
                return false;
            }
            return any || _trail.IsEdge(leaf: leaf) || (hidden >= 0 && clear(from_x: x, from_z: z, leaf: _table.LeafOfRow(row: hidden)));
        }

        /// <summary>True when a place that was walked to on this top is PLACE_APART or less from the place.</summary>
        bool wasWalked(float x, float z) {
            for (int at = 0; at < _walked; at++) {
                if (_walked_top[at] == _top && Flat.Distance(from_x: x, from_z: z, to_x: _walked_x[at], to_z: _walked_z[at]) <= PLACE_APART) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Keeps a place that is walked to. With no room left, no place is picked any more.</summary>
        void keepWalked(float x, float z) {
            if (_walked == WALKED_ROOM || wasWalked(x: x, z: z)) {
                return;
            }
            _walked_top[_walked] = _top;
            _walked_x[_walked] = x;
            _walked_z[_walked++] = z;
        }
    }
}
