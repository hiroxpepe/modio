// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The edge of the known (TASK-072, §11.7.5): a cell that can be stood on and is seen, and has
    /// at least one cell next to it, in the 8 directions at its own level, that is not seen.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class CellFrontier {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The edge cell of the least cost (by CellWay) from the start, leaving out each cell for
        /// which skip is true (a place that is done, TASK-073); false when there is none.
        /// </summary>
        public static bool Nearest(CellMap map, int from_i, int from_k, int from_j, System.Func<int, int, int, bool>? skip, out int goal_i, out int goal_j) {
            return CellWay.Nearest(map: map, i: from_i, k: from_k, j: from_j, is_goal: (i, k, j) => isEdge(map: map, i: i, k: k, j: j) && (skip is null || !skip(i, k, j)), goal_i: out goal_i, goal_j: out goal_j);
        }

        /// <summary>
        /// The edge cell of the least cost (by CellWay) from the start; false when there is none.
        /// </summary>
        public static bool Nearest(CellMap map, int from_i, int from_k, int from_j, out int goal_i, out int goal_j) {
            return Nearest(map: map, from_i: from_i, from_k: from_k, from_j: from_j, skip: null, goal_i: out goal_i, goal_j: out goal_j);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // A cell that can be stood on and is seen, with a cell next to it, at its own level, not seen.
        static bool isEdge(CellMap map, int i, int k, int j) {
            if (map.StandHeight(i: i, k: k, j: j) is null || !map.IsSeen(i: i, k: k, j: j)) {
                return false;
            }
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if ((across != 0 || ahead != 0) && !map.IsSeen(i: i + across, k: k, j: j + ahead)) {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
