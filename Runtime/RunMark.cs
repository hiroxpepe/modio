// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The mark of the end of a run (docs/modio_spec.md 11.7.16; TASK-102). The editor tools wait until
    /// <see cref="Ended"/> is true and then read the rest. The part <see cref="RunResult"/> sets it, once, at the end.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class RunMark {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>True when the run has ended; it is set last, after the other values.</summary>
        public static bool Ended;

        /// <summary>The end as a number: 1 clear, 2 fell, 3 over (the numbers of <c>RunEnd</c>); 0 while it runs.</summary>
        public static int End;

        /// <summary>The seconds of the run, from the clock that time scale does not touch.</summary>
        public static float Seconds;

        /// <summary>The number of falls in the run.</summary>
        public static int Falls;

        /// <summary>The limit of seconds; a value of 0 or less is no limit.</summary>
        public static float Limit = 50f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Puts the marks back to the start of a play. The limit does not change.</summary>
        public static void Reset() {
            Ended = false;
            End = 0;
            Seconds = 0f;
            Falls = 0;
        }
    }
}
