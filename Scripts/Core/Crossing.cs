// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>The motion one tick of crossing asks for. Keep is "nothing new".</summary>
    public enum CrossingMotion {
        Keep,

        Idle,

        Run,

        Jump,

        Stop
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The ground ahead, as plain numbers: the same six as the GroundLook of
    /// germio. A distance of -1 means none was found.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct Ahead {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the numbers of the ground ahead.</summary>
        public Ahead(float edge_distance, float gap_length, float next_height, float rise_distance, float rise_height, float drop_height) {
            EdgeDistance = edge_distance;
            GapLength = gap_length;
            NextHeight = next_height;
            RiseDistance = rise_distance;
            RiseHeight = rise_height;
            DropHeight = drop_height;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The first place with no ground under the feet, or -1.</summary>
        public float EdgeDistance { get; }

        /// <summary>From the edge to the next ground under the feet, or -1.</summary>
        public float GapLength { get; }

        /// <summary>That next ground less the height of the feet, or 0.</summary>
        public float NextHeight { get; }

        /// <summary>The first place where the ground is over the feet, or -1.</summary>
        public float RiseDistance { get; }

        /// <summary>That ground less the height of the feet, or 0.</summary>
        public float RiseHeight { get; }

        /// <summary>At the edge, the height of the feet less the ground there, or -1.</summary>
        public float DropHeight { get; }
    }

    /// <summary>What one tick of crossing picked.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct CrossingPick {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a pick.</summary>
        public CrossingPick(CrossingMotion motion, bool blocked, float blocked_distance) {
            Motion = motion;
            Blocked = blocked;
            BlockedDistance = blocked_distance;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The motion asked for.</summary>
        public CrossingMotion Motion { get; }

        /// <summary>True when the way is shut.</summary>
        public bool Blocked { get; }

        /// <summary>How far ahead the way is shut, or -1.</summary>
        public float BlockedDistance { get; }
    }

    /// <summary>What one step of a crossing deed gives back.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct CrossingStep {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a step.</summary>
        public CrossingStep(CrossingMotion motion, float turn, bool done) {
            Motion = motion;
            Turn = turn;
            Done = done;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The motion asked for.</summary>
        public CrossingMotion Motion { get; }

        /// <summary>The turn still to make, in degrees; more than 0 is to the right.</summary>
        public float Turn { get; }

        /// <summary>True when Home is met.</summary>
        public bool Done { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Picks the motion over a gap or a step, from what is seen ahead.
    ///
    /// See docs/modio_spec.md 5.7, and TASK-042 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Crossing {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A rise the body goes up of itself.</summary>
        public const float WALK_UP = 0.3f;

        /// <summary>How near an edge or a rise a jump starts.</summary>
        public const float TAKE_OFF = 0.3f;

        /// <summary>The most a body goes down off an edge.</summary>
        public const float FALL_MOST = 3f;

        /// <summary>The speed up at the start of a running jump.</summary>
        public const float JUMP_SPEED = 6f;

        /// <summary>The top speed ahead, running.</summary>
        public const float RUN_SPEED = 3.25f;

        /// <summary>How fast a body falls.</summary>
        public const float FALL = 9.81f;

        /// <summary>A turn over this many degrees is made before moving.</summary>
        public const float FACE_NEAR = 10f;

        /// <summary>A kept place less than this many degrees off a way shuts it.</summary>
        public const float WAY_SHUT = 15f;

        /// <summary>How far ahead the ground is seen.</summary>
        public const float REACH = 6f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>The ways tried, off the line to Home, in degrees, in order.</summary>
        public static readonly float[] WAYS = { 0f, 30f, -30f, 60f, -60f, 90f, -90f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>True when a running jump goes <paramref name="length"/> ahead and <paramref name="rise"/> up.</summary>
        public static bool CanJump(float length, float rise) {
            double root = ((double) JUMP_SPEED * JUMP_SPEED) - (2.0 * FALL * rise);
            if (root < 0.0) {
                return false;
            }
            double time = (JUMP_SPEED + Math.Sqrt(root)) / FALL;
            return RUN_SPEED * time >= length;
        }

        /// <summary>The motion of one tick.</summary>
        public static CrossingPick Pick(bool on_ground, Ahead ahead) {
            if (!on_ground) {
                return new CrossingPick(motion: CrossingMotion.Keep, blocked: false, blocked_distance: -1f);
            }
            bool rise_first = ahead.RiseDistance >= 0f && (ahead.EdgeDistance < 0f || ahead.RiseDistance < ahead.EdgeDistance);
            if (rise_first) {
                if (ahead.RiseHeight <= WALK_UP || ahead.RiseDistance > TAKE_OFF) {
                    return go(motion: CrossingMotion.Run);
                }
                if (CanJump(length: ahead.RiseDistance, rise: ahead.RiseHeight)) {
                    return go(motion: CrossingMotion.Jump);
                }
                return new CrossingPick(motion: CrossingMotion.Stop, blocked: true, blocked_distance: ahead.RiseDistance);
            }
            if (ahead.EdgeDistance < 0f || ahead.EdgeDistance > TAKE_OFF) {
                return go(motion: CrossingMotion.Run);
            }
            if (ahead.GapLength >= 0f && CanJump(length: ahead.EdgeDistance + ahead.GapLength, rise: ahead.NextHeight)) {
                return go(motion: CrossingMotion.Jump);
            }
            if (ahead.DropHeight >= 0f && ahead.DropHeight <= FALL_MOST) {
                return go(motion: CrossingMotion.Run);
            }
            return new CrossingPick(motion: CrossingMotion.Stop, blocked: true, blocked_distance: ahead.EdgeDistance);
        }

        /// <summary>The angle of the way to a place x and z off, in degrees: 0 is +z, 90 is +x.</summary>
        public static float WayOf(float x, float z) {
            return (float) (Math.Atan2(x, z) * 180.0 / Math.PI);
        }

        /// <summary>An angle put between -180 and 180.</summary>
        public static float Turned(float degrees) {
            float turned = degrees % 360f;
            if (turned > 180f) {
                turned -= 360f;
            } else if (turned < -180f) {
                turned += 360f;
            }
            return turned;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A pick of an open way.</summary>
        static CrossingPick go(CrossingMotion motion) {
            return new CrossingPick(motion: motion, blocked: false, blocked_distance: -1f);
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One NPC's crossing: the ways tried, and the places that shut a way.
    ///
    /// See docs/modio_spec.md 5.7, and TASK-042 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CrossingDeed {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many places that shut a way are kept; the oldest goes first.</summary>
        public const int KEPT_MOST = 64;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The x of each kept place.</summary>
        readonly float[] _kept_x = new float[KEPT_MOST];

        /// <summary>The z of each kept place.</summary>
        readonly float[] _kept_z = new float[KEPT_MOST];

        /// <summary>How many places were ever kept.</summary>
        int _kept;

        /// <summary>The place in Crossing.WAYS of the way tried.</summary>
        int _way;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>One tick of the deed.</summary>
        public CrossingStep Step(float x, float z, float heading, float home_x, float home_z, bool on_ground, bool home_met, Ahead facing, Ahead to_home) {
            if (home_met) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: 0f, done: true);
            }
            float home_way = Crossing.WayOf(x: home_x - x, z: home_z - z);
            if (_way != 0 && on_ground && !Crossing.Pick(on_ground: true, ahead: to_home).Blocked) {
                _way = 0;
            }
            float turn = Crossing.Turned(degrees: home_way + Crossing.WAYS[_way] - heading);
            if (on_ground && Math.Abs(turn) > Crossing.FACE_NEAR) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: turn, done: false);
            }
            CrossingPick pick = Crossing.Pick(on_ground: on_ground, ahead: facing);
            if (pick.Blocked) {
                double way = heading * Math.PI / 180.0;
                keep(x: x + ((float) Math.Sin(way) * pick.BlockedDistance), z: z + ((float) Math.Cos(way) * pick.BlockedDistance));
                nextWay(x: x, z: z, home_way: home_way);
                return new CrossingStep(motion: CrossingMotion.Stop, turn: turn, done: false);
            }
            return new CrossingStep(motion: pick.Motion, turn: turn, done: false);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Keeps a place that shut a way.</summary>
        void keep(float x, float z) {
            int at = _kept % KEPT_MOST;
            _kept_x[at] = x;
            _kept_z[at] = z;
            _kept++;
        }

        /// <summary>Goes to the next way with no kept place on it; after the last, back to the first.</summary>
        void nextWay(float x, float z, float home_way) {
            int ways = Crossing.WAYS.Length;
            for (int step = 1; step <= ways; step++) {
                int next = (_way + step) % ways;
                if (!shut(x: x, z: z, way: home_way + Crossing.WAYS[next])) {
                    _way = next;
                    return;
                }
            }
            _way = (_way + 1) % ways;
        }

        /// <summary>True when a kept place, as far as Crossing.REACH, is less than Crossing.WAY_SHUT degrees off the way.</summary>
        bool shut(float x, float z, float way) {
            int count = Math.Min(_kept, KEPT_MOST);
            for (int i = 0; i < count; i++) {
                float x_far = _kept_x[i] - x;
                float z_far = _kept_z[i] - z;
                if ((x_far * x_far) + (z_far * z_far) > Crossing.REACH * Crossing.REACH) {
                    continue;
                }
                if (Math.Abs(Crossing.Turned(degrees: Crossing.WayOf(x: x_far, z: z_far) - way)) < Crossing.WAY_SHUT) {
                    return true;
                }
            }
            return false;
        }
    }
}
