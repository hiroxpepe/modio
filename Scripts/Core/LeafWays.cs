// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>One step over the leaves: its kind, the leaf it ends in, and how far a jump goes (TASK-109).</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct LeafStep {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a step.</summary>
        public LeafStep(CellMove move, int leaf, float length) {
            Move = move;
            Leaf = leaf;
            Length = length;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The kind of the step.</summary>
        public CellMove Move { get; }

        /// <summary>The leaf it ends in.</summary>
        public int Leaf { get; }

        /// <summary>How far, in m, a jump goes from the place to stand at to the place to land at; 0 for the others.</summary>
        public float Length { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The steps that can be made from a floor leaf, and their costs (docs/modio_spec.md 13.3; TASK-109): the runs
    /// over the joins, the climbs, the drops and the jumps. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafWays {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far out of a side the point that is asked is, and how high over the feet of a leaf the first point is asked.</summary>
        const float OUT = 0.125f, LEVEL = 0.125f;

        /// <summary>How far on a probe into a wall goes each time, and how many probes there are.</summary>
        const float INWARD = 0.25f;

        /// <summary>How many probes into a wall are made.</summary>
        const int INWARDS = 5;

        /// <summary>The height over the top of a leaf at which the leaf over it is asked.</summary>
        const float OVER = 0.01f;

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

        /// <summary>The rise up to which a climb costs CLIMB_COST, the cost of such a climb, and the speed of the climb over it.</summary>
        public const float CLIMB_FLAT = 1f, CLIMB_COST = 1.6f, CLIMB_SPEED = 1.5f;

        /// <summary>The cost of a drop, and the cost for each m of the fall; and the most fall, in m.</summary>
        public const float DROP_BASE = 1f, DROP_PER = 0.3f, DROP_MOST = 3f;

        /// <summary>The most rise of a jump, in m.</summary>
        public const float JUMP_UP = 1.5f;

        /// <summary>The most steps of a jump (each is 1 m across or ahead, or the root of two on a corner way).</summary>
        public const int JUMP_STEPS = 5;

        /// <summary>The cost of a jump, and the cost for each step of it.</summary>
        public const float JUMP_BASE = 1.2f, JUMP_PER = 0.25f;

        /// <summary>The run before the jump, taken off its length, in m.</summary>
        public const float JUMP_RUN = 0.2f;

        /// <summary>The low and the high speed of a run, in m for each second.</summary>
        public const float LOW_SPEED = 3.3f, HIGH_SPEED = 4.9f;

        /// <summary>The time, in seconds, that the air time must have over the time of the jump.</summary>
        public const float AIR_ROOM = 0.05f;

        /// <summary>The room that the arrays of Steps must have: 4 sides of 16 runs, 4 corners, 4 climbs, 4 drops and 8 ways of 4 jumps, and some over.</summary>
        public const int MOST_STEPS = 128;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly CellTree _tree;
        readonly CellJoins _joins;

        /// <summary>The leaves joined on a side, put by CellJoins.Side.</summary>
        readonly int[] _joined = new int[CellJoins.MOST_ON_SIDE];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The 4 sides, across and ahead, in the order of CellJoins (high across, low across, high ahead, low ahead).</summary>
        static readonly int[,] SIDES = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };

        /// <summary>The 4 corners, as the sides of CellJoins.Corner: across side, ahead side.</summary>
        static readonly int[,] CORNERS = { { 0, 2 }, { 0, 3 }, { 1, 2 }, { 1, 3 } };

        /// <summary>The 8 ways of a jump, across and ahead.</summary>
        static readonly int[,] WAYS = { { 0, 1 }, { 1, 0 }, { 0, -1 }, { -1, 0 }, { 1, 1 }, { 1, -1 }, { -1, -1 }, { -1, 1 } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the ways over a tree, with its joins.</summary>
        public LeafWays(CellTree tree, CellJoins joins) {
            _tree = tree;
            _joins = joins;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The least cost from a place to a goal place: a straight run. It keeps the search toward the goal.</summary>
        public static float Far(float from_x, float from_z, float to_x, float to_z) {
            return RUN_COST * (float)System.Math.Sqrt(((to_x - from_x) * (to_x - from_x)) + ((to_z - from_z) * (to_z - from_z)));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The steps that can be made from the leaf and their costs, put in the two arrays (each with the room of MOST_STEPS)
        /// in the order of the ways, and how many there are. A leaf that is not a floor leaf has none.
        /// </summary>
        public int Steps(int leaf, LeafStep[] steps, float[] costs) {
            if (!_tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z)) {
                return 0;
            }
            int count = 0;
            for (int side = 0; side < CellJoins.SIDES; side++) {
                int joined = _joins.Side(leaf: leaf, side: side, joined: _joined);
                for (int n = 0; n < joined && count < steps.Length; n++) {
                    count = addRun(target: _joined[n], from_x: from_x, from_z: from_z, scale: 1f, steps: steps, costs: costs, count: count);
                }
                count = climb(leaf: leaf, side: side, steps: steps, costs: costs, count: count);
                count = drop(leaf: leaf, side: side, steps: steps, costs: costs, count: count);
            }
            for (int corner = 0; corner < CORNERS.GetLength(0); corner++) {
                int at = _joins.Corner(leaf: leaf, across_side: CORNERS[corner, 0], ahead_side: CORNERS[corner, 1]);
                if (at != CellTree.NO_LEAF && count < steps.Length) {
                    count = addRun(target: at, from_x: from_x, from_z: from_z, scale: 1f, steps: steps, costs: costs, count: count);
                }
            }
            for (int way = 0; way < WAYS.GetLength(0); way++) {
                count = jump(leaf: leaf, way: way, steps: steps, costs: costs, count: count);
            }
            return count;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when a jump of this length, up this rise, is one the body can do at any speed of a run.</summary>
        static bool reach(float length, float rise) {
            if (rise > JUMP_UP + NEAR) {
                return false;
            }
            float longest = JumpFlight.AirTime(hold: JumpFlight.FULL_HOLD, rise: rise);
            float least_hold = JumpFlight.HoldFor(air_time: 0f, rise: rise);
            if (longest < 0f || least_hold < 0f) {
                return false;
            }
            float shortest = JumpFlight.AirTime(hold: least_hold, rise: rise);
            return length / HIGH_SPEED >= shortest && length / LOW_SPEED <= longest - AIR_ROOM;
        }

        /// <summary>The point out of a side of a leaf, at the middle of the side and the distance out from it.</summary>
        static void outOf(CellTree tree, int leaf, int side, float distance, out float x, out float z) {
            float size = tree.Size(leaf: leaf);
            float low_across = tree.LowAcross(leaf: leaf);
            float low_ahead = tree.LowAhead(leaf: leaf);
            x = low_across + (size / 2f) + (SIDES[side, 0] * ((size / 2f) + distance));
            z = low_ahead + (size / 2f) + (SIDES[side, 1] * ((size / 2f) + distance));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Puts a run to the leaf, at the cost of the distance between the places, and gives the new count.</summary>
        int addRun(int target, float from_x, float from_z, float scale, LeafStep[] steps, float[] costs, int count) {
            if (!_tree.Stand(leaf: target, x: out float to_x, z: out float to_z)) {
                return count;
            }
            steps[count] = new LeafStep(move: CellMove.Run, leaf: target, length: 0f);
            costs[count] = Far(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z) * scale;
            return count + 1;
        }

        /// <summary>
        /// The floor leaf over the wall that stands at the point (a solid leaf at the height of the feet, and solid leaves up
        /// to a leaf that is not solid), or NO_LEAF when that leaf is not a floor leaf.
        /// </summary>
        int topOver(float x, float z, float feet) {
            int current = _tree.Find(x: x, y: feet + LEVEL, z: z);
            if (current == CellTree.NO_LEAF || !_tree.Solid(leaf: current)) {
                return CellTree.NO_LEAF;
            }
            while (true) {
                float y = _tree.LowUp(leaf: current) + _tree.Size(leaf: current) + OVER;
                int next = _tree.Find(x: x, y: y, z: z);
                if (next == CellTree.NO_LEAF) {
                    return CellTree.NO_LEAF;
                }
                if (_tree.Floor(leaf: next)) {
                    return next;
                }
                if (!_tree.Solid(leaf: next)) {
                    return CellTree.NO_LEAF;
                }
                current = next;
            }
        }

        /// <summary>Puts the climb over the side, when there is one (13.3), and gives the new count.</summary>
        int climb(int leaf, int side, LeafStep[] steps, float[] costs, int count) {
            if (count >= steps.Length) {
                return count;
            }
            float feet = _tree.LowUp(leaf: leaf);
            _tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z);
            int target = CellTree.NO_LEAF;
            for (int inward = 0; inward < INWARDS && target == CellTree.NO_LEAF; inward++) {
                outOf(tree: _tree, leaf: leaf, side: side, distance: OUT + (inward * INWARD), x: out float x, z: out float z);
                target = topOver(x: x, z: z, feet: feet);
            }
            if (target == CellTree.NO_LEAF) {
                return count;
            }
            _tree.Stand(leaf: target, x: out float to_x, z: out float to_z);
            float top = _tree.LowUp(leaf: target);
            if (!_tree.RayReaches(x: to_x, z: to_z, feet: feet, top: top)) {
                return count;
            }
            for (float y = feet + ROOF_FIRST; y <= top + ROOF_OVER + NEAR; y += ROOF_PITCH) {
                int above = _tree.Find(x: from_x, y: y, z: from_z);
                if (above != CellTree.NO_LEAF && _tree.Solid(leaf: above)) {
                    return count;
                }
            }
            float rise = top - feet;
            steps[count] = new LeafStep(move: CellMove.Climb, leaf: target, length: 0f);
            costs[count] = rise <= CLIMB_FLAT + NEAR ? CLIMB_COST : CLIMB_COST + ((rise - CLIMB_FLAT) / CLIMB_SPEED);
            return count + 1;
        }

        /// <summary>Puts the drop over the side, when there is one (13.3), and gives the new count.</summary>
        int drop(int leaf, int side, LeafStep[] steps, float[] costs, int count) {
            if (count >= steps.Length) {
                return count;
            }
            float feet = _tree.LowUp(leaf: leaf);
            outOf(tree: _tree, leaf: leaf, side: side, distance: OUT, x: out float x, z: out float z);
            int beside = _tree.Find(x: x, y: feet + LEVEL, z: z);
            if (beside == CellTree.NO_LEAF || _tree.Solid(leaf: beside) || !_tree.Fits(x: x, z: z, feet: feet)) {
                return count;
            }
            if (_joins.FloorAt(x: x, z: z, feet: feet) != CellTree.NO_LEAF) {
                return count;
            }
            float y = feet - LEVEL;
            while (true) {
                int current = _tree.Find(x: x, y: y, z: z);
                if (current == CellTree.NO_LEAF || _tree.Solid(leaf: current) || _tree.LowUp(leaf: current) < feet - DROP_MOST - NEAR) {
                    return count;
                }
                if (_tree.Floor(leaf: current)) {
                    steps[count] = new LeafStep(move: CellMove.Drop, leaf: current, length: 0f);
                    costs[count] = DROP_BASE + (DROP_PER * (feet - _tree.LowUp(leaf: current)));
                    return count + 1;
                }
                y = _tree.LowUp(leaf: current) - OVER;
            }
        }

        /// <summary>True when the body can go through the point at the height, and over it as high as a jump goes (13.3).</summary>
        bool clear(float x, float z, float feet) {
            int low = _tree.Find(x: x, y: feet + LEVEL, z: z);
            if (low == CellTree.NO_LEAF || _tree.Solid(leaf: low) || !_tree.Fits(x: x, z: z, feet: feet)) {
                return false;
            }
            for (int up = 1; up <= 2; up++) {
                int over = _tree.Find(x: x, y: feet + up + LEVEL, z: z);
                if (over != CellTree.NO_LEAF && _tree.Solid(leaf: over)) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Puts the jumps over the way (a side or a corner), and gives the new count.</summary>
        int jump(int leaf, int way, LeafStep[] steps, float[] costs, int count) {
            float feet = _tree.LowUp(leaf: leaf);
            _tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z);
            int across = WAYS[way, 0];
            int ahead = WAYS[way, 1];
            bool corner = across != 0 && ahead != 0;
            float reach_out = (_tree.Size(leaf: leaf) / 2f) + OUT;
            if (_joins.FloorAt(x: from_x + (across * reach_out), z: from_z + (ahead * reach_out), feet: feet) != CellTree.NO_LEAF) {
                return count;
            }
            for (int step = 2; step <= JUMP_STEPS && count < steps.Length; step++) {
                float on_x = from_x + (across * (step - 1));
                float on_z = from_z + (ahead * (step - 1));
                bool open = clear(x: on_x, z: on_z, feet: feet);
                if (open && corner) {
                    open = clear(x: on_x - across, z: on_z, feet: feet) && clear(x: on_x, z: on_z - ahead, feet: feet);
                }
                if (!open) {
                    break;
                }
                int land = landing(x: from_x + (across * step), z: from_z + (ahead * step), feet: feet);
                if (land == CellTree.NO_LEAF) {
                    continue;
                }
                _tree.Stand(leaf: land, x: out float to_x, z: out float to_z);
                float length = (float)System.Math.Sqrt(((to_x - from_x) * (to_x - from_x)) + ((to_z - from_z) * (to_z - from_z)));
                if (reach(length: length - JUMP_RUN, rise: _tree.LowUp(leaf: land) - feet)) {
                    steps[count] = new LeafStep(move: CellMove.Jump, leaf: land, length: length);
                    costs[count] = JUMP_BASE + (JUMP_PER * step);
                    count++;
                }
            }
            return count;
        }

        /// <summary>The first floor leaf under the point, from 2 m over the feet down to DROP_MOST under them, or NO_LEAF.</summary>
        int landing(float x, float z, float feet) {
            float y = feet + 2f + LEVEL;
            int current = _tree.Find(x: x, y: y, z: z);
            while (current == CellTree.NO_LEAF && y > feet - DROP_MOST) {
                y -= ROOF_PITCH;
                current = _tree.Find(x: x, y: y, z: z);
            }
            while (current != CellTree.NO_LEAF) {
                if (_tree.Floor(leaf: current)) {
                    return current;
                }
                if (_tree.Solid(leaf: current) || _tree.LowUp(leaf: current) < feet - DROP_MOST - NEAR) {
                    return CellTree.NO_LEAF;
                }
                current = _tree.Find(x: x, y: _tree.LowUp(leaf: current) - OVER, z: z);
            }
            return CellTree.NO_LEAF;
        }
    }
}
