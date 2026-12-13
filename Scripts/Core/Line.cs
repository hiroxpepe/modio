// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The line of no (docs/route_points_spec.md 5, rules E and B): a move that is past the line of its door
    /// is put out. When no way is left, the search moves the line back, one give at a time.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Line {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>Where the line is at the start; a first guess, set and not measured.</summary>
        public const float START = 0.8f;

        /// <summary>How far one give moves the line back; a first guess, set and not measured.</summary>
        public const float STEP = 0.1f;

        /// <summary>The most gives: at this give every move is let in.</summary>
        public const int MOST_GIVE = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The line at a give: START, then 0.9, then 1 (the numbers as they are, not a sum of floats).</summary>
        public static float Limit(int give) {
            if (give <= 0) {
                return START;
            }
            return give == 1 ? 0.9f : 1f;
        }

        /// <summary>True when the move is let in by the doors at the give.</summary>
        public static bool Lets(CellMove move, RouteDoors doors, int give) {
            switch (move) {
                case CellMove.Jump:
                case CellMove.Drop:
                    return !(doors.Fear > Limit(give: give));
                case CellMove.Climb:
                    return !(doors.Fatigue > Limit(give: give));
                default:
                    return true;
            }
        }
    }
}
