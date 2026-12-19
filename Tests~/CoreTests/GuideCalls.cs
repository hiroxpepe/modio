// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Mind;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A call of the guide for the tests of one call: the guide may think for some frames before it plans (docs/modio_spec.md 13.28),
    /// so the call is made again, with the same body, till the guide does not think.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class GuideCalls {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many calls the guide may think for.</summary>
        const int CALLS = 4096;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Calls Next till the guide does not think, and gives the buttons of the last call.</summary>
        public static WalkButtons Plan(this Guide guide, float x, float y, float z, float heading, float speed, float speed_up, bool grounded, double time) {
            WalkButtons held = guide.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
            for (int call = 0; call < CALLS && guide.Thinking; call++) {
                held = guide.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
            }
            return held;
        }
    }
}
