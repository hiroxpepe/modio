// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Edge-6 of the habit of a run: a seen top to climb to, for the view and for play (TASK-098, docs/route_points_spec.md 5, rule G).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class TopWay {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much higher than the stand of the body a top is, in metres, for the body to go up to it.</summary>
        public const double CLIMB_VIEW = 0.5;

        /// <summary>The most trips to a top in a run, so that the body still reaches Home.</summary>
        public const int MOST_CLIMB_TRIPS = 1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>True when the trips that are made in the run are fewer than the most.</summary>
        public static bool Allows(int trips) {
            return trips < MOST_CLIMB_TRIPS;
        }
    }
}
