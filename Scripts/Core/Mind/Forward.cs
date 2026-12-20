// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The sense of forward of the NPC before Home is seen: the heading of the body at its first call is the way ahead for the run,
    /// and a goal that is behind the body by more than BACK is not allowed (docs/modio_spec.md 13.40).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Forward {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the error of a float sum.</summary>
        const float ROOM = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far behind the body, in m, a goal may be.</summary>
        public const float BACK = 1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        float _across, _ahead;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True once the heading is kept.</summary>
        public bool Has { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Keeps the heading (degrees) as forward. The first call only: the later ones change nothing.</summary>
        public void Set(float heading_degrees) {
            if (Has) {
                return;
            }
            double turn = heading_degrees * (System.Math.PI / 180.0);
            _across = (float)System.Math.Sin(turn);
            _ahead = (float)System.Math.Cos(turn);
            Has = true;
        }

        /// <summary>How far the place is along forward from the start, in m.</summary>
        public float Progress(float x, float z) {
            return (x * _across) + (z * _ahead);
        }

        /// <summary>True when the goal is not behind the body by more than BACK. True when no forward is kept: the progress is 0 everywhere.</summary>
        public bool Allows(float body_x, float body_z, float goal_x, float goal_z) {
            return Progress(x: goal_x, z: goal_z) >= Progress(x: body_x, z: body_z) - BACK - ROOM;
        }
    }
}
