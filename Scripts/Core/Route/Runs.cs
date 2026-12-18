// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The runs of a way: the steps of a leaf are short, and the walk was made for steps of 1 m, so a run of steps that goes straight
    /// is walked as one step (docs/modio_spec.md 13.5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Runs {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How near to the same direction two steps must be (the cross of the unit lines) for a run to go on.</summary>
        const float SAME_LINE = 0.02f;

        /// <summary>How far from the straight line the place to stand at of a leaf between may be, when runs are joined in one step.</summary>
        const float STRAIGHT_ROOM = 0.1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// The last step that is joined to the step at the place at, in one run: a run is joined to the runs after it while the
        /// places to stand at of the leaves between are within STRAIGHT_ROOM of the straight line from the start to the far one.
        /// </summary>
        public static int Join(Tree tree, List<Step> way, int at, float from_x, float from_z) {
            int last = at;
            if (way[at].Move != CellMove.Run) {
                return last;
            }
            while (last + 1 < way.Count && way[last + 1].Move == CellMove.Run) {
                tree.Stand(leaf: way[last + 1].Leaf, x: out float far_x, z: out float far_z);
                float line_x = far_x - from_x, line_z = far_z - from_z;
                float length = Flat.Distance(from_x: from_x, from_z: from_z, to_x: far_x, to_z: far_z);
                if (length < 0.0001f) {
                    break;
                }
                bool straight = true;
                for (int between = at; between <= last && straight; between++) {
                    tree.Stand(leaf: way[between].Leaf, x: out float at_x, z: out float at_z);
                    float along = Flat.Along(from_x: from_x, from_z: from_z, line_x: line_x, line_z: line_z, x: at_x, z: at_z);
                    float side = Flat.Side(from_x: from_x, from_z: from_z, line_x: line_x, line_z: line_z, x: at_x, z: at_z);
                    straight = along > 0f && System.Math.Abs(side) <= STRAIGHT_ROOM;
                }
                if (!straight) {
                    break;
                }
                last++;
            }
            return last;
        }

        /// <summary>True when the step after the last one joined goes on in the same line, so the run does not stop.</summary>
        public static bool GoesOn(Tree tree, List<Step> way, int last, float from_x, float from_z, float to_x, float to_z) {
            if (last + 1 >= way.Count || way[last].Move != CellMove.Run || way[last + 1].Move != CellMove.Run) {
                return false;
            }
            tree.Stand(leaf: way[last + 1].Leaf, x: out float after_x, z: out float after_z);
            float first = Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
            float second = Flat.Distance(from_x: to_x, from_z: to_z, to_x: after_x, to_z: after_z);
            if (first < 0.0001f || second < 0.0001f) {
                return false;
            }
            float line_x = to_x - from_x, line_z = to_z - from_z;
            float cross = Flat.Side(from_x: to_x, from_z: to_z, line_x: line_x, line_z: line_z, x: after_x, z: after_z) / second;
            float dot = Flat.Along(from_x: to_x, from_z: to_z, line_x: line_x, line_z: line_z, x: after_x, z: after_z);
            return System.Math.Abs(cross) <= SAME_LINE && dot > 0f;
        }
    }
}
