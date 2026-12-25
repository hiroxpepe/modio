// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.TestBed.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What a body did in one step of the measure, in numbers. It makes nothing in memory.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class MoveFacts {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Where it was at the start, to the right.
        /// </summary>
        float _x;

        /// <summary>
        /// The same, up.
        /// </summary>
        float _y;

        /// <summary>
        /// The same, away.
        /// </summary>
        float _z;

        /// <summary>
        /// Which way the camera looked in the last frame, in degrees.
        /// </summary>
        float _look;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets how far up it got.
        /// </summary>
        public float Rise { get; private set; }

        /// <summary>
        /// Gets how far down it got, as a number over 0.
        /// </summary>
        public float Drop { get; private set; }

        /// <summary>
        /// Gets how far from its start it got on the flat.
        /// </summary>
        public float Far { get; private set; }

        /// <summary>
        /// Gets how fast it went on the flat at the most.
        /// </summary>
        public float Speed { get; private set; }

        /// <summary>
        /// Gets how far the camera turned in all, in degrees.
        /// </summary>
        public float Look { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Begins at a place.
        /// </summary>
        /// <param name="x">Where it is, to the right.</param>
        /// <param name="y">The same, up.</param>
        /// <param name="z">The same, away.</param>
        /// <param name="look">Which way the camera looks, in degrees.</param>
        public void Begin(float x, float y, float z, float look) {
            _x = x;
            _y = y;
            _z = z;
            _look = look;
            Rise = Drop = Far = Speed = Look = 0f;
        }

        /// <summary>
        /// Takes one frame.
        /// </summary>
        /// <param name="x">Where it is, to the right.</param>
        /// <param name="y">The same, up.</param>
        /// <param name="z">The same, away.</param>
        /// <param name="look">Which way the camera looks, in degrees.</param>
        /// <param name="speed">How fast it goes on the flat.</param>
        public void Step(float x, float y, float z, float look, float speed) {
            float right = x - _x;
            float ahead = z - _z;
            float turn = Math.Abs(look - _look) % 360f;
            _look = look;
            Rise = Math.Max(Rise, y - _y);
            Drop = Math.Max(Drop, _y - y);
            Far = Math.Max(Far, (float) Math.Sqrt(right * right + ahead * ahead));
            Speed = Math.Max(Speed, speed);
            Look += Math.Min(turn, 360f - turn);
        }

        /// <summary>
        /// Gives a number by its name.
        /// </summary>
        /// <param name="kind">Which one.</param>
        public float Of(MoveKind kind) {
            return kind switch {
                MoveKind.Rise => Rise,
                MoveKind.Drop => Drop,
                MoveKind.Far => Far,
                MoveKind.Speed => Speed,
                _ => Look
            };
        }
    }
}
