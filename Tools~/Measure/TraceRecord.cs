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
        public TraceRecord(float time, float x, float y, float z, bool grounded, float speed, string code) {
            Time = time;
            X = x;
            Y = y;
            Z = z;
            Grounded = grounded;
            Speed = speed;
            Code = code;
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
    }
}
