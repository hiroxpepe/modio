// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The climb of a block by a part of its own, with no search and no way (docs/modio_spec.md 13.48): when a block of 1 m or less is on the
    /// line ahead of the body, the body goes straight at it with B held, hits it and climbs.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Climber {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far ahead a block is looked for, in m.</summary>
        public const float AHEAD = 3f;

        /// <summary>How far from the kept heading the body may be, in degrees, before it turns.</summary>
        public const float STEER = 8f;

        /// <summary>How near the top the feet must be for the climb to be done, in m.</summary>
        public const float ROOM = 0.1f;

        /// <summary>How long a climb may take, in seconds.</summary>
        public const double TIME = 4.0;

        /// <summary>How long it waits after a climb that did not end, in seconds.</summary>
        public const double PAUSE = 2.0;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The ways of the body, for the look ahead.</summary>
        readonly Ways _ways;

        /// <summary>The heading kept, the height of the top, the time of the start and the time before which no climb begins.</summary>
        float _aim, _top;
        double _begun, _rest_until;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the part for the ways given.</summary>
        public Climber(Ways ways) {
            _ways = ways;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True while a climb is made.</summary>
        public bool On { get; private set; }

        /// <summary>The height of the top that is climbed to (0 when no climb is made).</summary>
        public float Top => On ? _top : 0f;

        /// <summary>How many climbs were done.</summary>
        public int Climbs { get; private set; }

        /// <summary>How many climbs did not end in 4 seconds.</summary>
        public int Failures { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// True when the part gives the buttons of this call: a climb is on or begins now. False when the climb ends, or when there is none
        /// to make.
        /// </summary>
        public bool Next(float x, float y, float z, float heading, bool grounded, double time, out WalkButtons held) {
            held = WalkButtons.None;
            float feet = y - Guide.FEET;
            if (On) {
                if (feet >= _top - ROOM) {
                    On = false;
                    Climbs++;
                    return false;
                }
                if (time - _begun > TIME) {
                    On = false;
                    Failures++;
                    _rest_until = time + PAUSE;
                    return false;
                }
            } else {
                if (!grounded || time < _rest_until || !_ways.BlockAhead(x: x, z: z, heading: heading, length: AHEAD, feet: feet, top: out float top, face: out _)) {
                    return false;
                }
                On = true;
                _aim = heading;
                _top = top;
                _begun = time;
            }
            float turn = Flat.Turn(from: heading, to: _aim);
            held = System.Math.Abs(turn) > STEER ? (turn > 0f ? WalkButtons.Right : WalkButtons.Left) : WalkButtons.Run | WalkButtons.Up;
            return true;
        }
    }
}
