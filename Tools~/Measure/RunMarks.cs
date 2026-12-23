// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The line of marks of a log (docs/npc_log_spec.md 7, docs/modio_spec.md 13.60.5): the table of the steps, the middle of Home, and the eye
    /// that found it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RunMarks {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The way between two points of the line that are looked at, in m.</summary>
        const float LINE_STEP = 0.01f;

        /// <summary>How far in a box a point must be to be hidden, in m: the numbers of a log have 3 places.</summary>
        const float ROOM = 0.002f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the marks.</summary>
        public RunMarks(int leaves, float seconds, float[]? home, float[]? found, uint? seed = null, float[]? mind = null) {
            Leaves = leaves;
            Seconds = seconds;
            Home = home;
            Found = found;
            Seed = seed;
            Mind = mind;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many leaves have their steps in the table.</summary>
        public int Leaves { get; }

        /// <summary>The seconds that the table took to make.</summary>
        public float Seconds { get; }

        /// <summary>The middle of Home (across, up, ahead), or null.</summary>
        public float[]? Home { get; }

        /// <summary>The eye when Home was found (across, up, ahead, the heading, the reach), or null.</summary>
        public float[]? Found { get; }

        /// <summary>The seed of the run, or null for a log that has none (docs/route_sim_spec.md 6.1).</summary>
        public uint? Seed { get; }

        /// <summary>Fear, Fatigue and Curiosity at the start of the run, or null.</summary>
        public float[]? Mind { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// True when a box is on the line from the eye to Home. It is worked out here from the boxes of the log, point by point, and not by the code
        /// of the game, so that it can show an error of the game.
        /// </summary>
        public static bool Hidden(float[,] boxes, float[] eye, float[] home) {
            float across = home[0] - eye[0], up = home[1] - eye[1], ahead = home[2] - eye[2];
            float length = MathF.Sqrt((across * across) + (up * up) + (ahead * ahead));
            int points = (int)(length / LINE_STEP);
            for (int at = 0; at <= points; at++) {
                float part = points == 0 ? 0f : at / (float)points;
                float x = eye[0] + (across * part), y = eye[1] + (up * part), z = eye[2] + (ahead * part);
                for (int box = 0; box < boxes.GetLength(0); box++) {
                    if (MathF.Abs(x - boxes[box, 0]) < (boxes[box, 3] / 2f) - ROOM && y > boxes[box, 1] + ROOM && y < boxes[box, 1] + boxes[box, 4] - ROOM
                        && MathF.Abs(z - boxes[box, 2]) < (boxes[box, 5] / 2f) - ROOM) {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
