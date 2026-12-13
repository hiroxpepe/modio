// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the nature of the NPC does to its sight: route point Sight (docs/route_points_spec.md
    /// 2 and 6). The reach is shorter when fear is high.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class SightLimit {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much of the reach is lost at full fear: 0.5 is half; a first guess, set and not measured.</summary>
        public const float MOST_SHRINK = 0.5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// The reach of the eye when fear is from 0 (none) to 1 (full): the reach times 1 less MOST_SHRINK times fear.
        /// A fear under 0 is taken as 0, and a fear over 1 as 1. The answer is never 0 unless the reach is 0.
        /// </summary>
        public static float Reach(float reach, float fear) {
            float kept = fear < 0f ? 0f : (fear > 1f ? 1f : fear);
            return reach * (1f - (MOST_SHRINK * kept));
        }
    }
}
