// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cell tree: a cell of 1 m cut by the faces of the boxes, down to 0.25 m, in a fixed pool
    /// (docs/modio_spec.md 13.1, 13.4 and 13.7; TASK-106). A leaf number is root * 73 + node: node 0 is the
    /// root, 1 to 8 are its children, 9 to 72 are the children of the children (node 9 + 8 * c + d).
    /// A child number c, and d, is across + 2 * up + 4 * ahead, each 0 or 1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Tree {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How high the layer over the top of a box is, that is cut to the edge of the top: the least leaf.</summary>
        const float LAYER = LEAST;

        /// <summary>How many children a cut gives.</summary>
        const int CHILDREN = 8;

        /// <summary>The mark in the tables for a root or a child that is not cut.</summary>
        const int NOT_CUT = -1;

        /// <summary>The parts of a meter and the step of the number of a top.</summary>
        const int KEY_PARTS = 8, KEY_STEP = 1021;

        /// <summary>How wide the body is from its middle (across and ahead), and how high it is: the numbers of 11.1.1.</summary>
        const float BODY_WIDE = 0.15f, BODY_HIGH = 0.8f;

        /// <summary>Two heights nearer than this are taken as the same, when the body and the boxes are asked.</summary>
        const float NEAR = 0.01f;

        /// <summary>How high the RayBox of the body goes over the feet: the number of 11.1.2.</summary>
        const float RAY_HIGH = 0.4675f;

        /// <summary>The bits of the answers that are kept for a leaf (13.60 rule 5).</summary>
        const byte SOLID_KNOWN = 1, SOLID = 2, FLOOR_KNOWN = 4, FLOOR = 8;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A face this near a side of a leaf is taken on the side, and a box must pass a leaf by more than this to cut it.</summary>
        public const float SNAP = 0.05f;

        /// <summary>How many leaf numbers each root has: the root, 8 children and 64 children of the children.</summary>
        public const int NODES_PER_ROOT = 73;

        /// <summary>The number given when no leaf is there.</summary>
        public const int NO_LEAF = -1;

        /// <summary>The least leaf: it is not cut again.</summary>
        public const float LEAST = 0.25f;

        /// <summary>How far in from the edge of the top under it the place to stand at is, at the least.</summary>
        public const float INSET = 0.25f;

        /// <summary>The most leaves that a root cell of 1 m can have: 8 children, each cut into 8.</summary>
        public const int LEAVES_IN_ROOT = 64;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly int _low_across, _low_up, _low_ahead;
        readonly int _count_across, _count_up, _count_ahead;
        readonly int _roots;
        readonly int _most_nodes;

        /// <summary>For each node of the pool: the first of its 8 children in the pool, or NOT_CUT.</summary>
        readonly int[] _first_child;

        /// <summary>For each root: its node in the pool, or NOT_CUT. A root that is not cut has no node.</summary>
        readonly int[] _root_node;

        /// <summary>The boxes, 6 numbers each.</summary>
        readonly float[,] _boxes;

        /// <summary>For each leaf number, the answers of Solid and Floor that were asked (13.60 rule 5): the bits SOLID_KNOWN, SOLID, FLOOR_KNOWN and FLOOR.</summary>
        readonly byte[] _answers;

        /// <summary>The numbers of the boxes with their top at a height, put by isOnTops.</summary>
        readonly int[] _tops;

        int _nodes;
        int _leaves;
        int _off_faces;
        int _box_count;
        bool _full;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes the tree over the roots from low to high (the high end is not in the range), with a pool
        /// of most_nodes, and cuts it by each box. All the memory is made here.
        /// </summary>
        public Tree(float[,] boxes, int low_across, int high_across, int low_up, int high_up, int low_ahead, int high_ahead, int most_nodes) {
            if (high_across <= low_across || high_up <= low_up || high_ahead <= low_ahead) {
                throw new System.ArgumentException("The range of roots is empty.");
            }
            if (most_nodes < 0) {
                throw new System.ArgumentException("The pool is under 0.");
            }
            _low_across = low_across;
            _low_up = low_up;
            _low_ahead = low_ahead;
            _count_across = high_across - low_across;
            _count_up = high_up - low_up;
            _count_ahead = high_ahead - low_ahead;
            _roots = _count_across * _count_up * _count_ahead;
            _most_nodes = most_nodes;
            _first_child = new int[most_nodes];
            for (int n = 0; n < most_nodes; n++) {
                _first_child[n] = NOT_CUT;
            }
            _root_node = new int[_roots];
            for (int n = 0; n < _roots; n++) {
                _root_node[n] = NOT_CUT;
            }
            _leaves = _roots;
            _answers = new byte[LeafRoom];
            _boxes = new float[boxes.GetLength(0), 6];
            _tops = new int[boxes.GetLength(0)];
            for (int at = 0; at < boxes.GetLength(0); at++) {
                for (int number = 0; number < 6; number++) {
                    _boxes[at, number] = boxes[at, number];
                }
            }
            _box_count = boxes.GetLength(0);
            for (int at = 0; at < boxes.GetLength(0); at++) {
                put(x: boxes[at, 0], y: boxes[at, 1], z: boxes[at, 2], size_x: boxes[at, 3], size_y: boxes[at, 4], size_z: boxes[at, 5]);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many nodes of the pool are used.</summary>
        public int Nodes => _nodes;

        /// <summary>How many leaves there are over the whole range: a root that is not cut is one leaf.</summary>
        public int Leaves => _leaves;

        /// <summary>How many faces of the boxes were off the steps (more than SNAP from every step of 0.25).</summary>
        public int OffFaces => _off_faces;

        /// <summary>True when a cut was needed and the pool had no room: the cutting has stopped.</summary>
        public bool Full => _full;

        /// <summary>How many boxes are kept.</summary>
        public int Boxes => _box_count;

        /// <summary>How many leaf numbers there can be: the roots times NODES_PER_ROOT. The arrays of a search have this room.</summary>
        public int LeafRoom => _roots * NODES_PER_ROOT;

        /// <summary>The number of the first root cell across.</summary>
        public int FirstAcross => _low_across;

        /// <summary>How many root cells there are across.</summary>
        public int RootsAcross => _count_across;

        /// <summary>The number of the first root cell up.</summary>
        public int FirstUp => _low_up;

        /// <summary>How many root cells there are up.</summary>
        public int RootsUp => _count_up;

        /// <summary>The number of the first root cell ahead.</summary>
        public int FirstAhead => _low_ahead;

        /// <summary>How many root cells there are ahead.</summary>
        public int RootsAhead => _count_ahead;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Puts the numbers of the leaves of the root cell of 1 m at (across, up, ahead) in leaves, and gives how many
        /// (at most LEAVES_IN_ROOT). A root that is not in the range gives 0. Makes no garbage.
        /// </summary>
        public int LeavesIn(int across, int up, int ahead, int[] leaves) {
            if (across < _low_across || across >= _low_across + _count_across
                || up < _low_up || up >= _low_up + _count_up
                || ahead < _low_ahead || ahead >= _low_ahead + _count_ahead) {
                return 0;
            }
            int root = (((across - _low_across) * _count_up) + (up - _low_up)) * _count_ahead + (ahead - _low_ahead);
            int number = root * NODES_PER_ROOT;
            int node = _root_node[root];
            if (node == NOT_CUT) {
                leaves[0] = number;
                return 1;
            }
            int first = _first_child[node];
            int at = 0;
            for (int child_number = 0; child_number < CHILDREN; child_number++) {
                if (_first_child[first + child_number] == NOT_CUT) {
                    leaves[at++] = number + 1 + child_number;
                    continue;
                }
                for (int second_number = 0; second_number < CHILDREN; second_number++) {
                    leaves[at++] = number + 9 + (CHILDREN * child_number) + second_number;
                }
            }
            return at;
        }

        /// <summary>The number of the cell that the leaf was cut from, or NO_LEAF for the leaf of a root.</summary>
        public int Parent(int leaf) {
            if (leaf < 0 || leaf / NODES_PER_ROOT >= _roots) {
                return NO_LEAF;
            }
            int root_number = (leaf / NODES_PER_ROOT) * NODES_PER_ROOT;
            int node = leaf - root_number;
            if (node == 0) {
                return NO_LEAF;
            }
            return node <= CHILDREN ? root_number : root_number + 1 + ((node - 9) / CHILDREN);
        }

        /// <summary>The leaf at a point (the low side of a leaf is in it, the high side is not), or NO_LEAF.</summary>
        public int Find(float x, float y, float z) {
            if (!(x >= _low_across && x < _low_across + _count_across)) {
                return NO_LEAF;
            }
            if (!(y >= _low_up && y < _low_up + _count_up)) {
                return NO_LEAF;
            }
            if (!(z >= _low_ahead && z < _low_ahead + _count_ahead)) {
                return NO_LEAF;
            }
            int i = (int)System.Math.Floor(x);
            int k = (int)System.Math.Floor(y);
            int j = (int)System.Math.Floor(z);
            int root = (((i - _low_across) * _count_up) + (k - _low_up)) * _count_ahead + (j - _low_ahead);
            int number = root * NODES_PER_ROOT;
            int node = _root_node[root];
            if (node == NOT_CUT) {
                return number;
            }
            float inside_x = x - i, inside_y = y - k, inside_z = z - j;
            int child_number = (inside_x >= 0.5f ? 1 : 0) + (inside_y >= 0.5f ? 2 : 0) + (inside_z >= 0.5f ? 4 : 0);
            int child = _first_child[node] + child_number;
            if (_first_child[child] == NOT_CUT) {
                return number + 1 + child_number;
            }
            inside_x -= (child_number & 1) * 0.5f;
            inside_y -= ((child_number >> 1) & 1) * 0.5f;
            inside_z -= ((child_number >> 2) & 1) * 0.5f;
            int second_number = (inside_x >= LEAST ? 1 : 0) + (inside_y >= LEAST ? 2 : 0) + (inside_z >= LEAST ? 4 : 0);
            return number + 9 + (CHILDREN * child_number) + second_number;
        }

        /// <summary>True when the number is a leaf of the tree now.</summary>
        public bool IsLeaf(int leaf) {
            if (leaf < 0) {
                return false;
            }
            int root = leaf / NODES_PER_ROOT;
            if (root >= _roots) {
                return false;
            }
            int node = leaf - (root * NODES_PER_ROOT);
            int at = _root_node[root];
            if (at == NOT_CUT) {
                return node == 0;
            }
            if (node == 0) {
                return false;
            }
            int first = _first_child[at];
            if (node <= CHILDREN) {
                return _first_child[first + node - 1] == NOT_CUT;
            }
            return _first_child[first + ((node - 9) / CHILDREN)] != NOT_CUT;
        }

        /// <summary>True when the leaf is solid: the middle of it is in a box (13.2).</summary>
        public bool Solid(int leaf) {
            if (leaf < 0 || leaf >= _answers.Length) {
                return false;
            }
            if ((_answers[leaf] & SOLID_KNOWN) == 0) {
                _answers[leaf] |= isInBox(leaf: leaf) ? (byte)(SOLID_KNOWN | SOLID) : SOLID_KNOWN;
            }
            return (_answers[leaf] & SOLID) != 0;
        }

        /// <summary>
        /// True when the body can stand in the leaf (13.2): the leaf is not solid, the area around its
        /// middle is wholly on tops at the bottom of the leaf, and the body there meets no box. Gives the
        /// place (the middle of the leaf across and ahead); the feet are at the bottom of the leaf.
        /// </summary>
        public bool Stand(int leaf, out float x, out float z) {
            x = 0f;
            z = 0f;
            if (!IsLeaf(leaf: leaf)) {
                return false;
            }
            Middle(leaf: leaf, x: out x, z: out z);
            if ((_answers[leaf] & FLOOR_KNOWN) == 0) {
                _answers[leaf] |= isFloor(leaf: leaf, x: x, z: z) ? (byte)(FLOOR_KNOWN | FLOOR) : FLOOR_KNOWN;
            }
            return (_answers[leaf] & FLOOR) != 0;
        }

        /// <summary>The middle of a leaf across and ahead, from its number alone: where the body stands when the leaf is a floor leaf.</summary>
        public void Middle(int leaf, out float x, out float z) {
            float half = Size(leaf: leaf) / 2f;
            x = LowAcross(leaf: leaf) + half;
            z = LowAhead(leaf: leaf) + half;
        }

        /// <summary>The sides of a box that is kept, across and ahead (docs/modio_spec.md 13.28).</summary>
        public void Sides(int box, out float low_x, out float high_x, out float low_z, out float high_z) {
            low_x = _boxes[box, 0] - (_boxes[box, 3] / 2f);
            high_x = _boxes[box, 0] + (_boxes[box, 3] / 2f);
            low_z = _boxes[box, 2] - (_boxes[box, 5] / 2f);
            high_z = _boxes[box, 2] + (_boxes[box, 5] / 2f);
        }

        /// <summary>True when the floor leaf is on the top of a box that is no more than the size given across and ahead (docs/modio_spec.md 13.58).</summary>
        public bool SmallTop(int leaf, float most) {
            int box = boxUnder(leaf: leaf);
            return box >= 0 && SmallBox(box: box, most: most);
        }

        /// <summary>True when the place is over the top of a box, and that top is at the height given (docs/modio_spec.md 13.59).</summary>
        public bool OverTop(float x, float z, float top) {
            return boxAt(x: x, z: z, feet: top) >= 0;
        }

        /// <summary>True when the box is no more than the size given across and ahead (docs/modio_spec.md 13.58).</summary>
        public bool SmallBox(int box, float most) {
            return _boxes[box, 3] <= most + SNAP && _boxes[box, 5] <= most + SNAP;
        }

        /// <summary>The height of the top of the box.</summary>
        public float TopOf(int box) {
            return _boxes[box, 1] + _boxes[box, 4];
        }

        /// <summary>The number of the top of the box, as TopKey gives it for a leaf on it.</summary>
        public int BoxKey(int box) {
            return keyOf(box: box, feet: TopOf(box: box));
        }

        /// <summary>
        /// A number for the top that a floor leaf is on, made from the place of the box, so that it is the same in every tree that
        /// holds the box; 0 when the leaf is on no top (docs/modio_spec.md 13.27).
        /// </summary>
        public int TopKey(int leaf) {
            int box = boxUnder(leaf: leaf);
            return box < 0 ? 0 : keyOf(box: box, feet: LowUp(leaf: leaf));
        }

        /// <summary>True when the body can stand in the leaf: the same as Stand, with no place given.</summary>
        public bool Floor(int leaf) {
            return Stand(leaf: leaf, x: out _, z: out _);
        }

        /// <summary>
        /// True when the RayBox of a body with its feet at a height goes into one box, over the point, that has the
        /// top given (11.1.2 and 13.3): the bottom of the box is under the feet and the RayBox, and the point is over it.
        /// </summary>
        public bool RayReaches(float x, float z, float feet, float top) {
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1];
                float high = bottom + _boxes[n, 4];
                if (System.Math.Abs(high - top) <= NEAR && bottom < feet + RAY_HIGH - NEAR
                    && System.Math.Abs(x - _boxes[n, 0]) <= (_boxes[n, 3] / 2f) + NEAR
                    && System.Math.Abs(z - _boxes[n, 2]) <= (_boxes[n, 5] / 2f) + NEAR) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when a box is on the straight line from one place to another (docs/modio_spec.md 13.60 rule 8). A line that only touches a side of a box is not blocked.</summary>
        public bool Blocks(float from_x, float from_y, float from_z, float to_x, float to_y, float to_z) {
            for (int n = 0; n < _box_count; n++) {
                float first = 0f, last = 1f;
                if (cut(from: from_x, to: to_x, low: _boxes[n, 0] - (_boxes[n, 3] / 2f), high: _boxes[n, 0] + (_boxes[n, 3] / 2f), first: ref first, last: ref last)
                    && cut(from: from_y, to: to_y, low: _boxes[n, 1], high: _boxes[n, 1] + _boxes[n, 4], first: ref first, last: ref last)
                    && cut(from: from_z, to: to_z, low: _boxes[n, 2] - (_boxes[n, 5] / 2f), high: _boxes[n, 2] + (_boxes[n, 5] / 2f), first: ref first, last: ref last)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when the body, with its feet at the height, meets no box at the place (x, z): the place is free.</summary>
        public bool Fits(float x, float z, float feet) {
            return !meetsBody(x: x, z: z, feet: feet);
        }

        /// <summary>
        /// Puts in the array the numbers of the boxes that the body may meet at a place in the range, with its feet in the range of
        /// heights, and gives how many; when the array has no room for them all, gives -1.
        /// </summary>
        public int BoxesIn(float low_x, float high_x, float low_feet, float high_feet, float low_z, float high_z, int[] boxes) {
            int count = 0;
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                float half_x = (_boxes[n, 3] / 2f) + BODY_WIDE, half_z = (_boxes[n, 5] / 2f) + BODY_WIDE;
                if (bottom >= high_feet + BODY_HIGH - NEAR || high <= low_feet + SNAP
                    || _boxes[n, 0] - half_x >= high_x || _boxes[n, 0] + half_x <= low_x
                    || _boxes[n, 2] - half_z >= high_z || _boxes[n, 2] + half_z <= low_z) {
                    continue;
                }
                if (count >= boxes.Length) {
                    return -1;
                }
                boxes[count++] = n;
            }
            return count;
        }

        /// <summary>
        /// The highest top, from low to high, of the boxes that the place (x, z) is over; under low when there is none. Only on
        /// such a top a floor is there at such a height.
        /// </summary>
        public float TopUnder(float x, float z, float low, float high) {
            float best = float.NegativeInfinity;
            for (int n = 0; n < _box_count; n++) {
                float top = _boxes[n, 1] + _boxes[n, 4];
                if (top > best && top >= low && top <= high
                    && System.Math.Abs(x - _boxes[n, 0]) <= (_boxes[n, 3] / 2f) + NEAR
                    && System.Math.Abs(z - _boxes[n, 2]) <= (_boxes[n, 5] / 2f) + NEAR) {
                    best = top;
                }
            }
            return best;
        }

        /// <summary>True when the body, with its feet at the height, meets none of these boxes at the place (x, z).</summary>
        public bool FitsAmong(float x, float z, float feet, int[] boxes, int count) {
            for (int at = 0; at < count; at++) {
                int n = boxes[at];
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                if (bottom < feet + BODY_HIGH - NEAR && high > feet + SNAP
                    && System.Math.Abs(x - _boxes[n, 0]) < (_boxes[n, 3] / 2f) + BODY_WIDE
                    && System.Math.Abs(z - _boxes[n, 2]) < (_boxes[n, 5] / 2f) + BODY_WIDE) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>The size of a leaf, from its number alone: 1, 0.5 or 0.25.</summary>
        public float Size(int leaf) {
            if (leaf < 0) {
                return 0f;
            }
            int node = leaf % NODES_PER_ROOT;
            if (node == 0) {
                return 1f;
            }
            return node <= CHILDREN ? 0.5f : LEAST;
        }

        /// <summary>The low side of a leaf across, from its number alone.</summary>
        public float LowAcross(int leaf) {
            int root = leaf / NODES_PER_ROOT;
            return _low_across + (root / (_count_up * _count_ahead)) + part(node: leaf - (root * NODES_PER_ROOT), shift: 0);
        }

        /// <summary>The low side of a leaf up, from its number alone.</summary>
        public float LowUp(int leaf) {
            int root = leaf / NODES_PER_ROOT;
            return _low_up + ((root / _count_ahead) % _count_up) + part(node: leaf - (root * NODES_PER_ROOT), shift: 1);
        }

        /// <summary>The low side of a leaf ahead, from its number alone.</summary>
        public float LowAhead(int leaf) {
            int root = leaf / NODES_PER_ROOT;
            return _low_ahead + (root % _count_ahead) + part(node: leaf - (root * NODES_PER_ROOT), shift: 2);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Cuts the part of a line that is still in a box, from first to last (0 is the start and 1 the end), by the range of the box on one axis.
        /// False when nothing is left.
        /// </summary>
        static bool cut(float from, float to, float low, float high, ref float first, ref float last) {
            float way = to - from;
            if (way == 0f) {
                return from > low && from < high;
            }
            float one = (low - from) / way, other = (high - from) / way;
            first = System.Math.Max(first, System.Math.Min(one, other));
            last = System.Math.Min(last, System.Math.Max(one, other));
            return first < last;
        }

        /// <summary>How far a node is from the low side of its root, on one way (shift 0 across, 1 up, 2 ahead).</summary>
        static float part(int node, int shift) {
            if (node == 0) {
                return 0f;
            }
            if (node <= CHILDREN) {
                return (((node - 1) >> shift) & 1) * 0.5f;
            }
            int inner = node - 9;
            return ((((inner / CHILDREN) >> shift) & 1) * 0.5f) + ((((inner % CHILDREN) >> shift) & 1) * LEAST);
        }

        /// <summary>True when a face is in a leaf by more than SNAP from each side.</summary>
        static bool inside(float face, float low, float size) {
            return face > low + SNAP && face < low + size - SNAP;
        }

        /// <summary>True when a leaf is to be cut by a box: the box passes it by more than SNAP each way, and a face is inside it (with sides_only, a face across or ahead).</summary>
        static bool meets(float low_x, float low_y, float low_z, float size, float box_low_x, float box_high_x, float box_low_y, float box_high_y, float box_low_z, float box_high_z, bool sides_only) {
            if (System.Math.Min(box_high_x, low_x + size) - System.Math.Max(box_low_x, low_x) <= SNAP) {
                return false;
            }
            if (System.Math.Min(box_high_y, low_y + size) - System.Math.Max(box_low_y, low_y) <= SNAP) {
                return false;
            }
            if (System.Math.Min(box_high_z, low_z + size) - System.Math.Max(box_low_z, low_z) <= SNAP) {
                return false;
            }
            return inside(face: box_low_x, low: low_x, size: size) || inside(face: box_high_x, low: low_x, size: size)
                || (!sides_only && (inside(face: box_low_y, low: low_y, size: size) || inside(face: box_high_y, low: low_y, size: size)))
                || inside(face: box_low_z, low: low_z, size: size) || inside(face: box_high_z, low: low_z, size: size);
        }

        /// <summary>True when the point is from the low side of a span and not to its high side.</summary>
        static bool isIn(float point, float low, float size) {
            return point >= low && point < low + size;
        }

        /// <summary>1 when a face is off the steps, else 0.</summary>
        static int off(float face) {
            return BoxSteps.Class(value: face, allowed: SNAP) == BoxSteps.OFF ? 1 : 0;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>True when the body can stand in the middle of the leaf: what Stand keeps.</summary>
        bool isFloor(int leaf, float x, float z) {
            float size = Size(leaf: leaf);
            if (Solid(leaf: leaf)) {
                return false;
            }
            float feet = LowUp(leaf: leaf);
            if (!isOnTops(x: x, z: z, half: System.Math.Max(size / 2f, INSET), feet: feet)) {
                // A top that is less than 0.5 m across has no inset: the body stands in the middle of it (docs/modio_spec.md 13.38.10).
                if (size / 2f >= INSET || !isSmallTop(x: x, z: z, feet: feet) || !isOnTops(x: x, z: z, half: size / 2f, feet: feet)) {
                    return false;
                }
            }
            return !meetsBody(x: x, z: z, feet: feet);
        }

        /// <summary>True when the middle of the leaf is in a box: what Solid keeps.</summary>
        bool isInBox(int leaf) {
            if (!IsLeaf(leaf: leaf)) {
                return false;
            }
            float half = Size(leaf: leaf) / 2f;
            float middle_x = LowAcross(leaf: leaf) + half, middle_y = LowUp(leaf: leaf) + half, middle_z = LowAhead(leaf: leaf) + half;
            for (int n = 0; n < _box_count; n++) {
                if (isIn(point: middle_x, low: _boxes[n, 0] - (_boxes[n, 3] / 2f), size: _boxes[n, 3])
                    && isIn(point: middle_y, low: _boxes[n, 1], size: _boxes[n, 4])
                    && isIn(point: middle_z, low: _boxes[n, 2] - (_boxes[n, 5] / 2f), size: _boxes[n, 5])) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The number of the box whose top the floor leaf is on, or -1.</summary>
        int boxUnder(int leaf) {
            return leaf < 0 || !Stand(leaf: leaf, x: out float x, z: out float z) ? -1 : boxAt(x: x, z: z, feet: LowUp(leaf: leaf));
        }

        /// <summary>The number of the box whose top is at the height of the feet and is under the place, or -1.</summary>
        int boxAt(float x, float z, float feet) {
            for (int n = 0; n < _box_count; n++) {
                if (System.Math.Abs(_boxes[n, 1] + _boxes[n, 4] - feet) <= SNAP
                    && System.Math.Abs(x - _boxes[n, 0]) <= _boxes[n, 3] / 2f && System.Math.Abs(z - _boxes[n, 2]) <= _boxes[n, 5] / 2f) {
                    return n;
                }
            }
            return -1;
        }

        /// <summary>The number of the top of the box at the height given.</summary>
        int keyOf(int box, float feet) {
            int across = (int)System.Math.Round(_boxes[box, 0] * KEY_PARTS);
            int up = (int)System.Math.Round(feet * KEY_PARTS);
            int ahead = (int)System.Math.Round(_boxes[box, 2] * KEY_PARTS);
            return (((across * KEY_STEP) + up) * KEY_STEP) + ahead + 1;
        }

        /// <summary>
        /// True when the area around the place, half wide each way, is wholly on tops at the height of the feet:
        /// the middle of each cell of 0.25 that the area touches by more than SNAP is on the top of a box.
        /// </summary>
        bool isOnTops(float x, float z, float half, float feet) {
            int first_across = (int)System.Math.Floor((x - half + SNAP) / LEAST);
            int last_across = (int)System.Math.Ceiling((x + half - SNAP) / LEAST) - 1;
            int first_ahead = (int)System.Math.Floor((z - half + SNAP) / LEAST);
            int last_ahead = (int)System.Math.Ceiling((z + half - SNAP) / LEAST) - 1;
            int tops = 0;
            for (int n = 0; n < _box_count; n++) {
                if (System.Math.Abs(_boxes[n, 1] + _boxes[n, 4] - feet) <= SNAP) {
                    _tops[tops++] = n;
                }
            }
            if (tops == 0) {
                return false;
            }
            for (int across = first_across; across <= last_across; across++) {
                for (int ahead = first_ahead; ahead <= last_ahead; ahead++) {
                    if (!isTopOf(x: (across + 0.5f) * LEAST, z: (ahead + 0.5f) * LEAST, tops: tops)) {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>True when a box with its top at the height of the feet (within SNAP) holds the point across and ahead.</summary>
        bool isTopAt(float x, float z, float feet) {
            for (int n = 0; n < _box_count; n++) {
                if (System.Math.Abs(_boxes[n, 1] + _boxes[n, 4] - feet) <= SNAP
                    && isIn(point: x, low: _boxes[n, 0] - (_boxes[n, 3] / 2f), size: _boxes[n, 3])
                    && isIn(point: z, low: _boxes[n, 2] - (_boxes[n, 5] / 2f), size: _boxes[n, 5])) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when the top at the place is less than 0.5 m across, across or ahead: the next cells of 0.25 m on both sides of the place are no top.</summary>
        bool isSmallTop(float x, float z, float feet) {
            return (!isTopAt(x: x - LEAST, z: z, feet: feet) && !isTopAt(x: x + LEAST, z: z, feet: feet))
                || (!isTopAt(x: x, z: z - LEAST, feet: feet) && !isTopAt(x: x, z: z + LEAST, feet: feet));
        }

        /// <summary>True when one of the first tops boxes of _tops holds the point across and ahead.</summary>
        bool isTopOf(float x, float z, int tops) {
            for (int t = 0; t < tops; t++) {
                int n = _tops[t];
                if (isIn(point: x, low: _boxes[n, 0] - (_boxes[n, 3] / 2f), size: _boxes[n, 3])
                    && isIn(point: z, low: _boxes[n, 2] - (_boxes[n, 5] / 2f), size: _boxes[n, 5])) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// True when the body at the place, with its feet at the height, meets a box: the box is within the width
        /// of the body across and ahead, its bottom is under the head, and its top is over the feet (11.1.1). A top
        /// within SNAP of the feet is the floor, and is not met: the feet are at the bottom of the leaf, and
        /// the top may be a little over it.
        /// </summary>
        bool meetsBody(float x, float z, float feet) {
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                if (bottom < feet + BODY_HIGH - NEAR && high > feet + SNAP
                    && System.Math.Abs(x - _boxes[n, 0]) < (_boxes[n, 3] / 2f) + BODY_WIDE
                    && System.Math.Abs(z - _boxes[n, 2]) < (_boxes[n, 5] / 2f) + BODY_WIDE) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Puts a box in: cuts the leaves that it cuts, and then the leaves over its top, so that they are cut to the edge of the top
        /// (docs/modio_spec.md 13.38.10). Gives how many were cut. Makes no garbage.
        /// </summary>
        int put(float x, float y, float z, float size_x, float size_y, float size_z) {
            int cuts = cut(x: x, y: y, z: z, size_x: size_x, size_y: size_y, size_z: size_z, sides_only: false);
            return cuts + cut(x: x, y: y + size_y, z: z, size_x: size_x, size_y: LAYER, size_z: size_z, sides_only: true);
        }

        /// <summary>
        /// Cuts the leaves a box cuts. With sides_only the faces up and down of the box do not cut (the layer over a top), and its faces
        /// are not counted as off the steps again. Gives how many were cut. Makes no garbage.
        /// </summary>
        int cut(float x, float y, float z, float size_x, float size_y, float size_z, bool sides_only) {
            float box_low_x = x - (size_x / 2f), box_high_x = x + (size_x / 2f);
            float box_low_y = y, box_high_y = y + size_y;
            float box_low_z = z - (size_z / 2f), box_high_z = z + (size_z / 2f);
            if (!sides_only) {
                _off_faces += off(face: box_low_x) + off(face: box_high_x) + off(face: box_low_y) + off(face: box_high_y) + off(face: box_low_z) + off(face: box_high_z);
            }
            int cut = 0;
            if (_full) {
                return cut;
            }
            int first_i = System.Math.Max(_low_across, (int)System.Math.Floor(box_low_x));
            int last_i = System.Math.Min(_low_across + _count_across - 1, (int)System.Math.Ceiling(box_high_x) - 1);
            int first_k = System.Math.Max(_low_up, (int)System.Math.Floor(box_low_y));
            int last_k = System.Math.Min(_low_up + _count_up - 1, (int)System.Math.Ceiling(box_high_y) - 1);
            int first_j = System.Math.Max(_low_ahead, (int)System.Math.Floor(box_low_z));
            int last_j = System.Math.Min(_low_ahead + _count_ahead - 1, (int)System.Math.Ceiling(box_high_z) - 1);
            for (int i = first_i; i <= last_i; i++) {
                for (int k = first_k; k <= last_k; k++) {
                    for (int j = first_j; j <= last_j; j++) {
                        int root = (((i - _low_across) * _count_up) + (k - _low_up)) * _count_ahead + (j - _low_ahead);
                        int node = _root_node[root];
                        if (node == NOT_CUT) {
                            if (!meets(low_x: i, low_y: k, low_z: j, size: 1f, box_low_x: box_low_x, box_high_x: box_high_x, box_low_y: box_low_y, box_high_y: box_high_y, box_low_z: box_low_z, box_high_z: box_high_z, sides_only: sides_only)) {
                                continue;
                            }
                            if (_nodes + 1 + CHILDREN > _most_nodes) {
                                _full = true;
                                return cut;
                            }
                            node = _nodes;
                            _root_node[root] = node;
                            _first_child[node] = node + 1;
                            _nodes += 1 + CHILDREN;
                            _leaves += CHILDREN - 1;
                            cut++;
                        }
                        int first = _first_child[node];
                        for (int child_number = 0; child_number < CHILDREN; child_number++) {
                            int child = first + child_number;
                            if (_first_child[child] != NOT_CUT) {
                                continue;
                            }
                            float low_x = i + ((child_number & 1) * 0.5f), low_y = k + (((child_number >> 1) & 1) * 0.5f), low_z = j + (((child_number >> 2) & 1) * 0.5f);
                            if (!meets(low_x: low_x, low_y: low_y, low_z: low_z, size: 0.5f, box_low_x: box_low_x, box_high_x: box_high_x, box_low_y: box_low_y, box_high_y: box_high_y, box_low_z: box_low_z, box_high_z: box_high_z, sides_only: sides_only)) {
                                continue;
                            }
                            if (_nodes + CHILDREN > _most_nodes) {
                                _full = true;
                                return cut;
                            }
                            _first_child[child] = _nodes;
                            _nodes += CHILDREN;
                            _leaves += CHILDREN - 1;
                            cut++;
                        }
                    }
                }
            }
            return cut;
        }
    }
}
