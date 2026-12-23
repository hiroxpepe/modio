// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The climb of a block of 1 m or less (docs/modio_spec.md 13.48 to 13.53, 13.58 and 13.59): the guide gives it the block of a step of the way. The body
    /// goes to the middle of the face, then straight at it with B held, hits it and climbs. It does not look for a block by itself.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Climb {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The phases: none, on the way to the place of the shift, at the face, and going back.</summary>
        const int OFF = 0, GO = 1, HIT = 2, BACKING = 3;

        /// <summary>How far past the face the middle of the block is looked at, in m (13.50).</summary>
        const float SIDE_IN = 0.1f;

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

        /// <summary>How far before the face a climb is to begin, in m, and how near the face the body is said to be at it (13.58).</summary>
        public const float BEFORE = 0.5f, AT_FACE = 0.3f;

        /// <summary>How near the place of the shift the body must be, in m, and the shift under which the place is not gone to.</summary>
        public const float THERE = 0.25f, SHIFT_LEAST = 0.2f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The ways of the body, for the look ahead.</summary>
        readonly Ways _ways;

        /// <summary>The heading kept and the height of the top.</summary>
        float _aim, _top;

        /// <summary>The place of the shift that is gone to, the place where the going back began, and the feet at the start and at the try.</summary>
        float _to_x, _to_z, _back_x, _back_z, _try_x, _try_z, _start_feet, _mark_x, _mark_z, _mark_feet;

        /// <summary>The phase.</summary>
        int _phase;

        /// <summary>The time of the start of all the tries, of the going back and of the mark.</summary>
        double _first, _back_begun, _mark_time;

        /// <summary>How many times the body went back.</summary>
        int _back_count;

        /// <summary>True when the body is at the face at the start, so that it goes back once before the first try (13.58).</summary>
        bool _back_first;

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

        /// <summary>True when the last climb was done; false while one is made, and after one that was given up (13.58).</summary>
        public bool Done { get; private set; }

        /// <summary>How many climbs were done.</summary>
        public int Climbs { get; private set; }

        /// <summary>How many climbs were given up.</summary>
        public int Failures { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The direction of a climb (0, 90, 180 or -90 degrees), from the place before it to a place on the top (13.58).</summary>
        public static float AimOf(float from_x, float from_z, float block_x, float block_z) {
            float across = block_x - from_x, ahead = block_z - from_z;
            return System.Math.Abs(across) > System.Math.Abs(ahead) ? (across > 0f ? 90f : -90f) : ahead > 0f ? 0f : 180f;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Begins the climb of the block that is at (block_x, block_z), toward the aim (0, 90, 180 or -90 degrees), from the place of the
        /// body (docs/modio_spec.md 13.58). A body that is off the middle of the face goes to the place before it first; a body that is at the
        /// face goes back once first, when there is floor behind it.
        /// </summary>
        public void Begin(float x, float z, float feet, float aim, float top, float block_x, float block_z, double time) {
            _aim = aim;
            _top = top;
            _first = time;
            _start_feet = feet;
            _back_count = 0;
            _back_first = false;
            Done = false;
            if (middleOf(x: x, z: z, feet: feet, aim: aim, block_x: block_x, block_z: block_z, middle: out float middle, face: out float face)) {
                if (System.Math.Abs(middle) > SHIFT_LEAST && Place(x: x, z: z, feet: feet, aim: aim, block_x: block_x, block_z: block_z, to_x: out _to_x, to_z: out _to_z)) {
                    _phase = GO;
                    mark(x: x, z: z, feet: feet, time: time);
                    return;
                }
                Flat.Ray(heading: aim, across: out float across, ahead: out float ahead);
                _back_first = face <= AT_FACE && _ways.FloorLine(from_x: x, from_z: z, to_x: x - (across * BEFORE), to_z: z - (ahead * BEFORE), feet: feet);
            }
            startTry(x: x, z: z, feet: feet, time: time);
        }

        /// <summary>
        /// The place before a block to begin its climb from: on the line of the middle of the face, BEFORE or more from the face, with floor all
        /// the way to it. False when there is no such place, or no block along the aim.
        /// </summary>
        public bool Place(float x, float z, float feet, float aim, float block_x, float block_z, out float to_x, out float to_z) {
            to_x = x;
            to_z = z;
            if (!middleOf(x: x, z: z, feet: feet, aim: aim, block_x: block_x, block_z: block_z, middle: out float middle, face: out float face)) {
                return false;
            }
            Flat.Ray(heading: aim, across: out float across, ahead: out float ahead);
            float back = System.Math.Max(0f, BEFORE - (face - Ways.LINE_STEP));
            to_x = x + (ahead * middle) - (across * back);
            to_z = z - (across * middle) - (ahead * back);
            return _ways.FloorLine(from_x: x, from_z: z, to_x: to_x, to_z: to_z, feet: feet);
        }

        /// <summary>True when the part gives the buttons of this call: a climb is on. False when the climb ends, or when none was begun.</summary>
        public bool Next(float x, float y, float z, float heading, bool grounded, double time, out WalkButtons held) {
            held = WalkButtons.None;
            if (_phase == OFF) {
                return false;
            }
            float feet = y - Guide.FEET;
            if (_phase == HIT && grounded && feet >= _top - ROOM && _ways.OverTop(x: x, z: z, top: _top)) {
                _phase = OFF;
                Done = true;
                Climbs++;
                return false;
            }
            if (time - _first > TIME || feet < _start_feet - FALL) {
                return giveUp();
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
                return giveUp();
            }
            if (_phase == HIT) {
                if (feet > _mark_feet + RISE_LEAST || Flat.Distance(from_x: x, from_z: z, to_x: _mark_x, to_z: _mark_z) > MOVED) {
                    mark(x: x, z: z, feet: feet, time: time);
                }
            }
            if (_phase == HIT && time - _mark_time > STALL) {
                if (_back_count >= RETRIES) {
                    return giveUp();
                }
                _back_count++;
                startBack(x: x, z: z, time: time);
            }
            if (_phase == BACKING) {
                if (Flat.Distance(from_x: x, from_z: z, to_x: _back_x, to_z: _back_z) < BACK && time - _back_begun <= BACK_TIME) {
                    held = WalkButtons.Down;
                    return true;
                }
                startTry(x: x, z: z, feet: feet, time: time);
            }
            float turn = Flat.Turn(from: heading, to: _aim);
            if (System.Math.Abs(turn) > STEER) {
                mark(x: x, z: z, feet: feet, time: time);
                held = turn > 0f ? WalkButtons.Right : WalkButtons.Left;
                return true;
            }
            if (_back_first) {
                startBack(x: x, z: z, time: time);
                held = WalkButtons.Down;
                return true;
            }
            held = WalkButtons.Run | WalkButtons.Up;
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// The middle of the face of the block, across the line from the place along the aim (right is positive), and how far the face is. The line
        /// is the one of the body, or, when it meets no block, the one that goes to the block that is given. The middle of a face that is wider than
        /// a block is where the line is. False when no line meets a block.
        /// </summary>
        bool middleOf(float x, float z, float feet, float aim, float block_x, float block_z, out float middle, out float face) {
            Flat.Ray(heading: aim, across: out float across, ahead: out float ahead);
            middle = 0f;
            if (!_ways.BlockAhead(x: x, z: z, heading: aim, length: AHEAD, feet: feet, top: out _, face: out face)) {
                middle = ((block_x - x) * ahead) - ((block_z - z) * across);
                if (!_ways.BlockAhead(x: x + (ahead * middle), z: z - (across * middle), heading: aim, length: AHEAD, feet: feet, top: out _, face: out face)) {
                    return false;
                }
            }
            if (_ways.BlockSide(x: x + (ahead * middle), z: z - (across * middle), heading: aim, at: face + SIDE_IN, feet: feet, middle: out float more)) {
                middle += more;
            }
            return true;
        }

        /// <summary>Starts a try at the face.</summary>
        void startTry(float x, float z, float feet, double time) {
            _phase = HIT;
            _try_x = x;
            _try_z = z;
            mark(x: x, z: z, feet: feet, time: time);
        }

        /// <summary>Starts to go back from the face.</summary>
        void startBack(float x, float z, double time) {
            _phase = BACKING;
            _back_first = false;
            _back_x = x;
            _back_z = z;
            _back_begun = time;
        }

        /// <summary>Marks the place, the feet and the time from which the body is seen to rise or move (13.51).</summary>
        void mark(float x, float z, float feet, double time) {
            _mark_x = x;
            _mark_z = z;
            _mark_feet = feet;
            _mark_time = time;
        }

        /// <summary>Ends the climb as one that was given up: a failure. Gives false.</summary>
        bool giveUp() {
            _phase = OFF;
            Failures++;
            return false;
        }
    }
}
