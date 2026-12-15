// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The cover of a panel over a face of a box, both flat shapes with sides along the world directions in one plane
    /// (docs/modio_spec.md 12.3; TASK-105). Pure functions that make no garbage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PanelCover {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The area of a shape of two ranges, or 0 when a range is empty.</summary>
        public static float Area(float low_first, float high_first, float low_second, float high_second) {
            if (high_first <= low_first || high_second <= low_second) {
                return 0f;
            }
            return (high_first - low_first) * (high_second - low_second);
        }

        /// <summary>The area that the panel (a, b) and the face (c, d) have in common.</summary>
        public static float Common(float panel_low_first, float panel_high_first, float panel_low_second, float panel_high_second, float face_low_first, float face_high_first, float face_low_second, float face_high_second) {
            return Area(low_first: Math.Max(panel_low_first, face_low_first), high_first: Math.Min(panel_high_first, face_high_first), low_second: Math.Max(panel_low_second, face_low_second), high_second: Math.Min(panel_high_second, face_high_second));
        }

        /// <summary>The longest that the panel (a, b) goes out over the face (c, d) on one side, or 0.</summary>
        public static float Out(float panel_low_first, float panel_high_first, float panel_low_second, float panel_high_second, float face_low_first, float face_high_first, float face_low_second, float face_high_second) {
            float most = Math.Max(face_low_first - panel_low_first, panel_high_first - face_high_first);
            most = Math.Max(most, Math.Max(face_low_second - panel_low_second, panel_high_second - face_high_second));
            return Math.Max(most, 0f);
        }
    }
}
