// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// What the guide needs of a mind (docs/modio_spec.md 13.4.6.1), and no more: its doors, the seed of the run, the time that goes by, and a
    /// move that has ended. The stand-in mind is behind it now; the mind of animo can take its place with no change of the guide.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface IRouteMind {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Properties [noun, adjective]

        /// <summary>The doors, each from 0 to 1.</summary>
        RouteDoors Doors { get; }

        /// <summary>The seed of the run; 0 is no seed.</summary>
        uint Seed { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Time has gone by.</summary>
        void Pass(float seconds);

        /// <summary>A move has ended: its kind, if it failed, and how long it took.</summary>
        void Tell(CellMove move, bool failed, float seconds);
    }
}
