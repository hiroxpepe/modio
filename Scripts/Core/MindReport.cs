// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives a step that has ended to the stub mind (docs/route_points_spec.md 5, rule C).
    /// See TASK-081 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class MindReport {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// A run or a climb that was done: Fatigue grows by the time. A drop that was done: Fear grows. A jump or a
        /// drop that failed: a fall. Nothing else changes a door.
        /// </summary>
        public static void Apply(StubMind mind, CellMove move, bool failed, float seconds) {
            if (failed) {
                if (move == CellMove.Jump || move == CellMove.Drop) {
                    mind.Fall();
                }
                return;
            }
            switch (move) {
                case CellMove.Run:
                    mind.Run(seconds: seconds);
                    break;
                case CellMove.Climb:
                    mind.Run(seconds: seconds);
                    mind.Climb();
                    break;
                case CellMove.Drop:
                    mind.Drop();
                    break;
            }
        }
    }
}
