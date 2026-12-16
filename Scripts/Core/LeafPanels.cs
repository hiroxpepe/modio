// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The squares of the panels on the true faces of the leaves that the NPC has seen (docs/modio_spec.md 13.5; TASK-112).
    /// A square is on the top of a seen floor leaf, or on the face of a seen solid leaf that is the wall of a climb. No Unity, no garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafPanels {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The step of the points that are looked at along a wall (m): the least leaf.</summary>
        const float STEP = 0.25f;

        /// <summary>How far out of the side of a leaf the leaf of the wall is looked for (m).</summary>
        const float OUT = 0.01f;

        /// <summary>The slack in the test of the first point of a wall leaf (m).</summary>
        const float SLACK = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The numbers of one square: four corners of three numbers each, in a ring.</summary>
        public const int NUMBERS = 12;

        /// <summary>The margin of a square from the sides of its leaf, as a part of the size of the leaf.</summary>
        public const float MARGIN = 0.05f;

        /// <summary>How far a square stands off the face, toward where the body is (m).</summary>
        public const float LIFT = 0.02f;

        /// <summary>How far a square of a leaf in view stands off the face (m), so that the two sets do not fight.</summary>
        public const float VIEW_LIFT = 0.03f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>What the NPC knows and the eye of it.</summary>
        readonly LeafKnown _know;

        /// <summary>The most squares.</summary>
        readonly int _room;

        /// <summary>The ways of the true tree: the climbs of a leaf say which sides are walls.</summary>
        readonly LeafWays _ways;

        /// <summary>The steps of a leaf.</summary>
        readonly LeafStep[] _steps = new LeafStep[LeafWays.MOST_STEPS];

        /// <summary>The costs of those steps.</summary>
        readonly float[] _costs = new float[LeafWays.MOST_STEPS];

        /// <summary>The leaves of a root cell.</summary>
        readonly int[] _scan = new int[CellTree.LEAVES_IN_ROOT];

        /// <summary>True for a square that is on a leaf that is in view now.</summary>
        readonly bool[] _view;

        /// <summary>True for a side of the leaf that has been made already (+x, -x, +z, -z).</summary>
        readonly bool[] _made = new bool[4];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the room for the most squares given.</summary>
        public LeafPanels(LeafKnown know, int room) {
            _know = know;
            _room = room;
            Corners = new float[room * NUMBERS];
            _view = new bool[room];
            _ways = new LeafWays(tree: know.Truth, joins: new CellJoins(tree: know.Truth));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many squares there are.</summary>
        public int Count { get; private set; }

        /// <summary>The corners of the squares: 12 numbers for each square.</summary>
        public float[] Corners { get; }

        /// <summary>True when there was no room for a square.</summary>
        public bool Full { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the square is on a leaf that is in view now.</summary>
        public bool InView(int square) {
            return square >= 0 && square < Count && _view[square];
        }

        /// <summary>Makes the squares again from the flags of the eye.</summary>
        public void Build() {
            Count = 0;
            Full = false;
            CellTree tree = _know.Truth;
            for (int across = tree.FirstAcross; across < tree.FirstAcross + tree.RootsAcross; across++) {
                for (int up = tree.FirstUp; up < tree.FirstUp + tree.RootsUp; up++) {
                    for (int ahead = tree.FirstAhead; ahead < tree.FirstAhead + tree.RootsAhead; ahead++) {
                        int many = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: _scan);
                        for (int at = 0; at < many; at++) {
                            int leaf = _scan[at];
                            if (_know.Seen.IsSeen(leaf: leaf) && tree.Floor(leaf: leaf)) {
                                top(leaf: leaf);
                                walls(leaf: leaf);
                            }
                        }
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Makes the square on the top of a floor leaf.</summary>
        void top(int leaf) {
            CellTree tree = _know.Truth;
            float size = tree.Size(leaf: leaf);
            float margin = MARGIN * size;
            bool in_view = _know.Seen.IsInView(leaf: leaf);
            float y = tree.LowUp(leaf: leaf) + (in_view ? VIEW_LIFT : LIFT);
            float x0 = tree.LowAcross(leaf: leaf) + margin, x1 = tree.LowAcross(leaf: leaf) + size - margin;
            float z0 = tree.LowAhead(leaf: leaf) + margin, z1 = tree.LowAhead(leaf: leaf) + size - margin;
            int at = next(in_view: in_view);
            if (at < 0) {
                return;
            }
            corner(at: at, n: 0, x: x0, y: y, z: z0);
            corner(at: at, n: 1, x: x0, y: y, z: z1);
            corner(at: at, n: 2, x: x1, y: y, z: z1);
            corner(at: at, n: 3, x: x1, y: y, z: z0);
        }

        /// <summary>Makes the squares on the walls of the climbs of a floor leaf, one side once.</summary>
        void walls(int leaf) {
            CellTree tree = _know.Truth;
            if (!tree.Stand(leaf: leaf, x: out float from_x, z: out float from_z)) {
                return;
            }
            int many = _ways.Steps(leaf: leaf, steps: _steps, costs: _costs);
            for (int side = 0; side < _made.Length; side++) {
                _made[side] = false;
            }
            for (int at = 0; at < many; at++) {
                if (_steps[at].Move != CellMove.Climb || !tree.Stand(leaf: _steps[at].Leaf, x: out float to_x, z: out float to_z)) {
                    continue;
                }
                float across = to_x - from_x, ahead = to_z - from_z;
                int side = System.Math.Abs(across) >= System.Math.Abs(ahead) ? (across > 0f ? 0 : 1) : (ahead > 0f ? 2 : 3);
                if (!_made[side]) {
                    _made[side] = true;
                    wall(leaf: leaf, side: side, high: tree.LowUp(leaf: _steps[at].Leaf));
                }
            }
        }

        /// <summary>Makes a square on each seen solid leaf that is next to the side of the floor leaf, from its height up to the height given.</summary>
        void wall(int leaf, int side, float high) {
            CellTree tree = _know.Truth;
            bool on_across = side < 2;
            float size = tree.Size(leaf: leaf);
            float low_up = tree.LowUp(leaf: leaf);
            float plane = on_across ? tree.LowAcross(leaf: leaf) + (side == 0 ? size : 0f) : tree.LowAhead(leaf: leaf) + (side == 2 ? size : 0f);
            float toward = (side == 0 || side == 2) ? 1f : -1f;
            float low_along = on_across ? tree.LowAhead(leaf: leaf) : tree.LowAcross(leaf: leaf);
            float high_along = low_along + size;
            for (float along = low_along + (STEP / 2f); along < high_along; along += STEP) {
                for (float y = low_up + (STEP / 2f); y < high; y += STEP) {
                    float out_to = plane + (toward * OUT);
                    int wall_leaf = on_across ? tree.Find(x: out_to, y: y, z: along) : tree.Find(x: along, y: y, z: out_to);
                    if (wall_leaf == CellTree.NO_LEAF || !tree.Solid(leaf: wall_leaf) || !_know.Seen.IsSeen(leaf: wall_leaf)) {
                        continue;
                    }
                    float wall_size = tree.Size(leaf: wall_leaf);
                    float wall_low = on_across ? tree.LowAhead(leaf: wall_leaf) : tree.LowAcross(leaf: wall_leaf);
                    float along_low = System.Math.Max(wall_low, low_along);
                    float up_low = System.Math.Max(tree.LowUp(leaf: wall_leaf), low_up);
                    if (along >= along_low + STEP - SLACK || y >= up_low + STEP - SLACK) {
                        continue;
                    }
                    float along_high = System.Math.Min(wall_low + wall_size, high_along);
                    float up_high = System.Math.Min(tree.LowUp(leaf: wall_leaf) + wall_size, high);
                    float margin = MARGIN * wall_size;
                    bool in_view = _know.Seen.IsInView(leaf: wall_leaf);
                    int at = next(in_view: in_view);
                    if (at < 0) {
                        return;
                    }
                    float stand = plane - (toward * (in_view ? VIEW_LIFT : LIFT));
                    float start = along_low + margin, end = along_high - margin, y0 = up_low + margin, y1 = up_high - margin;
                    if (on_across) {
                        corner(at: at, n: 0, x: stand, y: y0, z: start);
                        corner(at: at, n: 1, x: stand, y: y0, z: end);
                        corner(at: at, n: 2, x: stand, y: y1, z: end);
                        corner(at: at, n: 3, x: stand, y: y1, z: start);
                    } else {
                        corner(at: at, n: 0, x: start, y: y0, z: stand);
                        corner(at: at, n: 1, x: end, y: y0, z: stand);
                        corner(at: at, n: 2, x: end, y: y1, z: stand);
                        corner(at: at, n: 3, x: start, y: y1, z: stand);
                    }
                }
            }
        }

        /// <summary>Takes the next square and says if it is in view; gives -1 and sets Full when there is no room.</summary>
        int next(bool in_view) {
            if (Count >= _room) {
                Full = true;
                return -1;
            }
            _view[Count] = in_view;
            return Count++;
        }

        /// <summary>Puts a corner of a square.</summary>
        void corner(int at, int n, float x, float y, float z) {
            int to = (at * NUMBERS) + (n * 3);
            Corners[to] = x;
            Corners[to + 1] = y;
            Corners[to + 2] = z;
        }
    }
}
