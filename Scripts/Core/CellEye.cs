// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The eye over the cells (TASK-077, §11.7): marks the cells in sight, and gives the map each box
    /// cut to the span of the seen cells that touch it. What is in the way is read in a map of the
    /// real boxes that is kept here. The table of every box of the scene is read here and nowhere else.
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

        /// <summary>The map of the real boxes, read only to see what is in the way.</summary>
        readonly CellMap _truth;

        /// <summary>The cut last given to the map for each box (a row of six), and whether any was given.</summary>
        readonly float[,] _given;

        /// <summary>For each box, whether a cut was given.</summary>
        readonly bool[] _has_given;

        /// <summary>The cut that is made, kept so that no array is made on a look (TASK-078).</summary>
        readonly float[] _cut = new float[6];

        /// <summary>For each box, the cells across and ahead that are seen and touch it (low and high), and whether any is seen.</summary>
        readonly int[] _low_i, _high_i, _low_j, _high_j;

        /// <summary>For each box, whether a seen cell touches it, and whether its range grew in this look.</summary>
        readonly bool[] _touched, _grown;

        /// <summary>The call made for each cell newly seen; made once, so a look makes no garbage.</summary>
        readonly System.Action<int, int, int> _on_seen;

        /// <summary>The cell of the eye at the last call.</summary>
        int _cell_i, _cell_j;

        /// <summary>The heading at the last mark.</summary>
        float _marked_heading;

        // True when the cells were last marked with the look down.
        bool _marked_down;

        /// <summary>True once a call was made.</summary>
        bool _started;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Takes the map to fill and the table of every box of the scene.</summary>
        public CellEye(CellMap map, float[,] world) {
            _map = map;
            _world = world;
            _truth = new CellMap(boxes: world);
            int count = world.GetLength(0);
            _given = new float[count, 6];
            _has_given = new bool[count];
            _low_i = new int[count];
            _high_i = new int[count];
            _low_j = new int[count];
            _high_j = new int[count];
            _touched = new bool[count];
            _grown = new bool[count];
            _on_seen = onSeen;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of boxes given to the map.</summary>
        public int BoxCount { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Looks from the eye: marks the cells in sight, and gives the map the part of each box that is seen.</summary>
        public void Look(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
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
            if (moved || System.Math.Abs(turn) >= TURN_MARK || look_down != _marked_down) {
                SeenCells.Mark(truth: _truth, map: _map, eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, seen: _on_seen, look_down: look_down);
                give();
                _marked_heading = heading_degrees;
                _marked_down = look_down;
            }
            _cell_i = cell_i;
            _cell_j = cell_j;
            _started = true;
        }

        /// <summary>Makes the set of the cells in view now, from the eye of now (TASK-101, §11.7.15). It changes nothing that is seen.</summary>
        public void View(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
            SeenCells.View(truth: _truth, map: _map, eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, look_down: look_down);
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
        // private static Methods [verb]

        // True when the range and the cell on one line cross, or only meet at a face; counts one more in strict when they cross.
        static bool near(float low, float high, int cell, ref int strict) {
            if (low < (cell + 1) - CellMap.NEAR && high > cell + CellMap.NEAR) {
                strict++;
                return true;
            }
            return System.Math.Abs(high - cell) <= CellMap.NEAR || System.Math.Abs((cell + 1) - low) <= CellMap.NEAR;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Takes note, for each box that the cell touches or lies against, of the cell that is newly seen.
        void onSeen(int i, int k, int j) {
            for (int n = 0; n < _world.GetLength(0); n++) {
                int strict = 0;
                if (!near(low: _world[n, 0] - (_world[n, 3] / 2f), high: _world[n, 0] + (_world[n, 3] / 2f), cell: i, strict: ref strict)
                    || !near(low: _world[n, 1], high: _world[n, 1] + _world[n, 4], cell: k, strict: ref strict)
                    || !near(low: _world[n, 2] - (_world[n, 5] / 2f), high: _world[n, 2] + (_world[n, 5] / 2f), cell: j, strict: ref strict)
                    || strict < 2) {
                    continue;
                }
                if (!_touched[n]) {
                    _touched[n] = true;
                    _low_i[n] = i;
                    _high_i[n] = i;
                    _low_j[n] = j;
                    _high_j[n] = j;
                    _grown[n] = true;
                    continue;
                }
                if (i < _low_i[n]) {
                    _low_i[n] = i;
                    _grown[n] = true;
                }
                if (i > _high_i[n]) {
                    _high_i[n] = i;
                    _grown[n] = true;
                }
                if (j < _low_j[n]) {
                    _low_j[n] = j;
                    _grown[n] = true;
                }
                if (j > _high_j[n]) {
                    _high_j[n] = j;
                    _grown[n] = true;
                }
            }
        }

        // Gives the map each box whose seen span has grown, cut to that span.
        void give() {
            for (int n = 0; n < _world.GetLength(0); n++) {
                if (!_grown[n]) {
                    continue;
                }
                _grown[n] = false;
                float across_low = System.Math.Max(_world[n, 0] - (_world[n, 3] / 2f), _low_i[n]);
                float across_high = System.Math.Min(_world[n, 0] + (_world[n, 3] / 2f), _high_i[n] + 1);
                float ahead_low = System.Math.Max(_world[n, 2] - (_world[n, 5] / 2f), _low_j[n]);
                float ahead_high = System.Math.Min(_world[n, 2] + (_world[n, 5] / 2f), _high_j[n] + 1);
                if (across_low >= across_high || ahead_low >= ahead_high) {
                    continue;
                }
                _cut[0] = (across_low + across_high) / 2f;
                _cut[1] = _world[n, 1];
                _cut[2] = (ahead_low + ahead_high) / 2f;
                _cut[3] = across_high - across_low;
                _cut[4] = _world[n, 4];
                _cut[5] = ahead_high - ahead_low;
                if (same(n: n)) {
                    continue;
                }
                for (int part = 0; part < 6; part++) {
                    _given[n, part] = _cut[part];
                }
                _has_given[n] = true;
                _map.Learn(box: _cut);
                BoxCount++;
            }
        }

        // True when the cut that is made is the one last given for the box.
        bool same(int n) {
            if (!_has_given[n]) {
                return false;
            }
            for (int part = 0; part < 6; part++) {
                if (_cut[part] != _given[n, part]) {
                    return false;
                }
            }
            return true;
        }
    }
}
