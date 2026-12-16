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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly CellTree _truth;
        readonly LeafSeen _seen;
        readonly int[] _room = new int[CellTree.LEAVES_IN_ROOT];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the eye over the true tree, that marks the flags of seen.</summary>
        public LeafEye(CellTree truth, LeafSeen seen) {
            _truth = truth;
            _seen = seen;
        }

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

        /// <summary>True when no other leaf that is solid is on the line from the eye to the middle of the leaf.</summary>
        public bool Sees(float eye_x, float eye_y, float eye_z, int leaf) {
            float size = _truth.Size(leaf: leaf);
            float across = _truth.LowAcross(leaf: leaf) + (size / 2f) - eye_x;
            float up = _truth.LowUp(leaf: leaf) + (size / 2f) - eye_y;
            float ahead = _truth.LowAhead(leaf: leaf) + (size / 2f) - eye_z;
            float distance = (float)System.Math.Sqrt((across * across) + (up * up) + (ahead * ahead));
            int steps = (int)System.Math.Ceiling(distance / LINE_STEP);
            for (int n = 1; n < steps; n++) {
                float part = (float)n / steps;
                int other = _truth.Find(x: eye_x + (across * part), y: eye_y + (up * part), z: eye_z + (ahead * part));
                if (other != CellTree.NO_LEAF && other != leaf && _truth.Solid(leaf: other)) {
                    return false;
                }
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

        /// <summary>Goes over the root cells round the eye; for each leaf in the cone that the eye sees, marks it as seen (mark) or as in view.</summary>
        void go(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down, bool mark) {
            int high_i = (int)System.Math.Floor(eye_x + reach);
            int high_j = (int)System.Math.Floor(eye_z + reach);
            int high_k = (int)System.Math.Floor(eye_y + reach);
            float near = reach + 0.87f;
            for (int i = (int)System.Math.Floor(eye_x - reach); i <= high_i; i++) {
                for (int k = (int)System.Math.Floor(eye_y - reach); k <= high_k; k++) {
                    for (int j = (int)System.Math.Floor(eye_z - reach); j <= high_j; j++) {
                        float across = (i + 0.5f) - eye_x, up = (k + 0.5f) - eye_y, ahead = (j + 0.5f) - eye_z;
                        if ((across * across) + (up * up) + (ahead * ahead) > near * near) {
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
                            if (!Sees(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, leaf: leaf)) {
                                continue;
                            }
                            if (mark) {
                                _seen.Mark(leaf: leaf);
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
