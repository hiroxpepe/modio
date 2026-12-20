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

        /// <summary>How far from the heading of the body a head-on heading may be, in degrees (13.49).</summary>
        public const float FAN = 100f;

        /// <summary>The step of the shift across a head-on heading, and the most of it, in m (13.49).</summary>
        public const float SHIFT = 0.5f, SHIFT_MOST = 1.5f;

        /// <summary>How near the place of the shift the body must be, in m, and the shift under which the place is not gone to.</summary>
        public const float THERE = 0.25f, SHIFT_LEAST = 0.2f;

        /// <summary>The look is made once in so many calls while the part is not on.</summary>
        public const int LOOK_EVERY = 6;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The ways of the body, for the look ahead.</summary>
        readonly Ways _ways;

        /// <summary>The heading kept, the height of the top, the time of the start and the time before which no climb begins.</summary>
        float _aim, _top;
        double _begun, _rest_until;

        /// <summary>The place of the shift that is gone to, and whether the body is on the way to it.</summary>
        float _to_x, _to_z;
        bool _going;

        /// <summary>The calls since the last look.</summary>
        int _calls;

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
        public bool Next(float x, float y, float z, float heading, bool grounded, double time, bool seek, out WalkButtons held) {
            held = WalkButtons.None;
            float feet = y - Guide.FEET;
            if (On) {
                if (!_going && feet >= _top - ROOM) {
                    On = false;
                    Climbs++;
                    return false;
                }
                if (time - _begun > TIME) {
                    On = false;
                    _going = false;
                    Failures++;
                    _rest_until = time + PAUSE;
                    return false;
                }
            } else {
                if (!grounded || time < _rest_until || !begin(x: x, z: z, heading: heading, feet: feet, time: time, seek: seek)) {
                    return false;
                }
            }
            if (_going) {
                if (Flat.Distance(from_x: x, from_z: z, to_x: _to_x, to_z: _to_z) < THERE) {
                    _going = false;
                    _begun = time;
                } else {
                    float turn_to = Flat.Turn(from: heading, to: Flat.Bearing(from_x: x, from_z: z, to_x: _to_x, to_z: _to_z));
                    held = System.Math.Abs(turn_to) > STEER ? (turn_to > 0f ? WalkButtons.Right : WalkButtons.Left) : WalkButtons.Run;
                    return true;
                }
            }
            float turn = Flat.Turn(from: heading, to: _aim);
            held = System.Math.Abs(turn) > STEER ? (turn > 0f ? WalkButtons.Right : WalkButtons.Left) : WalkButtons.Run | WalkButtons.Up;
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Looks for a block and begins the climb: along the heading only (13.48), or with seek on along the head-on headings with a shift
        /// (13.49). True when it begins.
        /// </summary>
        bool begin(float x, float z, float heading, float feet, double time, bool seek) {
            if (!seek) {
                if (!_ways.BlockAhead(x: x, z: z, heading: heading, length: AHEAD, feet: feet, top: out float top, face: out _)) {
                    return false;
                }
                start(aim: heading, top: top, time: time);
                _going = false;
                return true;
            }
            _calls++;
            if (_calls % LOOK_EVERY != 1) {
                return false;
            }
            float best = float.MaxValue, best_aim = 0f, best_top = 0f, best_x = 0f, best_z = 0f;
            for (int axis = 0; axis < 360; axis += 90) {
                float off = System.Math.Abs(Flat.Turn(from: heading, to: axis));
                if (off > FAN) {
                    continue;
                }
                double radians = axis * (System.Math.PI / 180.0);
                float across = (float)System.Math.Cos(radians), ahead = -(float)System.Math.Sin(radians);
                for (float shift = -SHIFT_MOST; shift <= SHIFT_MOST + 0.01f; shift += SHIFT) {
                    float from_x = x + (across * shift), from_z = z + (ahead * shift);
                    if (!_ways.BlockAhead(x: from_x, z: from_z, heading: axis, length: AHEAD, feet: feet, top: out float top, face: out float face)) {
                        continue;
                    }
                    float value = System.Math.Abs(shift) + (face * 0.5f) + (off / 90f);
                    if (value < best) {
                        best = value;
                        best_aim = axis;
                        best_top = top;
                        best_x = from_x;
                        best_z = from_z;
                    }
                }
            }
            if (best == float.MaxValue) {
                return false;
            }
            start(aim: best_aim, top: best_top, time: time);
            _to_x = best_x;
            _to_z = best_z;
            _going = Flat.Distance(from_x: x, from_z: z, to_x: best_x, to_z: best_z) > SHIFT_LEAST;
            return true;
        }

        /// <summary>Starts a climb at the aim and the top given.</summary>
        void start(float aim, float top, double time) {
            On = true;
            _aim = aim;
            _top = top;
            _begun = time;
        }
    }
}
