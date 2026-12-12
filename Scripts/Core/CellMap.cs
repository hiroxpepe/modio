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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>Two numbers nearer than this are taken as the same: a box read from a scene may be off by a little.</summary>
        public const float NEAR = 0.01f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The boxes, as given.</summary>
        readonly float[,] _boxes;

        /// <summary>The tops found so far, by cell.</summary>
        readonly System.Collections.Generic.Dictionary<(int, int, int), float?> _tops = new System.Collections.Generic.Dictionary<(int, int, int), float?>();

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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The highest top of the boxes that make the cell solid, or null when none does.
        float? topOf(int i, int k, int j) {
            if (_tops.TryGetValue((i, k, j), out float? known)) {
                return known;
            }
            float? found = topFrom(i: i, k: k, j: j);
            _tops[(i, k, j)] = found;
            return found;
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
