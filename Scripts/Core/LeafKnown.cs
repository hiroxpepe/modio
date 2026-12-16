// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the NPC knows of the world, on the leaves (docs/modio_spec.md 13.5; TASK-111b-2). The known tree starts with no box;
    /// the eye reads the true tree, and each box that a seen leaf touches is put in the known tree, cut to the span that was seen.
    /// No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafKnown {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the heading turns before the leaves are marked again.</summary>
        const float TURN_MARK = 30f;

        /// <summary>How near two faces are when they meet.</summary>
        const float NEAR = 0.01f;

        /// <summary>The least size of a span across or ahead that is put in the known tree.</summary>
        const float LEAST_SPAN = 0.05f;

        /// <summary>The step of the heights that SeesColumn looks at.</summary>
        const float COLUMN_STEP = 0.25f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly float[,] _world;
        readonly LeafEye _eye;
        readonly int _low_up, _high_up;

        /// <summary>For each box: the span that was seen, low across, high across, low ahead, high ahead.</summary>
        readonly float[,] _span;

        /// <summary>For each box: the span that was put in the known tree last.</summary>
        readonly float[,] _given;

        readonly bool[] _touched, _has_given;
        readonly float[] _cut = new float[6];
        int _cell_i, _cell_j;
        float _marked_heading;
        bool _marked_down, _started;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes it over the true tree, the known tree, the boxes of the world and the range of heights (the roots from low_up up to high_up).</summary>
        public LeafKnown(CellTree truth, CellTree known, float[,] world, int low_up, int high_up) {
            Truth = truth;
            Known = known;
            Seen = new LeafSeen(tree: truth);
            _world = world;
            _low_up = low_up;
            _high_up = high_up;
            int count = world.GetLength(0);
            _span = new float[count, 4];
            _given = new float[count, 4];
            _touched = new bool[count];
            _has_given = new bool[count];
            for (int n = 0; n < count; n++) {
                _span[n, 0] = float.MaxValue;
                _span[n, 1] = float.MinValue;
                _span[n, 2] = float.MaxValue;
                _span[n, 3] = float.MinValue;
            }
            _eye = new LeafEye(truth: truth, seen: Seen, world: world);
            _eye.OnSeen = onSeen;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The true tree.</summary>
        public CellTree Truth { get; }

        /// <summary>The known tree.</summary>
        public CellTree Known { get; }

        /// <summary>The flags of seen, on the leaves of the true tree.</summary>
        public LeafSeen Seen { get; }

        /// <summary>How many boxes of the world were put in the known tree.</summary>
        public int BoxCount { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Marks the leaves in sight, and puts the boxes that they touch in the known tree. It is done only when the eye is in
        /// another root cell, or the heading has turned TURN_MARK or more, or look down has changed.
        /// </summary>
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
                _eye.Mark(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, look_down: look_down);
                give();
                _marked_heading = heading_degrees;
                _marked_down = look_down;
            }
            _cell_i = cell_i;
            _cell_j = cell_j;
            _started = true;
        }

        /// <summary>Makes the view: the seen leaves that are in sight now.</summary>
        public void View(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
            _eye.View(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, look_down: look_down);
        }

        /// <summary>True when a seen leaf of the true tree holds the place (x, z), at any height of the range.</summary>
        public bool SeesColumn(float x, float z) {
            for (float y = _low_up + (COLUMN_STEP / 2f); y < _high_up; y += COLUMN_STEP) {
                if (Seen.IsSeen(leaf: Truth.Find(x: x, y: y, z: z))) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when the point is in the range and the leaf of the true tree that holds it is not seen.</summary>
        public bool IsUnseenAt(float x, float y, float z) {
            int leaf = Truth.Find(x: x, y: y, z: z);
            return leaf != CellTree.NO_LEAF && !Seen.IsSeen(leaf: leaf);
        }

        /// <summary>True when the point is in the range and the leaf of the true tree that holds it is seen.</summary>
        public bool IsSeenAt(float x, float y, float z) {
            return Seen.IsSeen(leaf: Truth.Find(x: x, y: y, z: z));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>True when the range of a leaf on one line crosses the range of a box, or meets it at a face; strict counts one more when it crosses.</summary>
        static bool near(float low, float size, float box_low, float box_high, ref int strict) {
            float high = low + size;
            if (low < box_high - NEAR && high > box_low + NEAR) {
                strict++;
                return true;
            }
            return System.Math.Abs(high - box_low) <= NEAR || System.Math.Abs(low - box_high) <= NEAR;
        }

        /// <summary>
        /// The part of the range of the box that a leaf on one line gives: where the leaf crosses the box, that part; where it meets
        /// a face, the layer of the box that is as thick as the leaf.
        /// </summary>
        static void reach(float low, float size, float box_low, float box_high, out float from, out float to) {
            float high = low + size;
            if (low < box_high - NEAR && high > box_low + NEAR) {
                from = System.Math.Max(low, box_low);
                to = System.Math.Min(high, box_high);
            } else if (System.Math.Abs(high - box_low) <= NEAR) {
                from = box_low;
                to = System.Math.Min(box_high, box_low + size);
            } else {
                from = System.Math.Max(box_low, box_high - size);
                to = box_high;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Takes note, for each box that the leaf touches, of the span of the box that the leaf gives.</summary>
        void onSeen(int leaf) {
            float size = Truth.Size(leaf: leaf);
            float low_x = Truth.LowAcross(leaf: leaf), low_y = Truth.LowUp(leaf: leaf), low_z = Truth.LowAhead(leaf: leaf);
            for (int n = 0; n < _world.GetLength(0); n++) {
                float box_low_x = _world[n, 0] - (_world[n, 3] / 2f), box_high_x = _world[n, 0] + (_world[n, 3] / 2f);
                float box_low_y = _world[n, 1], box_high_y = _world[n, 1] + _world[n, 4];
                float box_low_z = _world[n, 2] - (_world[n, 5] / 2f), box_high_z = _world[n, 2] + (_world[n, 5] / 2f);
                int strict = 0;
                if (!near(low: low_x, size: size, box_low: box_low_x, box_high: box_high_x, strict: ref strict)
                    || !near(low: low_y, size: size, box_low: box_low_y, box_high: box_high_y, strict: ref strict)
                    || !near(low: low_z, size: size, box_low: box_low_z, box_high: box_high_z, strict: ref strict)
                    || strict < 2) {
                    continue;
                }
                reach(low: low_x, size: size, box_low: box_low_x, box_high: box_high_x, from: out float from_x, to: out float to_x);
                reach(low: low_z, size: size, box_low: box_low_z, box_high: box_high_z, from: out float from_z, to: out float to_z);
                _span[n, 0] = System.Math.Min(_span[n, 0], from_x);
                _span[n, 1] = System.Math.Max(_span[n, 1], to_x);
                _span[n, 2] = System.Math.Min(_span[n, 2], from_z);
                _span[n, 3] = System.Math.Max(_span[n, 3], to_z);
                _touched[n] = true;
            }
        }

        /// <summary>Puts each box with a new span in the known tree, cut to the span across and ahead, with its whole height.</summary>
        void give() {
            for (int n = 0; n < _world.GetLength(0); n++) {
                if (!_touched[n]) {
                    continue;
                }
                _touched[n] = false;
                float low_x = _span[n, 0], high_x = _span[n, 1], low_z = _span[n, 2], high_z = _span[n, 3];
                if (high_x - low_x < LEAST_SPAN || high_z - low_z < LEAST_SPAN) {
                    continue;
                }
                if (_has_given[n] && System.Math.Abs(_given[n, 0] - low_x) <= NEAR && System.Math.Abs(_given[n, 1] - high_x) <= NEAR
                    && System.Math.Abs(_given[n, 2] - low_z) <= NEAR && System.Math.Abs(_given[n, 3] - high_z) <= NEAR) {
                    continue;
                }
                _cut[0] = (low_x + high_x) / 2f;
                _cut[1] = _world[n, 1];
                _cut[2] = (low_z + high_z) / 2f;
                _cut[3] = high_x - low_x;
                _cut[4] = _world[n, 4];
                _cut[5] = high_z - low_z;
                Known.Learn(box: _cut);
                _given[n, 0] = low_x;
                _given[n, 1] = high_x;
                _given[n, 2] = low_z;
                _given[n, 3] = high_z;
                if (!_has_given[n]) {
                    _has_given[n] = true;
                    BoxCount++;
                }
            }
        }
    }
}
