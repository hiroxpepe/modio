// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core;
using Modio.Core.Route;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The state given to a guide from one place: the way faced turns as the left and right buttons ask, and the place is
    /// only where the test puts it. andIt says nothing of how the game moves a body: that is seen on the PC.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Seat {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>One frame, in seconds.</summary>
        public const float FRAME = 1f / 120f;

        /// <summary>The turn of the game, in degrees a second (docs/modio_spec.md 11.5).</summary>
        const float TURN = 120f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Puts the state at a place.</summary>
        public Seat(float x, float y, float z, float heading = 0f) {
            X = x;
            Y = y;
            Z = z;
            Heading = heading;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The place across.</summary>
        public float X { get; private set; }

        /// <summary>The place up.</summary>
        public float Y { get; private set; }

        /// <summary>The place ahead.</summary>
        public float Z { get; private set; }

        /// <summary>The way faced, in degrees.</summary>
        public float Heading { get; private set; }

        /// <summary>The speed across the ground: none.</summary>
        public float Speed => 0f;

        /// <summary>The speed up: none.</summary>
        public float SpeedUp => 0f;

        /// <summary>Always on the ground.</summary>
        public bool Grounded => true;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Puts the state at another place, as the test says. No garbage.</summary>
        public void Put(float x, float y, float z) {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>One frame: turns as the buttons ask. No garbage.</summary>
        public void Step(WalkButtons held) {
            int turn = (held & WalkButtons.Right) != 0 ? 1 : (held & WalkButtons.Left) != 0 ? -1 : 0;
            Heading += turn * TURN * FRAME;
        }
    }
}
