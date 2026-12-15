// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// How far the faces of the boxes of a level are from the steps of 1, 0.5 and 0.25
    /// (docs/modio_spec.md 12.2; TASK-105). Pure functions that make no garbage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class BoxSteps {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The face is on no step.</summary>
        public const int OFF = 0;

        /// <summary>The face is on a multiple of 1.</summary>
        public const int ON_ONE = 1;

        /// <summary>The face is on a multiple of 0.5 (and on none of 1).</summary>
        public const int ON_HALF = 2;

        /// <summary>The face is on a multiple of 0.25 (and on none of 0.5).</summary>
        public const int ON_QUARTER = 3;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The distance from the value to the nearest multiple of the step.</summary>
        public static float Gap(float value, float step) {
            float nearest = (float)Math.Floor(value / step + 0.5f) * step;
            return Math.Abs(value - nearest);
        }

        /// <summary>The biggest step that the value is on, within the allowed gap: ON_ONE, ON_HALF, ON_QUARTER or OFF.</summary>
        public static int Class(float value, float allowed) {
            if (Gap(value: value, step: 1f) <= allowed) {
                return ON_ONE;
            }
            if (Gap(value: value, step: 0.5f) <= allowed) {
                return ON_HALF;
            }
            if (Gap(value: value, step: 0.25f) <= allowed) {
                return ON_QUARTER;
            }
            return OFF;
        }

        /// <summary>
        /// Counts the 6 faces of every box by class into counts (4 places, set to 0 first) and gives in biggest the
        /// biggest gap to a multiple of 0.25. A row is: middle across, bottom, middle ahead, size across, up, ahead.
        /// </summary>
        public static void Count(float[,] boxes, float allowed, int[] counts, out float biggest) {
            for (int place = 0; place < counts.Length; place++) {
                counts[place] = 0;
            }
            biggest = 0f;
            for (int n = 0; n < boxes.GetLength(0); n++) {
                float half_across = boxes[n, 3] / 2f, half_ahead = boxes[n, 5] / 2f;
                add(value: boxes[n, 0] - half_across, allowed: allowed, counts: counts, biggest: ref biggest);
                add(value: boxes[n, 0] + half_across, allowed: allowed, counts: counts, biggest: ref biggest);
                add(value: boxes[n, 1], allowed: allowed, counts: counts, biggest: ref biggest);
                add(value: boxes[n, 1] + boxes[n, 4], allowed: allowed, counts: counts, biggest: ref biggest);
                add(value: boxes[n, 2] - half_ahead, allowed: allowed, counts: counts, biggest: ref biggest);
                add(value: boxes[n, 2] + half_ahead, allowed: allowed, counts: counts, biggest: ref biggest);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Counts one face in its class and keeps the biggest gap to a multiple of 0.25.
        static void add(float value, float allowed, int[] counts, ref float biggest) {
            counts[Class(value: value, allowed: allowed)]++;
            float gap = Gap(value: value, step: 0.25f);
            if (gap > biggest) {
                biggest = gap;
            }
        }
    }
}
