// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The doors of the mind that the cost reads (docs/route_points_spec.md 3 and 5, rule A): each
    /// from 0 to 1, with 0.5 as the middle.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct RouteDoors {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the doors.</summary>
        public RouteDoors(float fear, float fatigue, float curiosity = 0.5f) {
            Fear = fear;
            Fatigue = fatigue;
            Curiosity = curiosity;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Properties [noun, adjective]

        /// <summary>Every door at the middle: no cost is raised.</summary>
        public static RouteDoors Middle => new RouteDoors(fear: 0.5f, fatigue: 0.5f, curiosity: 0.5f);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>Fear: it raises the cost of a jump and of a drop.</summary>
        public float Fear { get; }

        /// <summary>Fatigue: it raises the cost of a climb.</summary>
        public float Fatigue { get; }

        /// <summary>The door of Curiosity, from 0 to 1; the want to climb reads it (TASK-099).</summary>
        public float Curiosity { get; }
    }
}
