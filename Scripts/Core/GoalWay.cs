// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// When the guide goes to an edge first, even if a way to Home is known (Goal-2 and Goal-3 of
    /// docs/route_points_spec.md 5, rule G; TASK-088).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class GoalWay {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>Goal-2: an edge is gone to first if the way to it has less than this times the steps of the way to Home.</summary>
        public const double NEAR_EDGE = 0.5;

        /// <summary>Goal-3: an edge is gone to first if the way to Home has this many jumps or more.</summary>
        public const int MANY_JUMPS = 2;

        /// <summary>The most trips to an edge in a run, so that the body still reaches Home.</summary>
        public const int MOST_TRIPS = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>True when the guide is to go to the edge first, for the way of Goal that the run has.</summary>
        public static bool TakesTrip(int way, int home_steps, int home_jumps, int edge_steps, int trips) {
            if (way == 0 || trips >= MOST_TRIPS) {
                return false;
            }
            if (way == 1) {
                return edge_steps < NEAR_EDGE * home_steps;
            }
            return way == 2 && home_jumps >= MANY_JUMPS;
        }
    }
}
