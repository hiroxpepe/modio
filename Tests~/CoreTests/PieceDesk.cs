// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The desk for the crossing by pieces (modio TASK-054): a round body of
    /// the radius of Pete, standing on the highest piece under its middle,
    /// with touch, a RayBox, and an eye on the pieces of a desk level. It
    /// gives the same calls as ContactEdge and the edges of the eye would.
    /// See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PieceDesk : IBroadPhaseSource, IRaySource, INameSource {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The time of one frame.</summary>
        public const float FRAME = 1f / 120f;

        /// <summary>The radius of the body (the collider of Pete.prefab).</summary>
        public const float RADIUS = 0.15f;

        /// <summary>How fast the speed on the ground goes up, a second (from the real Level_2: 0 to 3 in about 0.1 seconds).</summary>
        const float SPEED_UP = 30f;

        /// <summary>How far from the middle the body feels a side it is against: the radius, and a little more than the way gone in one frame (the contact offset of Unity).</summary>
        const float TOUCH_REACH = RADIUS + 0.02f;

        /// <summary>The turn of the body in a second.</summary>
        public const float TURN_SPEED = 120f;

        /// <summary>The top speed going back (Human, _BACKWARD_SPEED_LIMIT).</summary>
        public const float BACK_SPEED = 1f;

        /// <summary>The push of a run in the air (Human.cs).</summary>
        public const float AIR_PUSH = 90f;

        /// <summary>The frames from letting b go to the stop of going up.</summary>
        public const int CUT_FRAMES = 6;

        /// <summary>From the middle of the body to the back of the RayBox.</summary>
        public const float RAY_BACK = 0.1625f;

        /// <summary>From the middle of the body to the front of the RayBox.</summary>
        public const float RAY_FRONT = 0.2875f;

        /// <summary>Half the width of the RayBox.</summary>
        public const float RAY_HALF = 0.0625f;

        /// <summary>The top of the RayBox over the feet.</summary>
        public const float RAY_TOP = 0.4675f;

        /// <summary>The eye over the feet: the top of the body's collider.</summary>
        public const float EYE = 0.8f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The level.</summary>
        readonly DeskLevel _level;

        /// <summary>The speed across.</summary>
        float _speed_x;

        /// <summary>The speed up.</summary>
        float _speed_y;

        /// <summary>The speed ahead.</summary>
        float _speed_z;

        /// <summary>The last motion on the ground, other than a jump.</summary>
        CrossingMotion _ground_motion = CrossingMotion.Idle;

        /// <summary>Frames until a cut jump stops going up, or -1.</summary>
        int _cut_in = -1;

        /// <summary>The piece of a climb under way, or 0.</summary>
        int _climbing;

        /// <summary>For each piece: true when the body was against it in the last frame.</summary>
        readonly bool[] _against;

        /// <summary>For each piece: true when the RayBox was in it in the last frame.</summary>
        readonly bool[] _ray_in;

        /// <summary>The speed on the ground, along the way faced: it goes up by SPEED_UP a second, and is put to 0 when up is let go (the Stop of germio).</summary>
        float _flat_speed;

        /// <summary>True in this frame when y is held: a run, or the run of the ground kept.</summary>
        bool _y_held;

        /// <summary>The piece stood on in the last frame, or 0.</summary>
        int _standing;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Puts the body at a place, on the highest piece under it, facing a heading.</summary>
        public PieceDesk(DeskLevel level, float x = 0f, float z = 0f, float heading = 0f) {
            _level = level;
            int count = level.Boxes.GetLength(0);
            _against = new bool[count + 1];
            _ray_in = new bool[count + 1];
            X = x;
            Z = z;
            Heading = heading;
            int under = pieceUnder(x: x, z: z, feet: 100f);
            Y = under > 0 ? top(i: under - 1) : 0f;
            OnGround = true;
            HomeY = homeGround();
            Touch = new TouchState();
            senseTouch();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The middle of the body, across.</summary>
        public float X { get; private set; }

        /// <summary>The feet.</summary>
        public float Y { get; private set; }

        /// <summary>The middle of the body, ahead.</summary>
        public float Z { get; private set; }

        /// <summary>The way faced, in degrees.</summary>
        public float Heading { get; private set; }

        /// <summary>True on the ground.</summary>
        public bool OnGround { get; private set; }

        /// <summary>True once the body went under the height that takes it away.</summary>
        public bool TakenAway { get; private set; }

        /// <summary>The ground under Home.</summary>
        public float HomeY { get; }

        /// <summary>True when the body meets Home.</summary>
        /// <summary>True when the crystal (Home, its middle 0.5 over the ground) is in the sight of the eye, with nothing on the line.</summary>
        public bool HomeSeen => PieceEye.InSight(eye: new Vector3(x: X, y: Y + EYE, z: Z), heading: Heading, reach: 30f, half_yaw: 90f, half_pitch: 45f, point: new Vector3(x: _level.HomeX, y: HomeY + 0.5f, z: _level.HomeZ), rays: this);

        /// <summary>True when the body is at Home.</summary>
        public bool HomeMet => Math.Abs(X - _level.HomeX) <= 0.4f && Math.Abs(Z - _level.HomeZ) <= 0.4f && Math.Abs(Y - HomeY) <= 1f;

        /// <summary>The speed across the ground, of any way.</summary>
        public float AheadSpeed => (_speed_x * (float) Math.Sin(Heading * Math.PI / 180.0)) + (_speed_z * (float) Math.Cos(Heading * Math.PI / 180.0));

        /// <summary>What the body touches.</summary>
        public TouchState Touch { get; }

        /// <summary>How many climbs started.</summary>
        public int Climbs { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The piece of a place in the boxes of the level (its id less 1).</summary>
        public Piece PieceOf(int id) {
            int i = id - 1;
            float[,] b = _level.Boxes;
            return new Piece(id: id, kind: Pieces.GROUND, min: new Vector3(x: b[i, 0] - (b[i, 3] / 2f), y: b[i, 1], z: b[i, 2] - (b[i, 5] / 2f)), max: new Vector3(x: b[i, 0] + (b[i, 3] / 2f), y: b[i, 1] + b[i, 4], z: b[i, 2] + (b[i, 5] / 2f)));
        }

        /// <summary>The eye: keeps in the map what is in sight (germio Sight: reach 30, half yaw 90, half pitch 45), and the piece stood on.</summary>
        public void Look(PieceMap map, RawHit[] buffer) {
            Vector3 eye = new Vector3(x: X, y: Y + EYE, z: Z);
            int found = Find(origin: eye, radius: 30f, buffer: buffer);
            PieceEye.Take(eye: eye, heading: Heading, reach: 30f, half_yaw: 90f, half_pitch: 45f, hits: buffer, hit_count: found, names: this, rays: this, map: map);
            if (Touch.Standing != 0) {
                map.Keep(piece: PieceOf(id: Touch.Standing));
            }
        }

        /// <summary>The broad sphere: every piece within the radius of the origin.</summary>
        public int Find(Vector3 origin, float radius, RawHit[] buffer) {
            int written = 0;
            for (int i = 0; i < _level.Boxes.GetLength(0) && written < buffer.Length; i++) {
                Piece piece = PieceOf(id: i + 1);
                Vector3 closest = new Vector3(x: clamp(origin.X, piece.Min.X, piece.Max.X), y: clamp(origin.Y, piece.Min.Y, piece.Max.Y), z: clamp(origin.Z, piece.Min.Z, piece.Max.Z));
                float x_far = closest.X - origin.X;
                float y_far = closest.Y - origin.Y;
                float z_far = closest.Z - origin.Z;
                if ((x_far * x_far) + (y_far * y_far) + (z_far * z_far) > radius * radius) {
                    continue;
                }
                buffer[written] = new RawHit(id_value: i + 1, closest_point: closest, min: piece.Min, max: piece.Max);
                written++;
            }
            return written;
        }

        /// <summary>One line: the first piece it meets.</summary>
        public RawRay Cast(Vector3 from, Vector3 direction, float reach) {
            int best = 0;
            float nearest = reach;
            for (int i = 0; i < _level.Boxes.GetLength(0); i++) {
                Piece piece = PieceOf(id: i + 1);
                float t = lineMeets(from: from, direction: direction, piece: piece);
                if (t >= 0f && t <= nearest) {
                    nearest = t;
                    best = i + 1;
                }
            }
            return new RawRay(hit: best != 0, id_value: best);
        }

        /// <summary>The kind of a piece: every piece of a desk level is a ground.</summary>
        public (string Kind, string ID) NameOf(int instance_id) {
            return (Pieces.GROUND, string.Empty);
        }

        /// <summary>One frame: the body turns toward want degrees and does the motion.</summary>
        public void Frame(CrossingMotion motion, float want) {
            float turn = Crossing.Turned(degrees: want - Heading);
            float most = TURN_SPEED * FRAME;
            if (_climbing == 0) {
                Heading = Crossing.Turned(degrees: Heading + Math.Max(-most, Math.Min(most, turn)));
            }
            double turned = Heading * Math.PI / 180.0;
            _y_held = motion == CrossingMotion.Run || ((motion == CrossingMotion.Keep || motion == CrossingMotion.Jump) && _ground_motion == CrossingMotion.Run);
            if (_climbing != 0) {
                climb(motion: motion);
                senseTouch();
                return;
            }
            if (OnGround) {
                if (motion != CrossingMotion.Jump && motion != CrossingMotion.Keep && motion != CrossingMotion.CutJump) {
                    _ground_motion = motion;
                }
                float speed_on_ground = _ground_motion == CrossingMotion.Run ? Crossing.RUN_SPEED : _ground_motion == CrossingMotion.Walk ? Crossing.WALK_SPEED : _ground_motion == CrossingMotion.Back ? -BACK_SPEED : 0f;
                if (speed_on_ground == 0f || Math.Sign(speed_on_ground) != Math.Sign(_flat_speed)) {
                    _flat_speed = 0f;
                }
                _flat_speed = speed_on_ground > 0f ? Math.Min(speed_on_ground, _flat_speed + (SPEED_UP * FRAME)) : Math.Max(speed_on_ground, _flat_speed - (SPEED_UP * FRAME));
                _speed_x = _flat_speed * (float) Math.Sin(turned);
                _speed_z = _flat_speed * (float) Math.Cos(turned);
                if (motion == CrossingMotion.Jump) {
                    _speed_y = _ground_motion == CrossingMotion.Walk ? Crossing.WALK_JUMP_SPEED : Crossing.JUMP_SPEED;
                    OnGround = false;
                    _cut_in = -1;
                }
            } else if (motion == CrossingMotion.CutJump && _cut_in < 0 && _speed_y > 0f) {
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
                float speed = (float) Math.Sqrt((_speed_x * _speed_x) + (_speed_y * _speed_y) + (_speed_z * _speed_z));
                if (motion == CrossingMotion.Run && speed < Crossing.RUN_SPEED) {
                    _speed_x += AIR_PUSH * FRAME * (float) Math.Sin(turned);
                    _speed_z += AIR_PUSH * FRAME * (float) Math.Cos(turned);
                }
            }
            float next_x = X + (_speed_x * FRAME);
            float next_z = Z + (_speed_z * FRAME);
            float next_y = Y + (_speed_y * FRAME);
            float feet = Math.Max(Y, next_y);
            if (blocked(x: next_x, z: next_z, feet: feet)) {
                if (blocked(x: next_x, z: Z, feet: feet)) {
                    next_x = X;
                    _speed_x = 0f;
                }
                if (blocked(x: next_x, z: next_z, feet: feet)) {
                    next_z = Z;
                    _speed_z = 0f;
                }
            }
            if (_speed_y > 0f && headMeets(x: next_x, z: next_z, from: Y + Pieces.BODY_HEIGHT, to: next_y + Pieces.BODY_HEIGHT)) {
                _speed_y = 0f;
                next_y = Y;
            }
            X = next_x;
            Z = next_z;
            int under = pieceUnder(x: X, z: Z, feet: Math.Max(Y, next_y));
            float? ground = under > 0 ? top(i: under - 1) : (float?) null;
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
            senseTouch();
            senseRayBox();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>One frame of a climb: up at the speed of a climb while the motion is a run; any other motion ends it.</summary>
        void climb(CrossingMotion motion) {
            if (motion != CrossingMotion.Run && motion != CrossingMotion.Keep) {
                _climbing = 0;
                OnGround = false;
                _speed_y = 0f;
                return;
            }
            Y += PieceCrossing.CLIMB_SPEED * FRAME;
            if (Y >= top(i: _climbing - 1) - Pieces.RAY_BASE) {
                Y = top(i: _climbing - 1);
                _climbing = 0;
                OnGround = true;
                _speed_y = 0f;
            }
        }

        /// <summary>Gives the touch of this frame: the piece stood on, and the pieces the body is against.</summary>
        void senseTouch() {
            int count = _level.Boxes.GetLength(0);
            int standing = OnGround ? pieceUnder(x: X, z: Z, feet: Y) : 0;
            if (standing != 0 && Math.Abs(top(i: standing - 1) - Y) > 0.01f) {
                standing = 0;
            }
            if (standing != _standing) {
                if (_standing != 0) {
                    Touch.Leave(piece_id: _standing);
                }
                if (standing != 0) {
                    Touch.Touch(piece_id: standing, side: TouchSide.Under);
                }
                _standing = standing;
            }
            for (int i = 0; i < count; i++) {
                int id = i + 1;
                TouchSide side = TouchSide.North;
                bool against = id != standing && meetsSide(i: i, x: X, z: Z, feet: Y, reach: TOUCH_REACH, out side);
                if (against) {
                    Touch.Touch(piece_id: id, side: side);
                } else if (_against[id]) {
                    Touch.Leave(piece_id: id);
                    if (id == standing) {
                        Touch.Touch(piece_id: id, side: TouchSide.Under);
                    }
                }
                _against[id] = against;
            }
        }

        /// <summary>Gives RayIn and RayOut for this frame; a RayIn while the motion of the ground is a run starts a climb.</summary>
        void senseRayBox() {
            double turned = Heading * Math.PI / 180.0;
            float ahead_x = (float) Math.Sin(turned);
            float ahead_z = (float) Math.Cos(turned);
            for (int i = 0; i < _level.Boxes.GetLength(0); i++) {
                int id = i + 1;
                bool inside = rayBoxIn(i: i, ahead_x: ahead_x, ahead_z: ahead_z);
                if (inside && !_ray_in[id]) {
                    Touch.RayIn(piece_id: id);
                    if (_y_held && top(i: i) > Y + Pieces.RAY_BASE && _climbing == 0) {
                        _climbing = id;
                        OnGround = false;
                        _speed_x = 0f;
                        _speed_y = 0f;
                        _speed_z = 0f;
                        Climbs++;
                    }
                } else if (!inside && _ray_in[id]) {
                    Touch.RayOut(piece_id: id);
                }
                _ray_in[id] = inside;
            }
        }

        /// <summary>True when any of six points of the RayBox is in the box.</summary>
        bool rayBoxIn(int i, float ahead_x, float ahead_z) {
            float[,] b = _level.Boxes;
            float base_y = b[i, 1];
            float top_y = base_y + b[i, 4];
            if (top_y <= Y + Pieces.RAY_BASE || base_y >= Y + RAY_TOP) {
                return false;
            }
            for (int along = 0; along < 3; along++) {
                float forward = RAY_BACK + ((RAY_FRONT - RAY_BACK) * along / 2f);
                for (int sideways = -1; sideways <= 1; sideways += 2) {
                    float px = X + (ahead_x * forward) + (ahead_z * RAY_HALF * sideways);
                    float pz = Z + (ahead_z * forward) - (ahead_x * RAY_HALF * sideways);
                    if (over(i: i, x: px, z: pz)) {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>True when a box stops a body going to a place: its side meets the circle there, it is higher than RAY_BASE over the feet and not over the head, and the body would go deeper into it (a body against a side may go along it or away).</summary>
        bool blocked(float x, float z, float feet) {
            for (int i = 0; i < _level.Boxes.GetLength(0); i++) {
                if (meetsSide(i: i, x: x, z: z, feet: feet, reach: RADIUS + 0.005f, out TouchSide _) && nearSide(i: i, x: x, z: z) < nearSide(i: i, x: X, z: Z) - 0.0001f) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The length across from a place to the nearest point of box i.</summary>
        float nearSide(int i, float x, float z) {
            float[,] b = _level.Boxes;
            float near_x = clamp(x, b[i, 0] - (b[i, 3] / 2f), b[i, 0] + (b[i, 3] / 2f));
            float near_z = clamp(z, b[i, 2] - (b[i, 5] / 2f), b[i, 2] + (b[i, 5] / 2f));
            return (float) Math.Sqrt(((near_x - x) * (near_x - x)) + ((near_z - z) * (near_z - z)));
        }

        /// <summary>True when the circle at a place meets the side of box i, and box i is higher than RAY_BASE over the feet and not over the head; gives the side.</summary>
        bool meetsSide(int i, float x, float z, float feet, float reach, out TouchSide side) {
            side = TouchSide.North;
            float[,] b = _level.Boxes;
            float top_y = b[i, 1] + b[i, 4];
            if (top_y <= feet + Pieces.RAY_BASE || b[i, 1] >= feet + Pieces.BODY_HEIGHT) {
                return false;
            }
            float low_x = b[i, 0] - (b[i, 3] / 2f);
            float high_x = b[i, 0] + (b[i, 3] / 2f);
            float low_z = b[i, 2] - (b[i, 5] / 2f);
            float high_z = b[i, 2] + (b[i, 5] / 2f);
            float near_x = clamp(x, low_x, high_x);
            float near_z = clamp(z, low_z, high_z);
            float x_far = near_x - x;
            float z_far = near_z - z;
            if ((x_far * x_far) + (z_far * z_far) > reach * reach) {
                return false;
            }
            if (Math.Abs(z_far) >= Math.Abs(x_far)) {
                side = z_far >= 0f ? TouchSide.North : TouchSide.South;
            } else {
                side = x_far >= 0f ? TouchSide.East : TouchSide.West;
            }
            return true;
        }

        /// <summary>True when a box meets the head between two heights.</summary>
        bool headMeets(float x, float z, float from, float to) {
            float[,] b = _level.Boxes;
            for (int i = 0; i < b.GetLength(0); i++) {
                if (over(i: i, x: x, z: z) && b[i, 1] >= from && b[i, 1] <= to) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The piece (id) with the highest top under a place that the feet stand over or step up to, of a box not over the head; 0 when none.</summary>
        int pieceUnder(float x, float z, float feet) {
            int best = 0;
            float best_top = float.MinValue;
            float[,] b = _level.Boxes;
            for (int i = 0; i < b.GetLength(0); i++) {
                if (!over(i: i, x: x, z: z)) {
                    continue;
                }
                float t = top(i: i);
                if (b[i, 1] >= feet + Pieces.BODY_HEIGHT || t > feet + Pieces.RAY_BASE + 0.001f) {
                    continue;
                }
                if (t > best_top) {
                    best_top = t;
                    best = i + 1;
                }
            }
            return best;
        }

        /// <summary>The ground under Home.</summary>
        float homeGround() {
            float best = float.MinValue;
            for (int i = 0; i < _level.Boxes.GetLength(0); i++) {
                if (over(i: i, x: _level.HomeX, z: _level.HomeZ)) {
                    best = Math.Max(best, top(i: i));
                }
            }
            return best == float.MinValue ? 0f : best;
        }

        /// <summary>The top of box i.</summary>
        float top(int i) {
            return _level.Boxes[i, 1] + _level.Boxes[i, 4];
        }

        /// <summary>True when the place is over box i.</summary>
        bool over(int i, float x, float z) {
            float[,] b = _level.Boxes;
            return Math.Abs(x - b[i, 0]) <= b[i, 3] * 0.5f && Math.Abs(z - b[i, 2]) <= b[i, 5] * 0.5f;
        }

        /// <summary>Where a line from a point meets a box, as the length along it, or -1.</summary>
        static float lineMeets(Vector3 from, Vector3 direction, Piece piece) {
            float near = 0f;
            float far = float.MaxValue;
            if (!slab(from: from.X, way: direction.X, low: piece.Min.X, high: piece.Max.X, near: ref near, far: ref far)) {
                return -1f;
            }
            if (!slab(from: from.Y, way: direction.Y, low: piece.Min.Y, high: piece.Max.Y, near: ref near, far: ref far)) {
                return -1f;
            }
            if (!slab(from: from.Z, way: direction.Z, low: piece.Min.Z, high: piece.Max.Z, near: ref near, far: ref far)) {
                return -1f;
            }
            return near;
        }

        /// <summary>Makes the part of a line inside one pair of sides smaller; false when none is left.</summary>
        static bool slab(float from, float way, float low, float high, ref float near, ref float far) {
            if (Math.Abs(way) < 1e-6f) {
                return from >= low && from <= high;
            }
            float t1 = (low - from) / way;
            float t2 = (high - from) / way;
            if (t1 > t2) {
                (t1, t2) = (t2, t1);
            }
            near = Math.Max(near, t1);
            far = Math.Min(far, t2);
            return near <= far;
        }

        /// <summary>A value kept between low and high.</summary>
        static float clamp(float value, float low, float high) {
            return value < low ? low : value > high ? high : value;
        }
    }
}
