// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The crossing by pieces and by touch (modio TASK-053): the body goes
    /// from piece to piece on a path of known links, keeps off the sides,
    /// climbs by the RayBox, and gets out of a stop.
    ///
    /// See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PieceCrossing {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How long a move may go with the body moving less than its radius, in seconds.</summary>
        public const float STILL_MOST = 3f;

        /// <summary>The time a climb may take over its height at the speed of a climb, in seconds.</summary>
        public const float CLIMB_MORE = 1f;

        /// <summary>The speed of a climb (ClimbUp of stemic).</summary>
        public const float CLIMB_SPEED = 1.5f;

        /// <summary>How near a place the body must be to have got there.</summary>
        public const float THERE = 0.1f;

        /// <summary>The longest gap a jump is worked out for.</summary>
        public const float GAP_MOST = 5f;

        /// <summary>How far across a run jump that takes hold may go, from the side of one piece to another: under the 5.4 measured on 2026-12-12 to a piece 0.5 higher.</summary>
        public const float GRAB_REACH = 4.5f;

        /// <summary>How high the feet go in a run jump, over where it starts (1.77 measured on 2026-12-12).</summary>
        public const float JUMP_TOP = 1.77f;

        /// <summary>How much of a face the RayBox must go over in a run jump that takes hold, to be sure to take hold.</summary>
        public const float GRAB_MORE = 0.1f;

        /// <summary>The top of the RayBox over the feet.</summary>
        public const float RAY_TOP = 0.4675f;

        /// <summary>How far inside a piece a run jump that takes hold aims, from its sides.</summary>
        public const float AIM_IN = 0.5f;

        /// <summary>The most turn, in degrees, at which the body goes on moving and turns at once; over it, the body stops and turns in place. A stop of germio puts the speed to 0 (the up button let go), so small turns must not stop it.</summary>
        public const float STEER_MOST = 30f;

        /// <summary>The least length of a piece on the way of a jump that needs the run speed: the body gets to it in about 0.2 (it goes up by 30 a second), with its radius and a little room at each side.</summary>
        public const float RUN_ROOM = 0.6f;

        /// <summary>How far from the back side of its piece the body stops going back.</summary>
        public const float BACK_ROOM = 0.3f;

        /// <summary>Nearer than this, a place is walked to only when it is faced (FACE_NEAR), so the body does not go round it.</summary>
        public const float NEAR_PLACE = 1f;

        /// <summary>Under this speed, the body is still, for the turn at which it goes on.</summary>
        public const float STILL_SPEED = 0.5f;

        /// <summary>The part of the speed of a way of jumping the body must have at the side to jump.</summary>
        public const float SPEED_PART = 0.8f;

        /// <summary>How far back from the side a run jump that takes hold starts its run, to get to the run speed.</summary>
        public const float RUN_UP = 1.5f;

        /// <summary>The weight of a link on a path, other than a jump.</summary>
        public const int LINK_WEIGHT = 2;

        /// <summary>The weight of a jump on a path: two links, and one more, so a walk round of the same weight is taken over it.</summary>
        public const int JUMP_WEIGHT = 5;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The kind of the move under way, or None.</summary>
        LinkKind _move;

        /// <summary>The link of the move under way.</summary>
        PieceLink _link;

        /// <summary>The way of the move under way, in degrees.</summary>
        float _way;

        /// <summary>For a run jump that takes hold: the place aimed at.</summary>
        float _aim_x, _aim_z;

        /// <summary>For a run jump that takes hold: the place the run starts from.</summary>
        float _run_x, _run_z;

        /// <summary>True once the crystal (Home) has been seen.</summary>
        bool _home_seen;

        /// <summary>For a jump: true while the body goes back from the side, to get room for its run.</summary>
        bool _backing;

        /// <summary>For a jump: true once the body went back for room; a second stop at the side ends the move.</summary>
        bool _backed;

        /// <summary>True when the move under way can not go on, and ends as stopped.</summary>
        bool _gave_up;

        /// <summary>For a run jump that takes hold: true once the body is at the place the run starts from.</summary>
        bool _run_ready;

        /// <summary>The piece the move starts from.</summary>
        int _from;

        /// <summary>The piece the move goes to.</summary>
        int _to;

        /// <summary>True when a climb has stopped going back and runs at the step.</summary>
        bool _climb_running;

        /// <summary>True when the RayBox went into the step while running: the climb started.</summary>
        bool _climb_started;

        /// <summary>When the climb started.</summary>
        float _climb_at;

        /// <summary>The place of the body when it last moved its radius, in a move.</summary>
        float _still_x, _still_y, _still_z;

        /// <summary>When the body was last at _still_x, _still_y, _still_z.</summary>
        float _still_at;

        /// <summary>True from a jump until the ground is met again.</summary>
        bool _jumping;

        /// <summary>The plan of the jump under way.</summary>
        CrossingPlan _plan;

        /// <summary>The height of the feet when the jump started.</summary>
        float _jump_y;

        /// <summary>How many steps of the jump were in the air.</summary>
        int _air_steps;

        /// <summary>True while going back out of a stop.</summary>
        bool _getting_out;

        /// <summary>True while walking to the nearest point of the inside of the piece stood on.</summary>
        bool _to_middle;

        /// <summary>The weight of the path to each piece.</summary>
        readonly int[] _weight = new int[PieceMap.PIECES_MOST];

        /// <summary>The piece before each piece on the path.</summary>
        readonly int[] _before = new int[PieceMap.PIECES_MOST];

        /// <summary>True for each piece whose path is done.</summary>
        readonly bool[] _done = new bool[PieceMap.PIECES_MOST];

        /// <summary>The link from the piece before, to each piece.</summary>
        readonly PieceLink[] _links = new PieceLink[PieceMap.PIECES_MOST];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The four ways round: north, east, south, west.</summary>
        static readonly float[] WAYS_ROUND = { 0f, 90f, 180f, -90f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The kind of the move under way, or None.</summary>
        public LinkKind Move => _move;

        /// <summary>The piece the move under way goes to, or 0.</summary>
        public int MoveTo => _move == LinkKind.None ? 0 : _to;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>One step of the crossing.</summary>
        public CrossingStep Step(float x, float z, float y, float heading, float ahead_speed, float body_radius, TouchState touch, PieceMap map, float home_x, float home_y, float home_z, bool home_met, bool home_seen, float time, float fall_away) {
            if (home_met) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: 0f, done: true);
            }
            if (home_seen) {
                _home_seen = true;
            }
            int standing = touch.Standing;
            if (standing != 0) {
                map.MarkStood(id: standing);
            }
            if (_jumping) {
                if (standing == 0) {
                    _air_steps++;
                    return new CrossingStep(motion: Crossing.AirMotion(plan: _plan, air_steps: _air_steps, y: y, jump_y: _jump_y, ahead_speed: ahead_speed), turn: 0f, done: false);
                }
                _jumping = false;
            }
            if (_move != LinkKind.None) {
                if (standing == _to || (standing != 0 && standing != _from)) {
                    _move = LinkKind.None;
                } else if (stopped(x: x, y: y, z: z, touch: touch, time: time)) {
                    map.AddStop(from: _from, to: _to);
                    _move = LinkKind.None;
                    _getting_out = true;
                } else if (standing == 0) {
                    return keep();
                } else {
                    return moveStep(x: x, z: z, y: y, heading: heading, ahead_speed: ahead_speed, body_radius: body_radius, touch: touch, map: map, time: time);
                }
            }
            if (standing == 0) {
                return keep();
            }
            if (_getting_out) {
                if (touch.AgainstCount > 0) {
                    return getOut(touch: touch, heading: heading);
                }
                _getting_out = false;
                _to_middle = true;
            }
            if (!map.Find(id: standing, piece: out Piece from_piece)) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: 0f, done: false);
            }
            insideOf(piece: from_piece, body_radius: body_radius, low_x: out float low_x, high_x: out float high_x, low_z: out float low_z, high_z: out float high_z);
            bool inside = x >= low_x - Pieces.NEAR && x <= high_x + Pieces.NEAR && z >= low_z - Pieces.NEAR && z <= high_z + Pieces.NEAR;
            if (!inside) {
                _to_middle = true;
            }
            if (_to_middle) {
                float in_x = clamp(value: x, low: low_x, high: high_x);
                float in_z = clamp(value: z, low: low_z, high: high_z);
                if (far(x: x, z: z, to_x: in_x, to_z: in_z) > THERE / 2f) {
                    return walkWithin(from_piece: from_piece, map: map, x: x, z: z, heading: heading, to_x: in_x, to_z: in_z, body_radius: body_radius);
                }
                _to_middle = false;
            }
            int home_piece = _home_seen ? homePiece(map: map, home_x: home_x, home_y: home_y, home_z: home_z) : 0;
            if (home_piece == standing) {
                return walkWithin(from_piece: from_piece, map: map, x: x, z: z, heading: heading, to_x: home_x, to_z: home_z, body_radius: body_radius);
            }
            if (home_piece != 0 && home_piece != standing && pathTo(map: map, from: standing, to: home_piece, body_radius: body_radius, fall_away: fall_away, first: out int first, first_link: out PieceLink first_link)) {
                startMove(from: standing, to: first, link: first_link, x: x, y: y, z: z, time: time, map: map, home_x: home_x, home_z: home_z, body_radius: body_radius);
                return moveStep(x: x, z: z, y: y, heading: heading, ahead_speed: ahead_speed, body_radius: body_radius, touch: touch, map: map, time: time);
            }
            return look(x: x, z: z, y: y, heading: heading, ahead_speed: ahead_speed, body_radius: body_radius, touch: touch, map: map, from_piece: from_piece, home_x: home_x, home_y: home_y, home_z: home_z, time: time, fall_away: fall_away, low_x: low_x, high_x: high_x, low_z: low_z, high_z: high_z);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>A run jump that takes hold (5.7.1): b is apart from a across, no more than GRAB_REACH away, and its face is in the heights the RayBox goes through in the jump.</summary>
        static PieceLink grabLink(Piece from_piece, Piece to_piece, float fall_away) {
            PieceLink none = new PieceLink(kind: LinkKind.None, gap: 0f, rise: 0f, way: 0f);
            if (to_piece.Kind == Pieces.WALL || to_piece.Top <= fall_away + Pieces.NEAR) {
                return none;
            }
            float gap_x = Math.Max(0f, Math.Max(to_piece.Min.X - from_piece.Max.X, from_piece.Min.X - to_piece.Max.X));
            float gap_z = Math.Max(0f, Math.Max(to_piece.Min.Z - from_piece.Max.Z, from_piece.Min.Z - to_piece.Max.Z));
            float across = (float) Math.Sqrt((gap_x * gap_x) + (gap_z * gap_z));
            if (across <= Pieces.NEAR || across > GRAB_REACH) {
                return none;
            }
            float rise = to_piece.Top - from_piece.Top;
            if (to_piece.Top < from_piece.Top + Pieces.RAY_BASE) {
                return none;
            }
            float flight = across / Crossing.RUN_SPEED;
            float feet = from_piece.Top + (Crossing.JUMP_SPEED * flight) - (0.5f * Crossing.FALL * flight * flight);
            if (feet + RAY_TOP < to_piece.Base + GRAB_MORE) {
                return none;
            }
            return new PieceLink(kind: LinkKind.JumpGrab, gap: across, rise: rise, way: float.NaN);
        }

        /// <summary>True when a kept piece other than a and b is between them, in the heights a run jump from a goes through (it would hit the head or the body).</summary>
        static bool inTheAir(Piece from_piece, Piece to_piece, float body_radius, PieceMap map) {
            stripOf(from_low: from_piece.Min.X, from_high: from_piece.Max.X, to_low: to_piece.Min.X, to_high: to_piece.Max.X, low: out float low_x, high: out float high_x);
            stripOf(from_low: from_piece.Min.Z, from_high: from_piece.Max.Z, to_low: to_piece.Min.Z, to_high: to_piece.Max.Z, low: out float low_z, high: out float high_z);
            float low = from_piece.Top + Pieces.RAY_BASE;
            float high = from_piece.Top + JUMP_TOP + Pieces.BODY_HEIGHT;
            for (int i = 0; i < map.Count; i++) {
                Piece other = map.At(index: i);
                if (other.ID == from_piece.ID || other.ID == to_piece.ID || other.Top <= low || other.Base >= high) {
                    continue;
                }
                if (other.Max.X <= low_x - body_radius || other.Min.X >= high_x + body_radius || other.Max.Z <= low_z - body_radius || other.Min.Z >= high_z + body_radius) {
                    continue;
                }
                return true;
            }
            return false;
        }

        /// <summary>The length of a piece on a way of 0, 90, 180 or -90 degrees.</summary>
        static float lengthOn(Piece piece, float way) {
            return way == 0f || way == 180f ? piece.Max.Z - piece.Min.Z : piece.Max.X - piece.Min.X;
        }

        /// <summary>The most turn at which the body goes on: STEER_MOST while it moves; FACE_NEAR from still, so a jump or a run starts on its way.</summary>
        static float turnMost(float ahead_speed) {
            return Math.Abs(ahead_speed) < STILL_SPEED ? Crossing.FACE_NEAR : STEER_MOST;
        }

        /// <summary>The speed across a way of jumping needs at the side: the run speed for a run, the walk speed for a walk, 0 for a jump from still.</summary>
        static float speedOf(CrossingJump way) {
            switch (way) {
                case CrossingJump.Run:
                case CrossingJump.ShortRun:
                    return Crossing.RUN_SPEED;
                case CrossingJump.Walk:
                case CrossingJump.ShortWalk:
                    return Crossing.WALK_SPEED;
                default:
                    return 0f;
            }
        }

        /// <summary>The range on one line between two pieces: the gap when they are apart, or what they have in common.</summary>
        static void stripOf(float from_low, float from_high, float to_low, float to_high, out float low, out float high) {
            if (from_high < to_low) {
                low = from_high;
                high = to_low;
            } else if (to_high < from_low) {
                low = to_high;
                high = from_low;
            } else {
                low = Math.Max(from_low, to_low);
                high = Math.Min(from_high, to_high);
            }
        }

        /// <summary>On one line, the nearest points of two ranges: the ends that face each other when they are apart, or the middle of what they have in common.</summary>
        static void nearestOn(float low, float high, float other_low, float other_high, out float at, out float other_at) {
            if (high < other_low) {
                at = high;
                other_at = other_low;
            } else if (other_high < low) {
                at = low;
                other_at = other_high;
            } else {
                at = (Math.Max(low, other_low) + Math.Min(high, other_high)) / 2f;
                other_at = at;
            }
        }

        /// <summary>How far a line from a place inside a piece goes before it leaves the piece across.</summary>
        static float leaveAt(float x, float z, float way_x, float way_z, Piece piece) {
            float far_x = way_x > 1e-6f ? (piece.Max.X - x) / way_x : way_x < -1e-6f ? (piece.Min.X - x) / way_x : float.MaxValue;
            float far_z = way_z > 1e-6f ? (piece.Max.Z - z) / way_z : way_z < -1e-6f ? (piece.Min.Z - z) / way_z : float.MaxValue;
            return Math.Max(0f, Math.Min(far_x, far_z));
        }

        /// <summary>The lowest base of a kept piece over the way from a to b, less the top of a, or -1 when none.</summary>
        static float headRoom(Piece from_piece, Piece to_piece, float way, PieceMap map) {
            float low_x, high_x, low_z, high_z;
            if (way == 0f || way == 180f) {
                low_x = Math.Max(from_piece.Min.X, to_piece.Min.X);
                high_x = Math.Min(from_piece.Max.X, to_piece.Max.X);
                low_z = way == 0f ? from_piece.Max.Z : to_piece.Min.Z;
                high_z = way == 0f ? to_piece.Max.Z : from_piece.Min.Z;
            } else {
                low_z = Math.Max(from_piece.Min.Z, to_piece.Min.Z);
                high_z = Math.Min(from_piece.Max.Z, to_piece.Max.Z);
                low_x = way == 90f ? from_piece.Max.X : to_piece.Min.X;
                high_x = way == 90f ? to_piece.Max.X : from_piece.Min.X;
            }
            float lowest = float.MaxValue;
            for (int i = 0; i < map.Count; i++) {
                Piece over = map.At(index: i);
                if (over.ID == from_piece.ID || over.ID == to_piece.ID || over.Base <= from_piece.Top + Pieces.NEAR) {
                    continue;
                }
                if (over.Max.X <= low_x || over.Min.X >= high_x || over.Max.Z <= low_z || over.Min.Z >= high_z) {
                    continue;
                }
                lowest = Math.Min(lowest, over.Base);
            }
            return lowest == float.MaxValue ? -1f : lowest - from_piece.Top;
        }

        /// <summary>The kept ground or block whose bounds hold Home across, with the highest top no higher than Home; 0 when none.</summary>
        static int homePiece(PieceMap map, float home_x, float home_y, float home_z) {
            int best = 0;
            float best_top = float.MinValue;
            for (int i = 0; i < map.Count; i++) {
                Piece piece = map.At(index: i);
                if (piece.Kind == Pieces.WALL) {
                    continue;
                }
                if (home_x < piece.Min.X - Pieces.NEAR || home_x > piece.Max.X + Pieces.NEAR || home_z < piece.Min.Z - Pieces.NEAR || home_z > piece.Max.Z + Pieces.NEAR) {
                    continue;
                }
                if (piece.Top > home_y + 0.01f || piece.Top <= best_top) {
                    continue;
                }
                best = piece.ID;
                best_top = piece.Top;
            }
            return best;
        }

        /// <summary>The inside of a piece: its bounds made smaller by the radius on every side, or the line down its middle.</summary>
        static void insideOf(Piece piece, float body_radius, out float low_x, out float high_x, out float low_z, out float high_z) {
            low_x = piece.Min.X + body_radius;
            high_x = piece.Max.X - body_radius;
            low_z = piece.Min.Z + body_radius;
            high_z = piece.Max.Z - body_radius;
            if (high_x < low_x) {
                low_x = (piece.Min.X + piece.Max.X) / 2f;
                high_x = low_x;
            }
            if (high_z < low_z) {
                low_z = (piece.Min.Z + piece.Max.Z) / 2f;
                high_z = low_z;
            }
        }

        /// <summary>True when one piece stands on another: its base is at the top of the other, and they share some of their area.</summary>
        static bool isOn(Piece upper, Piece lower) {
            if (Math.Abs(upper.Base - lower.Top) > Pieces.RAY_BASE) {
                return false;
            }
            return upper.Min.X < lower.Max.X - Pieces.NEAR && upper.Max.X > lower.Min.X + Pieces.NEAR && upper.Min.Z < lower.Max.Z - Pieces.NEAR && upper.Max.Z > lower.Min.Z + Pieces.NEAR && !(upper.Min.X <= lower.Min.X + Pieces.NEAR && upper.Max.X >= lower.Max.X - Pieces.NEAR && upper.Min.Z <= lower.Min.Z + Pieces.NEAR && upper.Max.Z >= lower.Max.Z - Pieces.NEAR);
        }

        /// <summary>True when a piece is in the way of a body on the ground: over its area, higher than RAY_BASE over its top, and lower than the head.</summary>
        static bool inTheWay(Piece piece, Piece ground) {
            if (piece.Top <= ground.Top + Pieces.RAY_BASE || piece.Base >= ground.Top + Pieces.BODY_HEIGHT - Pieces.NEAR) {
                return false;
            }
            return piece.Min.X < ground.Max.X && piece.Max.X > ground.Min.X && piece.Min.Z < ground.Max.Z && piece.Max.Z > ground.Min.Z;
        }

        /// <summary>The way to a piece on the piece stood on: to its side that faces the body.</summary>
        static float wayOnto(Piece piece, float x, float z) {
            float north = piece.Min.Z - z;
            float south = z - piece.Max.Z;
            float east = piece.Min.X - x;
            float west = x - piece.Max.X;
            float most = Math.Max(Math.Max(north, south), Math.Max(east, west));
            return most == north ? 0f : most == south ? 180f : most == east ? 90f : -90f;
        }

        /// <summary>The way off a piece onto the piece under it: the side where the lower piece goes on past it, nearest the way to Home.</summary>
        static float wayOff(Piece upper, Piece lower, float x, float z, float home_x, float home_z, float body_radius) {
            float to_home = Crossing.WayOf(x: home_x - x, z: home_z - z);
            float best = 0f;
            float best_off = float.MaxValue;
            float room = 2f * body_radius;
            float[] ways = WAYS_ROUND;
            for (int i = 0; i < ways.Length; i++) {
                float way = ways[i];
                float past = way == 0f ? lower.Max.Z - upper.Max.Z : way == 180f ? upper.Min.Z - lower.Min.Z : way == 90f ? lower.Max.X - upper.Max.X : upper.Min.X - lower.Min.X;
                if (past < room) {
                    continue;
                }
                float off = Math.Abs(Crossing.Turned(degrees: way - to_home));
                if (off < best_off) {
                    best_off = off;
                    best = way;
                }
            }
            return best;
        }

        /// <summary>A step of walking to a place on the piece stood on, going round any piece on it that is too high to walk over.</summary>
        static CrossingStep walkWithin(Piece from_piece, PieceMap map, float x, float z, float heading, float to_x, float to_z, float body_radius) {
            float clear = body_radius + 0.05f;
            int nearest = -1;
            float nearest_far = float.MaxValue;
            for (int i = 0; i < map.Count; i++) {
                Piece other = map.At(index: i);
                if (other.ID == from_piece.ID || !inTheWay(piece: other, ground: from_piece)) {
                    continue;
                }
                float t = lineMeetsArea(x: x, z: z, to_x: to_x, to_z: to_z, low_x: other.Min.X - clear, high_x: other.Max.X + clear, low_z: other.Min.Z - clear, high_z: other.Max.Z + clear);
                if (t >= 0f && t < nearest_far) {
                    nearest_far = t;
                    nearest = i;
                }
            }
            if (nearest < 0) {
                return walkTo(x: x, z: z, heading: heading, to_x: to_x, to_z: to_z);
            }
            Piece block = map.At(index: nearest);
            float round = body_radius + 0.1f;
            float best_x = to_x;
            float best_z = to_z;
            float best_far = float.MaxValue;
            for (int corner = 0; corner < 4; corner++) {
                float corner_x = (corner & 1) == 0 ? block.Min.X - round : block.Max.X + round;
                float corner_z = (corner & 2) == 0 ? block.Min.Z - round : block.Max.Z + round;
                if (corner_x < from_piece.Min.X + body_radius || corner_x > from_piece.Max.X - body_radius || corner_z < from_piece.Min.Z + body_radius || corner_z > from_piece.Max.Z - body_radius) {
                    continue;
                }
                if (far(x: x, z: z, to_x: corner_x, to_z: corner_z) <= THERE) {
                    continue;
                }
                float through = far(x: x, z: z, to_x: corner_x, to_z: corner_z) + far(x: corner_x, z: corner_z, to_x: to_x, to_z: to_z);
                if (through < best_far) {
                    best_far = through;
                    best_x = corner_x;
                    best_z = corner_z;
                }
            }
            return walkTo(x: x, z: z, heading: heading, to_x: best_x, to_z: best_z);
        }

        /// <summary>Where a line across from one place to another first meets an area, as a part of its length from 0 to 1, or -1.</summary>
        static float lineMeetsArea(float x, float z, float to_x, float to_z, float low_x, float high_x, float low_z, float high_z) {
            float near = 0f;
            float far_part = 1f;
            float way_x = to_x - x;
            float way_z = to_z - z;
            if (!part(from: x, way: way_x, low: low_x, high: high_x, near: ref near, far_part: ref far_part) || !part(from: z, way: way_z, low: low_z, high: high_z, near: ref near, far_part: ref far_part)) {
                return -1f;
            }
            return near;
        }

        /// <summary>Makes the part of a line inside one pair of sides smaller; false when none is left.</summary>
        static bool part(float from, float way, float low, float high, ref float near, ref float far_part) {
            if (Math.Abs(way) < 1e-6f) {
                return from >= low && from <= high;
            }
            float t1 = (low - from) / way;
            float t2 = (high - from) / way;
            if (t1 > t2) {
                float t = t1;
                t1 = t2;
                t2 = t;
            }
            near = Math.Max(near, t1);
            far_part = Math.Min(far_part, t2);
            return near <= far_part;
        }

        /// <summary>A step away from the side the body is against: back when it is in front, a walk when it is behind, and a turn first when it is to one side.</summary>
        static CrossingStep getOut(TouchState touch, float heading) {
            touch.AgainstAt(index: 0, piece_id: out int _, side: out TouchSide side);
            float toward = side == TouchSide.North ? 0f : side == TouchSide.East ? 90f : side == TouchSide.South ? 180f : -90f;
            float ahead_off = Crossing.Turned(degrees: toward - heading);
            if (Math.Abs(ahead_off) <= 45f) {
                return new CrossingStep(motion: CrossingMotion.Back, turn: ahead_off, done: false);
            }
            float behind_off = Crossing.Turned(degrees: toward + 180f - heading);
            if (Math.Abs(behind_off) <= 45f) {
                return new CrossingStep(motion: CrossingMotion.Walk, turn: behind_off, done: false);
            }
            return new CrossingStep(motion: CrossingMotion.Idle, turn: ahead_off, done: false);
        }

        /// <summary>A step of walking to a place: a turn in place first when the place is more than STEER_MOST off the way faced; under that, the body walks and turns at once.</summary>
        static CrossingStep walkTo(float x, float z, float heading, float to_x, float to_z) {
            float turn = Crossing.Turned(degrees: Crossing.WayOf(x: to_x - x, z: to_z - z) - heading);
            float most = far(x: x, z: z, to_x: to_x, to_z: to_z) < NEAR_PLACE ? Crossing.FACE_NEAR : STEER_MOST;
            return new CrossingStep(motion: Math.Abs(turn) > most ? CrossingMotion.Idle : CrossingMotion.Walk, turn: turn, done: false);
        }

        /// <summary>A step that keeps the motion under way.</summary>
        static CrossingStep keep() {
            return new CrossingStep(motion: CrossingMotion.Keep, turn: 0f, done: false);
        }

        /// <summary>A value kept between low and high.</summary>
        static float clamp(float value, float low, float high) {
            return value < low ? low : value > high ? high : value;
        }

        /// <summary>The length across from one place to another.</summary>
        static float far(float x, float z, float to_x, float to_z) {
            return (float) Math.Sqrt(((to_x - x) * (to_x - x)) + ((to_z - z) * (to_z - z)));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Starts a move.</summary>
        void startMove(int from, int to, PieceLink link, float x, float y, float z, float time, PieceMap map, float home_x, float home_z, float body_radius) {
            _move = link.Kind;
            _way = link.Way;
            if (link.Kind == LinkKind.JumpGrab && map.Find(id: from, piece: out Piece stood) && map.Find(id: to, piece: out Piece aimed)) {
                runOf(from_piece: stood, to_piece: aimed, body_radius: body_radius);
            } else if (float.IsNaN(link.Way) && map.Find(id: from, piece: out Piece from_piece) && map.Find(id: to, piece: out Piece to_piece)) {
                _way = isOn(upper: to_piece, lower: from_piece) ? wayOnto(piece: to_piece, x: x, z: z) : wayOff(upper: from_piece, lower: to_piece, x: x, z: z, home_x: home_x, home_z: home_z, body_radius: body_radius);
            }
            _link = link;
            _from = from;
            _to = to;
            _climb_running = false;
            _climb_started = false;
            _backing = false;
            _backed = false;
            _gave_up = false;
            _still_x = x;
            _still_y = y;
            _still_z = z;
            _still_at = time;
        }

        /// <summary>True when the move under way has stopped, by the table "How a move ends".</summary>
        bool stopped(float x, float y, float z, TouchState touch, float time) {
            if (_gave_up) {
                return true;
            }
            float moved = (float) Math.Sqrt(((x - _still_x) * (x - _still_x)) + ((y - _still_y) * (y - _still_y)) + ((z - _still_z) * (z - _still_z)));
            if (moved >= 0.15f) {
                _still_x = x;
                _still_y = y;
                _still_z = z;
                _still_at = time;
            } else if (time - _still_at > STILL_MOST) {
                return true;
            }
            if (_move == LinkKind.Climb) {
                if (_climb_started) {
                    return time - _climb_at > (_link.Rise / CLIMB_SPEED) + CLIMB_MORE;
                }
                if (!_climb_running) {
                    return false;
                }
            }
            return touch.Standing == _from && touch.AgainstCount > 0;
        }

        /// <summary>The next step of the move under way.</summary>
        CrossingStep moveStep(float x, float z, float y, float heading, float ahead_speed, float body_radius, TouchState touch, PieceMap map, float time) {
            if (!map.Find(id: _from, piece: out Piece from_piece) || !map.Find(id: _to, piece: out Piece to_piece)) {
                _move = LinkKind.None;
                return new CrossingStep(motion: CrossingMotion.Idle, turn: 0f, done: false);
            }
            float turn = Crossing.Turned(degrees: _way - heading);
            if (_move == LinkKind.Climb && !_climb_running) {
                if (touch.IsRayIn(piece_id: _to)) {
                    return new CrossingStep(motion: CrossingMotion.Back, turn: turn, done: false);
                }
                _climb_running = true;
            }
            if (_move == LinkKind.JumpGrab) {
                return grabStep(x: x, z: z, y: y, heading: heading, ahead_speed: ahead_speed, from_piece: from_piece, map: map, body_radius: body_radius);
            }
            bool along_z = _way == 0f || _way == 180f;
            float low = along_z ? Math.Max(from_piece.Min.X, to_piece.Min.X) + body_radius : Math.Max(from_piece.Min.Z, to_piece.Min.Z) + body_radius;
            float high = along_z ? Math.Min(from_piece.Max.X, to_piece.Max.X) - body_radius : Math.Min(from_piece.Max.Z, to_piece.Max.Z) - body_radius;
            if (high < low) {
                low = (low + high) / 2f;
                high = low;
            }
            float side = along_z ? x : z;
            float lined = clamp(value: side, low: low, high: high);
            if (Math.Abs(side - lined) > THERE && touch.Standing == _from && !_climb_started) {
                return along_z ? walkWithin(from_piece: from_piece, map: map, x: x, z: z, heading: heading, to_x: lined, to_z: z, body_radius: body_radius) : walkWithin(from_piece: from_piece, map: map, x: x, z: z, heading: heading, to_x: x, to_z: lined, body_radius: body_radius);
            }
            if (Math.Abs(turn) > turnMost(ahead_speed: ahead_speed)) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: turn, done: false);
            }
            switch (_move) {
                case LinkKind.Walk:
                    return new CrossingStep(motion: CrossingMotion.Walk, turn: turn, done: false);
                case LinkKind.GoDown:
                    double down_way = _way * Math.PI / 180.0;
                    if (leaveAt(x: x, z: z, way_x: (float) Math.Sin(down_way), way_z: (float) Math.Cos(down_way), piece: from_piece) > Crossing.TAKE_OFF || ahead_speed < STILL_SPEED) {
                        return new CrossingStep(motion: CrossingMotion.Walk, turn: turn, done: false);
                    }
                    _jumping = true;
                    _plan = new CrossingPlan(way: CrossingJump.Walk, aim: 0f, landing: 0f, rise: _link.Rise);
                    _jump_y = y;
                    _air_steps = 0;
                    return new CrossingStep(motion: CrossingMotion.Jump, turn: turn, done: false);
                case LinkKind.Climb:
                    if (touch.IsRayIn(piece_id: _to) && !_climb_started) {
                        _climb_started = true;
                        _climb_at = time;
                    }
                    return new CrossingStep(motion: CrossingMotion.Run, turn: turn, done: false);
                case LinkKind.Jump:
                    return jumpStep(x: x, z: z, y: y, ahead_speed: ahead_speed, turn: turn, from_piece: from_piece, to_piece: to_piece, map: map);
                default:
                    return new CrossingStep(motion: CrossingMotion.Idle, turn: 0f, done: false);
            }
        }

        /// <summary>A step of the way up to a jump, and the jump.</summary>
        CrossingStep jumpStep(float x, float z, float y, float ahead_speed, float turn, Piece from_piece, Piece to_piece, PieceMap map) {
            float edge;
            if (_way == 0f) {
                edge = from_piece.Max.Z - z;
            } else if (_way == 180f) {
                edge = z - from_piece.Min.Z;
            } else if (_way == 90f) {
                edge = from_piece.Max.X - x;
            } else {
                edge = x - from_piece.Min.X;
            }
            float length = (_way == 0f || _way == 180f) ? to_piece.Max.Z - to_piece.Min.Z : to_piece.Max.X - to_piece.Min.X;
            float room = headRoom(from_piece: from_piece, to_piece: to_piece, way: _way, map: map);
            Ahead ahead = new Ahead(edge_distance: Math.Max(0f, edge), gap_length: _link.Gap, next_height: _link.Rise, rise_distance: -1f, rise_height: 0f, drop_height: -1f, next_length: length, head_room: room);
            CrossingPick pick = Crossing.Pick(on_ground: true, ahead: ahead);
            if (_backing) {
                if (edge < Math.Min(RUN_UP, lengthOn(piece: from_piece, way: _way) - BACK_ROOM)) {
                    return new CrossingStep(motion: CrossingMotion.Back, turn: turn, done: false);
                }
                _backing = false;
            }
            bool slow = pick.Motion == CrossingMotion.Jump && ahead_speed < SPEED_PART * speedOf(way: pick.Plan.Way);
            if ((pick.Blocked || slow) && !_backed && edge < RUN_UP && _link.Plan.Way != CrossingJump.None) {
                _backing = true;
                _backed = true;
                return new CrossingStep(motion: CrossingMotion.Back, turn: turn, done: false);
            }
            if (pick.Blocked || slow) {
                _gave_up = _backed;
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

        /// <summary>Looking, when no path to Home is known (5.7.1, "Looking"): no turning round; the link to a new piece, nearest the crystal when it is seen, else the lowest, then the one most in front; never a piece stood on; with none, the path through pieces stood on to a new piece; with none, a walk on to the side in front.</summary>
        CrossingStep look(float x, float z, float y, float heading, float ahead_speed, float body_radius, TouchState touch, PieceMap map, Piece from_piece, float home_x, float home_y, float home_z, float time, float fall_away, float low_x, float high_x, float low_z, float high_z) {
            double turned = heading * Math.PI / 180.0;
            float ahead_x = (float) Math.Sin(turned);
            float ahead_z = (float) Math.Cos(turned);
            int best = 0;
            PieceLink best_link = default;
            float best_top = float.MaxValue;
            float best_score = float.MaxValue;
            for (int i = 0; i < map.Count; i++) {
                Piece to_piece = map.At(index: i);
                if (to_piece.ID == from_piece.ID || map.IsStood(id: to_piece.ID) || map.IsShut(from: from_piece.ID, to: to_piece.ID)) {
                    continue;
                }
                PieceLink link = linkOf(from_piece: from_piece, to_piece: to_piece, body_radius: body_radius, map: map, fall_away: fall_away);
                if (link.Kind == LinkKind.None) {
                    continue;
                }
                float middle_x = (to_piece.Min.X + to_piece.Max.X) / 2f;
                float middle_z = (to_piece.Min.Z + to_piece.Max.Z) / 2f;
                if (_home_seen) {
                    float up = to_piece.Top - home_y;
                    float score = (float) Math.Sqrt((far(x: middle_x, z: middle_z, to_x: home_x, to_z: home_z) * far(x: middle_x, z: middle_z, to_x: home_x, to_z: home_z)) + (up * up));
                    if (score < best_score) {
                        best = to_piece.ID;
                        best_link = link;
                        best_score = score;
                    }
                    continue;
                }
                float across = far(x: x, z: z, to_x: middle_x, to_z: middle_z);
                float front = across > Pieces.NEAR ? -(((middle_x - x) * ahead_x) + ((middle_z - z) * ahead_z)) / across : 0f;
                if (to_piece.Top < best_top - Pieces.NEAR || (Math.Abs(to_piece.Top - best_top) <= Pieces.NEAR && front < best_score)) {
                    best = to_piece.ID;
                    best_link = link;
                    best_top = to_piece.Top;
                    best_score = front;
                }
            }
            if (best == 0) {
                int best_first = 0;
                for (int i = 0; i < map.Count; i++) {
                    Piece to_piece = map.At(index: i);
                    if (to_piece.ID == from_piece.ID || map.IsStood(id: to_piece.ID)) {
                        continue;
                    }
                    float score = _home_seen ? far(x: (to_piece.Min.X + to_piece.Max.X) / 2f, z: (to_piece.Min.Z + to_piece.Max.Z) / 2f, to_x: home_x, to_z: home_z) + Math.Abs(to_piece.Top - home_y) : to_piece.Top;
                    if (score >= best_score && best_first != 0) {
                        continue;
                    }
                    if (pathTo(map: map, from: from_piece.ID, to: to_piece.ID, body_radius: body_radius, fall_away: fall_away, first: out int first, first_link: out PieceLink first_link)) {
                        best_first = first;
                        best_link = first_link;
                        best_score = score;
                    }
                }
                best = best_first;
            }
            if (best == 0) {
                float out_far = leaveAt(x: x, z: z, way_x: ahead_x, way_z: ahead_z, piece: from_piece) - body_radius - THERE;
                if (out_far > THERE) {
                    return walkWithin(from_piece: from_piece, map: map, x: x, z: z, heading: heading, to_x: clamp(value: x + (ahead_x * out_far), low: low_x, high: high_x), to_z: clamp(value: z + (ahead_z * out_far), low: low_z, high: high_z), body_radius: body_radius);
                }
                return new CrossingStep(motion: CrossingMotion.Idle, turn: 0f, done: false);
            }
            startMove(from: from_piece.ID, to: best, link: best_link, x: x, y: y, z: z, time: time, map: map, home_x: home_x, home_z: home_z, body_radius: body_radius);
            return moveStep(x: x, z: z, y: y, heading: heading, ahead_speed: ahead_speed, body_radius: body_radius, touch: touch, map: map, time: time);
        }

        /// <summary>The path with the smallest weight from one piece to another, leaving out shut links; gives its first piece and link.</summary>
        bool pathTo(PieceMap map, int from, int to, float body_radius, float fall_away, out int first, out PieceLink first_link) {
            first = 0;
            first_link = default;
            int count = map.Count;
            int from_at = -1;
            int to_at = -1;
            for (int i = 0; i < count; i++) {
                _weight[i] = int.MaxValue;
                _before[i] = -1;
                _done[i] = false;
                int id = map.At(index: i).ID;
                if (id == from) {
                    from_at = i;
                }
                if (id == to) {
                    to_at = i;
                }
            }
            if (from_at < 0 || to_at < 0) {
                return false;
            }
            _weight[from_at] = 0;
            for (int round = 0; round < count; round++) {
                int best_at = -1;
                for (int i = 0; i < count; i++) {
                    if (!_done[i] && _weight[i] != int.MaxValue && (best_at < 0 || _weight[i] < _weight[best_at])) {
                        best_at = i;
                    }
                }
                if (best_at < 0 || best_at == to_at) {
                    break;
                }
                _done[best_at] = true;
                Piece from_piece = map.At(index: best_at);
                for (int other_at = 0; other_at < count; other_at++) {
                    if (_done[other_at] || other_at == best_at) {
                        continue;
                    }
                    Piece to_piece = map.At(index: other_at);
                    if (map.IsShut(from: from_piece.ID, to: to_piece.ID)) {
                        continue;
                    }
                    PieceLink link = linkOf(from_piece: from_piece, to_piece: to_piece, body_radius: body_radius, map: map, fall_away: fall_away);
                    if (link.Kind == LinkKind.None) {
                        continue;
                    }
                    int weight = _weight[best_at] + (link.Kind == LinkKind.Jump || link.Kind == LinkKind.JumpGrab ? JUMP_WEIGHT : LINK_WEIGHT);
                    if (weight < _weight[other_at]) {
                        _weight[other_at] = weight;
                        _before[other_at] = best_at;
                        _links[other_at] = link;
                    }
                }
            }
            if (_weight[to_at] == int.MaxValue) {
                return false;
            }
            int at = to_at;
            while (_before[at] != from_at) {
                at = _before[at];
            }
            first = map.At(index: at).ID;
            first_link = _links[at];
            return true;
        }

        /// <summary>The link from a to b, with the room over the head from the pieces kept, and no jump worked out over GAP_MOST.</summary>
        PieceLink linkOf(Piece from_piece, Piece to_piece, float body_radius, PieceMap map, float fall_away) {
            if (isOn(upper: to_piece, lower: from_piece)) {
                float up = to_piece.Top - from_piece.Top;
                LinkKind onto = up <= Pieces.RAY_BASE ? LinkKind.Walk : up <= Crossing.CLIMB_MOST + Pieces.NEAR ? LinkKind.Climb : LinkKind.None;
                return new PieceLink(kind: onto, gap: 0f, rise: up, way: float.NaN);
            }
            if (isOn(upper: from_piece, lower: to_piece)) {
                float down = to_piece.Top - from_piece.Top;
                LinkKind off = down >= -Pieces.RAY_BASE ? LinkKind.Walk : down >= -Crossing.FALL_MOST && to_piece.Top > fall_away + Pieces.NEAR ? LinkKind.GoDown : LinkKind.None;
                return new PieceLink(kind: off, gap: 0f, rise: down, way: float.NaN);
            }
            float gap_x = Math.Max(to_piece.Min.X - from_piece.Max.X, from_piece.Min.X - to_piece.Max.X);
            float gap_z = Math.Max(to_piece.Min.Z - from_piece.Max.Z, from_piece.Min.Z - to_piece.Max.Z);
            if (gap_x > GAP_MOST || gap_z > GAP_MOST) {
                return new PieceLink(kind: LinkKind.None, gap: 0f, rise: 0f, way: 0f);
            }
            float way = to_piece.Min.Z >= from_piece.Max.Z - Pieces.NEAR ? 0f : to_piece.Max.Z <= from_piece.Min.Z + Pieces.NEAR ? 180f : to_piece.Min.X >= from_piece.Max.X - Pieces.NEAR ? 90f : -90f;
            PieceLink side_link = Pieces.LinkOf(from_piece: from_piece, to_piece: to_piece, body_radius: body_radius, head_room: headRoom(from_piece: from_piece, to_piece: to_piece, way: way, map: map), fall_away: fall_away);
            if (side_link.Kind == LinkKind.Jump && speedOf(way: side_link.Plan.Way) >= Crossing.RUN_SPEED && lengthOn(piece: from_piece, way: way) < RUN_ROOM) {
                return new PieceLink(kind: LinkKind.None, gap: 0f, rise: 0f, way: 0f);
            }
            if (side_link.Kind != LinkKind.None) {
                return side_link;
            }
            PieceLink grab = grabLink(from_piece: from_piece, to_piece: to_piece, fall_away: fall_away);
            return grab.Kind == LinkKind.JumpGrab && inTheAir(from_piece: from_piece, to_piece: to_piece, body_radius: body_radius, map: map) ? new PieceLink(kind: LinkKind.None, gap: 0f, rise: 0f, way: 0f) : grab;
        }

        /// <summary>Sets the places of a run jump that takes hold, from a to b: the place aimed at is the point of b nearest a, AIM_IN inside its sides; the run starts RUN_UP back from the side of a nearest b, on the line to the aim.</summary>
        void runOf(Piece from_piece, Piece to_piece, float body_radius) {
            insideOf(piece: from_piece, body_radius: body_radius + THERE, low_x: out float low_x, high_x: out float high_x, low_z: out float low_z, high_z: out float high_z);
            float aim_low_x = to_piece.Max.X - to_piece.Min.X > 2f * AIM_IN ? to_piece.Min.X + AIM_IN : (to_piece.Min.X + to_piece.Max.X) / 2f;
            float aim_high_x = to_piece.Max.X - to_piece.Min.X > 2f * AIM_IN ? to_piece.Max.X - AIM_IN : aim_low_x;
            float aim_low_z = to_piece.Max.Z - to_piece.Min.Z > 2f * AIM_IN ? to_piece.Min.Z + AIM_IN : (to_piece.Min.Z + to_piece.Max.Z) / 2f;
            float aim_high_z = to_piece.Max.Z - to_piece.Min.Z > 2f * AIM_IN ? to_piece.Max.Z - AIM_IN : aim_low_z;
            nearestOn(low: low_x, high: high_x, other_low: aim_low_x, other_high: aim_high_x, at: out float off_x, other_at: out _aim_x);
            nearestOn(low: low_z, high: high_z, other_low: aim_low_z, other_high: aim_high_z, at: out float off_z, other_at: out _aim_z);
            float across = far(x: off_x, z: off_z, to_x: _aim_x, to_z: _aim_z);
            float way_x = across > Pieces.NEAR ? (_aim_x - off_x) / across : 0f;
            float way_z = across > Pieces.NEAR ? (_aim_z - off_z) / across : 0f;
            _run_x = clamp(value: off_x - (way_x * RUN_UP), low: low_x, high: high_x);
            _run_z = clamp(value: off_z - (way_z * RUN_UP), low: low_z, high: high_z);
            _run_ready = false;
        }

        /// <summary>A step of a run jump that takes hold: walk to the place the run starts from, face the aim, run, and jump at the side of the piece stood on; in the air, keep the run (y held).</summary>
        CrossingStep grabStep(float x, float z, float y, float heading, float ahead_speed, Piece from_piece, PieceMap map, float body_radius) {
            if (!_run_ready) {
                if (far(x: x, z: z, to_x: _run_x, to_z: _run_z) > THERE / 2f) {
                    return walkWithin(from_piece: from_piece, map: map, x: x, z: z, heading: heading, to_x: _run_x, to_z: _run_z, body_radius: body_radius);
                }
                _run_ready = true;
            }
            float way = Crossing.WayOf(x: _aim_x - x, z: _aim_z - z);
            float turn = Crossing.Turned(degrees: way - heading);
            if (Math.Abs(turn) > turnMost(ahead_speed: ahead_speed)) {
                return new CrossingStep(motion: CrossingMotion.Idle, turn: turn, done: false);
            }
            double turned = way * Math.PI / 180.0;
            float out_far = leaveAt(x: x, z: z, way_x: (float) Math.Sin(turned), way_z: (float) Math.Cos(turned), piece: from_piece);
            if (out_far > Crossing.TAKE_OFF) {
                return new CrossingStep(motion: CrossingMotion.Run, turn: turn, done: false);
            }
            _jumping = true;
            _plan = new CrossingPlan(way: CrossingJump.Run, aim: 0f, landing: 0f, rise: _link.Rise);
            _jump_y = y;
            _air_steps = 0;
            return new CrossingStep(motion: CrossingMotion.Jump, turn: turn, done: false);
        }
    }
}
