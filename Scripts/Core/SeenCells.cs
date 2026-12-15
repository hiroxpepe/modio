// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Which cells the eye sees (TASK-070, §11.7.3). A cell (i, k, j) has its middle at
    /// (i + 0.5, k + 0.5, j + 0.5). A heading of 0 is ahead (the positive z), and a turn to the
    /// right (the positive x) is a positive angle.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class SeenCells {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// True when the middle of the cell is within the reach of the eye, within half_yaw of the
        /// heading across, and within half_pitch up or down (the eye looks level). With look_down, the cone
        /// under the eye is seen too: each cell lower than the eye by an angle more down than half_pitch, over any yaw.
        /// </summary>
        public static bool Contains(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, int cell_i, int cell_k, int cell_j, bool look_down = false) {
            float across = (cell_i + 0.5f) - eye_x;
            float up = (cell_k + 0.5f) - eye_y;
            float ahead = (cell_j + 0.5f) - eye_z;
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

        /// <summary>
        /// True when the cell is in the sight of the eye (see Contains) and the line from the eye to
        /// its middle, stepped cell by cell, goes through no solid cell of the map on the way. The
        /// cell itself may be solid: the face of a box is seen, and only what is past it is hidden.
        /// </summary>
        public static bool Sees(CellMap map, float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, int cell_i, int cell_k, int cell_j, bool look_down = false) {
            if (!Contains(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, cell_i: cell_i, cell_k: cell_k, cell_j: cell_j, look_down: look_down)) {
                return false;
            }
            float across = (cell_i + 0.5f) - eye_x;
            float up = (cell_k + 0.5f) - eye_y;
            float ahead = (cell_j + 0.5f) - eye_z;
            int i = (int)System.Math.Floor(eye_x), k = (int)System.Math.Floor(eye_y), j = (int)System.Math.Floor(eye_z);
            int step_i = across > 0f ? 1 : -1, step_k = up > 0f ? 1 : -1, step_j = ahead > 0f ? 1 : -1;
            float delta_i = across == 0f ? float.PositiveInfinity : System.Math.Abs(1f / across);
            float delta_k = up == 0f ? float.PositiveInfinity : System.Math.Abs(1f / up);
            float delta_j = ahead == 0f ? float.PositiveInfinity : System.Math.Abs(1f / ahead);
            float next_i = across == 0f ? float.PositiveInfinity : ((i + (step_i > 0 ? 1 : 0)) - eye_x) / across;
            float next_k = up == 0f ? float.PositiveInfinity : ((k + (step_k > 0 ? 1 : 0)) - eye_y) / up;
            float next_j = ahead == 0f ? float.PositiveInfinity : ((j + (step_j > 0 ? 1 : 0)) - eye_z) / ahead;
            int left = System.Math.Abs(cell_i - i) + System.Math.Abs(cell_k - k) + System.Math.Abs(cell_j - j) + 3;
            while (!(i == cell_i && k == cell_k && j == cell_j) && left-- > 0) {
                if (next_i <= next_k && next_i <= next_j) {
                    i += step_i;
                    next_i += delta_i;
                } else if (next_k <= next_j) {
                    k += step_k;
                    next_k += delta_k;
                } else {
                    j += step_j;
                    next_j += delta_j;
                }
                if (i == cell_i && k == cell_k && j == cell_j) {
                    return true;
                }
                if (map.Solid(i: i, k: k, j: j)) {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Marks as seen, in the map, each cell in the cube of side twice the reach round the eye
        /// that is in sight. It makes nothing new.
        /// </summary>
        public static void Mark(CellMap map, float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
            Mark(truth: map, map: map, eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, seen: null, look_down: look_down);
        }

        /// <summary>
        /// The same, with two maps: what is in the way is read in the map of the real boxes (truth), and
        /// the mark is put in the map. Each cell that is newly marked is told to seen, when it is not null.
        /// </summary>
        public static void Mark(CellMap truth, CellMap map, float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, System.Action<int, int, int>? seen, bool look_down = false) {
            int high_i = (int)System.Math.Floor(eye_x + reach);
            int high_j = (int)System.Math.Floor(eye_z + reach);
            double slope = System.Math.Tan(half_pitch * System.Math.PI / 180.0);
            for (int i = (int)System.Math.Floor(eye_x - reach); i <= high_i; i++) {
                for (int j = (int)System.Math.Floor(eye_z - reach); j <= high_j; j++) {
                    float across = (i + 0.5f) - eye_x;
                    float ahead = (j + 0.5f) - eye_z;
                    float level = (float)System.Math.Sqrt((across * across) + (ahead * ahead));
                    if (level > reach || (!look_down && !yawIn(across: across, ahead: ahead, heading_degrees: heading_degrees, half_yaw: half_yaw))) {
                        continue;
                    }
                    double deep = System.Math.Sqrt(System.Math.Max(0f, (reach * reach) - (level * level)));
                    double room = System.Math.Min(level * slope, deep) + 1.0;
                    if (look_down) {
                        room = deep + 1.0;
                    }
                    int high_k = (int)System.Math.Floor(eye_y + room);
                    for (int k = (int)System.Math.Floor(eye_y - room); k <= high_k; k++) {
                        if (!map.IsSeen(i: i, k: k, j: j) && Sees(map: truth, eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, cell_i: i, cell_k: k, cell_j: j, look_down: look_down)) {
                            map.MarkSeen(i: i, k: k, j: j);
                            seen?.Invoke(i, k, j);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Makes the set of the cells in view now (TASK-101, §11.7.15): the cells that are seen, and that
        /// the eye sees from where it is now. The set is cleared first, so it holds only the view of now.
        /// </summary>
        public static void View(CellMap truth, CellMap map, float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
            map.ClearView();
            int high_i = (int)System.Math.Floor(eye_x + reach);
            int high_j = (int)System.Math.Floor(eye_z + reach);
            double slope = System.Math.Tan(half_pitch * System.Math.PI / 180.0);
            for (int i = (int)System.Math.Floor(eye_x - reach); i <= high_i; i++) {
                for (int j = (int)System.Math.Floor(eye_z - reach); j <= high_j; j++) {
                    float across = (i + 0.5f) - eye_x;
                    float ahead = (j + 0.5f) - eye_z;
                    float level = (float)System.Math.Sqrt((across * across) + (ahead * ahead));
                    if (level > reach || (!look_down && !yawIn(across: across, ahead: ahead, heading_degrees: heading_degrees, half_yaw: half_yaw))) {
                        continue;
                    }
                    double deep = System.Math.Sqrt(System.Math.Max(0f, (reach * reach) - (level * level)));
                    double room = System.Math.Min(level * slope, deep) + 1.0;
                    if (look_down) {
                        room = deep + 1.0;
                    }
                    int high_k = (int)System.Math.Floor(eye_y + room);
                    for (int k = (int)System.Math.Floor(eye_y - room); k <= high_k; k++) {
                        if (map.IsSeen(i: i, k: k, j: j) && Sees(map: truth, eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, cell_i: i, cell_k: k, cell_j: j, look_down: look_down)) {
                            map.MarkView(i: i, k: k, j: j);
                        }
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // True when the place across and ahead of the eye is within half_yaw of the heading.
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
    }
}
