// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The map of 1 m cubes, made from the boxes of a level (TASK-056, §11.1). A cell (i, k, j) is the
    /// cube from (i, k, j) to (i + 1, k + 1, j + 1): i across (x), k up (y), j ahead (z).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CellMap {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much of the height of a cell a box covers, at the least, to make it solid.</summary>
        const float COVER = 0.5f;

        /// <summary>How far apart the points looked at on a line are.</summary>
        const float SAMPLE = 0.125f;

        /// <summary>How wide the body is from its middle, and how high.</summary>
        const float BODY_WIDE = 0.15f, BODY_HIGH = 0.8f;

        /// <summary>How many cells past the boxes, each way, the tops are kept for.</summary>
        const int ROOM = 8;

        /// <summary>A top kept as this or under is no top: the cell is not solid.</summary>
        const float NONE = -1000000f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>Two numbers nearer than this are taken as the same: a box read from a scene may be off by a little.</summary>
        public const float NEAR = 0.01f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The boxes, as given.</summary>
        readonly float[,] _boxes;

        /// <summary>The tops found so far, by cell: not a number when not yet looked at, under NONE when not solid.</summary>
        readonly float[] _tops;

        /// <summary>How many cells the tops are kept for, across, up and ahead.</summary>
        readonly int _count_across, _count_up, _count_ahead;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the map.</summary>
        /// <param name="boxes">Each row: the base of a box (x, y, z: the middle across, the bottom, the middle ahead), then its size (x, y, z).</param>
        public CellMap(float[,] boxes) {
            _boxes = boxes;
            int count = boxes.GetLength(0);
            for (int n = 0; n < count; n++) {
                int low_across = (int)System.Math.Floor(boxes[n, 0] - (boxes[n, 3] / 2f));
                int high_across = (int)System.Math.Ceiling(boxes[n, 0] + (boxes[n, 3] / 2f));
                int low_up = (int)System.Math.Floor(boxes[n, 1]);
                int high_up = (int)System.Math.Ceiling(boxes[n, 1] + boxes[n, 4]);
                int low_ahead = (int)System.Math.Floor(boxes[n, 2] - (boxes[n, 5] / 2f));
                int high_ahead = (int)System.Math.Ceiling(boxes[n, 2] + (boxes[n, 5] / 2f));
                LowAcross = n == 0 ? low_across : System.Math.Min(LowAcross, low_across);
                HighAcross = n == 0 ? high_across : System.Math.Max(HighAcross, high_across);
                LowUp = n == 0 ? low_up : System.Math.Min(LowUp, low_up);
                HighUp = n == 0 ? high_up : System.Math.Max(HighUp, high_up);
                LowAhead = n == 0 ? low_ahead : System.Math.Min(LowAhead, low_ahead);
                HighAhead = n == 0 ? high_ahead : System.Math.Max(HighAhead, high_ahead);
            }
            _count_across = (HighAcross - LowAcross) + (2 * ROOM);
            _count_up = (HighUp - LowUp) + (2 * ROOM);
            _count_ahead = (HighAhead - LowAhead) + (2 * ROOM);
            _tops = new float[_count_across * _count_up * _count_ahead];
            for (int n = 0; n < _tops.Length; n++) {
                _tops[n] = float.NaN;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The floor of the low sides of the boxes, across.</summary>
        public int LowAcross { get; }

        /// <summary>The ceiling of the high sides of the boxes, across.</summary>
        public int HighAcross { get; }

        /// <summary>The floor of the bottoms of the boxes.</summary>
        public int LowUp { get; }

        /// <summary>The ceiling of the tops of the boxes.</summary>
        public int HighUp { get; }

        /// <summary>The floor of the low sides of the boxes, ahead.</summary>
        public int LowAhead { get; }

        /// <summary>The ceiling of the high sides of the boxes, ahead.</summary>
        public int HighAhead { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the cell is solid.</summary>
        public bool Solid(int i, int k, int j) {
            return topOf(i: i, k: k, j: j) is not null;
        }

        /// <summary>The height the body stands at in the cell, or null when it cannot stand there.</summary>
        public float? StandHeight(int i, int k, int j) {
            if (Solid(i: i, k: k, j: j) || Solid(i: i, k: k + 1, j: j)) {
                return null;
            }
            return topOf(i: i, k: k - 1, j: j);
        }

        /// <summary>
        /// True when the body can run in a straight line from one place to another: at each point of
        /// the line there is a top under its feet, no more than the step off the one before, and no
        /// box in its way.
        /// </summary>
        public bool Open(float from_x, float from_z, float from_height, float to_x, float to_z, float step) {
            float length = (float)System.Math.Sqrt(((to_x - from_x) * (to_x - from_x)) + ((to_z - from_z) * (to_z - from_z)));
            int count = System.Math.Max(1, (int)System.Math.Ceiling(length / SAMPLE));
            float height = from_height;
            for (int n = 1; n <= count; n++) {
                float x = from_x + ((to_x - from_x) * n / count);
                float z = from_z + ((to_z - from_z) * n / count);
                float? top = null;
                for (int box = 0; box < _boxes.GetLength(0); box++) {
                    float high = _boxes[box, 1] + _boxes[box, 4];
                    bool over = System.Math.Abs(x - _boxes[box, 0]) <= (_boxes[box, 3] / 2f) + NEAR && System.Math.Abs(z - _boxes[box, 2]) <= (_boxes[box, 5] / 2f) + NEAR;
                    if (over && high <= height + step + NEAR && (top is null || high > top)) {
                        top = high;
                    }
                    bool near = System.Math.Abs(x - _boxes[box, 0]) < (_boxes[box, 3] / 2f) + BODY_WIDE && System.Math.Abs(z - _boxes[box, 2]) < (_boxes[box, 5] / 2f) + BODY_WIDE;
                    if (near && high > height + step + NEAR && _boxes[box, 1] < height + BODY_HIGH) {
                        return false;
                    }
                }
                if (top is null || height - top.Value > step + NEAR) {
                    return false;
                }
                height = top.Value;
            }
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The highest top of the boxes that make the cell solid, or null when none does.
        float? topOf(int i, int k, int j) {
            int across = (i - LowAcross) + ROOM, up = (k - LowUp) + ROOM, ahead = (j - LowAhead) + ROOM;
            if (across < 0 || across >= _count_across || up < 0 || up >= _count_up || ahead < 0 || ahead >= _count_ahead) {
                return topFrom(i: i, k: k, j: j);
            }
            int at = (((across * _count_up) + up) * _count_ahead) + ahead;
            float known = _tops[at];
            if (float.IsNaN(known)) {
                float? found = topFrom(i: i, k: k, j: j);
                known = found ?? NONE;
                _tops[at] = known;
            }
            return known <= NONE ? null : known;
        }

        // The highest top of the boxes that make the cell solid, worked out from the boxes.
        float? topFrom(int i, int k, int j) {
            float across = i + 0.5f;
            float ahead = j + 0.5f;
            float? top = null;
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                float x = _boxes[n, 0], bottom = _boxes[n, 1], z = _boxes[n, 2];
                float size_x = _boxes[n, 3], size_y = _boxes[n, 4], size_z = _boxes[n, 5];
                if (across < x - (size_x / 2f) - NEAR || across >= x + (size_x / 2f) - NEAR || ahead < z - (size_z / 2f) - NEAR || ahead >= z + (size_z / 2f) - NEAR) {
                    continue;
                }
                float high = bottom + size_y;
                float cover = System.Math.Min(k + 1f, high) - System.Math.Max(k, bottom);
                if (cover < COVER - NEAR) {
                    continue;
                }
                if (top is null || high > top) {
                    top = high;
                }
            }
            return top;
        }
    }
}
