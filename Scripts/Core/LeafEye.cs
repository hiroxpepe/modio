// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye of the NPC over the leaves of a cell tree (docs/modio_spec.md 13.5; TASK-111): which leaves are in the
    /// cone of sight, and which of them the eye sees. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafEye {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The step of the line from the eye to the middle of a leaf.</summary>
        const float LINE_STEP = 0.125f;

        /// <summary>How far past the face of a leaf the line is put, to be sure that it is in the next leaf.</summary>
        const float LEAF_NUDGE = 0.002f;

        /// <summary>How far from a box a leaf must be to be looked at, when the eye has the boxes of the world.</summary>
        const float CARE = 1.5f;

        /// <summary>How far outside the face of a leaf the point is that tells if the leaf is open there.</summary>
        const float EXPOSE_STEP = 0.01f;

        /// <summary>The distance from the middle of a root cell of 1 m to a corner of it.</summary>
        const float ROOT_RADIUS = 0.87f;

        /// <summary>A root cell nearer than this to the eye, across and ahead, is never left out by the cone.</summary>
        const float ROOT_NEAR = 1.5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly CellTree _truth;
        readonly LeafSeen _seen;
        readonly float[,]? _world;
        readonly int[] _room = new int[CellTree.LEAVES_IN_ROOT];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the eye over the true tree, that marks the flags of seen.</summary>
        public LeafEye(CellTree truth, LeafSeen seen) : this(truth: truth, seen: seen, world: null) {
        }

        /// <summary>
        /// Makes the eye over the true tree, that marks the flags of seen. With the boxes of the world, only the leaves that are within CARE of
        /// a box are looked at: what matters is the air round the boxes (the faces, the edges, the places to stand at), not the open air.
        /// </summary>
        public LeafEye(CellTree truth, LeafSeen seen, float[,]? world) {
            _truth = truth;
            _seen = seen;
            _world = world;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>Called, with the leaf, for each leaf that Mark takes as seen for the first time. It may be null.</summary>
        public System.Action<int>? OnSeen { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>True when a place is in the cone of the eye: within reach, within half yaw of the heading and within half pitch.</summary>
        public static bool Contains(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, float x, float y, float z, bool look_down = false) {
            float across = x - eye_x;
            float up = y - eye_y;
            float ahead = z - eye_z;
            float level = (float)System.Math.Sqrt((across * across) + (ahead * ahead));
            if ((level * level) + (up * up) > reach * reach) {
                return false;
            }
            float pitch = (float)(System.Math.Atan2(up, level) * 180.0 / System.Math.PI);
            if (look_down && pitch < -half_pitch) {
                return true;
            }
            if (!yawIn(across: across, ahead: ahead, heading_degrees: heading_degrees, half_yaw: half_yaw)) {
                return false;
            }
            return System.Math.Abs(pitch) <= half_pitch;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// True when no other leaf that is solid is on the line from the eye to the middle of the leaf. The line is followed from leaf to leaf
        /// (to the place where it goes out of each one), so a long line in the open is a few steps.
        /// </summary>
        public bool Sees(float eye_x, float eye_y, float eye_z, int leaf) {
            float size = _truth.Size(leaf: leaf);
            float across = _truth.LowAcross(leaf: leaf) + (size / 2f) - eye_x;
            float up = _truth.LowUp(leaf: leaf) + (size / 2f) - eye_y;
            float ahead = _truth.LowAhead(leaf: leaf) + (size / 2f) - eye_z;
            float distance = (float)System.Math.Sqrt((across * across) + (up * up) + (ahead * ahead));
            if (distance < LINE_STEP) {
                return true;
            }
            float unit_x = across / distance, unit_y = up / distance, unit_z = ahead / distance;
            float along = 0f;
            while (along < distance) {
                float point_x = eye_x + (unit_x * along), point_y = eye_y + (unit_y * along), point_z = eye_z + (unit_z * along);
                int other = _truth.Find(x: point_x, y: point_y, z: point_z);
                if (other == leaf) {
                    return true;
                }
                if (other == CellTree.NO_LEAF) {
                    along += LINE_STEP;
                    continue;
                }
                if (_truth.Solid(leaf: other)) {
                    return false;
                }
                along += System.Math.Max(outOf(leaf: other, x: point_x, y: point_y, z: point_z, unit_x: unit_x, unit_y: unit_y, unit_z: unit_z), 0f) + LEAF_NUDGE;
            }
            return true;
        }

        /// <summary>Marks the leaves in the cone that the eye sees and that are not seen yet.</summary>
        public void Mark(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
            go(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, look_down: look_down, mark: true);
        }

        /// <summary>Clears the view and marks the seen leaves that are in the cone and that the eye sees now.</summary>
        public void View(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
            _seen.ClearView();
            go(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, look_down: look_down, mark: false);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>How far along a line, on one axis, from a point in the range of a leaf, to the end of the range; very far when the line does not move on the axis.</summary>
        static float endOfRange(float point, float low, float size, float unit) {
            if (unit > 0.000001f) {
                return (low + size - point) / unit;
            }
            if (unit < -0.000001f) {
                return (low - point) / unit;
            }
            return float.MaxValue;
        }

        /// <summary>
        /// False only when a root cell of 1 m, with its middle at (across, up, ahead) from the eye, is surely out of the cone: the cone is
        /// widened by the angle that the cell fills. A cell that is near the eye, or straight over or under it, is not left out.
        /// </summary>
        static bool rootInCone(float across, float up, float ahead, float heading_degrees, float half_yaw, float half_pitch, bool look_down) {
            float level = (float)System.Math.Sqrt((across * across) + (ahead * ahead));
            if (level < ROOT_NEAR) {
                return true;
            }
            float far = (float)System.Math.Sqrt((level * level) + (up * up));
            float pitch = (float)(System.Math.Atan2(up, level) * 180.0 / System.Math.PI);
            float pitch_margin = (float)(System.Math.Asin(System.Math.Min(1.0, ROOT_RADIUS / far)) * 180.0 / System.Math.PI);
            if (look_down && pitch < -(half_pitch + pitch_margin)) {
                return true;
            }
            if (System.Math.Abs(pitch) > half_pitch + pitch_margin) {
                return false;
            }
            float yaw_margin = (float)(System.Math.Asin(System.Math.Min(1.0, ROOT_RADIUS / level)) * 180.0 / System.Math.PI);
            return yawIn(across: across, ahead: ahead, heading_degrees: heading_degrees, half_yaw: half_yaw + yaw_margin);
        }

        /// <summary>True when the place across and ahead of the eye is within half_yaw of the heading.</summary>
        static bool yawIn(float across, float ahead, float heading_degrees, float half_yaw) {
            float yaw = (float)(System.Math.Atan2(across, ahead) * 180.0 / System.Math.PI);
            float turn = yaw - heading_degrees;
            while (turn > 180f) {
                turn -= 360f;
            }
            while (turn <= -180f) {
                turn += 360f;
            }
            return System.Math.Abs(turn) <= half_yaw;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>How far along the unit line, from a point in the leaf, the line goes out of the leaf.</summary>
        float outOf(int leaf, float x, float y, float z, float unit_x, float unit_y, float unit_z) {
            float size = _truth.Size(leaf: leaf);
            float least = float.MaxValue;
            least = System.Math.Min(least, endOfRange(point: x, low: _truth.LowAcross(leaf: leaf), size: size, unit: unit_x));
            least = System.Math.Min(least, endOfRange(point: y, low: _truth.LowUp(leaf: leaf), size: size, unit: unit_y));
            least = System.Math.Min(least, endOfRange(point: z, low: _truth.LowAhead(leaf: leaf), size: size, unit: unit_z));
            return least;
        }

        /// <summary>True when the leaf is within CARE of a box of the world, or the eye has no boxes.</summary>
        bool isCared(int leaf) {
            float[,]? world = _world;
            if (world is null) {
                return true;
            }
            float half = _truth.Size(leaf: leaf) / 2f;
            float middle_x = _truth.LowAcross(leaf: leaf) + half, middle_y = _truth.LowUp(leaf: leaf) + half, middle_z = _truth.LowAhead(leaf: leaf) + half;
            float room = CARE + half;
            for (int n = 0; n < world.GetLength(0); n++) {
                if (System.Math.Abs(middle_x - world[n, 0]) <= (world[n, 3] / 2f) + room
                    && middle_y >= world[n, 1] - room && middle_y <= world[n, 1] + world[n, 4] + room
                    && System.Math.Abs(middle_z - world[n, 2]) <= (world[n, 5] / 2f) + room) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when the leaf, which is solid, has a leaf that is not solid (or the end of the range) at one of its six faces: a leaf that is deep in a box cannot be seen.</summary>
        bool isExposed(int leaf) {
            float size = _truth.Size(leaf: leaf);
            float half = size / 2f;
            float out_to = half + EXPOSE_STEP;
            float middle_x = _truth.LowAcross(leaf: leaf) + half, middle_y = _truth.LowUp(leaf: leaf) + half, middle_z = _truth.LowAhead(leaf: leaf) + half;
            return isOpen(x: middle_x + out_to, y: middle_y, z: middle_z) || isOpen(x: middle_x - out_to, y: middle_y, z: middle_z)
                || isOpen(x: middle_x, y: middle_y + out_to, z: middle_z) || isOpen(x: middle_x, y: middle_y - out_to, z: middle_z)
                || isOpen(x: middle_x, y: middle_y, z: middle_z + out_to) || isOpen(x: middle_x, y: middle_y, z: middle_z - out_to);
        }

        /// <summary>True when the point is not in a leaf that is solid (a point out of the range is open).</summary>
        bool isOpen(float x, float y, float z) {
            int other = _truth.Find(x: x, y: y, z: z);
            return other == CellTree.NO_LEAF || !_truth.Solid(leaf: other);
        }

        /// <summary>Goes over the root cells round the eye; for each leaf in the cone that the eye sees, marks it as seen (mark) or as in view.</summary>
        void go(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down, bool mark) {
            int low_i = System.Math.Max((int)System.Math.Floor(eye_x - reach), _truth.FirstAcross);
            int high_i = System.Math.Min((int)System.Math.Floor(eye_x + reach), _truth.FirstAcross + _truth.RootsAcross - 1);
            int low_j = System.Math.Max((int)System.Math.Floor(eye_z - reach), _truth.FirstAhead);
            int high_j = System.Math.Min((int)System.Math.Floor(eye_z + reach), _truth.FirstAhead + _truth.RootsAhead - 1);
            int low_k = System.Math.Max((int)System.Math.Floor(eye_y - reach), _truth.FirstUp);
            int high_k = System.Math.Min((int)System.Math.Floor(eye_y + reach), _truth.FirstUp + _truth.RootsUp - 1);
            float near = reach + 0.87f;
            for (int i = low_i; i <= high_i; i++) {
                for (int k = low_k; k <= high_k; k++) {
                    for (int j = low_j; j <= high_j; j++) {
                        float across = (i + 0.5f) - eye_x, up = (k + 0.5f) - eye_y, ahead = (j + 0.5f) - eye_z;
                        if ((across * across) + (up * up) + (ahead * ahead) > near * near) {
                            continue;
                        }
                        if (!rootInCone(across: across, up: up, ahead: ahead, heading_degrees: heading_degrees, half_yaw: half_yaw, half_pitch: half_pitch, look_down: look_down)) {
                            continue;
                        }
                        int count = _truth.LeavesIn(across: i, up: k, ahead: j, leaves: _room);
                        for (int at = 0; at < count; at++) {
                            int leaf = _room[at];
                            if (mark ? _seen.IsSeen(leaf: leaf) : !_seen.IsSeen(leaf: leaf)) {
                                continue;
                            }
                            float half = _truth.Size(leaf: leaf) / 2f;
                            if (!Contains(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch,
                                x: _truth.LowAcross(leaf: leaf) + half, y: _truth.LowUp(leaf: leaf) + half, z: _truth.LowAhead(leaf: leaf) + half, look_down: look_down)) {
                                continue;
                            }
                            if (!isCared(leaf: leaf)) {
                                continue;
                            }
                            if (_truth.Solid(leaf: leaf) && !isExposed(leaf: leaf)) {
                                continue;
                            }
                            if (!Sees(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, leaf: leaf)) {
                                continue;
                            }
                            if (mark) {
                                _seen.Mark(leaf: leaf);
                                OnSeen?.Invoke(leaf);
                            } else {
                                _seen.MarkView(leaf: leaf);
                            }
                        }
                    }
                }
            }
        }
    }
}
