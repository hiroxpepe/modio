// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cell tree: a cell of 1 m cut by the faces of the boxes, down to 0.25 m, in a fixed pool
    /// (docs/modio_spec.md 13.1, 13.4 and 13.7; TASK-106). A leaf number is root * 73 + node: node 0 is the
    /// root, 1 to 8 are its children, 9 to 72 are the children of the children (node 9 + 8 * c + d).
    /// A child number c, and d, is across + 2 * up + 4 * ahead, each 0 or 1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CellTree {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The least leaf: it is not cut again.</summary>
        const float LEAST = 0.25f;

        /// <summary>How many children a cut gives.</summary>
        const int CHILDREN = 8;

        /// <summary>The mark in the tables for a root or a child that is not cut.</summary>
        const int NOT_CUT = -1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A face this near a side of a leaf is taken on the side, and a box must pass a leaf by more than this to cut it.</summary>
        public const float SNAP = 0.05f;

        /// <summary>How many leaf numbers each root has: the root, 8 children and 64 children of the children.</summary>
        public const int NODES_PER_ROOT = 73;

        /// <summary>The number given when no leaf is there.</summary>
        public const int NO_LEAF = -1;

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

        int _nodes;
        int _leaves;
        int _off_faces;
        bool _full;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes the tree over the roots from low to high (the high end is not in the range), with a pool
        /// of most_nodes, and learns each box. All the memory is made here.
        /// </summary>
        public CellTree(float[,] boxes, int low_across, int high_across, int low_up, int high_up, int low_ahead, int high_ahead, int most_nodes) {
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
            for (int at = 0; at < boxes.GetLength(0); at++) {
                cut(x: boxes[at, 0], y: boxes[at, 1], z: boxes[at, 2], size_x: boxes[at, 3], size_y: boxes[at, 4], size_z: boxes[at, 5]);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many nodes of the pool are used.</summary>
        public int Nodes => _nodes;

        /// <summary>How many leaves there are over the whole range: a root that is not cut is one leaf.</summary>
        public int Leaves => _leaves;

        /// <summary>How many faces of the boxes learned were off the steps (more than SNAP from every step of 0.25).</summary>
        public int OffFaces => _off_faces;

        /// <summary>True when a cut was needed and the pool had no room: the cutting has stopped.</summary>
        public bool Full => _full;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Learns a box: { middle x, bottom y, middle z, size x, size y, size z }. Cuts the leaves it cuts,
        /// the roots first, in the order of their numbers, then the children. Gives how many leaves were cut.
        /// </summary>
        public int Learn(float[] box) {
            if (box == null || box.Length < 6) {
                throw new System.ArgumentException("A box has 6 numbers.");
            }
            return cut(x: box[0], y: box[1], z: box[2], size_x: box[3], size_y: box[4], size_z: box[5]);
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

        /// <summary>True when a leaf is to be cut by a box: the box passes it by more than SNAP each way, and a face is inside it.</summary>
        static bool meets(float low_x, float low_y, float low_z, float size, float box_low_x, float box_high_x, float box_low_y, float box_high_y, float box_low_z, float box_high_z) {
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
                || inside(face: box_low_y, low: low_y, size: size) || inside(face: box_high_y, low: low_y, size: size)
                || inside(face: box_low_z, low: low_z, size: size) || inside(face: box_high_z, low: low_z, size: size);
        }

        /// <summary>1 when a face is off the steps, else 0.</summary>
        static int off(float face) {
            return BoxSteps.Class(value: face, allowed: SNAP) == BoxSteps.OFF ? 1 : 0;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Cuts the leaves a box cuts. Gives how many were cut. Makes no garbage.</summary>
        int cut(float x, float y, float z, float size_x, float size_y, float size_z) {
            float box_low_x = x - (size_x / 2f), box_high_x = x + (size_x / 2f);
            float box_low_y = y, box_high_y = y + size_y;
            float box_low_z = z - (size_z / 2f), box_high_z = z + (size_z / 2f);
            _off_faces += off(face: box_low_x) + off(face: box_high_x) + off(face: box_low_y) + off(face: box_high_y) + off(face: box_low_z) + off(face: box_high_z);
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
                            if (!meets(low_x: i, low_y: k, low_z: j, size: 1f, box_low_x: box_low_x, box_high_x: box_high_x, box_low_y: box_low_y, box_high_y: box_high_y, box_low_z: box_low_z, box_high_z: box_high_z)) {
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
                            if (!meets(low_x: low_x, low_y: low_y, low_z: low_z, size: 0.5f, box_low_x: box_low_x, box_high_x: box_high_x, box_low_y: box_low_y, box_high_y: box_high_y, box_low_z: box_low_z, box_high_z: box_high_z)) {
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
