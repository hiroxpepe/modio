// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cells of the planes of a world of boxes, for a trial (not in the spec yet): the tops that touch at the same height are
    /// one plane, a box that stands on a plane is a hole in it, and a plane is cut into squares of 1 m from its middle (13.14), with
    /// a ring of 0.25 m at its edge, and the squares cut to 0.5 m and 0.25 m where the edge of a hole goes through them. The cells are made once,
    /// in the constructor; nothing is made after that.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlaneCells {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The gap that is taken to be no gap, and the height that is taken to be one height (as in 12.2).</summary>
        const float SNAP = 0.05f;

        /// <summary>A part of a cell that a point stands for: the smallest cell.</summary>
        const float STEP = 0.25f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most cells that are kept.</summary>
        public const int ROOM = 8192;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The low corner and the side of each cell, the height of its top, and the plane it is in.</summary>
        readonly float[] _x, _z, _size, _top;

        /// <summary>The plane that each cell is in.</summary>
        readonly int[] _plane;

        /// <summary>The low edges across and ahead, the high edges across and ahead, the low edge up and the top of each box.</summary>
        readonly float[] _low_x, _high_x, _low_z, _high_z, _low_y, _top_y;

        /// <summary>The box that is the head of the plane that each box is in.</summary>
        readonly int[] _head;

        /// <summary>The cells that are kept, and the planes that were found.</summary>
        int _count, _planes;

        /// <summary>True when the room was not enough.</summary>
        bool _full;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the cells from the boxes, each row of which is the middle across, the low edge, the middle ahead, and the three sizes.</summary>
        public PlaneCells(float[,] boxes, int room = ROOM) {
            _x = new float[room];
            _z = new float[room];
            _size = new float[room];
            _top = new float[room];
            _plane = new int[room];
            int total = boxes.GetLength(0);
            _low_x = new float[total];
            _high_x = new float[total];
            _low_z = new float[total];
            _high_z = new float[total];
            _low_y = new float[total];
            _top_y = new float[total];
            _head = new int[total];
            for (int i = 0; i < total; i++) {
                _low_x[i] = onStep(value: boxes[i, 0] - boxes[i, 3] / 2f);
                _high_x[i] = onStep(value: boxes[i, 0] + boxes[i, 3] / 2f);
                _low_z[i] = onStep(value: boxes[i, 2] - boxes[i, 5] / 2f);
                _high_z[i] = onStep(value: boxes[i, 2] + boxes[i, 5] / 2f);
                _low_y[i] = onStep(value: boxes[i, 1]);
                _top_y[i] = onStep(value: boxes[i, 1] + boxes[i, 4]);
                _head[i] = i;
            }
            for (int i = 0; i < total; i++) {
                for (int k = i + 1; k < total; k++) {
                    if (Math.Abs(_top_y[i] - _top_y[k]) <= SNAP && touch(first: i, second: k)) {
                        _head[headOf(box: i)] = headOf(box: k);
                    }
                }
            }
            for (int i = 0; i < total; i++) {
                if (headOf(box: i) == i) {
                    cutPlane(head: i);
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The cells that are kept.</summary>
        public int Count => _count;

        /// <summary>The planes that were found.</summary>
        public int Planes => _planes;

        /// <summary>True when the room was not enough and some cells were left out.</summary>
        public bool Full => _full;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The low edge across of a cell.</summary>
        public float X(int cell) => _x[cell];

        /// <summary>The low edge ahead of a cell.</summary>
        public float Z(int cell) => _z[cell];

        /// <summary>The side of a cell: 1, 0.5 or 0.25 m.</summary>
        public float Size(int cell) => _size[cell];

        /// <summary>The height of the top that a cell is on.</summary>
        public float Top(int cell) => _top[cell];

        /// <summary>The number of the plane that a cell is in.</summary>
        public int Plane(int cell) => _plane[cell];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A number taken to the nearest step of 0.25.
        static float onStep(float value) {
            return (float)(Math.Round(value * 4.0) / 4.0);
        }

        // The side of the big cells (13.16): 1 m when both lengths have a whole metre, and 0.5 m when one of them is under 1 m.
        static float bigOf(float first, float second) {
            return first > 1f - 0.001f && second > 1f - 0.001f ? 1f : 0.5f;
        }

        // The number of big cells that a length holds.
        static int wholeOf(float length, float big) {
            return (int)Math.Floor(length / big + 0.001f);
        }

        // The part of the rest of a side that is put at the low end: half of it, taken down to a step of 0.25.
        static float lowRest(float rest) {
            return (float)(Math.Floor(rest / 2f / STEP + 0.001f) * STEP);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The box that is the head of the plane of a box.
        int headOf(int box) {
            while (_head[box] != box) {
                _head[box] = _head[_head[box]];
                box = _head[box];
            }
            return box;
        }

        // True when the tops of two boxes touch or cross in the plan.
        bool touch(int first, int second) {
            float gap_x = Math.Max(_low_x[first] - _high_x[second], _low_x[second] - _high_x[first]);
            float gap_z = Math.Max(_low_z[first] - _high_z[second], _low_z[second] - _high_z[first]);
            float over_x = Math.Min(_high_x[first], _high_x[second]) - Math.Max(_low_x[first], _low_x[second]);
            float over_z = Math.Min(_high_z[first], _high_z[second]) - Math.Max(_low_z[first], _low_z[second]);
            return (gap_x <= SNAP && over_z > SNAP) || (gap_z <= SNAP && over_x > SNAP);
        }

        // Cuts the plane that has the box as its head into cells from its middle (13.14): the whole metres of each side are cells
        // of 1 m, the rest of the side is split at the two ends, and what is at the ends is cut to squares of 0.25 m.
        void cutPlane(int head) {
            float low_x = float.MaxValue, low_z = float.MaxValue, high_x = float.MinValue, high_z = float.MinValue;
            for (int i = 0; i < _head.Length; i++) {
                if (headOf(box: i) != head) {
                    continue;
                }
                low_x = Math.Min(low_x, _low_x[i]);
                low_z = Math.Min(low_z, _low_z[i]);
                high_x = Math.Max(high_x, _high_x[i]);
                high_z = Math.Max(high_z, _high_z[i]);
            }
            int plane = _planes++;
            float big = bigOf(first: high_x - low_x, second: high_z - low_z);
            int whole_x = wholeOf(length: high_x - low_x, big: big);
            int whole_z = wholeOf(length: high_z - low_z, big: big);
            float start_x = low_x + lowRest(rest: high_x - low_x - whole_x * big);
            float start_z = low_z + lowRest(rest: high_z - low_z - whole_z * big);
            for (int i = 0; i < whole_x; i++) {
                for (int k = 0; k < whole_z; k++) {
                    cutCell(x: start_x + i * big, z: start_z + k * big, size: big, head: head, plane: plane);
                }
            }
            int units_x = (int)Math.Round((high_x - low_x) / STEP);
            int units_z = (int)Math.Round((high_z - low_z) / STEP);
            for (int i = 0; i < units_x; i++) {
                for (int k = 0; k < units_z; k++) {
                    float x = low_x + i * STEP;
                    float z = low_z + k * STEP;
                    if (x > start_x - SNAP && x < start_x + whole_x * big - SNAP && z > start_z - SNAP && z < start_z + whole_z * big - SNAP) {
                        continue;
                    }
                    cutCell(x: x, z: z, size: STEP, head: head, plane: plane);
                }
            }
        }

        // Keeps a square if it is all in the plane, leaves it if none of it is, and cuts it in four if only a part of it is.
        void cutCell(float x, float z, float size, int head, int plane) {
            int unit = (int)Math.Round(size / STEP);
            int inside = 0;
            for (int i = 0; i < unit; i++) {
                for (int k = 0; k < unit; k++) {
                    if (isFree(x: x + (i + 0.5f) * STEP, z: z + (k + 0.5f) * STEP, head: head)) {
                        inside++;
                    }
                }
            }
            if (inside == 0) {
                return;
            }
            if (inside == unit * unit || unit == 1) {
                keep(x: x, z: z, size: size, head: head, plane: plane);
                return;
            }
            float half = size / 2f;
            cutCell(x: x, z: z, size: half, head: head, plane: plane);
            cutCell(x: x + half, z: z, size: half, head: head, plane: plane);
            cutCell(x: x, z: z + half, size: half, head: head, plane: plane);
            cutCell(x: x + half, z: z + half, size: half, head: head, plane: plane);
        }

        // True when a point is on the plane that has the box as its head, and no box stands on the plane at that point.
        bool isFree(float x, float z, int head) {
            float top = _top_y[head];
            bool on_plane = false;
            for (int i = 0; i < _head.Length; i++) {
                if (x < _low_x[i] || x >= _high_x[i] || z < _low_z[i] || z >= _high_z[i]) {
                    continue;
                }
                if (headOf(box: i) == head) {
                    on_plane = true;
                } else if (_top_y[i] > top + SNAP && _low_y[i] < top + SNAP) {
                    return false;
                }
            }
            return on_plane;
        }

        // Keeps a cell, or says that the room is full.
        void keep(float x, float z, float size, int head, int plane) {
            if (_count >= _x.Length) {
                _full = true;
                return;
            }
            _x[_count] = x;
            _z[_count] = z;
            _size[_count] = size;
            _top[_count] = _top_y[head];
            _plane[_count] = plane;
            _count++;
        }
    }
}
