// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using Modio.Core.World;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The panels that a run went over, and how much two runs are different by them (docs/modio_spec.md 13.61).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PanelPath {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>Two runs that are this much different, or more, are different ways.</summary>
        public const float DIFFERENT = 0.75f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The panels that the body was over while it was on the ground, each one once.</summary>
        public static HashSet<int> Of(PlaneCells cells, IReadOnlyList<TraceRecord> records) {
            var path = new HashSet<int>();
            foreach (TraceRecord record in records) {
                if (!record.Grounded) {
                    continue;
                }
                int cell = CellAt(cells: cells, x: record.X, feet: record.Y - BoxOrder.FEET, z: record.Z);
                if (cell >= 0) {
                    path.Add(cell);
                }
            }
            return path;
        }

        /// <summary>The panel under a body at the place with its feet at the height, or -1.</summary>
        public static int CellAt(PlaneCells cells, float x, float feet, float z) {
            for (int cell = 0; cell < cells.Count; cell++) {
                if (Math.Abs(feet - cells.Top(cell: cell)) < BoxOrder.TOP_NEAR
                    && x >= cells.X(cell: cell) && x < cells.X(cell: cell) + cells.Size(cell: cell)
                    && z >= cells.Z(cell: cell) && z < cells.Z(cell: cell) + cells.Size(cell: cell)) {
                    return cell;
                }
            }
            return -1;
        }

        /// <summary>How much two runs are different, from 0 to 1: 1 less the area in both over the area of the run that has less.</summary>
        public static float Difference(PlaneCells cells, HashSet<int> first, HashSet<int> second) {
            float both = 0f;
            foreach (int cell in first) {
                if (second.Contains(cell)) {
                    both += areaOf(cells: cells, cell: cell);
                }
            }
            float least = Math.Min(Area(cells: cells, path: first), Area(cells: cells, path: second));
            return least <= 0f ? 0f : 1f - (both / least);
        }

        /// <summary>The area of the panels of a run, in square metres.</summary>
        public static float Area(PlaneCells cells, HashSet<int> path) {
            float sum = 0f;
            foreach (int cell in path) {
                sum += areaOf(cells: cells, cell: cell);
            }
            return sum;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The area of a panel, in square metres.</summary>
        static float areaOf(PlaneCells cells, int cell) {
            return cells.Size(cell: cell) * cells.Size(cell: cell);
        }
    }
}
