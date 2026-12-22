// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Route;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>One frame of a move log as the body of the desk needs it.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct PlayFrame {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a frame.</summary>
        public PlayFrame(int number, float time, float x, float y, float z, float heading, float speed_across, float speed_up, float speed_ahead, bool grounded, WalkButtons given) {
            Number = number;
            Time = time;
            X = x;
            Y = y;
            Z = z;
            Heading = heading;
            SpeedAcross = speed_across;
            SpeedUp = speed_up;
            SpeedAhead = speed_ahead;
            Grounded = grounded;
            Given = given;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of the frame in the game.</summary>
        public int Number { get; }

        /// <summary>The seconds of the frame.</summary>
        public float Time { get; }

        /// <summary>The place of the body across (m).</summary>
        public float X { get; }

        /// <summary>The place of the body up (m).</summary>
        public float Y { get; }

        /// <summary>The place of the body ahead (m).</summary>
        public float Z { get; }

        /// <summary>The way the body faces, in degrees.</summary>
        public float Heading { get; }

        /// <summary>The speed across (m/s).</summary>
        public float SpeedAcross { get; }

        /// <summary>The speed up (m/s).</summary>
        public float SpeedUp { get; }

        /// <summary>The speed ahead (m/s).</summary>
        public float SpeedAhead { get; }

        /// <summary>True when the body is on the ground.</summary>
        public bool Grounded { get; }

        /// <summary>The buttons the guide gave in this frame.</summary>
        public WalkButtons Given { get; }
    }
}
