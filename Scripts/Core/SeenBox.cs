// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A found box is cut to the range that was seen (TASK-068, §11.7.2).
    /// A box is a row as CellMap takes it: the middle across, the bottom, the middle ahead,
    /// then the size across, up and ahead.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class SeenBox {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// The box cut, across and ahead, to the square from eye minus reach to eye plus reach.
        /// The height is not cut. Null when the box does not touch the square.
        /// </summary>
        public static float[]? Cut(float[] box, float eye_x, float eye_z, float reach) {
            float across_low = System.Math.Max(box[0] - box[3] / 2f, eye_x - reach);
            float across_high = System.Math.Min(box[0] + box[3] / 2f, eye_x + reach);
            float ahead_low = System.Math.Max(box[2] - box[5] / 2f, eye_z - reach);
            float ahead_high = System.Math.Min(box[2] + box[5] / 2f, eye_z + reach);
            if (across_low >= across_high || ahead_low >= ahead_high) {
                return null;
            }
            return new float[] {
                (across_low + across_high) / 2f, box[1], (ahead_low + ahead_high) / 2f,
                across_high - across_low, box[4], ahead_high - ahead_low
            };
        }
    }
}
