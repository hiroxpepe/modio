// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the NPC knows (docs/modio_spec.md 13.5 and 13.60): the true tree, which is one for all, and the flags of the leaves that the NPC has
    /// seen, which are its own. The eye marks the leaves in sight. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Known {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the heading turns before the leaves are marked again.</summary>
        const float TURN_MARK = 30f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Eye _eye;
        int _cell_i, _cell_j;
        float _marked_heading;
        bool _marked_down, _started;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes what is known, with nothing seen, over the true tree and the boxes that it was made from.</summary>
        public Known(Tree truth, float[,] world) {
            Truth = truth;
            Seen = new Seen(tree: truth);
            _eye = new Eye(truth: truth, seen: Seen, world: world);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The true tree.</summary>
        public Tree Truth { get; }

        /// <summary>The flags of seen, on the leaves of the true tree.</summary>
        public Seen Seen { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Marks the leaves in sight. It is done only when the eye is in another root cell, or the heading has turned TURN_MARK or more, or look
        /// down has changed.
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

        /// <summary>
        /// True when the eye sees the place itself: it is in reach and in the cone, and no box is on the straight line to it (docs/modio_spec.md
        /// 13.60 rule 8). For the middle of a thing, such as Home.
        /// </summary>
        public bool SeesPlace(float eye_x, float eye_y, float eye_z, float heading_degrees, float reach, float half_yaw, float half_pitch, float x, float y, float z) {
            return Eye.Contains(eye_x: eye_x, eye_y: eye_y, eye_z: eye_z, heading_degrees: heading_degrees, reach: reach, half_yaw: half_yaw, half_pitch: half_pitch, x: x, y: y, z: z)
                && !Truth.Blocks(from_x: eye_x, from_y: eye_y, from_z: eye_z, to_x: x, to_y: y, to_z: z);
        }

        /// <summary>True when the point is in the range and the leaf of the true tree that holds it is not seen.</summary>
        public bool IsUnseenAt(float x, float y, float z) {
            int leaf = Truth.Find(x: x, y: y, z: z);
            return leaf != Tree.NO_LEAF && !Seen.IsSeen(leaf: leaf);
        }

        /// <summary>True when the point is in the range and the leaf of the true tree that holds it is seen.</summary>
        public bool IsSeenAt(float x, float y, float z) {
            return Seen.IsSeen(leaf: Truth.Find(x: x, y: y, z: z));
        }
    }
}
