// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The boxes that a run stood on, in order, with the loops taken out (docs/modio_spec.md 13.31.4): a box that comes a second
    /// time takes away all that is after its first time. The boxes are numbered from 1 in the order that the log puts them.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class BoxOrder {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the feet are under the middle of the body (m), as in the desk body.</summary>
        public const float FEET = 0.055f;

        /// <summary>How near to the top of a box the feet are (m), and how far out of its sides the body may be.</summary>
        public const float TOP_NEAR = 0.15f, SIDE_OUT = 0.2f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the number (from 1) of the box that the body stands on, or 0 when it stands on none.</summary>
        public static int Under(float[,] boxes, float x, float y, float z) {
            for (int at = 0; at < boxes.GetLength(0); at++) {
                if (Math.Abs(y - FEET - (boxes[at, 1] + boxes[at, 4])) < TOP_NEAR
                    && Math.Abs(x - boxes[at, 0]) <= (boxes[at, 3] / 2f) + SIDE_OUT
                    && Math.Abs(z - boxes[at, 2]) <= (boxes[at, 5] / 2f) + SIDE_OUT) {
                    return at + 1;
                }
            }
            return 0;
        }

        /// <summary>Gives the boxes that the run stood on, one after the other, with the loops taken out.</summary>
        public static List<int> Of(float[,] boxes, IReadOnlyList<TraceRecord> records) {
            var order = new List<int>();
            int last = 0;
            foreach (TraceRecord record in records) {
                if (!record.Grounded) {
                    continue;
                }
                int box = Under(boxes: boxes, x: record.X, y: record.Y, z: record.Z);
                if (box == 0 || box == last) {
                    continue;
                }
                last = box;
                int at = order.IndexOf(box);
                if (at >= 0) {
                    order.RemoveRange(at + 1, order.Count - at - 1);
                } else {
                    order.Add(box);
                }
            }
            return order;
        }
    }
}
