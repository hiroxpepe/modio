// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.World;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye of the NPC, with the numbers of the game, that looks as CellWalkEdge.Update does: down at the feet when it must, and then for the
    /// goal (docs/route_sim_spec.md 3.1).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RouteEye {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The numbers of Sight of germio: how high over the body the eye is, how far it sees, and the half of its yaw and of its pitch.</summary>
        public const float HEIGHT = 1.6f, REACH = 30f, HALF_YAW = 90f, HALF_PITCH = 45f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Known _know;
        readonly FeetLook _feet;
        readonly IRouteGoal? _goal;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the eye over what an NPC knows, for a goal or for none.</summary>
        public RouteEye(Known know, IRouteGoal? goal) {
            _know = know;
            _goal = goal;
            _feet = new FeetLook(know: know);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True once the goal was in sight.</summary>
        public bool Found { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>One look from a body with its feet at the place. True when the goal comes into sight for the first time.</summary>
        public bool Look(float x, float feet, float z, float heading, float fear, bool grounded) {
            float up = feet + Guide.FEET + HEIGHT, reach = SightLimit.Reach(reach: REACH, fear: fear);
            bool look_down = _feet.Needed(x: x, feet: feet, z: z, grounded: grounded);
            _know.Look(eye_x: x, eye_y: up, eye_z: z, heading_degrees: heading, reach: reach, half_yaw: HALF_YAW, half_pitch: HALF_PITCH, look_down: look_down);
            if (Found || _goal is null || !_goal.Seen(know: _know, eye_x: x, eye_y: up, eye_z: z, heading: heading, reach: reach)) {
                return false;
            }
            Found = true;
            return true;
        }
    }
}
