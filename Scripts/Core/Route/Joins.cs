// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The joins of the floor leaves of a cell tree (docs/modio_spec.md 13.3; TASK-108): the leaves that
    /// have a side in common, and the leaf at a corner. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Joins {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The pitch that a side is read at, and how far out of the side the point that is asked is.</summary>
        const float PITCH = 0.25f, OUT = 0.125f;

        /// <summary>How far the place to stand at in a leaf may be from the body (the square of it is used), when the body is in no floor leaf.</summary>
        const float PLACE_ROOM = 1.5f;

        /// <summary>How many of the places round the body are tried each way (the room is PITCH times AROUND).</summary>
        const int AROUND = 6;

        /// <summary>Two heights nearer than this are the same.</summary>
        const float NEAR = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the feet may be off, for a run.</summary>
        public const float RUN_STEP = 0.3f;

        /// <summary>How many sides a leaf has across and ahead.</summary>
        public const int SIDES = 4;

        /// <summary>The most leaves that are joined on one side.</summary>
        public const int MOST_ON_SIDE = 16;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Tree _tree;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the joins over a tree.</summary>
        public Joins(Tree tree) {
            _tree = tree;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// How many leaves are joined to the leaf on the side, put in joined (it stops when joined is full).
        /// A leaf that is not a floor leaf has none. The side is 0 (high across), 1 (low across), 2 (high ahead) or 3 (low ahead).
        /// </summary>
        public int Side(int leaf, int side, int[] joined) {
            if (!_tree.Floor(leaf: leaf)) {
                return 0;
            }
            float size = _tree.Size(leaf: leaf);
            float feet = _tree.LowUp(leaf: leaf);
            bool across = side < 2;
            float low_across = _tree.LowAcross(leaf: leaf);
            float low_ahead = _tree.LowAhead(leaf: leaf);
            float out_at = across
                ? (side == 0 ? low_across + size + OUT : low_across - OUT)
                : (side == 2 ? low_ahead + size + OUT : low_ahead - OUT);
            float low_along = across ? low_ahead : low_across;
            int places = (int)System.Math.Round(size / PITCH);
            int count = 0;
            for (int n = 0; n < places && count < joined.Length; n++) {
                float along = low_along + ((n + 0.5f) * PITCH);
                int found = across
                    ? FloorAt(x: out_at, z: along, feet: feet)
                    : FloorAt(x: along, z: out_at, feet: feet);
                if (found != Tree.NO_LEAF && !has(joined: joined, count: count, leaf: found)) {
                    joined[count] = found;
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// The leaf at the corner of the leaf (across_side 0 or 1, ahead_side 2 or 3), or NO_LEAF. The leaf at the corner and the
        /// two leaves at the sides of the corner must all be floor leaves, not more than RUN_STEP off in height.
        /// </summary>
        public int Corner(int leaf, int across_side, int ahead_side) {
            if (!_tree.Floor(leaf: leaf)) {
                return Tree.NO_LEAF;
            }
            float size = _tree.Size(leaf: leaf);
            float feet = _tree.LowUp(leaf: leaf);
            float low_across = _tree.LowAcross(leaf: leaf);
            float low_ahead = _tree.LowAhead(leaf: leaf);
            float x_out = across_side == 0 ? low_across + size + OUT : low_across - OUT;
            float z_out = ahead_side == 2 ? low_ahead + size + OUT : low_ahead - OUT;
            float x_in = across_side == 0 ? low_across + size - OUT : low_across + OUT;
            float z_in = ahead_side == 2 ? low_ahead + size - OUT : low_ahead + OUT;
            if (FloorAt(x: x_out, z: z_in, feet: feet) == Tree.NO_LEAF) {
                return Tree.NO_LEAF;
            }
            if (FloorAt(x: x_in, z: z_out, feet: feet) == Tree.NO_LEAF) {
                return Tree.NO_LEAF;
            }
            return FloorAt(x: x_out, z: z_out, feet: feet);
        }

        /// <summary>
        /// The floor leaf the body is in. The body may be where no floor leaf is (a leaf is a floor only when its middle is a quarter from
        /// the edge of the top), so then the floor leaf whose place to stand at is the nearest, within PLACE_ROOM, is taken. NO_LEAF when there is none.
        /// </summary>
        public int NearFloor(float x, float feet, float z) {
            int leaf = FloorAt(x: x, z: z, feet: feet);
            if (leaf != Tree.NO_LEAF) {
                return leaf;
            }
            float nearest = PLACE_ROOM * PLACE_ROOM;
            for (int across = -AROUND; across <= AROUND; across++) {
                for (int ahead = -AROUND; ahead <= AROUND; ahead++) {
                    int other = FloorAt(x: x + (across * PITCH), z: z + (ahead * PITCH), feet: feet);
                    if (other == Tree.NO_LEAF || !_tree.Stand(leaf: other, x: out float place_x, z: out float place_z)) {
                        continue;
                    }
                    float far = ((place_x - x) * (place_x - x)) + ((place_z - z) * (place_z - z));
                    if (far < nearest) {
                        nearest = far;
                        leaf = other;
                    }
                }
            }
            return leaf;
        }

        /// <summary>The floor leaf at the place whose feet are not more than RUN_STEP off the feet, or NO_LEAF.</summary>
        public int FloorAt(float x, float z, float feet) {
            for (int n = 0; n < 3; n++) {
                int found = _tree.Find(x: x, y: feet + heightOf(n: n), z: z);
                if (found != Tree.NO_LEAF && _tree.Floor(leaf: found) && System.Math.Abs(_tree.LowUp(leaf: found) - feet) <= RUN_STEP + NEAR) {
                    return found;
                }
            }
            return Tree.NO_LEAF;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when the leaf is one of the first count of joined.</summary>
        static bool has(int[] joined, int count, int leaf) {
            for (int n = 0; n < count; n++) {
                if (joined[n] == leaf) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The height over the feet that the nth point is asked at: 0.125, then -0.125, then 0.375.</summary>
        static float heightOf(int n) {
            switch (n) {
                case 0:
                    return 0.125f;
                case 1:
                    return -0.125f;
                default:
                    return 0.375f;
            }
        }
    }
}
