// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The steps that can be made from a floor leaf, and their costs (docs/modio_spec.md 13.3; TASK-109): the runs
    /// over the joins, the climbs, the drops and the jumps. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Ways {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The step of the walk along the line of a landing, the most way that is walked, and the rounds that cut the last step in two (docs/modio_spec.md 13.23).</summary>
        const float ROOM_STEP = 0.25f, ROOM_MOST = 8f;

        /// <summary>How many times the last step of the walk along the line is cut in two.</summary>
        const int ROOM_ROUNDS = 10;

        /// <summary>How far out of a side the point that is asked is, and how high over the feet of a leaf the first point is asked.</summary>
        const float OUT = 0.125f, LEVEL = 0.125f;

        /// <summary>How far on a probe into a wall goes each time, and how many probes there are.</summary>
        const float INWARD = 0.25f;

        /// <summary>How many probes into a wall are made.</summary>
        const int INWARDS = 5;

        /// <summary>The pitch of the columns that landings are looked for in, in m (docs/modio_spec.md 13.25).</summary>
        const float COLUMN = 0.5f;

        /// <summary>The step of the look across the face of a block, and how far it goes each side (13.50).</summary>
        const float SIDE_STEP = 0.125f, SIDE_MOST = 1.25f;

        /// <summary>The pitch of the points of the flight that are tested, in m, the rise under which two floors are of one height, and the holds of b that are taken as one.</summary>
        const float FLIGHT_STEP = 0.0625f, SAME_HEIGHT = 0.25f, SAME_HOLD = 0.001f;

        /// <summary>How many times the last step of the walk to an edge is cut in two.</summary>
        const int MARGIN_ROUNDS = 6;

        /// <summary>The first and the last rise of the table of windows, in quarters of a meter.</summary>
        const int RISE_FIRST = -12, RISE_LAST = 6;

        /// <summary>How many columns of _ground there are across and ahead: the columns of 2 times JUMP_MOST and some over.</summary>
        const int GROUND = 24;

        /// <summary>The height over the top of a leaf at which the leaf over it is asked.</summary>
        const float OVER = 0.01f;

        /// <summary>How far under a top the next lower top of a column is asked from.</summary>
        const float TOP_STEP = 0.001f;

        /// <summary>The pitch at which the room over the start is asked, and the first height over the feet.</summary>
        const float ROOF_PITCH = 0.5f, ROOF_FIRST = 1.125f;

        /// <summary>How far over the top of a climb the room is asked, at the most.</summary>
        const float ROOF_OVER = 0.875f;

        /// <summary>The root of two: the length of a step on a corner way.</summary>
        const float DIAGONAL = 1.41421356f;

        /// <summary>Two heights nearer than this are the same.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The cost of a run of 1 m.</summary>
        public const float RUN_COST = 0.28f;

        /// <summary>The speed of a climb, the time to face the side and to touch it, and the most rise of a climb (13.44).</summary>
        public const float CLIMB_SPEED = 1.5f, CLIMB_LEAD = 0.2f, CLIMB_MOST = 1f;

        /// <summary>The part of its time that a climb costs in the search: the want to climb a block and not go round it (docs/modio_spec.md 13.47).</summary>
        public const float CLIMB_LIKE = 0.25f;

        /// <summary>The widest face that is a block (13.50), and the pitch of the walk along a line (docs/modio_spec.md 13.25), in m.</summary>
        public const float BLOCK_WIDE = 1f, LINE_STEP = 0.25f;

        /// <summary>The cost of a drop, and the cost for each m of the fall; and the most fall, in m.</summary>
        public const float DROP_BASE = 1f, DROP_PER = 0.3f, DROP_MOST = 3f;

        /// <summary>The most rise of a jump, in m.</summary>
        public const float JUMP_UP = 1.5f;

        /// <summary>The cost of a jump, and the cost for each meter of it.</summary>
        public const float JUMP_BASE = 1.2f, JUMP_PER = 0.25f;

        /// <summary>The least and the most length of a jump between two places to stand at, in m (docs/modio_spec.md 13.25).</summary>
        public const float JUMP_LEAST = 1f, JUMP_MOST = 5f;

        /// <summary>The most jumps kept for a leaf (docs/modio_spec.md 13.25).</summary>
        public const int MOST_JUMPS = 64;

        /// <summary>The margin that a landing should have, and the most that is looked for, in m (docs/modio_spec.md 13.25).</summary>
        public const float MARGIN_WANT = 0.75f, MARGIN_MOST = 2f;

        /// <summary>The run before the jump, taken off its length, in m.</summary>
        public const float JUMP_RUN = 0.2f;

        /// <summary>The low and the high speed of a run, in m for each second.</summary>
        public const float LOW_SPEED = 3.3f, HIGH_SPEED = 4.9f;

        /// <summary>The slowing of the body on a floor with no button, in m for each second for each second (docs/modio_spec.md 13.23).</summary>
        public const float STOP_SLOW = 4.8f;

        /// <summary>The room that is kept over the way to stop, in m.</summary>
        public const float EDGE_ROOM = 0.1f;

        /// <summary>The cost of a fall, in seconds: a fall sends the body to the start (the falls of 2026-12-19 were 9.6 and 14.6 seconds into a run).</summary>
        public const float FALL_COST = 10f;

        /// <summary>The time, in seconds, that the air time must have over the time of the jump.</summary>
        public const float AIR_ROOM = 0.05f;

        /// <summary>The run before a long jump, in m: the way the body takes from rest to its jump just after the push of a run (docs/modio_spec.md 13.31).</summary>
        public const float FAST_RUN = 0.33f;

        /// <summary>The speed of the body in the air of a long jump, in m for each second: the speed just after the push of a run (docs/modio_spec.md 13.31).</summary>
        public const float FAST_OFF = 4.84f;

        /// <summary>The room that the flight of a long jump must have in front, at the back and at the two sides, in m.</summary>
        public const float FAST_ROOM = 0.3f;

        /// <summary>The most height of the feet in a flight over the feet of its start, in m: over the top of the highest jump.</summary>
        public const float FLIGHT_TOP = 2f;

        /// <summary>How many boxes near a flight are kept; with more, every box is asked.</summary>
        public const int NEAR_BOXES = 32;

        /// <summary>The room that the flight of a jump that is not long must have at the two sides, in m.</summary>
        public const float SIDE_ROOM = 0.25f;

        /// <summary>The room that the flight of a long jump must have under the feet while the body goes up or over a thing, in m.</summary>
        public const float FAST_LOW = 0.12f;

        /// <summary>How far the air time of a long jump may be from the time that the body needs, in seconds.</summary>
        public const float FAST_AIR = 0.02f;

        /// <summary>The room that the arrays of Steps must have: the runs, the climbs and the drops, and MOST_JUMPS jumps, and some over.</summary>
        public const int MOST_STEPS = 128;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Tree _tree;
        readonly Joins _joins;

        /// <summary>The leaves joined on a side, put by Joins.Side.</summary>
        readonly int[] _joined = new int[Joins.MOST_ON_SIDE];

        /// <summary>For the columns round the leaf of a call of Steps: 0 not asked, 1 a floor of the height of the feet, 2 none.</summary>
        readonly byte[] _ground = new byte[GROUND * GROUND];

        /// <summary>The numbers of the first column of _ground across and ahead, and the feet that it is asked at.</summary>
        int _ground_across, _ground_ahead;

        float _ground_feet;

        /// <summary>The boxes that the flights of the jump now looked at may meet, and how many (-1 when there are too many to keep).</summary>
        readonly int[] _near = new int[NEAR_BOXES];

        int _near_count;

        /// <summary>The rise that the least and the most air time are kept for, and the two times (the least is -1 when no jump gets up).</summary>
        float _air_rise = float.NaN;

        float _air_least, _air_most;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The 4 sides, across and ahead, in the order of Joins (high across, low across, high ahead, low ahead).</summary>
        static readonly int[,] SIDES = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };

        /// <summary>The 4 corners, as the sides of Joins.Corner: across side, ahead side.</summary>
        static readonly int[,] CORNERS = { { 0, 2 }, { 0, 3 }, { 1, 2 }, { 1, 3 } };

        /// <summary>The least and the most length (less JUMP_RUN) of a jump up a rise, from -3 to 1.5 m at 0.25 m: where reach can be true.</summary>
        static readonly float[] WINDOW_LEAST = windows(least: true), WINDOW_MOST = windows(least: false);

        /// <summary>The 16 directions that the margin is looked for in, across and ahead, at 22.5 degrees.</summary>
        static readonly float[,] DIRECTIONS = {
            { 1f, 0f }, { 0.9238795f, 0.3826834f }, { 0.7071068f, 0.7071068f }, { 0.3826834f, 0.9238795f },
            { 0f, 1f }, { -0.3826834f, 0.9238795f }, { -0.7071068f, 0.7071068f }, { -0.9238795f, 0.3826834f },
            { -1f, 0f }, { -0.9238795f, -0.3826834f }, { -0.7071068f, -0.7071068f }, { -0.3826834f, -0.9238795f },
            { 0f, -1f }, { 0.3826834f, -0.9238795f }, { 0.7071068f, -0.7071068f }, { 0.9238795f, -0.3826834f } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the ways over a tree, with its joins.</summary>
        public Ways(Tree tree, Joins joins) {
            _tree = tree;
            _joins = joins;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many times Steps has been called (a count for the tests of the search).</summary>
        public int Calls { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The way that the body goes with no button, from a speed, until it stops (docs/modio_spec.md 13.23).</summary>
        public static float StopWay(float speed) {
            return speed * speed / (2f * STOP_SLOW);
        }

        /// <summary>The least speed that a jump can land at: the speed of its longest flight (docs/modio_spec.md 13.24).</summary>
        public static float LandSpeed(float length, float rise) {
            float air = JumpFlight.AirTime(hold: JumpFlight.FULL_HOLD, rise: rise);
            if (air <= 0f) {
                return HIGH_SPEED;
            }
            return (length - JUMP_RUN) / air;
        }

        /// <summary>
        /// True when a jump of this length, up this rise, is too long for the low speed of a run: a long jump, which the body makes
        /// only at the speed just after the push of a run (docs/modio_spec.md 13.31).
        /// </summary>
        public static bool Fast(float length, float rise) {
            float longest = JumpFlight.AirTime(hold: JumpFlight.FULL_HOLD, rise: rise);
            return longest > 0f && (length - JUMP_RUN) / LOW_SPEED > longest - AIR_ROOM;
        }

        /// <summary>The cap of the speed at a landing, from its room, for a jump of this length and rise (docs/modio_spec.md 13.24).</summary>
        public static float Cap(float room, float length, float rise) {
            float from_room = Flat.Root(value: 2f * STOP_SLOW * (room - EDGE_ROOM));
            if (from_room >= HIGH_SPEED) {
                return HIGH_SPEED;
            }
            float least = LandSpeed(length: length, rise: rise);
            return from_room > least ? from_room : least;
        }

        /// <summary>The cost that a landing with this room adds to a jump: the cost of a fall, by the part of the needed room that is short (docs/modio_spec.md 13.23 and 13.24).</summary>
        public static float RiskCost(float room, float speed) {
            float need = StopWay(speed: speed) + EDGE_ROOM;
            if (room >= need) {
                return 0f;
            }
            return FALL_COST * (need - (room > 0f ? room : 0f)) / need;
        }

        /// <summary>The cost that a landing with this margin adds to a jump (docs/modio_spec.md 13.25).</summary>
        public static float MarginCost(float margin) {
            if (margin >= MARGIN_WANT) {
                return 0f;
            }
            return FALL_COST * (MARGIN_WANT - (margin > 0f ? margin : 0f)) / MARGIN_WANT;
        }

        /// <summary>The least cost from a place to a goal place: a straight run. It keeps the search toward the goal.</summary>
        public static float Far(float from_x, float from_z, float to_x, float to_z) {
            return RUN_COST * Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The steps that can be made from the leaf and their costs, put in the two arrays (each with the room of MOST_STEPS)
        /// in the order of the ways, and how many there are. A leaf that is not a floor leaf has none.
        /// </summary>
        public int Steps(int leaf, Step[] steps, float[] costs) {
            Calls++;
            if (!_tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z)) {
                return 0;
            }
            int count = 0;
            for (int side = 0; side < Joins.SIDES; side++) {
                int joined = _joins.Side(leaf: leaf, side: side, joined: _joined);
                for (int n = 0; n < joined && count < steps.Length; n++) {
                    count = addRun(target: _joined[n], from_x: from_x, from_z: from_z, scale: 1f, steps: steps, costs: costs, count: count);
                }
                count = climb(leaf: leaf, side: side, steps: steps, costs: costs, count: count);
                count = drop(leaf: leaf, side: side, steps: steps, costs: costs, count: count);
            }
            for (int corner = 0; corner < CORNERS.GetLength(0); corner++) {
                int at = _joins.Corner(leaf: leaf, across_side: CORNERS[corner, 0], ahead_side: CORNERS[corner, 1]);
                if (at != Tree.NO_LEAF && count < steps.Length) {
                    count = addRun(target: at, from_x: from_x, from_z: from_z, scale: 1f, steps: steps, costs: costs, count: count);
                }
            }
            return jumps(leaf: leaf, from_x: from_x, from_z: from_z, steps: steps, costs: costs, count: count);
        }

        /// <summary>
        /// The room of a landing: the way from the place to stand at in the landing leaf, in the bearing of the jump from the leaf
        /// it is made from, over floor leaves of the height of the landing, to the edge (docs/modio_spec.md 13.23).
        /// </summary>
        public float Room(int from, int land) {
            return roomTo(from: from, land: land, limit: ROOM_MOST);
        }

        /// <summary>The margin of a landing leaf: the least way from its place to stand at to a place with no floor of its height (docs/modio_spec.md 13.25).</summary>
        public float Margin(int land) {
            if (!_tree.Stand(leaf: land, x: out float x, z: out float z)) {
                return 0f;
            }
            return marginTo(x: x, z: z, feet: _tree.LowUp(leaf: land), limit: MARGIN_MOST);
        }

        /// <summary>The cap of the speed at the landing of a jump from a leaf to a leaf (docs/modio_spec.md 13.24).</summary>
        public float CapFor(int from, int land) {
            _tree.Stand(leaf: from, x: out float from_x, z: out float from_z);
            _tree.Stand(leaf: land, x: out float land_x, z: out float land_z);
            float length = Flat.Distance(from_x: from_x, from_z: from_z, to_x: land_x, to_z: land_z);
            float rise = _tree.LowUp(leaf: land) - _tree.LowUp(leaf: from);
            return Cap(room: Room(from: from, land: land), length: length, rise: rise);
        }
        /// <summary>
        /// True when, on the line along the heading (0 is ahead, 90 is across) from the place, the first solid column is a block that can be
        /// climbed (13.45) and is at most length away, with floor all the way to it: top is the height of its top, face how far the block is (13.48).
        /// </summary>
        public bool BlockAhead(float x, float z, float heading, float length, float feet, out float top, out float face) {
            Flat.Ray(heading: heading, across: out float across, ahead: out float ahead);
            int leaf = blockTop(from_x: x, from_z: z, across: across, ahead: ahead, length: length, feet: feet, whole: true, face: out face);
            top = leaf == Tree.NO_LEAF ? 0f : _tree.LowUp(leaf: leaf);
            return leaf != Tree.NO_LEAF;
        }

        /// <summary>
        /// The middle of the face of the block that is met along the heading from the place (13.50), across the line, in m (right is positive,
        /// as the heading turns right): true when the face is a block, 1 m wide or less; false for a wider face, which is a side of a floor, and
        /// when there is no solid column at the distance given (a little past the face).
        /// </summary>
        public bool BlockSide(float x, float z, float heading, float at, float feet, out float middle) {
            middle = 0f;
            Flat.Ray(heading: heading, across: out float across, ahead: out float ahead);
            float side_x = ahead, side_z = -across;
            float at_x = x + (across * at), at_z = z + (ahead * at);
            if (!solidAt(x: at_x, z: at_z, feet: feet)) {
                return false;
            }
            float low = 0f, high = 0f;
            for (float t = SIDE_STEP; t <= SIDE_MOST && solidAt(x: at_x + (side_x * t), z: at_z + (side_z * t), feet: feet); t += SIDE_STEP) {
                high = t;
            }
            for (float t = SIDE_STEP; t <= SIDE_MOST && solidAt(x: at_x - (side_x * t), z: at_z - (side_z * t), feet: feet); t += SIDE_STEP) {
                low = -t;
            }
            if (high - low > BLOCK_WIDE + (SIDE_STEP / 2f)) {
                return false;
            }
            middle = (high + low) / 2f;
            return true;
        }

        /// <summary>True when the place is over the top of a box, and that top is at the height given: the body is on the block (13.59).</summary>
        public bool OverTop(float x, float z, float top) {
            return _tree.OverTop(x: x, z: z, top: top);
        }

        /// <summary>True when a leaf that a body can stand in is at the place, at the height given (13.58, the look at a line of floor).</summary>
        public bool OnTop(float x, float z, float top) {
            return _joins.FloorAt(x: x, z: z, feet: top) != Tree.NO_LEAF;
        }

        /// <summary>True when there is floor at the height of the feet all the way of the line from one place to another (13.58).</summary>
        public bool FloorLine(float from_x, float from_z, float to_x, float to_z, float feet) {
            float length = Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
            int steps = (int)System.Math.Ceiling(length / LINE_STEP);
            for (int n = 0; n <= steps; n++) {
                float part = steps == 0 ? 0f : n / (float)steps;
                if (!OnTop(x: from_x + ((to_x - from_x) * part), z: from_z + ((to_z - from_z) * part), top: feet)) {
                    return false;
                }
            }
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The table of the windows of reach, for the rises from RISE_FIRST to RISE_LAST quarters of a meter.</summary>
        static float[] windows(bool least) {
            var table = new float[RISE_LAST - RISE_FIRST + 1];
            for (int n = 0; n < table.Length; n++) {
                float rise = (RISE_FIRST + n) * 0.25f;
                float longest = JumpFlight.AirTime(hold: JumpFlight.FULL_HOLD, rise: rise);
                float least_hold = JumpFlight.HoldFor(air_time: 0f, rise: rise);
                if (longest < 0f || least_hold < 0f || rise > JUMP_UP + NEAR) {
                    table[n] = least ? float.PositiveInfinity : float.NegativeInfinity;
                    continue;
                }
                table[n] = least ? JumpFlight.AirTime(hold: least_hold, rise: rise) * HIGH_SPEED : ((longest - AIR_ROOM) * FAST_OFF) + FAST_RUN;
            }
            return table;
        }

        /// <summary>False when no landing at about this way (within COLUMN) and this rise can be reached; true when it may be (a rise that is not of 0.25 m always may).</summary>
        static bool mayReach(float away, float rise) {
            float quarters = rise * 4f;
            int n = (int)System.Math.Floor(quarters + 0.5f);
            if (System.Math.Abs(quarters - n) > 0.01f || n < RISE_FIRST || n > RISE_LAST) {
                return true;
            }
            float length = away - JUMP_RUN;
            return length + COLUMN >= WINDOW_LEAST[n - RISE_FIRST] && length - COLUMN <= WINDOW_MOST[n - RISE_FIRST];
        }

        /// <summary>The point out of a side of a leaf, at the middle of the side and the distance out from it.</summary>
        static void outOf(Tree tree, int leaf, int side, float distance, out float x, out float z) {
            float size = tree.Size(leaf: leaf);
            float low_across = tree.LowAcross(leaf: leaf);
            float low_ahead = tree.LowAhead(leaf: leaf);
            x = low_across + (size / 2f) + (SIDES[side, 0] * ((size / 2f) + distance));
            z = low_ahead + (size / 2f) + (SIDES[side, 1] * ((size / 2f) + distance));
        }
        /// <summary>The index of the dearest of the jumps from first to count.</summary>
        static int dearest(float[] costs, int first, int count) {
            int pick = first;
            for (int n = first + 1; n < count; n++) {
                if (costs[n] > costs[pick]) {
                    pick = n;
                }
            }
            return pick;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The room of a landing, not more than the limit (the walk stops there).</summary>
        float roomTo(int from, int land, float limit) {
            _tree.Stand(leaf: from, x: out float from_x, z: out float from_z);
            _tree.Stand(leaf: land, x: out float land_x, z: out float land_z);
            float length = Flat.Distance(from_x: from_x, from_z: from_z, to_x: land_x, to_z: land_z);
            if (length < NEAR) {
                return 0f;
            }
            float across = (land_x - from_x) / length;
            float ahead = (land_z - from_z) / length;
            float feet = _tree.LowUp(leaf: land);
            float last = 0f;
            float next = ROOM_STEP;
            while (_joins.FloorAt(x: land_x + (across * next), z: land_z + (ahead * next), feet: feet) != Tree.NO_LEAF) {
                last = next;
                if (next >= limit) {
                    return limit;
                }
                next += ROOM_STEP;
            }
            for (int round = 0; round < ROOM_ROUNDS; round++) {
                float middle = (last + next) / 2f;
                if (_joins.FloorAt(x: land_x + (across * middle), z: land_z + (ahead * middle), feet: feet) != Tree.NO_LEAF) {
                    last = middle;
                } else {
                    next = middle;
                }
            }
            return last;
        }

        /// <summary>Puts a run to the leaf, at the cost of the distance between the places, and gives the new count.</summary>
        int addRun(int target, float from_x, float from_z, float scale, Step[] steps, float[] costs, int count) {
            if (!_tree.Stand(leaf: target, x: out float to_x, z: out float to_z)) {
                return count;
            }
            steps[count] = new Step(move: CellMove.Run, leaf: target, length: 0f);
            costs[count] = Far(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z) * scale;
            return count + 1;
        }

        /// <summary>
        /// The floor leaf over the wall that stands at the point (a solid leaf at the height of the feet, and solid leaves up
        /// to a leaf that is not solid), or NO_LEAF when that leaf is not a floor leaf.
        /// </summary>
        int topOver(float x, float z, float feet) {
            int current = _tree.Find(x: x, y: feet + LEVEL, z: z);
            if (current == Tree.NO_LEAF || !_tree.Solid(leaf: current)) {
                return Tree.NO_LEAF;
            }
            while (true) {
                float y = _tree.LowUp(leaf: current) + _tree.Size(leaf: current) + OVER;
                int next = _tree.Find(x: x, y: y, z: z);
                if (next == Tree.NO_LEAF) {
                    return Tree.NO_LEAF;
                }
                if (_tree.Floor(leaf: next)) {
                    return next;
                }
                if (!_tree.Solid(leaf: next)) {
                    return Tree.NO_LEAF;
                }
                current = next;
            }
        }

        /// <summary>Puts the climb over the side, when there is one (13.3), and gives the new count.</summary>
        int climb(int leaf, int side, Step[] steps, float[] costs, int count) {
            if (count >= steps.Length) {
                return count;
            }
            float feet = _tree.LowUp(leaf: leaf);
            _tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z);
            int target = Tree.NO_LEAF;
            for (int inward = 0; inward < INWARDS && target == Tree.NO_LEAF; inward++) {
                outOf(tree: _tree, leaf: leaf, side: side, distance: OUT + (inward * INWARD), x: out float x, z: out float z);
                target = topOver(x: x, z: z, feet: feet);
            }
            if (target == Tree.NO_LEAF) {
                return count;
            }
            _tree.Stand(leaf: target, x: out float to_x, z: out float to_z);
            float top = _tree.LowUp(leaf: target);
            if (!_tree.RayReaches(x: to_x, z: to_z, feet: feet, top: top)) {
                return count;
            }
            for (float y = feet + ROOF_FIRST; y <= top + ROOF_OVER + NEAR; y += ROOF_PITCH) {
                int above = _tree.Find(x: from_x, y: y, z: from_z);
                if (above != Tree.NO_LEAF && _tree.Solid(leaf: above)) {
                    return count;
                }
            }
            float rise = top - feet;
            if (rise > CLIMB_MOST + NEAR) {
                return count;
            }
            steps[count] = new Step(move: CellMove.Climb, leaf: target, length: 0f);
            costs[count] = CLIMB_LIKE * (CLIMB_LEAD + (rise / CLIMB_SPEED));
            return count + 1;
        }

        /// <summary>Puts the drop over the side, when there is one (13.3), and gives the new count.</summary>
        int drop(int leaf, int side, Step[] steps, float[] costs, int count) {
            if (count >= steps.Length) {
                return count;
            }
            float feet = _tree.LowUp(leaf: leaf);
            outOf(tree: _tree, leaf: leaf, side: side, distance: OUT, x: out float x, z: out float z);
            int beside = _tree.Find(x: x, y: feet + LEVEL, z: z);
            if (beside == Tree.NO_LEAF || _tree.Solid(leaf: beside) || !_tree.Fits(x: x, z: z, feet: feet)) {
                return count;
            }
            if (_joins.FloorAt(x: x, z: z, feet: feet) != Tree.NO_LEAF) {
                return count;
            }
            float y = feet - LEVEL;
            while (true) {
                int current = _tree.Find(x: x, y: y, z: z);
                if (current == Tree.NO_LEAF || _tree.Solid(leaf: current) || _tree.LowUp(leaf: current) < feet - DROP_MOST - NEAR) {
                    return count;
                }
                if (_tree.Floor(leaf: current)) {
                    steps[count] = new Step(move: CellMove.Drop, leaf: current, length: 0f);
                    costs[count] = DROP_BASE + (DROP_PER * (feet - _tree.LowUp(leaf: current)));
                    return count + 1;
                }
                y = _tree.LowUp(leaf: current) - OVER;
            }
        }

        /// <summary>The margin of a place, not more than the limit: the least way to a place with no floor of the height, in the 16 directions.</summary>
        float marginTo(float x, float z, float feet, float limit) {
            float least = limit;
            for (int direction = 0; direction < DIRECTIONS.GetLength(0); direction++) {
                least = edgeAlong(x: x, z: z, across: DIRECTIONS[direction, 0], ahead: DIRECTIONS[direction, 1], feet: feet, limit: least);
            }
            return least;
        }

        /// <summary>
        /// The way from a place along a direction to the first place with no floor of the height, or the limit when the floor goes on
        /// that far. The walk is of LINE_STEP, and the last step is cut in two MARGIN_ROUNDS times.
        /// </summary>
        float edgeAlong(float x, float z, float across, float ahead, float feet, float limit) {
            float last = 0f;
            while (last < limit) {
                float next = last + LINE_STEP < limit ? last + LINE_STEP : limit;
                if (_joins.FloorAt(x: x + (across * next), z: z + (ahead * next), feet: feet) == Tree.NO_LEAF) {
                    for (int round = 0; round < MARGIN_ROUNDS; round++) {
                        float middle = (last + next) / 2f;
                        if (_joins.FloorAt(x: x + (across * middle), z: z + (ahead * middle), feet: feet) != Tree.NO_LEAF) {
                            last = middle;
                        } else {
                            next = middle;
                        }
                    }
                    return last;
                }
                last = next;
            }
            return limit;
        }

        /// <summary>
        /// True when every point of the line to the place, at the pitch LINE_STEP, has a floor of the height of the feet of the start,
        /// asked at the middle of the column of the point (the answer of a column is kept for the call of Steps).
        /// </summary>
        bool floorAlong(float from_x, float from_z, float across, float ahead, float length) {
            for (float at = LINE_STEP; at < length; at += LINE_STEP) {
                int i = (int)System.Math.Floor((from_x + (across * at)) / COLUMN) - _ground_across;
                int j = (int)System.Math.Floor((from_z + (ahead * at)) / COLUMN) - _ground_ahead;
                if (i < 0 || i >= GROUND || j < 0 || j >= GROUND) {
                    return false;
                }
                int key = (i * GROUND) + j;
                if (_ground[key] == 0) {
                    float middle_x = (i + _ground_across + 0.5f) * COLUMN;
                    float middle_z = (j + _ground_ahead + 0.5f) * COLUMN;
                    _ground[key] = _joins.FloorAt(x: middle_x, z: middle_z, feet: _ground_feet) != Tree.NO_LEAF ? (byte)1 : (byte)2;
                }
                if (_ground[key] == 2) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>True when a jump of this length, up this rise, is one the body can do: at any speed of a run, or as a long jump (docs/modio_spec.md 13.31).</summary>
        bool reach(float length, float rise) {
            if (rise > JUMP_UP + NEAR) {
                return false;
            }
            if (rise != _air_rise) {
                // The least and the most air time of a rise are kept: the landings of a call are at few heights.
                _air_rise = rise;
                _air_most = JumpFlight.AirTime(hold: JumpFlight.FULL_HOLD, rise: rise);
                float least_hold = JumpFlight.HoldFor(air_time: 0f, rise: rise);
                _air_least = _air_most < 0f || least_hold < 0f ? -1f : JumpFlight.AirTime(hold: least_hold, rise: rise);
            }
            if (_air_least < 0f) {
                return false;
            }
            return length / HIGH_SPEED >= _air_least && (length - FAST_RUN) / FAST_OFF <= _air_most - AIR_ROOM;
        }

        /// <summary>
        /// True when the body goes clear from the place to the landing, at the least and at the most speed of a run in the air
        /// (docs/modio_spec.md 13.26). The two flights are one when b is held for the same time in the two.
        /// </summary>
        bool flightClear(float from_x, float from_z, float across, float ahead, float length, float feet, float rise) {
            if (Fast(length: length, rise: rise)) {
                return longClear(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, rise: rise);
            }
            // The jump is one that the body can do (reach), so with no box near its flights it is clear.
            if (nearBoxes(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, rise: rise) == 0) {
                return true;
            }
            float slow = JumpFlight.HoldFor(air_time: (length - JUMP_RUN) / LOW_SPEED, rise: rise);
            float fast = JumpFlight.HoldFor(air_time: (length - JUMP_RUN) / Push.MOST, rise: rise);
            if (slow < 0f || fast < 0f) {
                return false;
            }
            float fast_air = JumpFlight.AirTime(hold: fast, rise: rise);
            float slow_air = slow - fast >= SAME_HOLD ? JumpFlight.AirTime(hold: slow, rise: rise) : fast_air;
            if (fast_air <= 0f || slow_air <= 0f) {
                return false;
            }
            if (!flightClearWith(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: fast, air: fast_air, run: JUMP_RUN, low: 0f)) {
                return false;
            }
            if (slow - fast >= SAME_HOLD && !flightClearWith(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: slow, air: slow_air, run: JUMP_RUN, low: 0f)) {
                return false;
            }
            float left = ahead * SIDE_ROOM, right = across * SIDE_ROOM;
            return flightClearWith(from_x: from_x - left, from_z: from_z + right, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: fast, air: fast_air, run: JUMP_RUN, low: 0f)
                && flightClearWith(from_x: from_x + left, from_z: from_z - right, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: fast, air: fast_air, run: JUMP_RUN, low: 0f);
        }

        /// <summary>
        /// True when the body goes clear in a long jump (docs/modio_spec.md 13.31): the button gives the air time of the flight at
        /// the speed FAST_OFF, the run-up has a floor, and the flight is clear in the middle and, with FAST_LOW under the feet,
        /// FAST_ROOM to the back, to the front and to the two sides.
        /// </summary>
        bool longClear(float from_x, float from_z, float across, float ahead, float length, float feet, float rise) {
            // The air times of the rise were kept by reach, which is asked for each jump before this.
            float need = (length - FAST_RUN) / FAST_OFF;
            if (need <= _air_least - FAST_AIR || need >= _air_most + FAST_AIR || !floorAlong(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: FAST_RUN + EDGE_ROOM)) {
                return false;
            }
            if (nearBoxes(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, rise: rise) == 0) {
                return true;
            }
            float hold = JumpFlight.HoldFor(air_time: need, rise: rise);
            float air = hold < 0f ? -1f : JumpFlight.AirTime(hold: hold, rise: rise);
            if (air <= 0f || System.Math.Abs(air - need) >= FAST_AIR) {
                return false;
            }
            float back = across * FAST_ROOM, front = ahead * FAST_ROOM;
            return flightClearWith(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: hold, air: air, run: FAST_RUN, low: 0f)
                && flightClearWith(from_x: from_x - back, from_z: from_z - front, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: hold, air: air, run: FAST_RUN, low: FAST_LOW)
                && flightClearWith(from_x: from_x + back, from_z: from_z + front, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: hold, air: air, run: FAST_RUN, low: FAST_LOW)
                && flightClearWith(from_x: from_x - front, from_z: from_z + back, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: hold, air: air, run: FAST_RUN, low: FAST_LOW)
                && flightClearWith(from_x: from_x + front, from_z: from_z - back, across: across, ahead: ahead, length: length, feet: feet, rise: rise, hold: hold, air: air, run: FAST_RUN, low: FAST_LOW);
        }

        /// <summary>
        /// Keeps the boxes that a flight of the jump may meet, with the room of a long jump round the line, and gives how many
        /// (-1 when there are too many to keep): often none, and then every flight of the jump is clear.
        /// </summary>
        int nearBoxes(float from_x, float from_z, float across, float ahead, float length, float feet, float rise) {
            float to_x = from_x + (across * length), to_z = from_z + (ahead * length);
            _near_count = _tree.BoxesIn(
                low_x: System.Math.Min(from_x, to_x) - FAST_ROOM, high_x: System.Math.Max(from_x, to_x) + FAST_ROOM,
                low_feet: System.Math.Min(feet, feet + rise), high_feet: feet + FLIGHT_TOP,
                low_z: System.Math.Min(from_z, to_z) - FAST_ROOM, high_z: System.Math.Max(from_z, to_z) + FAST_ROOM,
                boxes: _near);
            return _near_count;
        }

        /// <summary>
        /// True when the body goes clear in the flight of a hold of b with this air time, after a run of this length: at each point
        /// of the line, at the pitch FLIGHT_STEP, the body at the height of the flight meets none of the near boxes. The speed is
        /// the one that takes the body to the landing in the time of the flight. The height is taken lower by low, but not under
        /// the feet of the start, and not under the landing while the body comes down.
        /// </summary>
        bool flightClearWith(float from_x, float from_z, float across, float ahead, float length, float feet, float rise, float hold, float air, float run, float low) {
            float speed = (length - run) / air;
            float before = float.NegativeInfinity;
            for (float at = run + FLIGHT_STEP; at <= length - FLIGHT_STEP; at += FLIGHT_STEP) {
                float plain = feet + JumpFlight.HeightAt(hold: hold, time: (at - run) / speed);
                float height = plain - low;
                if (height < feet || (plain < before && height < feet + rise)) {
                    height = plain;
                }
                before = plain;
                float x = from_x + (across * at), z = from_z + (ahead * at);
                if (_near_count < 0 ? !_tree.Fits(x: x, z: z, feet: height) : !_tree.FitsAmong(x: x, z: z, feet: height, boxes: _near, count: _near_count)) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Puts the jumps to the floor leaves in the columns round the leaf (docs/modio_spec.md 13.25), at most MOST_JUMPS and at most
        /// the room of the arrays; when there are more, the jumps of least cost are kept. Gives the new count.
        /// </summary>
        int jumps(int leaf, float from_x, float from_z, Step[] steps, float[] costs, int count) {
            int first = count;
            int capacity = steps.Length - first < MOST_JUMPS ? steps.Length - first : MOST_JUMPS;
            if (capacity <= 0) {
                return count;
            }
            float feet = _tree.LowUp(leaf: leaf);
            System.Array.Clear(_ground, 0, _ground.Length);
            _ground_feet = feet;
            int low = (int)System.Math.Floor((from_x - JUMP_MOST) / COLUMN);
            int high = (int)System.Math.Ceiling((from_x + JUMP_MOST) / COLUMN);
            int low_ahead = (int)System.Math.Floor((from_z - JUMP_MOST) / COLUMN);
            int high_ahead = (int)System.Math.Ceiling((from_z + JUMP_MOST) / COLUMN);
            _ground_across = low;
            _ground_ahead = low_ahead;
            for (int i = low; i <= high; i++) {
                float x = (i + 0.5f) * COLUMN;
                for (int j = low_ahead; j <= high_ahead; j++) {
                    float z = (j + 0.5f) * COLUMN;
                    float away = Flat.Distance(from_x: from_x, from_z: from_z, to_x: x, to_z: z);
                    if (away < JUMP_LEAST - COLUMN || away > JUMP_MOST + COLUMN) {
                        continue;
                    }
                    count = jumpsIn(leaf: leaf, from_x: from_x, from_z: from_z, x: x, z: z, away: away, feet: feet, first: first, capacity: capacity, steps: steps, costs: costs, count: count);
                }
            }
            return count;
        }

        /// <summary>True when the line from the take-off meets a block on the way: a piece that the body can climb (13.45).</summary>
        bool blockOn(float from_x, float from_z, float across, float ahead, float length, float feet) {
            return blockTop(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, whole: false, face: out _) != Tree.NO_LEAF;
        }

        /// <summary>True when the column at the place has solid at the height of the feet.</summary>
        bool solidAt(float x, float z, float feet) {
            int here = _tree.Find(x: x, y: feet + LEVEL, z: z);
            return here != Tree.NO_LEAF && _tree.Solid(leaf: here);
        }

        /// <summary>The floor leaf on the top of a block that the line meets and that the body can climb (13.45), or none; face is how far along the line the block is; whole says that the floor must be all the way to it.</summary>
        int blockTop(float from_x, float from_z, float across, float ahead, float length, float feet, bool whole, out float face) {
            face = 0f;
            bool ground = true;
            for (float at = LINE_STEP; at <= length; at += LINE_STEP) {
                float x = from_x + (across * at);
                float z = from_z + (ahead * at);
                int here = _tree.Find(x: x, y: feet + LEVEL, z: z);
                if (here != Tree.NO_LEAF && _tree.Solid(leaf: here)) {
                    if (!ground) {
                        return Tree.NO_LEAF;
                    }
                    int top = topOver(x: x, z: z, feet: feet);
                    if (top != Tree.NO_LEAF && _tree.LowUp(leaf: top) - feet <= CLIMB_MOST + NEAR) {
                        face = at;
                        return top;
                    }
                    return Tree.NO_LEAF;
                }
                ground = _joins.FloorAt(x: x, z: z, feet: feet) != Tree.NO_LEAF;
                if (whole && !ground) {
                    return Tree.NO_LEAF;
                }
            }
            return Tree.NO_LEAF;
        }

        /// <summary>Puts the jumps to the floor leaves in the column at (x, z), from JUMP_UP over the feet down to DROP_MOST under them, and gives the new count.</summary>
        int jumpsIn(int leaf, float from_x, float from_z, float x, float z, float away, float feet, int first, int capacity, Step[] steps, float[] costs, int count) {
            // A floor is on the top of a box: the tops of the boxes of the column are looked at from the highest down, and the
            // leaves between them are not.
            float least = feet - DROP_MOST - LEVEL;
            float top = _tree.TopUnder(x: x, z: z, low: least, high: feet + JUMP_UP + LEVEL);
            while (top >= least) {
                int current = _tree.Find(x: x, y: top + OVER, z: z);
                float low = current != Tree.NO_LEAF ? _tree.LowUp(leaf: current) : float.NegativeInfinity;
                float rise = low - feet;
                bool same = rise < SAME_HEIGHT && rise > -SAME_HEIGHT;
                if (low >= feet - DROP_MOST - NEAR && mayReach(away: away, rise: rise)
                    && !(same && floorAlong(from_x: from_x, from_z: from_z, across: (x - from_x) / away, ahead: (z - from_z) / away, length: away))) {
                    int below = _tree.Find(x: x, y: low - OVER, z: z);
                    if (below != Tree.NO_LEAF && _tree.Solid(leaf: below) && _tree.Stand(leaf: current, x: out float to_x, z: out float to_z)) {
                        count = tryJump(leaf: leaf, land: current, x: x, z: z, to_x: to_x, to_z: to_z, feet: feet, first: first, capacity: capacity, steps: steps, costs: costs, count: count);
                    }
                }
                top = _tree.TopUnder(x: x, z: z, low: least, high: top - TOP_STEP);
            }
            return count;
        }

        /// <summary>
        /// Puts the jump to the landing, when it holds the rules of the candidates (docs/modio_spec.md 13.25), and gives the new count.
        /// The cheap tests come first.
        /// </summary>
        int tryJump(int leaf, int land, float x, float z, float to_x, float to_z, float feet, int first, int capacity, Step[] steps, float[] costs, int count) {
            if (x - _tree.LowAcross(leaf: land) >= COLUMN || z - _tree.LowAhead(leaf: land) >= COLUMN) {
                return count;
            }
            _tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z);
            float length = Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
            float rise = _tree.LowUp(leaf: land) - feet;
            if (length < JUMP_LEAST || length > JUMP_MOST || rise < -DROP_MOST - NEAR || !reach(length: length - JUMP_RUN, rise: rise)) {
                return count;
            }
            for (int n = 0; n < first; n++) {
                if (steps[n].Leaf == land) {
                    return count;
                }
            }
            float across = (to_x - from_x) / length;
            float ahead = (to_z - from_z) / length;
            bool same = rise < SAME_HEIGHT && rise > -SAME_HEIGHT;
            if (same && floorAlong(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length)) {
                return count;
            }
            if (blockOn(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet)) {
                return count;
            }
            float lower = JUMP_BASE + (JUMP_PER * length);
            int slot = count;
            if (count - first >= capacity) {
                slot = dearest(costs: costs, first: first, count: count);
                if (lower >= costs[slot]) {
                    return count;
                }
            }
            if (!flightClear(from_x: from_x, from_z: from_z, across: across, ahead: ahead, length: length, feet: feet, rise: rise)) {
                return count;
            }
            float speed = LandSpeed(length: length, rise: rise);
            float cost = lower + RiskCost(room: roomTo(from: leaf, land: land, limit: StopWay(speed: speed) + EDGE_ROOM + ROOM_STEP), speed: speed);
            if (count - first >= capacity && cost >= costs[slot]) {
                return count;
            }
            cost += MarginCost(margin: marginTo(x: to_x, z: to_z, feet: _tree.LowUp(leaf: land), limit: MARGIN_WANT));
            if (count - first >= capacity) {
                slot = dearest(costs: costs, first: first, count: count);
                if (cost >= costs[slot]) {
                    return count;
                }
            }
            steps[slot] = new Step(move: CellMove.Jump, leaf: land, length: length);
            costs[slot] = cost;
            return slot == count ? count + 1 : count;
        }
    }
}
