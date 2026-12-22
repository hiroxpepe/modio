// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The sums of the flat ground (across and ahead), written once (docs/modio_spec.md 13.20; TASK-123): the distance, the bearing,
    /// the turn, and how far a place is along a line and off it. Floats only, no state and no garbage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Flat {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A line shorter than this has no direction.</summary>
        const float NO_LINE = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The length of the line between two places on the ground, 0 or more.</summary>
        public static float Distance(float from_x, float from_z, float to_x, float to_z) {
            double across = to_x - from_x, ahead = to_z - from_z;
            return (float)System.Math.Sqrt((across * across) + (ahead * ahead));
        }

        /// <summary>The square root of a number, 0 for a number under 0 (the one place where a root is taken, 13.20).</summary>
        public static float Root(float value) {
            return value > 0f ? (float)System.Math.Sqrt(value) : 0f;
        }

        /// <summary>The direction from a place to another, in degrees: 0 is ahead (along z), 90 is to the right (along x). 0 for two places that are the same.</summary>
        public static float Bearing(float from_x, float from_z, float to_x, float to_z) {
            return (float)(System.Math.Atan2(to_x - from_x, to_z - from_z) * (180.0 / System.Math.PI));
        }

        /// <summary>The parts across and ahead of a line of 1 m along the heading, in degrees (docs/modio_spec.md 13.57): 0 is ahead, 90 is to the right.</summary>
        public static void Ray(float heading, out float across, out float ahead) {
            double turn = heading * (System.Math.PI / 180.0);
            across = (float)System.Math.Sin(turn);
            ahead = (float)System.Math.Cos(turn);
        }

        /// <summary>An angle brought to the range from -180 to 180, of any size. An angle of exactly 180 or -180 keeps its sign.</summary>
        public static float Wrap(float angle) {
            float turn = angle % 360f;
            if (turn > 180f) {
                turn -= 360f;
            }
            if (turn < -180f) {
                turn += 360f;
            }
            return turn;
        }

        /// <summary>The turn from the direction from to the direction to, in degrees, the short way round.</summary>
        public static float Turn(float from, float to) {
            return Wrap(angle: to - from);
        }

        /// <summary>How far a place is along the line from (from_x, from_z) to that place plus (line_x, line_z), in m; 0 for a line of no length.</summary>
        public static float Along(float from_x, float from_z, float line_x, float line_z, float x, float z) {
            float length = Distance(from_x: 0f, from_z: 0f, to_x: line_x, to_z: line_z);
            if (length < NO_LINE) {
                return 0f;
            }
            return (((x - from_x) * line_x) + ((z - from_z) * line_z)) / length;
        }

        /// <summary>How far a place is off that line, in m: over 0 to the right of it; 0 for a line of no length.</summary>
        public static float Side(float from_x, float from_z, float line_x, float line_z, float x, float z) {
            float length = Distance(from_x: 0f, from_z: 0f, to_x: line_x, to_z: line_z);
            if (length < NO_LINE) {
                return 0f;
            }
            return (((x - from_x) * line_z) - ((z - from_z) * line_x)) / length;
        }
    }
}
