// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What a run says one time, for the line of marks of the log (docs/npc_log_spec.md 7, docs/modio_spec.md 13.60.5): the table of the steps,
    /// Home, and the eye that found it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class MoveMarks {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many leaves have their steps in the table.</summary>
        public int Leaves { get; set; }

        /// <summary>The seconds that the table took to make.</summary>
        public float Seconds { get; set; }

        /// <summary>The middle of Home (across, up, ahead); null when the scene has none.</summary>
        public float[]? Home { get; set; }

        /// <summary>The eye when Home was found: across, up, ahead, the heading and the reach; null when it was not found.</summary>
        public float[]? Found { get; set; }

        /// <summary>The seed of the run (docs/route_sim_spec.md 6.1); null when there is no mind.</summary>
        public uint? Seed { get; set; }

        /// <summary>The doors of the mind at the start of the run; null when there is no mind.</summary>
        public RouteDoors? Mind { get; set; }
    }
}
