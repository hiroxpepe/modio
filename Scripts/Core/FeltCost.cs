// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cost that the NPC feels: the base cost times a factor from the doors (docs/route_points_spec.md 5,
    /// rules A and B). The factor is never under 1 and has an end, so a way that exists stays open.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class FeltCost {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much the factor goes up from the middle of a door to its top; set, not measured.</summary>
        public const double MOST_RISE = 1.0;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The factor of a door: 1 at the middle or under it, and up to 1 plus MOST_RISE at the top.</summary>
        public static double Factor(float door) {
            if (!(door > 0.5f)) {
                return 1.0;
            }
            double over = door >= 1f ? 1.0 : (door - 0.5) / 0.5;
            return 1.0 + (MOST_RISE * over);
        }

        /// <summary>The factor for a kind of step: fear for a jump and a drop, fatigue for a climb, 1 for a run.</summary>
        public static double Of(CellMove move, RouteDoors doors) {
            switch (move) {
                case CellMove.Jump:
                case CellMove.Drop:
                    return Factor(door: doors.Fear);
                case CellMove.Climb:
                    return Factor(door: doors.Fatigue);
                default:
                    return 1.0;
            }
        }
    }
}
