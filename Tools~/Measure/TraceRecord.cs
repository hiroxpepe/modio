// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The parts of one record of a move log that the measures read (docs/npc_log_spec.md 3): the time of the frame, the place of
    /// the body, whether it is on the ground, the speed, and the code of the reason of the guide.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class TraceRecord {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a record.</summary>
        public TraceRecord(float time, float x, float y, float z, bool grounded, float speed, string code, bool given = false, float real = 0f, string wish = "", float heading = 0f, float speed_up = 0f) {
            Time = time;
            X = x;
            Y = y;
            Z = z;
            Grounded = grounded;
            Speed = speed;
            Code = code;
            Given = given;
            Real = real > 0f ? real : time;
            Wish = wish;
            Heading = heading;
            SpeedUp = speed_up;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The seconds of the frame.</summary>
        public float Time { get; }

        /// <summary>The place of the body across (m).</summary>
        public float X { get; }

        /// <summary>The place of the body up (m).</summary>
        public float Y { get; }

        /// <summary>The place of the body ahead (m).</summary>
        public float Z { get; }

        /// <summary>True when the body is on the ground.</summary>
        public bool Grounded { get; }

        /// <summary>The speed of the body (m/s).</summary>
        public float Speed { get; }

        /// <summary>The code of the reason: a letter (W for the walk, G for the guide) and a number, such as W27.</summary>
        public string Code { get; }

        /// <summary>True when the NPC gave a button.</summary>
        public bool Given { get; }

        /// <summary>The seconds of the frame by the clock with no upper limit; the seconds of the frame when the log has no such number.</summary>
        public float Real { get; }

        /// <summary>The wish as the log has it: the row that the move was picked from, how many tops were in it, and the leaf; empty when the log has none.</summary>
        public string Wish { get; }

        /// <summary>The heading of the body, in degrees.</summary>
        public float Heading { get; }

        /// <summary>The speed of the body up (m/s).</summary>
        public float SpeedUp { get; }
    }
}
