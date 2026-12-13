// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The chance of a run (docs/route_points_spec.md 5, rules D and F): a seed, and a number from 0 up to but
    /// not including 1 that is a pure function of the seed, a cell and a step. It keeps no state and makes no
    /// garbage, so the same seed gives the same route and a run can be made again.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Chance {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The seed of a run from a number of ticks; never 0 (0 is the mark of no chance).</summary>
        public static uint SeedOf(long ticks) {
            uint folded = unchecked((uint)(ticks ^ (ticks >> 32)));
            return folded == 0u ? 1u : folded;
        }

        /// <summary>A number from 0 up to but not including 1, from the seed, the cell and the step.</summary>
        public static double Unit(uint seed, int cell, int step) {
            unchecked {
                uint mix = seed;
                mix ^= (uint)cell * 0x9E3779B1u;
                mix = (mix ^ (mix >> 15)) * 0x85EBCA77u;
                mix ^= (uint)step * 0xC2B2AE3Du;
                mix = (mix ^ (mix >> 13)) * 0x27D4EB2Fu;
                mix ^= mix >> 16;
                return mix / 4294967296.0;
            }
        }
    }
}
