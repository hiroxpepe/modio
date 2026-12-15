// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>
    /// The end of a run that the game tells (docs/modio_spec.md 11.7.16; TASK-102). The numbers are fixed,
    /// since the editor tools read them from the mark of the game.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public enum RunEnd {
        /// <summary>The run goes on.</summary>
        Running = 0,

        /// <summary>The body is at Home.</summary>
        Clear = 1,

        /// <summary>The body fell.</summary>
        Fell = 2,

        /// <summary>The limit of seconds came.</summary>
        Over = 3,
    }
}
