// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using Modio.Core.World;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Home as the goal of a run (docs/route_sim_spec.md 3.3): seen when its middle is in sight, and got to when the body is over its place.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class HomeGoal : IRouteGoal {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How near its middle the body must be, across and ahead, and how near its height the feet must be, in m.</summary>
        const float NEAR = 0.5f, NEAR_UP = 1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes Home from its middle.</summary>
        public HomeGoal(float x, float y, float z) {
            X = x;
            Y = y;
            Z = z;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>Where it is, across.</summary>
        public float X { get; }

        /// <summary>The height of its middle.</summary>
        public float Y { get; }

        /// <summary>Where it is, ahead.</summary>
        public float Z { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the middle is in sight, as in the game (docs/modio_spec.md 13.60 rule 8).</summary>
        public bool Seen(Known know, float eye_x, float eye_y, float eye_z, float heading, float reach) {
            return know.SeesPlace(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading, reach: reach, half_yaw: RouteEye.HALF_YAW, half_pitch: RouteEye.HALF_PITCH, x: X, y: Y, z: Z);
        }

        /// <summary>True when the body is at Home.</summary>
        public bool Reached(float x, float feet, float z) {
            return Math.Abs(feet - Y) <= NEAR_UP && Flat.Distance(from_x: x, from_z: z, to_x: X, to_z: Z) <= NEAR;
        }
    }
}
