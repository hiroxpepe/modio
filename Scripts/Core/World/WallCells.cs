// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cells of the four sides of each box of a world of boxes, for a trial (13.15): each face is cut into squares of 1 m from its
    /// middle, in its length and in its height, with squares of 0.25 m at the ends, and the part of a face that is against another box is
    /// a hole. The cells are made once, in the constructor; nothing is made after that.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class WallCells {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far out from a face a point is taken to see if another box is there, and the gap that is taken to be no gap.</summary>
        const float OUT = 0.05f;

        /// <summary>A part of a cell that a point stands for: the smallest cell.</summary>
        const float STEP = 0.25f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most cells that are kept.</summary>
        public const int ROOM = 8192;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The low edge along the wall, the low edge up, the side and the place of the face of each cell.</summary>
        readonly float[] _along, _up, _size, _place;

        /// <summary>The face of each cell, and the row of the box that it belongs to.</summary>
        readonly int[] _face, _box;

        /// <summary>The low edges and the high edges of each box, across, up and ahead.</summary>
        readonly float[] _low_x, _high_x, _low_y, _high_y, _low_z, _high_z;

        /// <summary>The cells that are kept.</summary>
        int _count;

        /// <summary>True when the room was not enough.</summary>
        bool _full;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the cells from the boxes, each row of which is the middle across, the low edge, the middle ahead, and the three sizes.</summary>
        public WallCells(float[,] boxes, int room = ROOM) {
            _along = new float[room];
            _up = new float[room];
            _size = new float[room];
            _place = new float[room];
            _face = new int[room];
            _box = new int[room];
            int total = boxes.GetLength(0);
            _low_x = new float[total];
            _high_x = new float[total];
            _low_y = new float[total];
            _high_y = new float[total];
            _low_z = new float[total];
            _high_z = new float[total];
            for (int i = 0; i < total; i++) {
                _low_x[i] = onStep(value: boxes[i, 0] - boxes[i, 3] / 2f);
                _high_x[i] = onStep(value: boxes[i, 0] + boxes[i, 3] / 2f);
                _low_y[i] = onStep(value: boxes[i, 1]);
                _high_y[i] = onStep(value: boxes[i, 1] + boxes[i, 4]);
                _low_z[i] = onStep(value: boxes[i, 2] - boxes[i, 5] / 2f);
                _high_z[i] = onStep(value: boxes[i, 2] + boxes[i, 5] / 2f);
            }
            for (int i = 0; i < total; i++) {
                for (int face = 0; face < 4; face++) {
                    cutFace(box: i, face: face);
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The cells that are kept.</summary>
        public int Count => _count;

        /// <summary>True when the room was not enough and some cells were left out.</summary>
        public bool Full => _full;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The face of a cell: 0 low x, 1 high x, 2 low z, 3 high z.</summary>
        public int Face(int cell) => _face[cell];

        /// <summary>The row of the box that the face of the cell belongs to.</summary>
        public int Box(int cell) => _box[cell];

        /// <summary>The low edge of a cell along the wall: z for the faces of x, x for the faces of z.</summary>
        public float Along(int cell) => _along[cell];

        /// <summary>The low edge of a cell up.</summary>
        public float Up(int cell) => _up[cell];

        /// <summary>The side of a cell: 1, 0.5 or 0.25 m.</summary>
        public float Size(int cell) => _size[cell];

        /// <summary>The place of the face of a cell: x for the faces of x, z for the faces of z.</summary>
        public float Place(int cell) => _place[cell];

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

        // Cuts a face of a box into cells from its middle (13.15): the whole m of the length and of the height are cells of 1 m,
        // the rest is split at the two ends, and what is at the ends is cut to squares of 0.25 m.
        void cutFace(int box, int face) {
            bool of_x = face < 2;
            float low_along = of_x ? _low_z[box] : _low_x[box];
            float high_along = of_x ? _high_z[box] : _high_x[box];
            float low_up = _low_y[box];
            float high_up = _high_y[box];
            float big = bigOf(first: high_along - low_along, second: high_up - low_up);
            int whole_along = wholeOf(length: high_along - low_along, big: big);
            int whole_up = wholeOf(length: high_up - low_up, big: big);
            float start_along = low_along + lowRest(rest: high_along - low_along - whole_along * big);
            float start_up = low_up + lowRest(rest: high_up - low_up - whole_up * big);
            for (int i = 0; i < whole_along; i++) {
                for (int k = 0; k < whole_up; k++) {
                    cutCell(box: box, face: face, along: start_along + i * big, up: start_up + k * big, size: big);
                }
            }
            int units_along = (int)Math.Round((high_along - low_along) / STEP);
            int units_up = (int)Math.Round((high_up - low_up) / STEP);
            for (int i = 0; i < units_along; i++) {
                for (int k = 0; k < units_up; k++) {
                    float at_along = low_along + i * STEP;
                    float at_up = low_up + k * STEP;
                    if (at_along > start_along - OUT && at_along < start_along + whole_along * big - OUT && at_up > start_up - OUT && at_up < start_up + whole_up * big - OUT) {
                        continue;
                    }
                    cutCell(box: box, face: face, along: at_along, up: at_up, size: STEP);
                }
            }
        }

        // Keeps a square if none of it is hidden, leaves it if all of it is, and cuts it in four if only a part of it is.
        void cutCell(int box, int face, float along, float up, float size) {
            int unit = (int)Math.Round(size / STEP);
            int seen = 0;
            for (int i = 0; i < unit; i++) {
                for (int k = 0; k < unit; k++) {
                    if (isSeen(box: box, face: face, along: along + (i + 0.5f) * STEP, up: up + (k + 0.5f) * STEP)) {
                        seen++;
                    }
                }
            }
            if (seen == 0) {
                return;
            }
            if (seen == unit * unit || unit == 1) {
                keep(box: box, face: face, along: along, up: up, size: size);
                return;
            }
            float half = size / 2f;
            cutCell(box: box, face: face, along: along, up: up, size: half);
            cutCell(box: box, face: face, along: along + half, up: up, size: half);
            cutCell(box: box, face: face, along: along, up: up + half, size: half);
            cutCell(box: box, face: face, along: along + half, up: up + half, size: half);
        }

        // True when the point of a face is not hidden: the point just out from the face is in no other box.
        bool isSeen(int box, int face, float along, float up) {
            float x, z;
            if (face < 2) {
                x = (face == 0 ? _low_x[box] - OUT : _high_x[box] + OUT);
                z = along;
            } else {
                x = along;
                z = (face == 2 ? _low_z[box] - OUT : _high_z[box] + OUT);
            }
            for (int i = 0; i < _low_x.Length; i++) {
                if (i != box && x >= _low_x[i] && x < _high_x[i] && up >= _low_y[i] && up < _high_y[i] && z >= _low_z[i] && z < _high_z[i]) {
                    return false;
                }
            }
            return true;
        }

        // Keeps a cell, or says that the room is full.
        void keep(int box, int face, float along, float up, float size) {
            if (_count >= _along.Length) {
                _full = true;
                return;
            }
            _face[_count] = face;
            _box[_count] = box;
            _along[_count] = along;
            _up[_count] = up;
            _size[_count] = size;
            _place[_count] = face switch {
                0 => _low_x[box],
                1 => _high_x[box],
                2 => _low_z[box],
                _ => _high_z[box]
            };
            _count++;
        }
    }
}
