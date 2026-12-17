// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using Modio.Core.Route;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>How a body goes from one piece to another (docs/modio_spec.md 5.7.1).</summary>
    public enum LinkKind {
        None,

        Walk,

        Climb,

        GoDown,

        Jump,

        JumpGrab
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>One piece of a level, as the eye or touch gives it: its id, its kind, and its bounds.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct Piece {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a piece.</summary>
        public Piece(int id, string kind, Vector3 min, Vector3 max) {
            ID = id;
            Kind = kind;
            Min = min;
            Max = max;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The id of the piece (the instance id of its object).</summary>
        public int ID { get; }

        /// <summary>The kind: Ground, Block or Wall.</summary>
        public string Kind { get; }

        /// <summary>The lowest x, y and z of its collider.</summary>
        public Vector3 Min { get; }

        /// <summary>The highest x, y and z of its collider.</summary>
        public Vector3 Max { get; }

        /// <summary>Its highest y.</summary>
        public float Top => Max.Y;

        /// <summary>Its lowest y.</summary>
        public float Base => Min.Y;
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>The link from one piece to another.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct PieceLink {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a link.</summary>
        public PieceLink(LinkKind kind, float gap, float rise, float way, CrossingPlan plan = default) {
            Kind = kind;
            Gap = gap;
            Rise = rise;
            Way = way;
            Plan = plan;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The kind of link.</summary>
        public LinkKind Kind { get; }

        /// <summary>The space between the two sides on the way (0 or less when they meet).</summary>
        public float Gap { get; }

        /// <summary>The top of the far piece less the top of the near one.</summary>
        public float Rise { get; }

        /// <summary>The way, in degrees: 0 north, 90 east, 180 south, -90 west.</summary>
        public float Way { get; }

        /// <summary>For a jump, its plan.</summary>
        public CrossingPlan Plan { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The links between pieces (modio TASK-052), by the table of
    /// docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Pieces {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How high the base of the RayBox is over the feet: a rise over this is a climb.</summary>
        public const float RAY_BASE = 0.0425f;

        /// <summary>The height of the body's collider.</summary>
        public const float BODY_HEIGHT = 0.8f;

        /// <summary>How near two sides must be to be taken as meeting.</summary>
        public const float NEAR = 0.001f;

        /// <summary>The kind of a ground.</summary>
        public const string GROUND = "Ground";

        /// <summary>The kind of a block.</summary>
        public const string BLOCK = "Block";

        /// <summary>The kind of a wall.</summary>
        public const string WALL = "Wall";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The kind of a piece by its name, as Like of germio: Ground, Block or Wall, checked in that order; "" for any other name.</summary>
        public static string KindOf(string name) {
            if (name.Contains(value: GROUND)) {
                return GROUND;
            }
            if (name.Contains(value: BLOCK)) {
                return BLOCK;
            }
            if (name.Contains(value: WALL)) {
                return WALL;
            }
            return "";
        }

        /// <summary>True when a kind is kept as a piece.</summary>
        public static bool IsPiece(string kind) {
            return kind == GROUND || kind == BLOCK || kind == WALL;
        }

        /// <summary>The link from a to b, by the table of 5.7.1, across one side of a only.</summary>
        public static PieceLink LinkOf(Piece from_piece, Piece to_piece, float body_radius, float head_room, float fall_away) {
            PieceLink none = new PieceLink(kind: LinkKind.None, gap: 0f, rise: 0f, way: 0f);
            if (to_piece.Kind == WALL || to_piece.Top <= fall_away + NEAR) {
                return none;
            }
            if (to_piece.Base >= from_piece.Top + BODY_HEIGHT - NEAR) {
                return none;
            }
            bool north = to_piece.Min.Z >= from_piece.Max.Z - NEAR;
            bool south = to_piece.Max.Z <= from_piece.Min.Z + NEAR;
            bool east = to_piece.Min.X >= from_piece.Max.X - NEAR;
            bool west = to_piece.Max.X <= from_piece.Min.X + NEAR;
            int sides = (north ? 1 : 0) + (south ? 1 : 0) + (east ? 1 : 0) + (west ? 1 : 0);
            if (sides != 1) {
                return none;
            }
            float common;
            float gap;
            float way;
            float length;
            if (north || south) {
                common = Math.Min(from_piece.Max.X, to_piece.Max.X) - Math.Max(from_piece.Min.X, to_piece.Min.X);
                gap = north ? to_piece.Min.Z - from_piece.Max.Z : from_piece.Min.Z - to_piece.Max.Z;
                way = north ? 0f : 180f;
                length = to_piece.Max.Z - to_piece.Min.Z;
            } else {
                common = Math.Min(from_piece.Max.Z, to_piece.Max.Z) - Math.Max(from_piece.Min.Z, to_piece.Min.Z);
                gap = east ? to_piece.Min.X - from_piece.Max.X : from_piece.Min.X - to_piece.Max.X;
                way = east ? 90f : -90f;
                length = to_piece.Max.X - to_piece.Min.X;
            }
            if (common < (2f * body_radius) - NEAR) {
                return none;
            }
            float rise = to_piece.Top - from_piece.Top;
            if (gap <= NEAR) {
                if (rise >= -RAY_BASE && rise <= RAY_BASE) {
                    return new PieceLink(kind: LinkKind.Walk, gap: gap, rise: rise, way: way);
                }
                if (rise > RAY_BASE && rise <= Crossing.CLIMB_MOST + NEAR) {
                    return new PieceLink(kind: LinkKind.Climb, gap: gap, rise: rise, way: way);
                }
                if (rise < -RAY_BASE && rise >= -Crossing.FALL_MOST) {
                    return new PieceLink(kind: LinkKind.GoDown, gap: gap, rise: rise, way: way);
                }
                return none;
            }
            Ahead ahead = new Ahead(edge_distance: 0f, gap_length: gap, next_height: rise, rise_distance: -1f, rise_height: 0f, drop_height: -1f, next_length: length, head_room: head_room);
            CrossingPlan plan = Crossing.Plan(ahead: ahead);
            if (plan.Way == CrossingJump.None) {
                return none;
            }
            return new PieceLink(kind: LinkKind.Jump, gap: gap, rise: rise, way: way, plan: plan);
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The pieces seen or touched, and how many times each link stopped
    /// (modio TASK-052). Arrays made once; no call makes garbage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PieceMap {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many pieces are kept.</summary>
        public const int PIECES_MOST = 64;

        /// <summary>How many links with stops are kept.</summary>
        public const int LINKS_MOST = 128;

        /// <summary>How many stops shut a link.</summary>
        public const int STOPS_TO_SHUT = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The pieces kept.</summary>
        readonly Piece[] _pieces = new Piece[PIECES_MOST];

        /// <summary>True for each piece stood on.</summary>
        readonly bool[] _stood = new bool[PIECES_MOST];

        /// <summary>The first piece of each link with stops.</summary>
        readonly int[] _link_from = new int[LINKS_MOST];

        /// <summary>The second piece of each link with stops.</summary>
        readonly int[] _link_to = new int[LINKS_MOST];

        /// <summary>How many times each link stopped.</summary>
        readonly int[] _link_stops = new int[LINKS_MOST];

        /// <summary>How many links with stops are kept.</summary>
        int _link_count;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many pieces are kept.</summary>
        public int Count { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Keeps a piece; a piece with the same id is changed.</summary>
        public void Keep(Piece piece) {
            int at = indexOf(id: piece.ID);
            if (at >= 0) {
                _pieces[at] = piece;
                return;
            }
            if (Count < PIECES_MOST) {
                _pieces[Count] = piece;
                _stood[Count] = false;
                Count++;
            }
        }

        /// <summary>The piece at a place in the list.</summary>
        public Piece At(int index) {
            return _pieces[index];
        }

        /// <summary>Finds a piece by its id.</summary>
        public bool Find(int id, out Piece piece) {
            int at = indexOf(id: id);
            piece = at >= 0 ? _pieces[at] : default;
            return at >= 0;
        }

        /// <summary>Marks a piece as stood on.</summary>
        public void MarkStood(int id) {
            int at = indexOf(id: id);
            if (at >= 0) {
                _stood[at] = true;
            }
        }

        /// <summary>True when the piece was stood on.</summary>
        public bool IsStood(int id) {
            int at = indexOf(id: id);
            return at >= 0 && _stood[at];
        }

        /// <summary>How many times the link from one piece to another stopped.</summary>
        public int Stops(int from, int to) {
            int at = linkOf(from: from, to: to);
            return at >= 0 ? _link_stops[at] : 0;
        }

        /// <summary>One more stop of the link from one piece to another.</summary>
        public void AddStop(int from, int to) {
            int at = linkOf(from: from, to: to);
            if (at >= 0) {
                _link_stops[at]++;
                return;
            }
            if (_link_count < LINKS_MOST) {
                _link_from[_link_count] = from;
                _link_to[_link_count] = to;
                _link_stops[_link_count] = 1;
                _link_count++;
            }
        }

        /// <summary>True when the link stopped STOPS_TO_SHUT times or more.</summary>
        public bool IsShut(int from, int to) {
            return Stops(from: from, to: to) >= STOPS_TO_SHUT;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The place of a piece in the list, or -1.</summary>
        int indexOf(int id) {
            for (int i = 0; i < Count; i++) {
                if (_pieces[i].ID == id) {
                    return i;
                }
            }
            return -1;
        }

        /// <summary>The place of a link in the list, or -1.</summary>
        int linkOf(int from, int to) {
            for (int i = 0; i < _link_count; i++) {
                if (_link_from[i] == from && _link_to[i] == to) {
                    return i;
                }
            }
            return -1;
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye for pieces (modio TASK-050, TASK-055): what the broad sphere
    /// found, kept when it is in sight, with nothing between the eye and it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PieceEye {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much the eye looks down, for each 1 ahead, for those points.</summary>
        const float LOOK_DOWN = 0.5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>How far ahead the eye looks for a point of a big piece, when its nearest point is out of sight.</summary>
        static readonly float[] LOOK_FARS = { 2f, 4f, 8f, 16f };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Keeps in the map each hit of a piece kind that is within the reach,
        /// within the half yaw of the heading and the half pitch, and seen by a
        /// line from the eye. Gives how many were kept.
        /// </summary>
        public static int Take(Vector3 eye, float heading, float reach, float half_yaw, float half_pitch, RawHit[] hits, int hit_count, INameSource names, IRaySource rays, PieceMap map) {
            int kept = 0;
            double turned = heading * Math.PI / 180.0;
            float ahead_x = (float) Math.Sin(turned);
            float ahead_z = (float) Math.Cos(turned);
            for (int i = 0; i < hit_count; i++) {
                RawHit hit = hits[i];
                (string kind, string _) = names.NameOf(instance_id: hit.ID);
                if (!Pieces.IsPiece(kind: kind)) {
                    continue;
                }
                bool seen = sees(eye: eye, point: hit.ClosestPoint, id: hit.ID, heading: heading, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, rays: rays);
                for (int k = 0; !seen && k < LOOK_FARS.Length; k++) {
                    float look_far = LOOK_FARS[k];
                    Vector3 point = nearestIn(min: hit.Min, max: hit.Max, x: eye.X + (ahead_x * look_far), y: eye.Y - (look_far * LOOK_DOWN), z: eye.Z + (ahead_z * look_far));
                    seen = sees(eye: eye, point: point, id: hit.ID, heading: heading, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, rays: rays);
                }
                if (!seen) {
                    continue;
                }
                map.Keep(piece: new Piece(id: hit.ID, kind: kind, min: hit.Min, max: hit.Max));
                kept++;
            }
            return kept;
        }

        /// <summary>True when a point (the crystal) is in sight (in reach, yaw and pitch), and a line to it meets nothing on the way.</summary>
        public static bool InSight(Vector3 eye, float heading, float reach, float half_yaw, float half_pitch, Vector3 point, IRaySource rays) {
            float x_far = point.X - eye.X;
            float y_far = point.Y - eye.Y;
            float z_far = point.Z - eye.Z;
            float across = (float) Math.Sqrt((x_far * x_far) + (z_far * z_far));
            float far = (float) Math.Sqrt((across * across) + (y_far * y_far));
            if (far > reach || far < 0.001f) {
                return far < 0.001f;
            }
            if (across > 0.001f) {
                float bearing = Crossing.Turned(degrees: Crossing.WayOf(x: x_far, z: z_far) - heading);
                float pitch = (float) (Math.Atan2(y_far, across) * 180.0 / Math.PI);
                if (Math.Abs(bearing) > half_yaw || Math.Abs(pitch) > half_pitch) {
                    return false;
                }
            }
            RawRay ray = rays.Cast(from: eye, direction: new Vector3(x: x_far / far, y: y_far / far, z: z_far / far), reach: far - 0.05f);
            return !ray.Hit;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when a point of a piece is in sight (in reach, yaw and pitch), and a ray to it meets the piece first.</summary>
        static bool sees(Vector3 eye, Vector3 point, int id, float heading, float reach, float half_yaw, float half_pitch, IRaySource rays) {
            float x_far = point.X - eye.X;
            float y_far = point.Y - eye.Y;
            float z_far = point.Z - eye.Z;
            float across = (float) Math.Sqrt((x_far * x_far) + (z_far * z_far));
            float far = (float) Math.Sqrt((across * across) + (y_far * y_far));
            if (far > reach) {
                return false;
            }
            if (across > 0.001f) {
                float bearing = Crossing.Turned(degrees: Crossing.WayOf(x: x_far, z: z_far) - heading);
                if (Math.Abs(bearing) > half_yaw) {
                    return false;
                }
                float pitch = (float) (Math.Atan2(y_far, across) * 180.0 / Math.PI);
                if (Math.Abs(pitch) > half_pitch) {
                    return false;
                }
            }
            if (far > 0.001f) {
                Vector3 way = new Vector3(x: x_far / far, y: y_far / far, z: z_far / far);
                RawRay ray = rays.Cast(from: eye, direction: way, reach: far + 0.01f);
                return RayResultLogic.Confirms(ray: ray, expected_id: id);
            }
            return true;
        }

        /// <summary>The point of a box nearest a place.</summary>
        static Vector3 nearestIn(Vector3 min, Vector3 max, float x, float y, float z) {
            return new Vector3(x: Math.Max(min.X, Math.Min(max.X, x)), y: Math.Max(min.Y, Math.Min(max.Y, y)), z: Math.Max(min.Z, Math.Min(max.Z, z)));
        }
    }
}
