// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The word for the way a run ended, as the head of the move log says it (docs/modio_spec.md 13.39.11). No Unity.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class RunWord {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The words.</summary>
        public const string CLEAR = "clear", FELL = "fell", OVER = "over", TICK_OFF = "tick-off", STOPPED = "stopped";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The word for the end number of the run (1 clear, 2 fell, 3 over); with no end, tick-off when the tick of NPC play was taken off, and stopped when not.</summary>
        public static string Of(int end, bool tick_off) {
            switch (end) {
                case 1:
                    return CLEAR;
                case 2:
                    return FELL;
                case 3:
                    return OVER;
                default:
                    return tick_off ? TICK_OFF : STOPPED;
            }
        }
    }
}
