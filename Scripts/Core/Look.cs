// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The body looks around only with a reason, and only once in a place (TASK-073, §11.7.6).
    /// The place is cut in 8 directions of 45 degrees, the middles at 0, 45, 90 and so on, each
    /// marked seen or not seen. A positive angle is a turn to the right.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Look {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many directions the place is cut in, and how many degrees each is.</summary>
        const int DIRECTIONS = 8;

        /// <summary>How many degrees each direction is.</summary>
        const float STEP = 45f;

        /// <summary>How far off a number of degrees may be and still be the same.</summary>
        const float NEAR = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>Which of the directions are seen.</summary>
        readonly bool[] _seen = new bool[DIRECTIONS];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the look with no direction seen.</summary>
        public Look() {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when all 8 directions are seen: the place is done.</summary>
        public bool Done {
            get {
                for (int n = 0; n < DIRECTIONS; n++) {
                    if (!_seen[n]) {
                        return false;
                    }
                }
                return true;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Marks as seen each direction whose middle is within half_yaw of the heading.</summary>
        public void Cover(float heading_degrees, float half_yaw) {
            for (int n = 0; n < DIRECTIONS; n++) {
                if (System.Math.Abs(turnTo(n: n, heading_degrees: heading_degrees)) <= half_yaw + NEAR) {
                    _seen[n] = true;
                }
            }
        }

        /// <summary>
        /// The angle to turn, or null when there is no reason to turn: an edge or Home is in view,
        /// or the place is done. Otherwise the turn that puts the nearest direction not seen straight
        /// ahead, by the shorter way round, and to the right when both ways are equal.
        /// </summary>
        public float? Next(float heading_degrees, bool edge_in_view, bool home_in_view) {
            if (edge_in_view || home_in_view || Done) {
                return null;
            }
            float? best = null;
            for (int n = 0; n < DIRECTIONS; n++) {
                if (_seen[n]) {
                    continue;
                }
                float turn = turnTo(n: n, heading_degrees: heading_degrees);
                if (best is null || System.Math.Abs(turn) < System.Math.Abs(best.Value) - NEAR || (System.Math.Abs(System.Math.Abs(turn) - System.Math.Abs(best.Value)) <= NEAR && turn > best.Value)) {
                    best = turn;
                }
            }
            return best;
        }

        /// <summary>Clears the marks, for a new place.</summary>
        public void NewPlace() {
            for (int n = 0; n < DIRECTIONS; n++) {
                _seen[n] = false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The turn, from the heading, that puts the middle of a direction straight ahead, over -180 and up to 180.
        static float turnTo(int n, float heading_degrees) {
            float turn = (n * STEP) - heading_degrees;
            while (turn > 180f) {
                turn -= 360f;
            }
            while (turn <= -180f) {
                turn += 360f;
            }
            return turn;
        }
    }
}
