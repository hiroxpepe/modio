// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The want to climb: a seen top to climb to, for the view and for play, while Curiosity is more than Fatigue (TASK-099, docs/route_points_spec.md 5, rule H).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class TopWay {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much higher than the stand of the body a top is, in metres, for the body to go up to it.</summary>
        public const double CLIMB_VIEW = 0.5;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>True when the want to climb holds: Curiosity is more than Fatigue (rule H).</summary>
        public static bool Wants(float curiosity, float fatigue) {
            return curiosity > fatigue;
        }
    }
}
