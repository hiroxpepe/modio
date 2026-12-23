// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// What a run is for (docs/route_sim_spec.md 3.3): where it is, whether the eye sees it, and whether a body has got to it. A run knows no
    /// more of its goal than this, so another goal is another class and no change of the run.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface IRouteGoal {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Properties [noun, adjective]

        /// <summary>Where it is, across.</summary>
        float X { get; }

        /// <summary>The height of its middle.</summary>
        float Y { get; }

        /// <summary>Where it is, ahead.</summary>
        float Z { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>True when the eye at the place, with the heading and the reach, sees it.</summary>
        bool Seen(Known know, float eye_x, float eye_y, float eye_z, float heading, float reach);

        /// <summary>True when a body with its feet at the place has got to it.</summary>
        bool Reached(float x, float feet, float z);
    }
}
