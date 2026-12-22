// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The squares of the panels of the NPC: the cells of the laying (PlaneCells for the tops, WallCells for the sides) that the NPC has seen
    /// (docs/modio_spec.md 13.18; TASK-119). No Unity, no garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Panels {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far over a top, or inside a face, the point is that the leaf of a cell is looked for at (m).</summary>
        const float LOOK = 0.01f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The numbers of one square: four corners of three numbers each, in a ring.</summary>
        public const int NUMBERS = 12;

        /// <summary>The margin of a square from the sides of its cell, as a part of the size of the cell.</summary>
        public const float MARGIN = 0.05f;

        /// <summary>How far a square stands off the face, toward where the body is (m).</summary>
        public const float LIFT = 0.02f;

        /// <summary>How far a square of a cell in view stands off the face (m), so that the two sets do not fight.</summary>
        public const float VIEW_LIFT = 0.03f;

        /// <summary>The most that a top square is over the floor of a place of the way to be under it (m).</summary>
        public const float WAY_OVER = 0.1f;

        /// <summary>How many numbers a face of the way has (docs/modio_spec.md 13.46).</summary>
        public const int FACE_NUMBERS = 6;

        /// <summary>How far, in m, the start of a face of the way may be from the plane of its squares.</summary>
        public const float FACE_NEAR = 0.6f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The seen flags and the true tree.</summary>
        readonly Known _know;

        /// <summary>The most squares.</summary>
        readonly int _room;

        /// <summary>The cells of the tops of the planes: made once.</summary>
        readonly PlaneCells _planes;

        /// <summary>The cells of the sides of the boxes: made once.</summary>
        readonly WallCells _walls;

        /// <summary>True for a square that is on a cell that is in view now.</summary>
        readonly bool[] _view;

        /// <summary>True for a square that is under a place of the way that was marked last.</summary>
        readonly bool[] _on_way;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>No face: for the mark of a way that has none.</summary>
        static readonly float[] NO_FACES = new float[0];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the cells of the boxes once, and the room for the most squares given.</summary>
        public Panels(Known know, float[,] boxes, int room) {
            _know = know;
            _room = room;
            _planes = new PlaneCells(boxes: boxes);
            _walls = new WallCells(boxes: boxes);
            Corners = new float[room * NUMBERS];
            _view = new bool[room];
            _on_way = new bool[room];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many squares there are.</summary>
        public int Count { get; private set; }

        /// <summary>How many of the squares that were marked last are sides.</summary>
        public int WaySides { get; private set; }

        /// <summary>The corners of the squares: 12 numbers for each square.</summary>
        public float[] Corners { get; }

        /// <summary>True when there was no room for a square.</summary>
        public bool Full { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the square is on a cell that is in view now.</summary>
        public bool InView(int square) {
            return square >= 0 && square < Count && _view[square];
        }

        /// <summary>True when the square is under a place of the way that was marked last (docs/modio_spec.md 13.36).</summary>
        public bool OnWay(int square) {
            return square >= 0 && square < Count && _on_way[square];
        }

        /// <summary>
        /// Marks the top squares that are under the places given (3 numbers for each: across, the height of the floor, ahead), and takes
        /// the mark off every other square; gives how many are marked. A side square is never marked. No memory is taken.
        /// </summary>
        public int MarkWay(float[] places, int count) {
            return MarkWay(places: places, count: count, faces: NO_FACES, face_count: 0);
        }

        /// <summary>
        /// As the other MarkWay, and a side square is marked too when it is on a face of the way (6 numbers for each face, as WayFaces of
        /// the guide gives them: the stand of the start, the stand of the end, the lower height and the higher height); docs/modio_spec.md
        /// 13.46. No memory is taken.
        /// </summary>
        public int MarkWay(float[] places, int count, float[] faces, int face_count) {
            int marked = 0;
            WaySides = 0;
            for (int square = 0; square < Count; square++) {
                int first = square * NUMBERS;
                float low_x = Corners[first], height = Corners[first + 1], low_z = Corners[first + 2];
                float high_x = Corners[first + 6], high_z = Corners[first + 8];
                bool on = false;
                bool side = false;
                if (Corners[first + 7] == height && high_x > low_x && high_z > low_z) {
                    float pad = MARGIN * (high_x - low_x) / (1f - (2f * MARGIN));
                    for (int place = 0; place < count && !on; place++) {
                        float x = places[place * 3], y = places[(place * 3) + 1], z = places[(place * 3) + 2];
                        on = x >= low_x - pad && x <= high_x + pad && z >= low_z - pad && z <= high_z + pad && height - y >= 0f && height - y <= WAY_OVER;
                    }
                } else {
                    for (int face = 0; face < face_count && !on; face++) {
                        on = onFace(square: square, faces: faces, at: face * FACE_NUMBERS);
                    }
                    side = on;
                }
                _on_way[square] = on;
                if (on) {
                    marked++;
                    if (side) {
                        WaySides++;
                    }
                }
            }
            return marked;
        }

        /// <summary>Makes the squares again from what is seen.</summary>
        public void Build() {
            Count = 0;
            Full = false;
            for (int cell = 0; cell < _planes.Count; cell++) {
                top(cell: cell);
            }
            for (int cell = 0; cell < _walls.Count; cell++) {
                side(cell: cell);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Makes the square on the top of a cell, when the leaf over its middle is open air and is seen (it need not be a place to stand on).
        void top(int cell) {
            Tree tree = _know.Truth;
            float size = _planes.Size(cell: cell);
            float height = _planes.Top(cell: cell);
            int leaf = tree.Find(x: _planes.X(cell: cell) + (size / 2f), y: height + LOOK, z: _planes.Z(cell: cell) + (size / 2f));
            if (leaf == Tree.NO_LEAF || tree.Solid(leaf: leaf) || !_know.Seen.IsSeen(leaf: leaf)) {
                return;
            }
            bool in_view = _know.Seen.IsInView(leaf: leaf);
            int at = next(in_view: in_view);
            if (at < 0) {
                return;
            }
            float margin = MARGIN * size;
            float y = height + (in_view ? VIEW_LIFT : LIFT);
            float x0 = _planes.X(cell: cell) + margin, x1 = _planes.X(cell: cell) + size - margin;
            float z0 = _planes.Z(cell: cell) + margin, z1 = _planes.Z(cell: cell) + size - margin;
            corner(at: at, n: 0, x: x0, y: y, z: z0);
            corner(at: at, n: 1, x: x0, y: y, z: z1);
            corner(at: at, n: 2, x: x1, y: y, z: z1);
            corner(at: at, n: 3, x: x1, y: y, z: z0);
        }

        // Makes the square on the face of a side cell, when the leaf just inside the face, at its middle, is seen.
        void side(int cell) {
            Tree tree = _know.Truth;
            int face = _walls.Face(cell: cell);
            float size = _walls.Size(cell: cell);
            float place = _walls.Place(cell: cell);
            float sign = face % 2 == 0 ? -1f : 1f;
            float along = _walls.Along(cell: cell), up = _walls.Up(cell: cell);
            float middle = along + (size / 2f), middle_up = up + (size / 2f);
            bool of_x = face < 2;
            int leaf = of_x ? tree.Find(x: place - (sign * LOOK), y: middle_up, z: middle) : tree.Find(x: middle, y: middle_up, z: place - (sign * LOOK));
            if (leaf == Tree.NO_LEAF || !_know.Seen.IsSeen(leaf: leaf)) {
                return;
            }
            bool in_view = _know.Seen.IsInView(leaf: leaf);
            int at = next(in_view: in_view);
            if (at < 0) {
                return;
            }
            float margin = MARGIN * size;
            float stand = place + (sign * (in_view ? VIEW_LIFT : LIFT));
            float start = along + margin, end = along + size - margin, y0 = up + margin, y1 = up + size - margin;
            if (of_x) {
                corner(at: at, n: 0, x: stand, y: y0, z: start);
                corner(at: at, n: 1, x: stand, y: y0, z: end);
                corner(at: at, n: 2, x: stand, y: y1, z: end);
                corner(at: at, n: 3, x: stand, y: y1, z: start);
            } else {
                corner(at: at, n: 0, x: start, y: y0, z: stand);
                corner(at: at, n: 1, x: end, y: y0, z: stand);
                corner(at: at, n: 2, x: end, y: y1, z: stand);
                corner(at: at, n: 3, x: start, y: y1, z: stand);
            }
        }

        // True when the side square is on the face (6 numbers at 'at' in the faces): its plane is between the two stands and not far from the
        // start, the line of the stands meets the plane inside the square, and the heights of the square are inside the heights of the face.
        bool onFace(int square, float[] faces, int at) {
            int first = square * NUMBERS;
            float from_x = faces[at], from_z = faces[at + 1], to_x = faces[at + 2], to_z = faces[at + 3];
            float low = faces[at + 4], high = faces[at + 5];
            float low_y = Corners[first + 1], high_y = Corners[first + 7];
            if (high_y <= low || low_y >= high) {
                return false;
            }
            bool of_x = Corners[first] == Corners[first + 6];
            float plane = of_x ? Corners[first] : Corners[first + 2];
            float start = of_x ? from_x : from_z, end = of_x ? to_x : to_z;
            float other_start = of_x ? from_z : from_x, other_end = of_x ? to_z : to_x;
            float low_along = of_x ? Corners[first + 2] : Corners[first];
            float high_along = of_x ? Corners[first + 5] : Corners[first + 3];
            if (((start - plane) * (end - plane)) > 0f || end == start || System.Math.Abs(start - plane) > FACE_NEAR) {
                return false;
            }
            float meet = other_start + ((other_end - other_start) * (plane - start) / (end - start));
            float pad = MARGIN * (high_along - low_along) / (1f - (2f * MARGIN));
            return meet >= low_along - pad && meet <= high_along + pad;
        }

        // Takes the next square and says if it is in view; gives -1 and sets Full when there is no room.
        int next(bool in_view) {
            if (Count >= _room) {
                Full = true;
                return -1;
            }
            _view[Count] = in_view;
            _on_way[Count] = false;
            return Count++;
        }

        // Puts a corner of a square.
        void corner(int at, int n, float x, float y, float z) {
            int to = (at * NUMBERS) + (n * 3);
            Corners[to] = x;
            Corners[to + 1] = y;
            Corners[to + 2] = z;
        }
    }
}
