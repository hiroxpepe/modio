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
        // Fields

        /// <summary>The boxes, as given.</summary>
        readonly float[,] _boxes;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the map.</summary>
        /// <param name="boxes">Each row: the base of a box (x, y, z: the middle across, the bottom, the middle ahead), then its size (x, y, z).</param>
        public CellMap(float[,] boxes) {
            _boxes = boxes;
        }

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
            float across = i + 0.5f;
            float ahead = j + 0.5f;
            float? top = null;
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                float x = _boxes[n, 0], bottom = _boxes[n, 1], z = _boxes[n, 2];
                float size_x = _boxes[n, 3], size_y = _boxes[n, 4], size_z = _boxes[n, 5];
                if (across < x - (size_x / 2f) || across >= x + (size_x / 2f) || ahead < z - (size_z / 2f) || ahead >= z + (size_z / 2f)) {
                    continue;
                }
                float high = bottom + size_y;
                float cover = System.Math.Min(k + 1f, high) - System.Math.Max(k, bottom);
                if (cover < COVER) {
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
