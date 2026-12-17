// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using Modio.Core.Route;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>The motion one tick of crossing asks for. Keep is "nothing new"; CutJump is the abort_jump of germio; Back is going back.</summary>
    public enum CrossingMotion {
        Keep,

        Idle,

        Run,

        Jump,

        Stop,

        Walk,

        CutJump,

        Back
    }

    /// <summary>A way of jumping (docs/modio_spec.md 5.7, The length of a jump).</summary>
    public enum CrossingJump {
        None,

        Run,

        Walk,

        ShortRun,

        ShortWalk,

        Still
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
        public Ahead(float edge_distance, float gap_length, float next_height, float rise_distance, float rise_height, float drop_height, float next_length = -1f, float head_room = -1f) {
            EdgeDistance = edge_distance;
            GapLength = gap_length;
            NextHeight = next_height;
            RiseDistance = rise_distance;
            RiseHeight = rise_height;
            DropHeight = drop_height;
            NextLength = next_length;
            HeadRoom = head_room;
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

        /// <summary>How long the ground landed on goes on, from where it starts, or -1.</summary>
        public float NextLength { get; }

        /// <summary>The least room over the feet on the way of a jump, or -1 when nothing is over the head.</summary>
        public float HeadRoom { get; }
    }

    /// <summary>The way of a jump, picked before it starts.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct CrossingPlan {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a plan.</summary>
        public CrossingPlan(CrossingJump way, float aim, float landing, float rise) {
            Way = way;
            Aim = aim;
            Landing = landing;
            Rise = rise;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The way of jumping, or None.</summary>
        public CrossingJump Way { get; }

        /// <summary>For Still, the speed ahead to push up to in the air.</summary>
        public float Aim { get; }

        /// <summary>Where it comes down, ahead of where the jump starts.</summary>
        public float Landing { get; }

        /// <summary>The height of the ground landed on, over the feet.</summary>
        public float Rise { get; }
    }

    /// <summary>What one tick of crossing picked.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct CrossingPick {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a pick.</summary>
        public CrossingPick(CrossingMotion motion, bool blocked, float blocked_distance, CrossingPlan plan = default) {
            Motion = motion;
            Blocked = blocked;
            BlockedDistance = blocked_distance;
            Plan = plan;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The motion asked for.</summary>
        public CrossingMotion Motion { get; }

        /// <summary>True when the way is shut.</summary>
        public bool Blocked { get; }

        /// <summary>How far ahead the way is shut, or -1.</summary>
        public float BlockedDistance { get; }

        /// <summary>The plan of the jump ahead, when there is one.</summary>
        public CrossingPlan Plan { get; }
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
        public const float FACE_NEAR = 5f;

        /// <summary>A kept place less than this many degrees off a way shuts it.</summary>
        public const float WAY_SHUT = 15f;

        /// <summary>How tall the body is.</summary>
        public const float BODY_HEIGHT = 0.8f;

        /// <summary>The top speed ahead, walking.</summary>
        public const float WALK_SPEED = 1.5f;

        /// <summary>The speed up at the start of a walk jump.</summary>
        public const float WALK_JUMP_SPEED = 4.8f;

        /// <summary>How long after the start a short jump is cut.</summary>
        public const float CUT_AFTER = 0.1f;

        /// <summary>How far in from each end of the ground landed on a body comes down.</summary>
        public const float LAND_MARGIN = 0.3f;

        /// <summary>The push of a run, each second.</summary>
        public const float PUSH = 90f;

        /// <summary>The time of one step of a flight.</summary>
        public const float FRAME = 1f / 120f;

        /// <summary>How near an edge or a rise the way of the jump is taken up.</summary>
        public const float APPROACH = 1f;

        /// <summary>How far from a step to climb the body must be before it runs at it (TASK-048).</summary>
        public const float CLIMB_BACK = 1.1f;

        /// <summary>The highest step that is climbed: 1 was measured; a higher one may be the top of a box with room under it (TASK-048).</summary>
        public const float CLIMB_MOST = 1f;

        /// <summary>How far ahead the ground is seen.</summary>
        public const float REACH = 6f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>The ways tried, off the line to Home, in degrees, in order.</summary>
        public static readonly float[] WAYS = { 0f, 30f, -30f, 60f, -60f, 90f, -90f };

        /// <summary>The speeds ahead a still jump may push up to, in order.</summary>
        public static readonly float[] STILL_SPEEDS = { 0.75f, 1.5f, 2.25f, 3.25f };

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

        /// <summary>True when the rise comes first, is too high to walk up and no higher than CLIMB_MOST: a step to climb, with no gap before it (TASK-048).</summary>
        public static bool CanClimb(Ahead ahead) {
            return riseFirst(ahead: ahead) && ahead.RiseHeight > WALK_UP && ahead.RiseHeight <= CLIMB_MOST + 0.001f;
        }

        /// <summary>Where a jump comes down at the height rise, ahead of where it starts, or -1.</summary>
        public static float Flight(CrossingJump way, float aim, float rise, float head_room = -1f) {
            bool walk = way == CrossingJump.Walk || way == CrossingJump.ShortWalk;
            bool cut = way == CrossingJump.ShortRun || way == CrossingJump.ShortWalk;
            bool run = way == CrossingJump.Run || way == CrossingJump.ShortRun;
            float ahead_speed = run ? RUN_SPEED : walk ? WALK_SPEED : 0f;
            float up_speed = walk ? WALK_JUMP_SPEED : JUMP_SPEED;
            float top = way == CrossingJump.Still ? aim : RUN_SPEED;
            float distance = 0f;
            float height = 0f;
            float highest = 0f;
            bool was_cut = false;
            int cut_step = (int) Math.Round(CUT_AFTER / FRAME);
            int steps = (int) Math.Round(3f / FRAME);
            for (int i = 0; i < steps; i++) {
                if (cut && !was_cut && i + 1 >= cut_step && up_speed > 0f) {
                    up_speed = 0f;
                    was_cut = true;
                }
                up_speed -= FALL * FRAME;
                bool push = run || (way == CrossingJump.Still && height >= rise + 0.1f && ahead_speed < aim);
                if (push && Math.Sqrt((ahead_speed * ahead_speed) + (up_speed * up_speed)) < RUN_SPEED) {
                    ahead_speed = Math.Min(top, ahead_speed + (PUSH * FRAME));
                }
                distance += ahead_speed * FRAME;
                height += up_speed * FRAME;
                highest = Math.Max(highest, height);
                if (head_room >= 0f && highest + BODY_HEIGHT > head_room) {
                    return -1f;
                }
                if (up_speed < 0f && height <= rise) {
                    return highest >= rise ? distance : -1f;
                }
            }
            return -1f;
        }

        /// <summary>The way of jumping that comes down nearest the middle of the ground landed on.</summary>
        public static CrossingPlan Plan(Ahead ahead) {
            bool rise_first = riseFirst(ahead: ahead);
            float first;
            float start;
            float rise;
            bool drop = false;
            if (rise_first) {
                first = ahead.RiseDistance;
                start = ahead.RiseDistance;
                rise = ahead.RiseHeight;
            } else if (ahead.EdgeDistance >= 0f && ahead.GapLength >= 0f) {
                first = ahead.EdgeDistance;
                start = ahead.EdgeDistance + ahead.GapLength;
                rise = ahead.NextHeight;
            } else if (ahead.EdgeDistance >= 0f && ahead.DropHeight >= 0f) {
                first = ahead.EdgeDistance;
                start = ahead.EdgeDistance;
                rise = -ahead.DropHeight;
                drop = true;
            } else {
                return new CrossingPlan(way: CrossingJump.None, aim: 0f, landing: -1f, rise: 0f);
            }
            float take = Math.Max(0f, first - TAKE_OFF);
            float length = ahead.NextLength;
            float low = start + LAND_MARGIN - take;
            float high = length < 0f ? low + 1f : start + length - LAND_MARGIN - take;
            if (high < low) {
                low = start - take;
                high = start + length - take;
            }
            float middle = (low + high) / 2f;
            CrossingPlan best = new CrossingPlan(way: CrossingJump.None, aim: 0f, landing: -1f, rise: rise);
            float nearest = float.MaxValue;
            if (drop) {
                float fall_time = (float) Math.Sqrt(2.0 * ahead.DropHeight / FALL);
                consider(way: CrossingJump.Walk, aim: 0f, landing: first - take + (WALK_SPEED * fall_time), rise: rise, low: low, high: high, middle: middle, best: ref best, nearest: ref nearest);
                consider(way: CrossingJump.Run, aim: 0f, landing: first - take + (RUN_SPEED * fall_time), rise: rise, low: low, high: high, middle: middle, best: ref best, nearest: ref nearest);
                return best;
            }
            consider(way: CrossingJump.Run, aim: 0f, landing: Flight(way: CrossingJump.Run, aim: 0f, rise: rise, head_room: ahead.HeadRoom), rise: rise, low: low, high: high, middle: middle, best: ref best, nearest: ref nearest);
            consider(way: CrossingJump.Walk, aim: 0f, landing: Flight(way: CrossingJump.Walk, aim: 0f, rise: rise, head_room: ahead.HeadRoom), rise: rise, low: low, high: high, middle: middle, best: ref best, nearest: ref nearest);
            consider(way: CrossingJump.ShortRun, aim: 0f, landing: Flight(way: CrossingJump.ShortRun, aim: 0f, rise: rise, head_room: ahead.HeadRoom), rise: rise, low: low, high: high, middle: middle, best: ref best, nearest: ref nearest);
            consider(way: CrossingJump.ShortWalk, aim: 0f, landing: Flight(way: CrossingJump.ShortWalk, aim: 0f, rise: rise, head_room: ahead.HeadRoom), rise: rise, low: low, high: high, middle: middle, best: ref best, nearest: ref nearest);
            foreach (float aim in STILL_SPEEDS) {
                consider(way: CrossingJump.Still, aim: aim, landing: Flight(way: CrossingJump.Still, aim: aim, rise: rise, head_room: ahead.HeadRoom), rise: rise, low: low, high: high, middle: middle, best: ref best, nearest: ref nearest);
            }
            return best;
        }

        /// <summary>The motion of one tick.</summary>
        public static CrossingPick Pick(bool on_ground, Ahead ahead) {
            if (!on_ground) {
                return new CrossingPick(motion: CrossingMotion.Keep, blocked: false, blocked_distance: -1f);
            }
            bool rise_first = riseFirst(ahead: ahead);
            if (rise_first && ahead.RiseHeight <= WALK_UP) {
                return go(motion: CrossingMotion.Run);
            }
            if (!rise_first && ahead.EdgeDistance < 0f) {
                return go(motion: CrossingMotion.Run);
            }
            float first = rise_first ? ahead.RiseDistance : ahead.EdgeDistance;
            if (first > APPROACH) {
                return go(motion: CrossingMotion.Run);
            }
            CrossingPlan plan = Plan(ahead: ahead);
            if (plan.Way == CrossingJump.None) {
                if (first > TAKE_OFF) {
                    return go(motion: CrossingMotion.Run);
                }
                return new CrossingPick(motion: CrossingMotion.Stop, blocked: true, blocked_distance: first);
            }
            bool slow = plan.Way == CrossingJump.Walk || plan.Way == CrossingJump.ShortWalk || plan.Way == CrossingJump.Still;
            CrossingMotion approach = slow ? CrossingMotion.Walk : CrossingMotion.Run;
            bool drop = !rise_first && ahead.GapLength < 0f;
            CrossingMotion motion = first > TAKE_OFF || drop ? approach : CrossingMotion.Jump;
            return new CrossingPick(motion: motion, blocked: false, blocked_distance: -1f, plan: plan);
        }

        /// <summary>The motion in the air, by the plan of a jump: the step of the air given (1 is the first), the height now, and the height when the jump started.</summary>
        public static CrossingMotion AirMotion(CrossingPlan plan, int air_steps, float y, float jump_y, float ahead_speed) {
            switch (plan.Way) {
                case CrossingJump.ShortRun:
                    return air_steps == 1 ? CrossingMotion.CutJump : CrossingMotion.Run;
                case CrossingJump.ShortWalk:
                    return air_steps == 1 ? CrossingMotion.CutJump : CrossingMotion.Idle;
                case CrossingJump.Run:
                    return CrossingMotion.Run;
                case CrossingJump.Still:
                    return y >= jump_y + plan.Rise + 0.1f && ahead_speed < plan.Aim ? CrossingMotion.Run : CrossingMotion.Idle;
                default:
                    return CrossingMotion.Idle;
            }
        }

        /// <summary>The name in germio of a motion (one of the seven doing-states); Keep gives <paramref name="last"/>.</summary>
        public static string MotionName(CrossingMotion motion, string last) {
            switch (motion) {
                case CrossingMotion.Idle:
                    return "idle";
                case CrossingMotion.Run:
                    return "run";
                case CrossingMotion.Walk:
                    return "walk";
                case CrossingMotion.Jump:
                    return "jump";
                case CrossingMotion.CutJump:
                    return "abort_jump";
                case CrossingMotion.Stop:
                    return "stop";
                case CrossingMotion.Back:
                    return "backward";
                default:
                    return last;
            }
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

        /// <summary>True when a rise comes before any edge.</summary>
        static bool riseFirst(Ahead ahead) {
            return ahead.RiseDistance >= 0f && (ahead.EdgeDistance < 0f || ahead.RiseDistance < ahead.EdgeDistance);
        }

        /// <summary>Takes a way of jumping when it comes down in the place, nearer the middle than the best so far.</summary>
        static void consider(CrossingJump way, float aim, float landing, float rise, float low, float high, float middle, ref CrossingPlan best, ref float nearest) {
            if (landing < low || landing > high) {
                return;
            }
            float off = Math.Abs(landing - middle);
            if (off < nearest) {
                nearest = off;
                best = new CrossingPlan(way: way, aim: aim, landing: landing, rise: rise);
            }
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

        /// <summary>True from a jump by a plan until the ground is met again.</summary>
        bool _jumping;

        /// <summary>The plan of the jump under way.</summary>
        CrossingPlan _plan;

        /// <summary>The height of the feet when the jump started.</summary>
        float _jump_y;

        /// <summary>How many steps of the jump were in the air.</summary>
        int _air_steps;

        /// <summary>True from going back from a step to climb until the body is far enough to run at it (TASK-048).</summary>
        bool _going_back;

        /// <summary>True from the end of going back until the climb starts or the step is gone, so a slow start of the run does not turn it back (TASK-048).</summary>
        bool _running_at;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>One tick of the deed.</summary>
        public CrossingStep Step(float x, float z, float heading, float y, float ahead_speed, float home_x, float home_z, bool on_ground, bool home_met, Ahead facing, Ahead to_home) {
            if (home_met) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: 0f, done: true);
            }
            if (!on_ground && _jumping) {
                return new CrossingStep(motion: inTheAir(y: y, ahead_speed: ahead_speed), turn: 0f, done: false);
            }
            _jumping = false;
            float home_way = Crossing.WayOf(x: home_x - x, z: home_z - z);
            if (_way != 0 && on_ground && !Crossing.Pick(on_ground: true, ahead: to_home).Blocked) {
                _way = 0;
            }
            float turn = Crossing.Turned(degrees: home_way + Crossing.WAYS[_way] - heading);
            if (on_ground && Math.Abs(turn) > Crossing.FACE_NEAR) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: turn, done: false);
            }
            if (on_ground && Crossing.CanClimb(ahead: facing)) {
                return new CrossingStep(motion: toClimb(rise: facing.RiseDistance, ahead_speed: ahead_speed), turn: turn, done: false);
            }
            _going_back = false;
            _running_at = false;
            CrossingPick pick = Crossing.Pick(on_ground: on_ground, ahead: facing);
            if (pick.Blocked) {
                double way = heading * Math.PI / 180.0;
                keep(x: x + ((float) Math.Sin(way) * pick.BlockedDistance), z: z + ((float) Math.Cos(way) * pick.BlockedDistance));
                nextWay(x: x, z: z, home_way: home_way);
                return new CrossingStep(motion: CrossingMotion.Stop, turn: turn, done: false);
            }
            if (pick.Motion == CrossingMotion.Jump) {
                if (pick.Plan.Way == CrossingJump.Still && ahead_speed > 0.1f) {
                    return new CrossingStep(motion: CrossingMotion.Stop, turn: turn, done: false);
                }
                _jumping = true;
                _plan = pick.Plan;
                _jump_y = y;
                _air_steps = 0;
            }
            return new CrossingStep(motion: pick.Motion, turn: turn, done: false);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The motion at a step to climb: back until it is far enough, then a run (up and y), which starts the climb.</summary>
        CrossingMotion toClimb(float rise, float ahead_speed) {
            if (_going_back) {
                if (rise < Crossing.CLIMB_BACK) {
                    return CrossingMotion.Back;
                }
                _going_back = false;
                _running_at = true;
                return CrossingMotion.Run;
            }
            if (_running_at || rise >= Crossing.CLIMB_BACK || ahead_speed >= 1f) {
                return CrossingMotion.Run;
            }
            _going_back = true;
            return CrossingMotion.Back;
        }

        /// <summary>The motion in the air, by the plan of the jump.</summary>
        CrossingMotion inTheAir(float y, float ahead_speed) {
            _air_steps++;
            return Crossing.AirMotion(plan: _plan, air_steps: _air_steps, y: y, jump_y: _jump_y, ahead_speed: ahead_speed);
        }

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
