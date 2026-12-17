// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The plain arithmetic of a turn: an angle in degrees brought to the range, and the direction from a place to another.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Turns {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>An angle in degrees, over -180 and up to 180.</summary>
        public static float Wrap(float angle) {
            while (angle > 180f) {
                angle -= 360f;
            }
            while (angle <= -180f) {
                angle += 360f;
            }
            return angle;
        }

        /// <summary>The direction, in degrees, from a place to another (0 is ahead, positive is to the right).</summary>
        public static float Bearing(float from_x, float from_z, float to_x, float to_z) {
            return (float)(System.Math.Atan2(to_x - from_x, to_z - from_z) * (180.0 / System.Math.PI));
        }
    }
}
