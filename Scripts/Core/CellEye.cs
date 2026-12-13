// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye over the cells (TASK-077, §11.7): gives the map only the boxes that are in reach of the
    /// eye, cut by SeenBox.Clip, and marks the cells in sight. The table of every box of the scene is
    /// read here and nowhere else.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CellEye {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The turn of the heading, in degrees, that makes the cells be marked again.</summary>
        const float TURN_MARK = 30f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The map that is filled.</summary>
        readonly CellMap _map;

        /// <summary>The table of every box of the scene.</summary>
        readonly float[,] _world;

        /// <summary>The cut last given to the map for each box; null when none was given.</summary>
        readonly float[]?[] _given;

        /// <summary>The cell of the eye at the last call.</summary>
        int _cell_i, _cell_j;

        /// <summary>The heading at the last mark.</summary>
        float _marked_heading;

        /// <summary>True once a call was made.</summary>
        bool _started;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Takes the map to fill and the table of every box of the scene.</summary>
        public CellEye(CellMap map, float[,] world) {
            _map = map;
            _world = world;
            _given = new float[]?[world.GetLength(0)];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of boxes given to the map.</summary>
        public int Learned { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Looks from the eye: gives the map the boxes in reach, and marks the cells in sight.</summary>
        public void Look(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch) {
            int cell_i = (int)System.Math.Floor(eye_x);
            int cell_j = (int)System.Math.Floor(eye_z);
            bool moved = !_started || cell_i != _cell_i || cell_j != _cell_j;
            float turn = heading_degrees - _marked_heading;
            while (turn > 180f) {
                turn -= 360f;
            }
            while (turn <= -180f) {
                turn += 360f;
            }
            if (moved) {
                give(middle_x: cell_i + 0.5f, middle_z: cell_j + 0.5f, reach: reach);
            }
            if (moved || System.Math.Abs(turn) >= TURN_MARK) {
                SeenCells.Mark(map: _map, eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch);
                _marked_heading = heading_degrees;
            }
            _cell_i = cell_i;
            _cell_j = cell_j;
            _started = true;
        }

        /// <summary>True when a cell of the column over the place is marked as seen.</summary>
        public bool SeesColumn(float x, float z) {
            int i = (int)System.Math.Floor(x);
            int j = (int)System.Math.Floor(z);
            for (int k = _map.LowUp; k <= _map.HighUp; k++) {
                if (_map.IsSeen(i: i, k: k, j: j)) {
                    return true;
                }
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Gives the map each box cut to the square round the middle, when the cut is new for that box.
        void give(float middle_x, float middle_z, float reach) {
            for (int n = 0; n < _world.GetLength(0); n++) {
                var box = new float[] { _world[n, 0], _world[n, 1], _world[n, 2], _world[n, 3], _world[n, 4], _world[n, 5] };
                float[]? cut = SeenBox.Clip(box: box, eye_x: middle_x, eye_z: middle_z, reach: reach);
                if (cut is null || same(a: cut, b: _given[n])) {
                    continue;
                }
                _given[n] = cut;
                _map.Learn(box: cut);
                Learned++;
            }
        }

        // True when the two cuts are the same.
        static bool same(float[] a, float[]? b) {
            if (b is null) {
                return false;
            }
            for (int n = 0; n < 6; n++) {
                if (a[n] != b[n]) {
                    return false;
                }
            }
            return true;
        }
    }
}
