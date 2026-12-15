// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The corners of a panel that stands on the side face of a wall cell (docs/modio_spec.md 11.7.17; TASK-104).
    /// A pure function that makes no garbage; the part that draws the panels is in Runtime.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class WallFace {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Writes 12 numbers, the 4 corners (x, y, z) of a square on the plane given, on the face of the cell (i, j) that looks
        /// at the cell (from_i, from_j). All 12 are NaN when that cell is not the next one across or ahead.
        /// </summary>
        public static void Corners(int i, int j, int from_i, int from_j, float plane, float low_along, float high_along, float low_up, float high_up, float lift, float[] corners) {
            if (from_j == j && (from_i == i - 1 || from_i == i + 1)) {
                float x = from_i == i - 1 ? plane - lift : plane + lift;
                set(corners: corners, at: 0, x: x, y: low_up, z: low_along);
                set(corners: corners, at: 3, x: x, y: low_up, z: high_along);
                set(corners: corners, at: 6, x: x, y: high_up, z: high_along);
                set(corners: corners, at: 9, x: x, y: high_up, z: low_along);
                return;
            }
            if (from_i == i && (from_j == j - 1 || from_j == j + 1)) {
                float z = from_j == j - 1 ? plane - lift : plane + lift;
                set(corners: corners, at: 0, x: low_along, y: low_up, z: z);
                set(corners: corners, at: 3, x: high_along, y: low_up, z: z);
                set(corners: corners, at: 6, x: high_along, y: high_up, z: z);
                set(corners: corners, at: 9, x: low_along, y: high_up, z: z);
                return;
            }
            for (int n = 0; n < 12; n++) {
                corners[n] = float.NaN;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Writes one corner into three places of the array.
        static void set(float[] corners, int at, float x, float y, float z) {
            corners[at] = x;
            corners[at + 1] = y;
            corners[at + 2] = z;
        }
    }
}
