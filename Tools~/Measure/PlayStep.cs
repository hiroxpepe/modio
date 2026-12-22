// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>The state of the body of the desk at one frame of a window, to set beside the frame of the log.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public struct PlayStep {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Fields

        /// <summary>The place of the frame in the frames of the run.</summary>
        public int At;

        /// <summary>The place of the body (m).</summary>
        public float X, Y, Z;

        /// <summary>The speed across, up and ahead (m/s).</summary>
        public float SpeedAcross, SpeedUp, SpeedAhead;

        /// <summary>The way the body faces, in degrees.</summary>
        public float Heading;

        /// <summary>True when the body is on the ground.</summary>
        public bool Grounded;
    }
}
