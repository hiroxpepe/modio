// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The map of 1 m cubes, made from the boxes of a level (TASK-056, §11.1). A cell (i, k, j) is the
    /// cube from (i, k, j) to (i + 1, k + 1, j + 1): i across (x), k up (y), j ahead (z).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CellMap {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much of the height of a cell a box covers, at the least, to make it solid.</summary>
        const float COVER = 0.5f;

        /// <summary>
        /// How far past its sides a box makes a cell solid, and how far inside its sides it is stood on.
        /// The boxes of a level are at steps of 0.25, so this is only for a cell with its middle on
        /// the edge of a box: it is solid, and it is not one to stand on.
        /// </summary>
        const float EDGE = 0.1f;

        /// <summary>How far in from the sides of a box the body stands, and how far off the middle of a cell that place may be.</summary>
        const float INSET = 0.25f, REACH = 0.3f;

        /// <summary>How far apart the points looked at on a line are.</summary>
        const float SAMPLE = 0.125f;

        /// <summary>How many cells past the boxes, each way, the tops are kept for.</summary>
        const int ROOM = 8;

        /// <summary>A top kept as this or under is no top: the cell is not solid.</summary>
        const float NONE = -1000000f;

        /// <summary>How many boxes the map that grows can learn.</summary>
        const int MOST = 4096;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>Two numbers nearer than this are taken as the same: a box read from a scene may be off by a little.</summary>
        public const float NEAR = 0.01f;

        /// <summary>How wide the body is from its middle (across and ahead).</summary>
        public const float BODY_WIDE = 0.15f;

        /// <summary>How high the body is: the height of its collider (§11.1.1). Every question of room is asked with this.</summary>
        public const float BODY_HIGH = 0.8f;

        /// <summary>The top of the RayBox over the feet: the climb starts only when a piece has its bottom under this (11.1.2).</summary>
        public const float RAY_HIGH = 0.4675f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The boxes: as given, or (for the map that grows) a room of rows kept for those that are learnt.</summary>
        readonly float[,] _boxes;

        /// <summary>How many rows of the boxes are in use.</summary>
        int _box_count;

        /// <summary>The cells that the eye has seen, by cell, kept as the tops are.</summary>
        readonly bool[] _seen;

        /// <summary>The cells that are in view now, by cell: a part of the seen cells, made again at each look of the debug view (§11.7.15).</summary>
        readonly bool[] _view;

        /// <summary>The tops found so far, by cell: not a number when not yet looked at, under NONE when not solid.</summary>
        readonly float[] _tops;

        /// <summary>The tops to stand on found so far, by cell, kept as the tops are.</summary>
        readonly float[] _stands;

        /// <summary>The place to stand at on each of those tops, across and ahead.</summary>
        readonly float[] _place_x, _place_z;

        /// <summary>How many cells the tops are kept for, across, up and ahead.</summary>
        readonly int _count_across, _count_up, _count_ahead;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the map.</summary>
        /// <param name="boxes">Each row: the base of a box (x, y, z: the middle across, the bottom, the middle ahead), then its size (x, y, z).</param>
        public CellMap(float[,] boxes) {
            _boxes = boxes;
            _box_count = boxes.GetLength(0);
            int count = _box_count;
            for (int n = 0; n < count; n++) {
                int low_across = (int)System.Math.Floor(boxes[n, 0] - (boxes[n, 3] / 2f));
                int high_across = (int)System.Math.Ceiling(boxes[n, 0] + (boxes[n, 3] / 2f));
                int low_up = (int)System.Math.Floor(boxes[n, 1]);
                int high_up = (int)System.Math.Ceiling(boxes[n, 1] + boxes[n, 4]);
                int low_ahead = (int)System.Math.Floor(boxes[n, 2] - (boxes[n, 5] / 2f));
                int high_ahead = (int)System.Math.Ceiling(boxes[n, 2] + (boxes[n, 5] / 2f));
                LowAcross = n == 0 ? low_across : System.Math.Min(LowAcross, low_across);
                HighAcross = n == 0 ? high_across : System.Math.Max(HighAcross, high_across);
                LowUp = n == 0 ? low_up : System.Math.Min(LowUp, low_up);
                HighUp = n == 0 ? high_up : System.Math.Max(HighUp, high_up);
                LowAhead = n == 0 ? low_ahead : System.Math.Min(LowAhead, low_ahead);
                HighAhead = n == 0 ? high_ahead : System.Math.Max(HighAhead, high_ahead);
            }
            _count_across = (HighAcross - LowAcross) + (2 * ROOM);
            _count_up = (HighUp - LowUp) + (2 * ROOM);
            _count_ahead = (HighAhead - LowAhead) + (2 * ROOM);
            _tops = new float[_count_across * _count_up * _count_ahead];
            _stands = new float[_tops.Length];
            _place_x = new float[_tops.Length];
            _place_z = new float[_tops.Length];
            _seen = new bool[_tops.Length];
            _view = new bool[_tops.Length];
            for (int n = 0; n < _tops.Length; n++) {
                _tops[n] = float.NaN;
                _stands[n] = float.NaN;
            }
        }

        /// <summary>
        /// Makes an empty map of a fixed block of cells, for the map that grows (TASK-069, §11.7.4).
        /// The block is from the low number to just under the high number on each line, with the
        /// same room round it as the other map has.
        /// </summary>
        public CellMap(int low_across, int high_across, int low_up, int high_up, int low_ahead, int high_ahead) {
            _boxes = new float[MOST, 6];
            _box_count = 0;
            LowAcross = low_across;
            HighAcross = high_across;
            LowUp = low_up;
            HighUp = high_up;
            LowAhead = low_ahead;
            HighAhead = high_ahead;
            _count_across = (HighAcross - LowAcross) + (2 * ROOM);
            _count_up = (HighUp - LowUp) + (2 * ROOM);
            _count_ahead = (HighAhead - LowAhead) + (2 * ROOM);
            _tops = new float[_count_across * _count_up * _count_ahead];
            _stands = new float[_tops.Length];
            _place_x = new float[_tops.Length];
            _place_z = new float[_tops.Length];
            _seen = new bool[_tops.Length];
            _view = new bool[_tops.Length];
            for (int n = 0; n < _tops.Length; n++) {
                _tops[n] = float.NaN;
                _stands[n] = float.NaN;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The floor of the low sides of the boxes, across.</summary>
        public int LowAcross { get; }

        /// <summary>The ceiling of the high sides of the boxes, across.</summary>
        public int HighAcross { get; }

        /// <summary>The floor of the bottoms of the boxes.</summary>
        public int LowUp { get; }

        /// <summary>The ceiling of the tops of the boxes.</summary>
        public int HighUp { get; }

        /// <summary>The floor of the low sides of the boxes, ahead.</summary>
        public int LowAhead { get; }

        /// <summary>The ceiling of the high sides of the boxes, ahead.</summary>
        public int HighAhead { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the cell is solid.</summary>
        public bool Solid(int i, int k, int j) {
            int at = placeOf(i: i, k: k, j: j);
            if (at < 0) {
                return topFrom(i: i, k: k, j: j, stand: false, x: out _, z: out _) is not null;
            }
            if (float.IsNaN(_tops[at])) {
                _tops[at] = topFrom(i: i, k: k, j: j, stand: false, x: out _, z: out _) ?? NONE;
            }
            return _tops[at] > NONE;
        }

        /// <summary>The height the body stands at in the cell, or null when it cannot stand there.</summary>
        public float? StandHeight(int i, int k, int j) {
            return StandPlace(i: i, k: k, j: j, x: out _, z: out _);
        }

        /// <summary>
        /// The height the body stands at in the cell, and the place it stands at: the middle of the
        /// cell, or a place a little off it, so the body is well in from the edge of the box under it.
        /// Null when the body cannot stand there.
        /// </summary>
        public float? StandPlace(int i, int k, int j, out float x, out float z) {
            float? stand = floorPlace(i: i, k: k, j: j, x: out x, z: out z);
            if (stand is null || stand.Value >= k + COVER - NEAR || Meets(x: x, z: z, feet: stand.Value)) {
                return null;
            }
            return stand;
        }

        /// <summary>Takes one box (the row as the other map takes it) and clears what was kept for the cells it covers, and for no other.</summary>
        public void Learn(float[] box) {
            if (_box_count >= _boxes.GetLength(0)) {
                return;
            }
            for (int n = 0; n < 6; n++) {
                _boxes[_box_count, n] = box[n];
            }
            _box_count++;
            int low_across = (int)System.Math.Floor(box[0] - (box[3] / 2f));
            int high_across = (int)System.Math.Ceiling(box[0] + (box[3] / 2f));
            int low_up = (int)System.Math.Floor(box[1]);
            int high_up = (int)System.Math.Ceiling(box[1] + box[4]);
            int low_ahead = (int)System.Math.Floor(box[2] - (box[5] / 2f));
            int high_ahead = (int)System.Math.Ceiling(box[2] + (box[5] / 2f));
            for (int i = low_across; i < high_across; i++) {
                for (int k = low_up; k < high_up; k++) {
                    for (int j = low_ahead; j < high_ahead; j++) {
                        int at = placeOf(i: i, k: k, j: j);
                        if (at >= 0) {
                            _tops[at] = float.NaN;
                            _stands[at] = float.NaN;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// True when the body at the place, with its feet at the height, meets a box: the box is within
        /// the width of the body across and ahead, its bottom is under the head, and its top is over the
        /// feet. A box that is under the feet is not met (§11.1.1).
        /// </summary>
        public bool Meets(float x, float z, float feet) {
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                if (bottom < feet + BODY_HIGH - NEAR && high > feet + NEAR
                    && System.Math.Abs(x - _boxes[n, 0]) < (_boxes[n, 3] / 2f) + BODY_WIDE
                    && System.Math.Abs(z - _boxes[n, 2]) < (_boxes[n, 5] / 2f) + BODY_WIDE) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// The real face of the wall cell (i, k, j) that looks at the cell (from_i, from_j) at the same height (11.7.17, row 9):
        /// the plane of the side of the box, and the panel cut to the box. False when the cell is not solid, or when
        /// (from_i, from_j) is not the next cell across or ahead.
        /// </summary>
        public bool Face(int i, int k, int j, int from_i, int from_j, float half, float margin, out float plane, out float low_along, out float high_along, out float low_up, out float high_up) {
            plane = 0f;
            low_along = 0f;
            high_along = 0f;
            low_up = 0f;
            high_up = 0f;
            bool across_face = from_j == j && (from_i == i - 1 || from_i == i + 1);
            bool ahead_face = from_i == i && (from_j == j - 1 || from_j == j + 1);
            if (!across_face && !ahead_face) {
                return false;
            }
            float across = i + 0.5f, ahead = j + 0.5f;
            int chosen = -1;
            float best = 0f;
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                float cover = System.Math.Min(k + 1f, high) - System.Math.Max(k, bottom);
                if (cover < COVER - NEAR
                    || System.Math.Abs(across - _boxes[n, 0]) > (_boxes[n, 3] / 2f) + EDGE
                    || System.Math.Abs(ahead - _boxes[n, 2]) > (_boxes[n, 5] / 2f) + EDGE) {
                    continue;
                }
                float side;
                if (across_face) {
                    side = from_i < i ? _boxes[n, 0] - (_boxes[n, 3] / 2f) : _boxes[n, 0] + (_boxes[n, 3] / 2f);
                } else {
                    side = from_j < j ? _boxes[n, 2] - (_boxes[n, 5] / 2f) : _boxes[n, 2] + (_boxes[n, 5] / 2f);
                }
                bool nearer = across_face ? (from_i < i ? side < best : side > best) : (from_j < j ? side < best : side > best);
                if (chosen < 0 || nearer) {
                    chosen = n;
                    best = side;
                }
            }
            if (chosen < 0) {
                return false;
            }
            float box_bottom = _boxes[chosen, 1], box_high = box_bottom + _boxes[chosen, 4];
            plane = best;
            low_up = System.Math.Max(k, box_bottom) + margin;
            high_up = System.Math.Min(k + 1f, box_high) - margin;
            if (across_face) {
                low_along = System.Math.Max(ahead - half, _boxes[chosen, 2] - (_boxes[chosen, 5] / 2f));
                high_along = System.Math.Min(ahead + half, _boxes[chosen, 2] + (_boxes[chosen, 5] / 2f));
            } else {
                low_along = System.Math.Max(across - half, _boxes[chosen, 0] - (_boxes[chosen, 3] / 2f));
                high_along = System.Math.Min(across + half, _boxes[chosen, 0] + (_boxes[chosen, 3] / 2f));
            }
            return true;
        }

        /// <summary>True when the RayBox of a body with its feet at a height goes into the piece, over the middle of the cell, that has the top given (11.1.2).</summary>
        public bool RayReaches(int i, int j, float feet, float top) {
            float x = i + 0.5f, z = j + 0.5f;
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                if (System.Math.Abs(high - top) <= NEAR && bottom < feet + RAY_HIGH - NEAR
                    && System.Math.Abs(x - _boxes[n, 0]) <= (_boxes[n, 3] / 2f) + NEAR
                    && System.Math.Abs(z - _boxes[n, 2]) <= (_boxes[n, 5] / 2f) + NEAR) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when the RayBox of a body with its feet at a height keeps in touch with the pieces over the middle of the cell, from the feet up to the top (11.2.2).</summary>
        public bool RayClimbs(int i, int j, float feet, float top) {
            float x = i + 0.5f, z = j + 0.5f;
            bool touched = false;
            float reach = feet;
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                if (bottom < feet + RAY_HIGH - NEAR && high > feet + NEAR && over(n: n, x: x, z: z)) {
                    touched = true;
                    if (high > reach) {
                        reach = high;
                    }
                }
            }
            if (!touched) {
                return false;
            }
            for (int turn = 0; turn < _box_count && reach < top - NEAR; turn++) {
                float best = reach;
                for (int n = 0; n < _box_count; n++) {
                    float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                    if (bottom <= reach + NEAR && high > best && over(n: n, x: x, z: z)) {
                        best = high;
                    }
                }
                if (best <= reach) {
                    return false;
                }
                reach = best;
            }
            return reach >= top - NEAR;
        }

        /// <summary>True when the cell is not solid and the body fits in it, with its feet at the bottom of the cell (§11.1.1).</summary>
        public bool Fits(int i, int k, int j) {
            return !Solid(i: i, k: k, j: j) && !Meets(x: i + 0.5f, z: j + 0.5f, feet: k);
        }

        /// <summary>Marks the cell as seen by the eye.</summary>
        public void MarkSeen(int i, int k, int j) {
            int at = placeOf(i: i, k: k, j: j);
            if (at >= 0) {
                _seen[at] = true;
            }
        }

        /// <summary>True when the cell has been marked as seen.</summary>
        public bool IsSeen(int i, int k, int j) {
            int at = placeOf(i: i, k: k, j: j);
            return at >= 0 && _seen[at];
        }

        /// <summary>Marks the cell as in view now (TASK-101, §11.7.15). It does not mark the cell as seen.</summary>
        public void MarkView(int i, int k, int j) {
            int at = placeOf(i: i, k: k, j: j);
            if (at >= 0) {
                _view[at] = true;
            }
        }

        /// <summary>True when the cell has been marked as in view now.</summary>
        public bool IsInView(int i, int k, int j) {
            int at = placeOf(i: i, k: k, j: j);
            return at >= 0 && _view[at];
        }

        /// <summary>Takes every cell out of the view. The seen cells are kept.</summary>
        public void ClearView() {
            System.Array.Clear(_view, 0, _view.Length);
        }

        /// <summary>
        /// True when the body can run in a straight line from one place to another: at each point of
        /// the line there is a top under its feet, no more than the step off the one before, and no
        /// box in its way.
        /// </summary>
        public bool Open(float from_x, float from_z, float from_height, float to_x, float to_z, float step) {
            float length = (float)System.Math.Sqrt(((to_x - from_x) * (to_x - from_x)) + ((to_z - from_z) * (to_z - from_z)));
            int count = System.Math.Max(1, (int)System.Math.Ceiling(length / SAMPLE));
            float height = from_height;
            for (int n = 1; n <= count; n++) {
                float x = from_x + ((to_x - from_x) * n / count);
                float z = from_z + ((to_z - from_z) * n / count);
                float? top = null;
                for (int box = 0; box < _box_count; box++) {
                    float high = _boxes[box, 1] + _boxes[box, 4];
                    bool over = System.Math.Abs(x - _boxes[box, 0]) <= (_boxes[box, 3] / 2f) + NEAR && System.Math.Abs(z - _boxes[box, 2]) <= (_boxes[box, 5] / 2f) + NEAR;
                    if (over && high <= height + step + NEAR && (top is null || high > top)) {
                        top = high;
                    }
                    bool near = System.Math.Abs(x - _boxes[box, 0]) < (_boxes[box, 3] / 2f) + BODY_WIDE && System.Math.Abs(z - _boxes[box, 2]) < (_boxes[box, 5] / 2f) + BODY_WIDE;
                    if (near && high > height + step + NEAR && _boxes[box, 1] < height + BODY_HIGH) {
                        return false;
                    }
                }
                if (top is null || height - top.Value > step + NEAR) {
                    return false;
                }
                height = top.Value;
            }
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The place nearest the middle of a cell that is well in from the sides of a box, on one line.
        static float inside(float middle, float box_middle, float size) {
            float half = (size / 2f) - INSET;
            if (half <= 0f) {
                return box_middle;
            }
            return System.Math.Max(box_middle - half, System.Math.Min(box_middle + half, middle));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // True when the box is over the point across and ahead, within NEAR of its sides.
        bool over(int n, float x, float z) {
            return System.Math.Abs(x - _boxes[n, 0]) <= (_boxes[n, 3] / 2f) + NEAR && System.Math.Abs(z - _boxes[n, 2]) <= (_boxes[n, 5] / 2f) + NEAR;
        }

        // The height of the top the body stands on over the cell, and the place it stands at: the top of
        // the boxes that make the cell under it solid. Null when the cell under it is not solid.
        float? floorPlace(int i, int k, int j, out float x, out float z) {
            int at = placeOf(i: i, k: k - 1, j: j);
            if (at < 0) {
                return topFrom(i: i, k: k - 1, j: j, stand: true, x: out x, z: out z);
            }
            if (float.IsNaN(_stands[at])) {
                _stands[at] = topFrom(i: i, k: k - 1, j: j, stand: true, x: out _place_x[at], z: out _place_z[at]) ?? NONE;
            }
            x = _place_x[at];
            z = _place_z[at];
            return _stands[at] <= NONE ? null : _stands[at];
        }

        // Where the numbers of a cell are kept, or -1 when the cell is too far from the boxes.
        int placeOf(int i, int k, int j) {
            int across = (i - LowAcross) + ROOM, up = (k - LowUp) + ROOM, ahead = (j - LowAhead) + ROOM;
            if (across < 0 || across >= _count_across || up < 0 || up >= _count_up || ahead < 0 || ahead >= _count_ahead) {
                return -1;
            }
            return (((across * _count_up) + up) * _count_ahead) + ahead;
        }

        // The highest top of the boxes that make the cell solid (or, with stand, that the body stands
        // on over the cell, and the place it stands at), or null when none does.
        float? topFrom(int i, int k, int j, bool stand, out float x, out float z) {
            float across = i + 0.5f;
            float ahead = j + 0.5f;
            x = across;
            z = ahead;
            float? top = null;
            for (int n = 0; n < _box_count; n++) {
                float bottom = _boxes[n, 1], high = bottom + _boxes[n, 4];
                float cover = System.Math.Min(k + 1f, high) - System.Math.Max(k, bottom);
                if (cover < COVER - NEAR) {
                    continue;
                }
                float at_x = across, at_z = ahead;
                if (stand) {
                    at_x = inside(middle: across, box_middle: _boxes[n, 0], size: _boxes[n, 3]);
                    at_z = inside(middle: ahead, box_middle: _boxes[n, 2], size: _boxes[n, 5]);
                    if (System.Math.Abs(at_x - across) > REACH + NEAR || System.Math.Abs(at_z - ahead) > REACH + NEAR) {
                        continue;
                    }
                } else if (System.Math.Abs(across - _boxes[n, 0]) > (_boxes[n, 3] / 2f) + EDGE || System.Math.Abs(ahead - _boxes[n, 2]) > (_boxes[n, 5] / 2f) + EDGE) {
                    continue;
                }
                if (top is null || high > top) {
                    top = high;
                    x = at_x;
                    z = at_z;
                }
            }
            return top;
        }
    }
}
