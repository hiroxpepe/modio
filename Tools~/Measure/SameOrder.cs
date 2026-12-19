// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// How much two runs are the same (docs/modio_spec.md 13.31.4 row 4): the longest order that is in the two of them, over the
    /// longer of the two.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class SameOrder {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The length of the longest order that is in both lists, the boxes in the same order but not always next to each other.</summary>
        public static int Longest(IReadOnlyList<int> first, IReadOnlyList<int> second) {
            var table = new int[first.Count + 1, second.Count + 1];
            for (int i = 1; i <= first.Count; i++) {
                for (int j = 1; j <= second.Count; j++) {
                    table[i, j] = first[i - 1] == second[j - 1] ? table[i - 1, j - 1] + 1 : Math.Max(table[i - 1, j], table[i, j - 1]);
                }
            }
            return table[first.Count, second.Count];
        }

        /// <summary>How much two runs are the same, from 0 to 1; two empty runs are the same.</summary>
        public static float Of(IReadOnlyList<int> first, IReadOnlyList<int> second) {
            int most = Math.Max(first.Count, second.Count);
            return most == 0 ? 1f : Longest(first: first, second: second) / (float)most;
        }

        /// <summary>
        /// Gives how much each pair of the runs is the same (pair 1 with 2, 1 with 3, then 2 with 3), and how many pairs are exactly
        /// the same order.
        /// </summary>
        public static List<float> Pairs(IReadOnlyList<List<int>> runs, out int same) {
            var pairs = new List<float>();
            same = 0;
            for (int i = 0; i < runs.Count; i++) {
                for (int j = i + 1; j < runs.Count; j++) {
                    pairs.Add(Of(first: runs[i], second: runs[j]));
                    if (runs[i].Count == runs[j].Count && Longest(first: runs[i], second: runs[j]) == runs[i].Count) {
                        same++;
                    }
                }
            }
            return pairs;
        }
    }
}
