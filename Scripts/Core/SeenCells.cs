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
        // public Methods [verb]

        /// <summary>
        /// True when the middle of the cell is within the reach of the eye, within half_yaw of the
        /// heading across, and within half_pitch up or down (the eye looks level).
        /// </summary>
        public static bool Contains(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, int cell_i, int cell_k, int cell_j) {
            float across = (cell_i + 0.5f) - eye_x;
            float up = (cell_k + 0.5f) - eye_y;
            float ahead = (cell_j + 0.5f) - eye_z;
            float level = (float)System.Math.Sqrt((across * across) + (ahead * ahead));
            if ((level * level) + (up * up) > reach * reach) {
                return false;
            }
            float yaw = (float)(System.Math.Atan2(across, ahead) * 180.0 / System.Math.PI);
            float turn = yaw - heading_degrees;
            while (turn > 180f) {
                turn -= 360f;
            }
            while (turn <= -180f) {
                turn += 360f;
            }
            if (System.Math.Abs(turn) > half_yaw) {
                return false;
            }
            float pitch = (float)(System.Math.Atan2(up, level) * 180.0 / System.Math.PI);
            return System.Math.Abs(pitch) <= half_pitch;
        }
    }
}
