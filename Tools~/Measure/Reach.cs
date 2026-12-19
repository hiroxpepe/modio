// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The measure of the end of a way (docs/modio_spec.md 13.37 and 13.38, and the folder Measures~/2026-12-19_3): how far the end of
    /// the way is from the body, and how many of the boxes near the body the way is over. It reads the places of the way that
    /// Guide.WayPlaces gives, and the boxes of the level as rows of the base and the size.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Reach {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The numbers of one place of the way: across, up, ahead.</summary>
        const int PLACE_NUMBERS = 3;

        /// <summary>How near to the top of a box a place of the way is, and how far out of its sides it may be (m).</summary>
        const float TOP_NEAR = 0.15f, SIDE_OUT = 0.05f;

        /// <summary>How far a box is from the body to be near (m).</summary>
        const double NEAR = 5.0;

        /// <summary>The width from which a box is a floor, not a box (m).</summary>
        const float FLOOR_WIDE = 8f;

        /// <summary>The tops that count: at most this far over the feet (m), at most this far under them, and not at the height of the feet.</summary>
        const float TOP_OVER = 1.5f, TOP_UNDER = -3f, TOP_SAME = 0.05f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the number (from 0) of the box that a place of the way is on the top of, or -1.</summary>
        public static int BoxUnder(float[,] boxes, float x, float y, float z) {
            for (int at = 0; at < boxes.GetLength(0); at++) {
                float top = boxes[at, 1] + boxes[at, 4];
                if (Math.Abs(y - top) < TOP_NEAR && Math.Abs(x - boxes[at, 0]) <= (boxes[at, 3] / 2f) + SIDE_OUT && Math.Abs(z - boxes[at, 2]) <= (boxes[at, 5] / 2f) + SIDE_OUT) {
                    return at;
                }
            }
            return -1;
        }

        /// <summary>Gives the boxes (from 0) that the places of the way are on the top of; the places are across, up and ahead for each.</summary>
        public static HashSet<int> OnWay(float[,] boxes, float[] places, int count) {
            var on_way = new HashSet<int>();
            for (int at = 0; at < count; at++) {
                int box = BoxUnder(boxes: boxes, x: places[at * PLACE_NUMBERS], y: places[(at * PLACE_NUMBERS) + 1], z: places[(at * PLACE_NUMBERS) + 2]);
                if (box >= 0) {
                    on_way.Add(box);
                }
            }
            return on_way;
        }

        /// <summary>
        /// Gives how many boxes are near the body (within 5 m across and ahead, not a floor, with the top from 3 m under to 1.5 m
        /// over the feet and not at the height of the feet), and how many of them the way is over.
        /// </summary>
        public static int Near(float[,] boxes, float x, float feet, float z, HashSet<int> on_way, out int used) {
            int near = 0;
            used = 0;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                if (!isNear(boxes: boxes, at: at, x: x, feet: feet, z: z, rise: out float _)) {
                    continue;
                }
                near++;
                if (on_way.Contains(at)) {
                    used++;
                }
            }
            return near;
        }

        /// <summary>Gives how many of the near boxes (as in Near) have the top at least this far over the feet (m).</summary>
        public static int NearUp(float[,] boxes, float x, float feet, float z, float least) {
            int up = 0;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                if (isNear(boxes: boxes, at: at, x: x, feet: feet, z: z, rise: out float rise) && rise >= least) {
                    up++;
                }
            }
            return up;
        }

        /// <summary>The line of one plan of a way: the first part is as kept in Measures~/2026-12-19_3/reach_plans.log, then if the mind wants tops and how many near boxes are over the stand.</summary>
        public static string Line(int level, uint run, bool home_known, double seconds, int leaves, double end_far, int boxes_on_way, int near, int used, bool want, int near_up) {
            return "L" + level + " run " + run + " home " + (home_known ? 1 : 0) + " t " + seconds.ToString("0.0", CultureInfo.InvariantCulture)
                + " leaves " + leaves + " end_far " + end_far.ToString("0.0", CultureInfo.InvariantCulture) + " boxes_on_way " + boxes_on_way
                + " near_boxes " + near + " near_used " + used + " want " + (want ? 1 : 0) + " near_up " + near_up;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when the box is near the body as Near counts it, and gives how far its top is over the feet.</summary>
        static bool isNear(float[,] boxes, int at, float x, float feet, float z, out float rise) {
            rise = boxes[at, 1] + boxes[at, 4] - feet;
            double away = Math.Sqrt(Math.Pow(boxes[at, 0] - x, 2) + Math.Pow(boxes[at, 2] - z, 2));
            return boxes[at, 3] < FLOOR_WIDE && away <= NEAR && rise <= TOP_OVER && rise >= TOP_UNDER && Math.Abs(rise) > TOP_SAME;
        }
    }
}
