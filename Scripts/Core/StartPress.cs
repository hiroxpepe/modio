// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// When the body of the NPC presses Start after a level (TASK-066 and TASK-067, §11.7).
    /// The rule is the one in germio.json: at Home and already beaten.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class StartPress {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>True when the body must press Start now. True only at Home and after the clear (TASK-066).</summary>
        public static bool Due(bool at_home, bool beaten) {
            return at_home && beaten;
        }
    }
}
