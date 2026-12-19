// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The pushes that give the body its speed in a run: one push adds PUSH, and a push comes while the speed is under
    /// RUN_LIMIT, on the ground and in the air. So the speed of a run is between RUN_LIMIT and MOST (docs/modio_spec.md 13.26).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Push {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>What one push adds to the speed ahead.</summary>
        public const float PUSH = 1.8f;

        /// <summary>The whole speed under which a run is pushed.</summary>
        public const float RUN_LIMIT = 3.25f;

        /// <summary>The most speed of a run: a push from just under the limit.</summary>
        public const float MOST = RUN_LIMIT + PUSH;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The speed in the air of a run that is at a speed when the body goes up: the pushes come till it is at the limit or over.</summary>
        public static float AirSpeed(float speed) {
            while (speed < RUN_LIMIT) {
                speed += PUSH;
            }
            return speed;
        }
    }
}
