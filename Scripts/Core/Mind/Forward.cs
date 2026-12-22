// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The sense of forward of the NPC before Home is seen: the heading of the body at its first call is the way ahead for the run,
    /// and a goal that is behind the highest ahead place of the body by more than BACK is not allowed (docs/modio_spec.md 13.40).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Forward {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float sum.</summary>
        const float ROOM = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far behind the highest ahead place of the body, in m, a goal may be.</summary>
        public const float BACK = 1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        float _across, _ahead;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The most progress the body has been at, in m; below any place until the first Reach.</summary>
        public float Reached { get; private set; } = float.NegativeInfinity;

        /// <summary>True once the heading is kept.</summary>
        public bool Has { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Keeps the heading (degrees) as forward. The first call only: the later ones change nothing.</summary>
        public void Set(float heading_degrees) {
            if (Has) {
                return;
            }
            Flat.Ray(heading: heading_degrees, across: out _across, ahead: out _ahead);
            Has = true;
        }

        /// <summary>Keeps the place of the body when it is the most ahead so far. Nothing happens before the heading is kept.</summary>
        public void Reach(float x, float z) {
            if (!Has) {
                return;
            }
            float progress = Progress(x: x, z: z);
            if (progress > Reached) {
                Reached = progress;
            }
        }

        /// <summary>How far the place is along forward from the start, in m.</summary>
        public float Progress(float x, float z) {
            return (x * _across) + (z * _ahead);
        }

        /// <summary>True when the goal is not behind the highest ahead place of the body, or the body now, by more than BACK. True when no forward is kept: the progress is 0 everywhere. The room is what a goal may be more behind, for a look that must leave nothing out.</summary>
        public bool Allows(float body_x, float body_z, float goal_x, float goal_z, float room = 0f) {
            float from = System.Math.Max(Progress(x: body_x, z: body_z), Reached);
            return Progress(x: goal_x, z: goal_z) >= from - BACK - ROOM - room;
        }
    }
}
