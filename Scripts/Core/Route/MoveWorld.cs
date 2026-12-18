// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The boxes of the level for the log (docs/npc_log_spec.md 15; TASK-124): each box with its id, and from them the place of the body to the box under it.
    /// No Unity, and no garbage in Fill.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class MoveWorld {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far over the feet a top may be, and still be the box under the body.</summary>
        const float OVER = 0.3f;

        /// <summary>The speed under which the body does not move.</summary>
        const float STILL = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The boxes: base x, y, z, then size x, y, z.</summary>
        readonly float[,] _boxes;

        /// <summary>The id of each box.</summary>
        readonly int[] _ids;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the world from the boxes (base x, y, z, then size x, y, z) and the id of each.</summary>
        public MoveWorld(float[,] boxes, int[] ids) {
            _boxes = boxes;
            _ids = ids;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many boxes.</summary>
        public int Count => _ids.Length;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Gives the place of the body to the box under it. Standing is the id of the piece stood on, or 0.</summary>
        public void Fill(ref MoveRecord record, int standing, float x, float feet, float z, float across_speed, float ahead_speed) {
            int box = standing != 0 ? indexOf(id: standing) : -1;
            if (box < 0) {
                box = under(x: x, feet: feet, z: z);
            }
            if (box < 0) {
                record.UnderID = 0;
                record.UnderGap = 0f;
                record.EdgeLowAcross = record.EdgeHighAcross = record.EdgeLowAhead = record.EdgeHighAhead = 0f;
                record.EdgeAlong = -1f;
                return;
            }
            float low_across = _boxes[box, 0] - (_boxes[box, 3] / 2f), high_across = _boxes[box, 0] + (_boxes[box, 3] / 2f);
            float low_ahead = _boxes[box, 2] - (_boxes[box, 5] / 2f), high_ahead = _boxes[box, 2] + (_boxes[box, 5] / 2f);
            record.UnderID = _ids[box];
            record.UnderGap = feet - (_boxes[box, 1] + _boxes[box, 4]);
            record.EdgeLowAcross = x - low_across;
            record.EdgeHighAcross = high_across - x;
            record.EdgeLowAhead = z - low_ahead;
            record.EdgeHighAhead = high_ahead - z;
            float speed = Flat.Distance(from_x: 0f, from_z: 0f, to_x: across_speed, to_z: ahead_speed);
            if (speed < STILL) {
                record.EdgeAlong = -1f;
                return;
            }
            if (record.EdgeLowAcross < 0f || record.EdgeHighAcross < 0f || record.EdgeLowAhead < 0f || record.EdgeHighAhead < 0f) {
                record.EdgeAlong = 0f;
                return;
            }
            float time_across = across_speed > 0f ? record.EdgeHighAcross / across_speed : across_speed < 0f ? record.EdgeLowAcross / -across_speed : float.MaxValue;
            float time_ahead = ahead_speed > 0f ? record.EdgeHighAhead / ahead_speed : ahead_speed < 0f ? record.EdgeLowAhead / -ahead_speed : float.MaxValue;
            record.EdgeAlong = (time_across < time_ahead ? time_across : time_ahead) * speed;
        }

        /// <summary>The id of a box.</summary>
        public int IDAt(int index) {
            return _ids[index];
        }

        /// <summary>A number of a box: 0 to 5 as the table of the boxes.</summary>
        public float NumberAt(int index, int part) {
            return _boxes[index, part];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The place of a box in the table, or -1.
        int indexOf(int id) {
            for (int at = 0; at < _ids.Length; at++) {
                if (_ids[at] == id) {
                    return at;
                }
            }
            return -1;
        }

        // The box with the highest top that is under the feet (or at most OVER over them) and has the place in its top, or -1.
        int under(float x, float feet, float z) {
            int found = -1;
            float highest = float.MinValue;
            for (int at = 0; at < _ids.Length; at++) {
                float top = _boxes[at, 1] + _boxes[at, 4];
                if (top > feet + OVER || top <= highest) {
                    continue;
                }
                if (System.Math.Abs(x - _boxes[at, 0]) > _boxes[at, 3] / 2f || System.Math.Abs(z - _boxes[at, 2]) > _boxes[at, 5] / 2f) {
                    continue;
                }
                highest = top;
                found = at;
            }
            return found;
        }
    }
}
