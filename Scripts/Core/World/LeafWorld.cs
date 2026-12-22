// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Mind;
using Modio.Core.Route;

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The class that Runtime uses over the leaves (docs/modio_spec.md 13.12 and 13.60): the true tree, the table of its steps, what the NPC has
    /// seen, the guide and the panels, made from the boxes of the world.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafWorld {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far under the feet the points are that FeetNeeded looks at.</summary>
        const float UNDER = 0.1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The nodes of the pool of the tree.</summary>
        public const int POOL = 65536;

        /// <summary>The most squares of the panels.</summary>
        public const int PANEL_ROOM = 4096;

        /// <summary>The roots that are put on each side of the boxes across and ahead, and under them.</summary>
        public const int ROUND = 2;

        /// <summary>The roots of air over the highest top.</summary>
        public const int AIR = 3;

        /// <summary>The line that is written when the room of the panels is used.</summary>
        public const string FULL_NOTE = "panels full";

        /// <summary>The line that is written when the eye looks down at the feet.</summary>
        public const string FEET_NOTE = "feet_not_seen";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The root cell of the last true of FeetNeeded.</summary>
        int _i, _j, _k;

        /// <summary>The range of roots of the tree.</summary>
        readonly int _low_across, _high_across, _low_up, _high_up, _low_ahead, _high_ahead;

        /// <summary>The leaves of a root cell, for SeesBounds.</summary>
        readonly int[] _scan = new int[Tree.LEAVES_IN_ROOT];

        bool _has, _told;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the tree over the range of roots that comes from the boxes, the table of the steps, and the guide and the panels over them.</summary>
        public LeafWorld(float[,] boxes, int panel_room = PANEL_ROOM) {
            float box_low_across = float.MaxValue, box_low_up = float.MaxValue, box_low_ahead = float.MaxValue;
            float box_high_across = float.MinValue, box_high_up = float.MinValue, box_high_ahead = float.MinValue;
            for (int at = 0; at < boxes.GetLength(0); at++) {
                box_low_across = System.Math.Min(box_low_across, boxes[at, 0] - (boxes[at, 3] / 2f));
                box_high_across = System.Math.Max(box_high_across, boxes[at, 0] + (boxes[at, 3] / 2f));
                box_low_up = System.Math.Min(box_low_up, boxes[at, 1]);
                box_high_up = System.Math.Max(box_high_up, boxes[at, 1] + boxes[at, 4]);
                box_low_ahead = System.Math.Min(box_low_ahead, boxes[at, 2] - (boxes[at, 5] / 2f));
                box_high_ahead = System.Math.Max(box_high_ahead, boxes[at, 2] + (boxes[at, 5] / 2f));
            }
            if (boxes.GetLength(0) == 0) {
                box_low_across = box_low_up = box_low_ahead = 0f;
                box_high_across = box_high_up = box_high_ahead = 1f;
            }
            int low_across = (int)System.Math.Floor(box_low_across) - ROUND, high_across = (int)System.Math.Ceiling(box_high_across) + ROUND;
            int low_up = (int)System.Math.Floor(box_low_up) - ROUND, high_up = (int)System.Math.Ceiling(box_high_up) + AIR;
            int low_ahead = (int)System.Math.Floor(box_low_ahead) - ROUND, high_ahead = (int)System.Math.Ceiling(box_high_ahead) + ROUND;
            var truth = new Tree(boxes: boxes, low_across: low_across, high_across: high_across, low_up: low_up, high_up: high_up, low_ahead: low_ahead, high_ahead: high_ahead, most_nodes: POOL);
            _low_across = low_across;
            _high_across = high_across;
            _low_up = low_up;
            _high_up = high_up;
            _low_ahead = low_ahead;
            _high_ahead = high_ahead;
            Know = new Known(truth: truth, world: boxes);
            Table = new StepTable(tree: truth, ways: new Ways(tree: truth, joins: new Joins(tree: truth)));
            Guide = new Guide(known: Know, table: Table);
            Panels = new Panels(know: Know, boxes: boxes, room: panel_room);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>What the NPC knows: the true tree and the seen flags.</summary>
        public Known Know { get; }

        /// <summary>The steps of every floor leaf, made one time here (docs/modio_spec.md 13.60).</summary>
        public StepTable Table { get; }

        /// <summary>The guide, over what is known.</summary>
        public Guide Guide { get; }

        /// <summary>The squares of the panels.</summary>
        public Panels Panels { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the eye must look down at the feet.</summary>
        public bool FeetNeeded(float x, float feet, float z, bool grounded) {
            if (!grounded) {
                return false;
            }
            int i = (int)System.Math.Floor(x);
            int j = (int)System.Math.Floor(z);
            float under = feet - UNDER;
            int k = (int)System.Math.Floor(under);
            if (_has && i == _i && j == _j && k == _k) {
                return false;
            }
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if (Know.IsUnseenAt(x: i + across + 0.5f, y: under, z: j + ahead + 0.5f)) {
                        _has = true;
                        _i = i;
                        _j = j;
                        _k = k;
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>Makes the view, and then the squares.</summary>
        public void View(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, bool look_down = false) {
            Know.View(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, look_down: look_down);
            Panels.Build();
        }

        /// <summary>True when a leaf that is seen is in a root cell in the box or within 0.5 m of it.</summary>
        public bool SeesBounds(float min_x, float min_y, float min_z, float max_x, float max_y, float max_z) {
            int first_across = System.Math.Max((int)System.Math.Floor(min_x - 0.5f), _low_across);
            int last_across = System.Math.Min((int)System.Math.Floor(max_x + 0.5f), _high_across - 1);
            int first_up = System.Math.Max((int)System.Math.Floor(min_y - 0.5f), _low_up);
            int last_up = System.Math.Min((int)System.Math.Floor(max_y + 0.5f), _high_up - 1);
            int first_ahead = System.Math.Max((int)System.Math.Floor(min_z - 0.5f), _low_ahead);
            int last_ahead = System.Math.Min((int)System.Math.Floor(max_z + 0.5f), _high_ahead - 1);
            for (int across = first_across; across <= last_across; across++) {
                for (int up = first_up; up <= last_up; up++) {
                    for (int ahead = first_ahead; ahead <= last_ahead; ahead++) {
                        int count = Know.Truth.LeavesIn(across: across, up: up, ahead: ahead, leaves: _scan);
                        for (int at = 0; at < count; at++) {
                            if (Know.Seen.IsSeen(leaf: _scan[at])) {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>True one time, the first time that the room of the panels is used.</summary>
        public bool FullToTell() {
            if (_told || !Panels.Full) {
                return false;
            }
            _told = true;
            return true;
        }
    }
}
