// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A level on the desk, with one body crossing it (modio TASK-043). The
    /// body is a point, moved by the numbers of a jump of docs/modio_spec.md
    /// 5.7. The ground ahead follows the rule of the GroundProbe of germio,
    /// written again here, as Scripts/Core names nothing of germio, with the
    /// ground seen as a line cast down from SEEN_OVER over the feet.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class DeskWorld {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The time of one frame.</summary>
        public const float FRAME = 1f / 120f;

        /// <summary>How tall the body is: a box with its base over this is over the head.</summary>
        public const float BODY_HEIGHT = 0.8f;

        /// <summary>How fast the body turns, in degrees a second.</summary>
        public const float TURN_SPEED = 120f;

        /// <summary>The step of the ground ahead, as in germio.</summary>
        public const float STEP = 0.05f;

        /// <summary>How much lower ground may be and still be under the feet, as in germio.</summary>
        public const float DROP = 0.5f;

        /// <summary>How much higher ground must be to be a rise, as in germio.</summary>
        public const float RISE = 0.25f;

        /// <summary>The push of a run, as Human.cs (12 times 7.5 a second, each second).</summary>
        public const float AIR_PUSH = 90f;

        /// <summary>How far over the feet the ground ahead is looked for (over the most a jump goes up).</summary>
        public const float SEEN_OVER = 2f;

        /// <summary>The frames from letting b go to the stop of going up (0.05 seconds).</summary>
        public const int CUT_FRAMES = 6;

        /// <summary>The top speed going back (Human, _BACKWARD_SPEED_LIMIT).</summary>
        public const float BACK_SPEED = 1f;

        /// <summary>The speed of a climb (ClimbUp of stemic).</summary>
        public const float CLIMB_SPEED = 1.5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The level.</summary>
        readonly DeskLevel _level;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Puts a body on the ground at the start of the level, facing +z.</summary>
        public DeskWorld(DeskLevel level) {
            _level = level;
            X = 0f;
            Z = 0f;
            Y = groundUnder(x: 0f, z: 0f, feet: 10f) ?? 0f;
            OnGround = true;
            HomeY = groundUnder(x: level.HomeX, z: level.HomeZ, feet: 100f) ?? 0f;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>Where the body is, across.</summary>
        public float X { get; private set; }

        /// <summary>The height of the feet.</summary>
        public float Y { get; private set; }

        /// <summary>Where the body is, ahead.</summary>
        public float Z { get; private set; }

        /// <summary>The way the body faces, in degrees.</summary>
        public float Heading { get; private set; }

        /// <summary>True when the body stands on the ground.</summary>
        public bool OnGround { get; private set; }

        /// <summary>True when the body went under the height that takes it away.</summary>
        public bool TakenAway { get; private set; }

        /// <summary>The height of the ground under Home.</summary>
        public float HomeY { get; }

        /// <summary>True when the body meets Home.</summary>
        public bool HomeMet => Math.Abs(X - _level.HomeX) <= 0.4f && Math.Abs(Z - _level.HomeZ) <= 0.4f && Math.Abs(Y - HomeY) <= 1f;

        /// <summary>How many climbs started.</summary>
        public int Climbs { get; private set; }

        /// <summary>The speed across the ground, of any way.</summary>
        public float AheadSpeed => (float) Math.Sqrt((_speed_x * _speed_x) + (_speed_z * _speed_z));

        /// <summary>The speed across.</summary>
        float _speed_x;

        /// <summary>The speed up.</summary>
        float _speed_y;

        /// <summary>The speed ahead.</summary>
        float _speed_z;

        /// <summary>The last motion on the ground, other than a jump.</summary>
        CrossingMotion _ground_motion = CrossingMotion.Idle;

        /// <summary>True while the body climbs.</summary>
        bool _climbing;

        /// <summary>True when a wall stopped the body in the last frame.</summary>
        bool _walled;

        /// <summary>Frames until a cut jump stops going up, or -1.</summary>
        int _cut_in = -1;

        /// <summary>True when the look under way needs the room over the head.</summary>
        bool _room_needed;

        /// <summary>The boxes near the way of the look under way.</summary>
        readonly int[] _near = new int[64];

        /// <summary>How many of _near are kept.</summary>
        int _near_count;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The ground ahead, the way of <paramref name="way"/> degrees, by the rule of germio.</summary>
        public Ahead Look(float way) {
            double turned = way * Math.PI / 180.0;
            float way_x = (float) Math.Sin(turned);
            float way_z = (float) Math.Cos(turned);
            nearTheWay(way_x: way_x, way_z: way_z);
            float edge = -1f;
            float gap = -1f;
            float next = 0f;
            float rise = -1f;
            float rise_height = 0f;
            float drop = -1f;
            int steps = (int) Math.Round(Crossing.REACH / STEP);
            for (int i = 0; i <= steps; i++) {
                float distance = i * STEP;
                float? height = groundSeen(x: X + (way_x * distance), z: Z + (way_z * distance), feet: Y);
                bool under = height.HasValue && height.Value >= Y - DROP;
                if (rise < 0f && edge < 0f && height.HasValue && height.Value > Y + RISE) {
                    rise = distance;
                    rise_height = height.Value - Y;
                }
                if (edge < 0f) {
                    if (!under) {
                        edge = distance;
                        drop = height.HasValue ? Y - height.Value : -1f;
                    }
                    continue;
                }
                if (under) {
                    gap = distance - edge;
                    next = height!.Value - Y;
                    break;
                }
            }
            float near = rise >= 0f && (edge < 0f || rise < edge) ? rise : edge;
            // Only a jump near at hand needs the room over the head; the desk looks no further, to stay quick.
            _room_needed = near >= 0f && near <= Crossing.APPROACH;
            float start;
            float level;
            if (rise >= 0f && (edge < 0f || rise < edge)) {
                start = rise;
                level = Y + rise_height;
            } else if (edge >= 0f && gap >= 0f) {
                start = edge + gap;
                level = Y + next;
            } else if (edge >= 0f && drop >= 0f) {
                start = edge;
                level = Y - drop;
            } else {
                return new Ahead(edge_distance: edge, gap_length: gap, next_height: next, rise_distance: rise, rise_height: rise_height, drop_height: drop, head_room: roomOver(way_x: way_x, way_z: way_z, end: Crossing.REACH));
            }
            float land_length = Crossing.REACH - start;
            for (int i = (int) Math.Round(start / STEP); i <= steps; i++) {
                float distance = i * STEP;
                float? height = groundSeen(x: X + (way_x * distance), z: Z + (way_z * distance), feet: Y);
                if (!height.HasValue || height.Value < level - DROP || height.Value > level + RISE) {
                    land_length = distance - start;
                    break;
                }
            }
            return new Ahead(edge_distance: edge, gap_length: gap, next_height: next, rise_distance: rise, rise_height: rise_height, drop_height: drop, next_length: land_length, head_room: roomOver(way_x: way_x, way_z: way_z, end: start + land_length));
        }

        /// <summary>One frame: the body turns toward <paramref name="want"/> degrees and does <paramref name="motion"/>.</summary>
        public void Frame(CrossingMotion motion, float want) {
            float turn = Crossing.Turned(degrees: want - Heading);
            float most = TURN_SPEED * FRAME;
            Heading = Crossing.Turned(degrees: Heading + Math.Max(-most, Math.Min(most, turn)));
            double turned = Heading * Math.PI / 180.0;
            if (_climbing) {
                climb(motion: motion, turned: turned);
                return;
            }
            if (OnGround) {
                if (motion != CrossingMotion.Jump && motion != CrossingMotion.Keep && motion != CrossingMotion.CutJump) {
                    _ground_motion = motion;
                }
                float speed_on_ground = _ground_motion == CrossingMotion.Run ? Crossing.RUN_SPEED : _ground_motion == CrossingMotion.Walk ? Crossing.WALK_SPEED : _ground_motion == CrossingMotion.Back ? -BACK_SPEED : 0f;
                _speed_x = speed_on_ground * (float) Math.Sin(turned);
                _speed_z = speed_on_ground * (float) Math.Cos(turned);
                if (motion == CrossingMotion.Jump) {
                    // As Human: a jump with up held and not y is of the power of a walk; any other, 1.25 times it.
                    _speed_y = _ground_motion == CrossingMotion.Walk ? Crossing.WALK_JUMP_SPEED : Crossing.JUMP_SPEED;
                    OnGround = false;
                    _cut_in = -1;
                }
            } else if (motion == CrossingMotion.CutJump && _cut_in < 0 && _speed_y > 0f) {
                // As Human: a jump cut short stops going up 0.05 seconds after b is let go.
                _cut_in = CUT_FRAMES;
            }
            if (_cut_in > 0) {
                _cut_in--;
                if (_cut_in == 0 && _speed_y > 0f) {
                    _speed_y = 0f;
                }
            }
            if (!OnGround) {
                _speed_y -= Crossing.FALL * FRAME;
                bool running = motion == CrossingMotion.Run;
                float speed = (float) Math.Sqrt((_speed_x * _speed_x) + (_speed_y * _speed_y) + (_speed_z * _speed_z));
                if (running && speed < Crossing.RUN_SPEED) {
                    // As Human.cs: the push of a run goes on in the air while the whole speed is under the top speed.
                    _speed_x += AIR_PUSH * FRAME * (float) Math.Sin(turned);
                    _speed_z += AIR_PUSH * FRAME * (float) Math.Cos(turned);
                }
            }
            float next_x = X + (_speed_x * FRAME);
            float next_z = Z + (_speed_z * FRAME);
            float next_y = Y + (_speed_y * FRAME);
            bool walled = wall(x: next_x, z: next_z, feet: Math.Max(Y, next_y));
            if (walled) {
                next_x = X;
                next_z = Z;
                _speed_x = 0f;
                _speed_z = 0f;
                if (OnGround && _ground_motion == CrossingMotion.Run && !_walled) {
                    // As the climb of stemic: it starts only at the frame the RayBox goes into the block, with y held.
                    _climbing = true;
                    OnGround = false;
                    _speed_y = 0f;
                    Climbs++;
                }
            }
            _walled = walled;
            if (_climbing) {
                return;
            }
            if (_speed_y > 0f && head(x: next_x, z: next_z, from: Y + BODY_HEIGHT, to: next_y + BODY_HEIGHT)) {
                _speed_y = 0f;
                next_y = Y;
            }
            X = next_x;
            Z = next_z;
            float? ground = groundUnder(x: X, z: Z, feet: Math.Max(Y, next_y));
            if (OnGround) {
                if (ground.HasValue && ground.Value >= Y - 0.05f) {
                    Y = ground.Value;
                } else {
                    OnGround = false;
                    _speed_y = 0f;
                }
            } else if (_speed_y <= 0f && ground.HasValue && next_y <= ground.Value) {
                Y = ground.Value;
                _speed_y = 0f;
                OnGround = true;
            } else {
                Y = next_y;
            }
            if (Y < _level.FallAway) {
                TakenAway = true;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>One frame of a climb: up at CLIMB_SPEED while the motion is a run; over the top, the climb ends. Any other motion lets the body fall.</summary>
        void climb(CrossingMotion motion, double turned) {
            if (motion != CrossingMotion.Run && motion != CrossingMotion.Keep) {
                _climbing = false;
                _speed_y = 0f;
                return;
            }
            Y += CLIMB_SPEED * FRAME;
            float ahead_x = X + (STEP * (float) Math.Sin(turned));
            float ahead_z = Z + (STEP * (float) Math.Cos(turned));
            if (!wall(x: ahead_x, z: ahead_z, feet: Y)) {
                _climbing = false;
                _walled = false;
                OnGround = true;
                _speed_y = 0f;
            }
        }

        /// <summary>The highest top under a place that the feet stand over or step up to, of a box not over the head; null when none.</summary>
        float? groundUnder(float x, float z, float feet) {
            float? best = null;
            float[,] boxes = _level.Boxes;
            for (int i = 0; i < boxes.GetLength(0); i++) {
                if (!over(i: i, x: x, z: z)) {
                    continue;
                }
                float top = boxes[i, 1] + boxes[i, 4];
                if (boxes[i, 1] >= feet + BODY_HEIGHT || top > feet + Crossing.WALK_UP + 0.001f) {
                    if (top > feet + Crossing.WALK_UP + 0.001f && boxes[i, 1] < feet + BODY_HEIGHT) {
                        // a box too high to step up to: still its top, for the ground ahead.
                        if (!best.HasValue || top > best.Value) {
                            best = top;
                        }
                    }
                    continue;
                }
                if (!best.HasValue || top > best.Value) {
                    best = top;
                }
            }
            return best;
        }

        /// <summary>The ground seen at a place, as a line cast down from SEEN_OVER over the feet would find it: the highest top no higher than that; null when none.</summary>
        float? groundSeen(float x, float z, float feet) {
            float? best = null;
            float[,] boxes = _level.Boxes;
            for (int n = 0; n < _near_count; n++) {
                int i = _near[n];
                float top = boxes[i, 1] + boxes[i, 4];
                if (over(i: i, x: x, z: z) && top <= feet + SEEN_OVER && (!best.HasValue || top > best.Value)) {
                    best = top;
                }
            }
            return best;
        }

        /// <summary>The least room over the feet from the feet to end, the way given: the base of a box over the way whose top is more than SEEN_OVER over the feet; -1 when none.</summary>
        float roomOver(float way_x, float way_z, float end) {
            float room = -1f;
            if (!_room_needed) {
                return room;
            }
            float[,] boxes = _level.Boxes;
            int steps = (int) Math.Round(end / STEP);
            for (int step = 0; step <= steps; step++) {
                float distance = step * STEP;
                float x = X + (way_x * distance);
                float z = Z + (way_z * distance);
                for (int n = 0; n < _near_count; n++) {
                    int i = _near[n];
                    float top = boxes[i, 1] + boxes[i, 4];
                    if (over(i: i, x: x, z: z) && top > Y + SEEN_OVER && boxes[i, 1] > Y && (room < 0f || boxes[i, 1] - Y < room)) {
                        room = boxes[i, 1] - Y;
                    }
                }
            }
            return room;
        }

        /// <summary>Keeps the boxes the way of a look may pass over, as far as REACH, to keep the look quick.</summary>
        void nearTheWay(float way_x, float way_z) {
            float[,] boxes = _level.Boxes;
            float end_x = X + (way_x * Crossing.REACH);
            float end_z = Z + (way_z * Crossing.REACH);
            _near_count = 0;
            for (int i = 0; i < boxes.GetLength(0); i++) {
                float half_x = boxes[i, 3] * 0.5f;
                float half_z = boxes[i, 5] * 0.5f;
                if (Math.Max(X, end_x) < boxes[i, 0] - half_x || Math.Min(X, end_x) > boxes[i, 0] + half_x || Math.Max(Z, end_z) < boxes[i, 2] - half_z || Math.Min(Z, end_z) > boxes[i, 2] + half_z) {
                    continue;
                }
                _near[_near_count++] = i;
            }
        }

        /// <summary>True when a box too high to step up to stands at the place.</summary>
        bool wall(float x, float z, float feet) {
            float[,] boxes = _level.Boxes;
            for (int i = 0; i < boxes.GetLength(0); i++) {
                float top = boxes[i, 1] + boxes[i, 4];
                if (over(i: i, x: x, z: z) && top > feet + Crossing.WALK_UP && boxes[i, 1] < feet + BODY_HEIGHT) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when the base of a box lies between two heights of the head.</summary>
        bool head(float x, float z, float from, float to) {
            float[,] boxes = _level.Boxes;
            for (int i = 0; i < boxes.GetLength(0); i++) {
                if (over(i: i, x: x, z: z) && boxes[i, 1] >= from && boxes[i, 1] <= to) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when the place is over box i.</summary>
        bool over(int i, float x, float z) {
            float[,] boxes = _level.Boxes;
            return Math.Abs(x - boxes[i, 0]) <= boxes[i, 3] * 0.5f && Math.Abs(z - boxes[i, 2]) <= boxes[i, 5] * 0.5f;
        }
    }
}
