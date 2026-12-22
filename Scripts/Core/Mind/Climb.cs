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
    public sealed class Climb {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The phases: none, on the way to the place of the shift, at the face, and going back.</summary>
        const int OFF = 0, GO = 1, HIT = 2, BACKING = 3;

        /// <summary>How far past the face the middle of the block is looked at, in m (13.50).</summary>
        const float SIDE_IN = 0.1f;

        /// <summary>How far ahead of the body a floor must be at the top for the climb to be done, in m (13.52).</summary>
        const float TOP_AHEAD = 0.15f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far ahead a block is looked for, in m.</summary>
        public const float AHEAD = 3f;

        /// <summary>How far from the kept heading the body may be, in degrees, before it turns.</summary>
        public const float STEER = 8f;

        /// <summary>How near the top the feet must be for the climb to be done, in m.</summary>
        public const float ROOM = 0.1f;

        /// <summary>How long all the tries of a climb may take together, in seconds.</summary>
        public const double TIME = 8.0;

        /// <summary>How long a try may go with the body neither rising nor moving, in seconds (13.51).</summary>
        public const double STALL = 1.0;

        /// <summary>The rise that shows the body goes up, and the move that shows it goes on, in m (13.51).</summary>
        public const float RISE_LEAST = 0.1f, MOVED = 0.1f;

        /// <summary>How far the body goes back after a try that failed, in m (13.50).</summary>
        public const float BACK = 0.5f;

        /// <summary>How long the going back may take, in seconds.</summary>
        public const double BACK_TIME = 1.0;

        /// <summary>How many times the body goes back.</summary>
        public const int RETRIES = 2;

        /// <summary>How far from the place where a try began the body may go, in m: a run past this is given up (13.52).</summary>
        public const float TRY_MOST = 4f;

        /// <summary>How far under the feet of the start the body may be before the climb ends: it has fallen (13.50), in m.</summary>
        public const float FALL = 0.5f;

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

        /// <summary>The heading kept and the height of the top.</summary>
        float _aim, _top;

        /// <summary>The time before which no climb begins.</summary>
        double _rest_until;

        /// <summary>The place of the shift that is gone to, the place where the going back began, and the feet at the start and at the try.</summary>
        float _to_x, _to_z, _back_x, _back_z, _try_x, _try_z, _start_feet, _mark_x, _mark_z, _mark_feet;

        /// <summary>The phase.</summary>
        int _phase;

        /// <summary>The time of the start of all the tries, of the going back and of the mark.</summary>
        double _first, _back_begun, _mark_time;

        /// <summary>How many times the body went back.</summary>
        int _back_count;

        /// <summary>The calls since the last look.</summary>
        int _calls;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the part for the ways given.</summary>
        public Climb(Ways ways) {
            _ways = ways;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True while a climb is made.</summary>
        public bool On => _phase != OFF;

        /// <summary>The height of the top that is climbed to (0 when no climb is made).</summary>
        public float Top => On ? _top : 0f;

        /// <summary>How many climbs were done.</summary>
        public int Climbs { get; private set; }

        /// <summary>How many climbs were given up.</summary>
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
            if (_phase == OFF) {
                if (!grounded || time < _rest_until || !begin(x: x, z: z, heading: heading, feet: feet, time: time, seek: seek)) {
                    return false;
                }
            } else {
                if (_phase == HIT && grounded && feet >= _top - ROOM && onTop(x: x, z: z)) {
                    _phase = OFF;
                    Climbs++;
                    return false;
                }
                if (time - _first > TIME || feet < _start_feet - FALL) {
                    return giveUp(time: time);
                }
            }
            if (_phase == GO) {
                if (Flat.Distance(from_x: x, from_z: z, to_x: _to_x, to_z: _to_z) < THERE) {
                    startTry(x: x, z: z, feet: feet, time: time);
                } else {
                    float turn_to = Flat.Turn(from: heading, to: Flat.Bearing(from_x: x, from_z: z, to_x: _to_x, to_z: _to_z));
                    if (System.Math.Abs(turn_to) > STEER) {
                        mark(x: x, z: z, feet: feet, time: time);
                        held = turn_to > 0f ? WalkButtons.Right : WalkButtons.Left;
                        return true;
                    }
                    if (feet > _mark_feet + RISE_LEAST || Flat.Distance(from_x: x, from_z: z, to_x: _mark_x, to_z: _mark_z) > MOVED) {
                        mark(x: x, z: z, feet: feet, time: time);
                    }
                    if (time - _mark_time > STALL) {
                        startTry(x: x, z: z, feet: feet, time: time);
                    } else {
                        held = WalkButtons.Run | WalkButtons.Up;
                        return true;
                    }
                }
            }
            if (_phase == HIT && Flat.Distance(from_x: x, from_z: z, to_x: _try_x, to_z: _try_z) > TRY_MOST) {
                return giveUp(time: time);
            }
            if (_phase == HIT) {
                if (feet > _mark_feet + RISE_LEAST || Flat.Distance(from_x: x, from_z: z, to_x: _mark_x, to_z: _mark_z) > MOVED) {
                    mark(x: x, z: z, feet: feet, time: time);
                }
            }
            if (_phase == HIT && time - _mark_time > STALL) {
                if (_back_count >= RETRIES) {
                    return giveUp(time: time);
                }
                _back_count++;
                _phase = BACKING;
                _back_x = x;
                _back_z = z;
                _back_begun = time;
            }
            if (_phase == BACKING) {
                if (Flat.Distance(from_x: x, from_z: z, to_x: _back_x, to_z: _back_z) < BACK && time - _back_begun <= BACK_TIME) {
                    held = WalkButtons.Down;
                    return true;
                }
                startTry(x: x, z: z, feet: feet, time: time);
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
                start(aim: heading, top: top, feet: feet, time: time);
                startTry(x: x, z: z, feet: feet, time: time);
                return true;
            }
            _calls++;
            if (_calls % LOOK_EVERY != 1) {
                return false;
            }
            float best = float.MaxValue, best_aim = 0f, best_top = 0f, best_x = 0f, best_z = 0f, best_face = 0f, best_across = 0f, best_ahead = 0f;
            for (int way = 0; way < 360; way += 90) {
                float off = System.Math.Abs(Flat.Turn(from: heading, to: way));
                if (off > FAN) {
                    continue;
                }
                double angle = way * (System.Math.PI / 180.0);
                float across = (float)System.Math.Cos(angle), ahead = -(float)System.Math.Sin(angle);
                for (float shift = -SHIFT_MOST; shift <= SHIFT_MOST + 0.01f; shift += SHIFT) {
                    float from_x = x + (across * shift), from_z = z + (ahead * shift);
                    if (!_ways.BlockAhead(x: from_x, z: from_z, heading: way, length: AHEAD, feet: feet, top: out float top, face: out float face)) {
                        continue;
                    }
                    float value = System.Math.Abs(shift) + (face * 0.5f) + (off / 90f);
                    if (value < best) {
                        best = value;
                        best_aim = way;
                        best_top = top;
                        best_x = from_x;
                        best_z = from_z;
                        best_face = face;
                        best_across = across;
                        best_ahead = ahead;
                    }
                }
            }
            if (best == float.MaxValue) {
                return false;
            }
            if (_ways.BlockSide(x: best_x, z: best_z, heading: best_aim, at: best_face + SIDE_IN, feet: feet, middle: out float middle)) {
                best_x += best_across * middle;
                best_z += best_ahead * middle;
            }
            start(aim: best_aim, top: best_top, feet: feet, time: time);
            _to_x = best_x;
            _to_z = best_z;
            if (Flat.Distance(from_x: x, from_z: z, to_x: best_x, to_z: best_z) > SHIFT_LEAST) {
                _phase = GO;
                mark(x: x, z: z, feet: feet, time: time);
            } else {
                startTry(x: x, z: z, feet: feet, time: time);
            }
            return true;
        }

        /// <summary>Starts a climb at the aim and the top given.</summary>
        void start(float aim, float top, float feet, double time) {
            _phase = GO;
            _aim = aim;
            _top = top;
            _first = time;
            _start_feet = feet;
            _back_count = 0;
        }

        /// <summary>Starts a try at the face.</summary>
        void startTry(float x, float z, float feet, double time) {
            _phase = HIT;
            _try_x = x;
            _try_z = z;
            mark(x: x, z: z, feet: feet, time: time);
        }

        /// <summary>True when the body, and a point a little ahead of it along the aim, are over the top of the block (13.52).</summary>
        bool onTop(float x, float z) {
            double angle = _aim * (System.Math.PI / 180.0);
            return _ways.OnTop(x: x, z: z, top: _top) && _ways.OnTop(x: x + ((float)System.Math.Sin(angle) * TOP_AHEAD), z: z + ((float)System.Math.Cos(angle) * TOP_AHEAD), top: _top);
        }

        /// <summary>Marks the place, the feet and the time from which the body is seen to rise or move (13.51).</summary>
        void mark(float x, float z, float feet, double time) {
            _mark_x = x;
            _mark_z = z;
            _mark_feet = feet;
            _mark_time = time;
        }

        /// <summary>Ends the climb as one that was given up: a failure, and the pause. Gives false.</summary>
        bool giveUp(double time) {
            _phase = OFF;
            Failures++;
            _rest_until = time + PAUSE;
            return false;
        }
    }
}
