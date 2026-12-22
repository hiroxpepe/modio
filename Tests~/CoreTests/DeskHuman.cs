// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A body on the desk that takes the same buttons as Human of germio and moves by the rules of
    /// docs/modio_spec.md §11.5 (TASK-062). Test equipment: the NPC is checked with it before the PC.
    /// Not kept: the move by the side of a block, the sound and the pictures.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class DeskHuman {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>One frame, in seconds.</summary>
        public const float FRAME = 1f / 120f;

        /// <summary>One step of the forces, in seconds.</summary>
        public const float FORCE_STEP = 0.02f;

        /// <summary>How far the place of the body is over its feet.</summary>
        public const float FEET = 0.055f;

        /// <summary>How wide the body is, from its middle.</summary>
        public const float WIDE = 0.15f;

        /// <summary>How high the body is.</summary>
        public const float HIGH = 0.8f;

        /// <summary>What one push adds to the speed ahead.</summary>
        public const float PUSH = Push.PUSH;

        /// <summary>The whole speed under which a walk is pushed.</summary>
        public const float WALK_LIMIT = 1.5f;

        /// <summary>The whole speed under which a run is pushed.</summary>
        public const float RUN_LIMIT = Push.RUN_LIMIT;

        /// <summary>How much the speed across goes down on the ground, a second a second.</summary>
        public const float RUB = 5.6f;

        /// <summary>The speed up of a jump with up held and no run.</summary>
        public const float WALK_JUMP = 4.8f;

        /// <summary>The speed of a turn, in degrees a second.</summary>
        public const float TURN = 120f;

        /// <summary>The speed of a climb.</summary>
        public const float CLIMB = 1.5f;

        /// <summary>A side no higher than this over the feet does not stop the body.</summary>
        public const float STEP_OVER = 0.05f;

        /// <summary>How many frames back the height is looked at when the body lands.</summary>
        public const int LAND_FRAMES = 9;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The boxes of the level.</summary>
        readonly float[,] _boxes;

        /// <summary>The heights of the last frames, the newest first.</summary>
        readonly float[] _heights = new float[LAND_FRAMES + 1];

        /// <summary>The speed, across, up and ahead.</summary>
        float _speed_x, _speed_y, _speed_z;

        /// <summary>The whole speed at the last step of the forces.</summary>
        float _whole_speed;

        /// <summary>The buttons of the frame before.</summary>
        WalkButtons _before;

        /// <summary>What the next step of the forces is to do.</summary>
        bool _walk, _run, _stop, _jump, _cut;

        /// <summary>The seconds left before the going up is cut, or under 0.</summary>
        float _cut_in = -1f;

        /// <summary>The time kept for the next step of the forces.</summary>
        float _kept;

        /// <summary>True while the fall is on.</summary>
        bool _fall = true;

        /// <summary>The box under the feet, or -1.</summary>
        int _under = -1;

        /// <summary>The boxes the RayBox is in, one bit a box.</summary>
        ulong _ray_in;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Puts the body in a level, on the ground.</summary>
        public DeskHuman(float[,] boxes, float x, float y, float z, float heading, float speed_x, float speed_y, float speed_z) {
            _boxes = boxes;
            Put(x: x, y: y, z: z, heading: heading, speed_x: speed_x, speed_y: speed_y, speed_z: speed_z, grounded: true, before: WalkButtons.None, kept: 0f);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The place of the body, across.</summary>
        public float X { get; private set; }

        /// <summary>The place of the body, 0.055 over its feet.</summary>
        public float Y { get; private set; }

        /// <summary>The place of the body, ahead.</summary>
        public float Z { get; private set; }

        /// <summary>The way the body faces, in degrees: 0 is ahead, 90 is across.</summary>
        public float Heading { get; private set; }

        /// <summary>True when the body takes itself to be on the ground, as Human does.</summary>
        public bool Grounded { get; private set; }

        /// <summary>True while the body climbs.</summary>
        public bool Climbing { get; private set; }

        /// <summary>The speed across the ground.</summary>
        public float Speed => (float)Math.Sqrt((_speed_x * _speed_x) + (_speed_z * _speed_z));

        /// <summary>The speed up.</summary>
        public float SpeedUp => _speed_y;

        /// <summary>The speed across (the x part).</summary>
        public float SpeedAcross => _speed_x;

        /// <summary>The speed ahead (the z part).</summary>
        public float SpeedAhead => _speed_z;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Puts the body at a state, with the buttons of the frame before and the time kept for the next force step. No garbage.</summary>
        public void Put(float x, float y, float z, float heading, float speed_x, float speed_y, float speed_z, bool grounded, WalkButtons before, float kept) {
            X = x;
            Y = y;
            Z = z;
            Heading = heading;
            _speed_x = speed_x;
            _speed_y = speed_y;
            _speed_z = speed_z;
            _whole_speed = wholeSpeed();
            _before = before;
            _walk = _run = _stop = _jump = _cut = false;
            _cut_in = -1f;
            _kept = kept;
            _fall = true;
            Climbing = false;
            Grounded = grounded;
            _under = grounded ? boxUnder(feet: y - FEET) : -1;
            _ray_in = rayIn();
            for (int n = 0; n < _heights.Length; n++) {
                _heights[n] = y;
            }
        }

        /// <summary>One frame of 1/120 second.</summary>
        public void Step(WalkButtons held) {
            Step(held: held, time: FRAME);
        }

        /// <summary>One frame of a time, as the game gave it.</summary>
        public void Step(WalkButtons held, float time) {
            bool up = (held & WalkButtons.Up) != 0, down = (held & WalkButtons.Down) != 0;
            bool run = (held & WalkButtons.Run) != 0, jump = (held & WalkButtons.Jump) != 0;
            bool up_before = (_before & WalkButtons.Up) != 0, down_before = (_before & WalkButtons.Down) != 0;
            bool run_before = (_before & WalkButtons.Run) != 0, jump_before = (_before & WalkButtons.Jump) != 0;
            bool ready = Grounded && !Climbing;
            // Idle, walk, run and stop, as the frames of Human set them.
            if (!up && !down && ready) {
                _walk = _run = _jump = false;
            }
            if (up && !run && ready) {
                _walk = true;
                _run = false;
            }
            if (up && run && !Climbing) {
                _run = true;
                _walk = false;
            }
            if (((up_before && !up) || (down_before && !down)) && ready) {
                _stop = true;
            }
            // Jump and cut.
            if (jump && !jump_before && ready) {
                Grounded = false;
                _under = -1;
                _jump = true;
            }
            if (!jump && jump_before && !Grounded) {
                _cut = true;
            }
            // Turn.
            if (!Climbing) {
                int turn = (held & WalkButtons.Right) != 0 ? 1 : (held & WalkButtons.Left) != 0 ? -1 : 0;
                Heading += turn * TURN * time;
            }
            // Climb.
            if (Climbing && up) {
                Y += CLIMB * time;
            }
            if (Climbing && run_before && !run) {
                Climbing = false;
                _fall = true;
            }
            if (_cut_in >= 0f) {
                _cut_in -= time;
                if (_cut_in < 0f && _speed_y > 0f) {
                    _speed_y = 0f;
                }
            }
            _kept += time;
            while (_kept >= FORCE_STEP) {
                _kept -= FORCE_STEP;
                force(held: held);
            }
            ray(run: run);
            for (int n = _heights.Length - 1; n > 0; n--) {
                _heights[n] = _heights[n - 1];
            }
            _heights[0] = Y;
            _before = held;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // One step of the forces, 0.02 second.
        void force(WalkButtons held) {
            _whole_speed = wholeSpeed();
            double way = Heading * Math.PI / 180.0;
            float ahead_x = (float)Math.Sin(way), ahead_z = (float)Math.Cos(way);
            if (_walk && _whole_speed < WALK_LIMIT) {
                _speed_x += ahead_x * PUSH;
                _speed_z += ahead_z * PUSH;
                _walk = false;
            }
            if (_run && _whole_speed < RUN_LIMIT) {
                _speed_x += ahead_x * PUSH;
                _speed_z += ahead_z * PUSH;
                _run = false;
            }
            if (_stop) {
                _speed_x = _speed_y = _speed_z = 0f;
                _stop = false;
            }
            if (_jump) {
                bool up = (held & WalkButtons.Up) != 0 || (held & WalkButtons.Down) != 0;
                _speed_y += (held & WalkButtons.Run) != 0 || !up ? JumpFlight.UP_SPEED : WALK_JUMP;
                _fall = true;
                _jump = false;
            }
            if (_cut) {
                _cut_in = JumpFlight.CUT_LAG;
                _cut = false;
            }
            bool on = _under >= 0;
            if (_fall && !on) {
                _speed_y -= JumpFlight.FALL * FORCE_STEP;
            }
            if (on) {
                float speed = Speed;
                if (speed > 0f) {
                    float less = Math.Max(0f, speed - (RUB * FORCE_STEP)) / speed;
                    _speed_x *= less;
                    _speed_z *= less;
                }
            }
            // Across and ahead, one after the other, stopped by a side.
            float feet = Y - FEET;
            float next_x = X + (_speed_x * FORCE_STEP);
            bool in_a_side = sideAt(x: X, z: Z, feet: feet);
            if (!in_a_side && sideAt(x: next_x, z: Z, feet: feet)) {
                _speed_x = 0f;
            } else {
                X = next_x;
            }
            float next_z = Z + (_speed_z * FORCE_STEP);
            if (!in_a_side && sideAt(x: X, z: next_z, feet: feet)) {
                _speed_z = 0f;
            } else {
                Z = next_z;
            }
            // Up and down.
            if (Climbing) {
                return;
            }
            float feet_before = Y - FEET;
            float feet_now = feet_before + (_speed_y * FORCE_STEP);
            if (_speed_y > 0f && headAt(feet: feet_now)) {
                _speed_y = 0f;
                feet_now = feet_before;
            }
            int under = _speed_y <= 0f ? boxUnder(feet: feet_before) : -1;
            if (under >= 0 && feet_now <= topOf(box: under)) {
                Y = topOf(box: under) + FEET;
                if (under != _under) {
                    land(box: under);
                }
                _speed_y = 0f;
                _under = under;
            } else {
                Y = feet_now + FEET;
                _under = -1;
            }
        }

        // The body comes down on a box, as the touch of Human takes it.
        void land(int box) {
            Grounded = true;
            _fall = true;
            if (isBlock(box: box)) {
                _speed_x = _speed_y = _speed_z = 0f;
                return;
            }
            if (Math.Round(Y, 1, MidpointRounding.AwayFromZero) != Math.Round(_heights[LAND_FRAMES - 1], 1, MidpointRounding.AwayFromZero)) {
                _speed_x = _speed_y = _speed_z = 0f;
            }
        }

        // The RayBox going into a box starts a climb; out of every box, it ends it.
        void ray(bool run) {
            ulong now = rayIn();
            ulong came_in = now & ~_ray_in;
            if (came_in != 0 && run && !Climbing) {
                Climbing = true;
                _fall = false;
                _speed_y = 0f;
            }
            if (now == 0 && _ray_in != 0 && Climbing) {
                Climbing = false;
                _fall = true;
            }
            _ray_in = now;
        }

        // The boxes the RayBox is in.
        ulong rayIn() {
            double way = Heading * Math.PI / 180.0;
            float middle_x = X + ((float)Math.Sin(way) * 0.225f), middle_z = Z + ((float)Math.Cos(way) * 0.225f);
            float low = (Y - FEET) + 0.0425f, high = (Y - FEET) + 0.4675f;
            ulong found = 0;
            for (int n = 0; n < _boxes.GetLength(0) && n < 64; n++) {
                if (high <= _boxes[n, 1] || low >= topOf(box: n)) {
                    continue;
                }
                if (Math.Abs(middle_x - _boxes[n, 0]) < (_boxes[n, 3] / 2f) + 0.0625f && Math.Abs(middle_z - _boxes[n, 2]) < (_boxes[n, 5] / 2f) + 0.0625f) {
                    found |= 1UL << n;
                }
            }
            return found;
        }

        // True when the body at this place would be in the side of a box.
        bool sideAt(float x, float z, float feet) {
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                if (topOf(box: n) - feet <= STEP_OVER || _boxes[n, 1] >= feet + HIGH) {
                    continue;
                }
                if (Math.Abs(x - _boxes[n, 0]) < (_boxes[n, 3] / 2f) + WIDE && Math.Abs(z - _boxes[n, 2]) < (_boxes[n, 5] / 2f) + WIDE) {
                    return true;
                }
            }
            return false;
        }

        // True when the head of the body would be in a box from under it.
        bool headAt(float feet) {
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                if (_boxes[n, 1] < feet + HIGH - 0.2f || _boxes[n, 1] > feet + HIGH) {
                    continue;
                }
                if (Math.Abs(X - _boxes[n, 0]) < (_boxes[n, 3] / 2f) + WIDE && Math.Abs(Z - _boxes[n, 2]) < (_boxes[n, 5] / 2f) + WIDE) {
                    return true;
                }
            }
            return false;
        }

        // The box with the highest top under the feet, or -1.
        int boxUnder(float feet) {
            int found = -1;
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                float top = topOf(box: n);
                if (top > feet + STEP_OVER) {
                    continue;
                }
                if (Math.Abs(X - _boxes[n, 0]) > _boxes[n, 3] / 2f || Math.Abs(Z - _boxes[n, 2]) > _boxes[n, 5] / 2f) {
                    continue;
                }
                if (found < 0 || top > topOf(box: found)) {
                    found = n;
                }
            }
            return found;
        }

        // The top of a box.
        float topOf(int box) {
            return _boxes[box, 1] + _boxes[box, 4];
        }

        // True when a box is a block: no more than 1 across.
        bool isBlock(int box) {
            return _boxes[box, 3] <= 1f;
        }

        // The whole speed.
        float wholeSpeed() {
            return (float)Math.Sqrt((_speed_x * _speed_x) + (_speed_y * _speed_y) + (_speed_z * _speed_z));
        }
    }
}
