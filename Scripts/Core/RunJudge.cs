// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Decides the end of a run from what the game shows (docs/modio_spec.md 11.7.16; TASK-102). It keeps no
    /// state and makes no garbage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class RunJudge {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// The end of the run now. In this order: seconds below 0 is running; Home is a clear; a fall is a fall;
        /// the seconds at the limit or more is over (a limit of 0 or less is no limit); else running.
        /// </summary>
        public static RunEnd Decide(bool home_reached, int fall_count, float seconds, float limit) {
            if (seconds < 0f) {
                return RunEnd.Running;
            }
            if (home_reached) {
                return RunEnd.Clear;
            }
            if (fall_count > 0) {
                return RunEnd.Fell;
            }
            if (limit > 0f && seconds >= limit) {
                return RunEnd.Over;
            }
            return RunEnd.Running;
        }
    }
}
