// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The flight of a jump of the body, from how long the jump button is held (TASK-061, §11.5).
    /// The numbers are those of Human in germio: the feet go up at 6.0 with y held, the fall is 9.81,
    /// and 0.05 seconds after b is let go the speed up is made 0 if the body is still going up.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class JumpFlight {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many times the range of a hold is cut in two.</summary>
        const int HALVES = 24;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The speed up at the start of a jump, with y held.</summary>
        public const float UP_SPEED = 6f;

        /// <summary>The fall, a second a second.</summary>
        public const float FALL = 9.81f;

        /// <summary>How long after b is let go the going up is cut.</summary>
        public const float CUT_LAG = 0.05f;

        /// <summary>A hold of this or more is a full jump.</summary>
        public const float FULL_HOLD = 0.5616f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>How far the feet go up.</summary>
        public static float Peak(float hold) {
            float cut = hold + CUT_LAG;
            if (cut >= UP_SPEED / FALL) {
                return UP_SPEED * UP_SPEED / (2f * FALL);
            }
            return (UP_SPEED * cut) - (FALL * cut * cut / 2f);
        }

        /// <summary>The height of the feet over the start, a time after the start of a jump (docs/modio_spec.md 13.25).</summary>
        public static float HeightAt(float hold, float time) {
            if (time <= 0f) {
                return 0f;
            }
            float cut = hold + CUT_LAG;
            if (cut >= UP_SPEED / FALL || time <= cut) {
                return (UP_SPEED * time) - (FALL * time * time / 2f);
            }
            float after = time - cut;
            return Peak(hold: hold) - (FALL * after * after / 2f);
        }

        /// <summary>The seconds from the start of the jump to the feet coming down to the rise, or -1.</summary>
        public static float AirTime(float hold, float rise) {
            float peak = Peak(hold: hold);
            if (rise > peak) {
                return -1f;
            }
            float cut = hold + CUT_LAG;
            if (cut >= UP_SPEED / FALL) {
                return (UP_SPEED + (float)System.Math.Sqrt((UP_SPEED * UP_SPEED) - (2f * FALL * rise))) / FALL;
            }
            return cut + (float)System.Math.Sqrt(2f * (peak - rise) / FALL);
        }

        /// <summary>The seconds till the feet are down to a height, from a speed up and a height over it.</summary>
        public static float TimeLeft(float speed_up, float over, bool cut) {
            float first = 0f;
            if (cut) {
                first = CUT_LAG;
                over += (speed_up * CUT_LAG) - (FALL * CUT_LAG * CUT_LAG / 2f);
                speed_up -= FALL * CUT_LAG;
                if (speed_up > 0f) {
                    speed_up = 0f;
                }
            }
            float under = (speed_up * speed_up) + (2f * FALL * over);
            if (under < 0f || (over < 0f && speed_up <= 0f)) {
                return first;
            }
            return first + ((speed_up + (float)System.Math.Sqrt(under)) / FALL);
        }

        /// <summary>The hold whose time in the air is nearest the one given, or -1.</summary>
        public static float HoldFor(float air_time, float rise) {
            if (rise > Peak(hold: FULL_HOLD)) {
                return -1f;
            }
            float low = 0f;
            float high = FULL_HOLD;
            // A short hold may not get up to the rise: the low end is the first hold that does.
            if (AirTime(hold: low, rise: rise) < 0f) {
                for (int n = 0; n < HALVES; n++) {
                    float middle = (low + high) / 2f;
                    if (AirTime(hold: middle, rise: rise) < 0f) {
                        low = middle;
                    } else {
                        high = middle;
                    }
                }
                low = high;
                high = FULL_HOLD;
            }
            if (air_time <= AirTime(hold: low, rise: rise)) {
                return low;
            }
            if (air_time >= AirTime(hold: high, rise: rise)) {
                return high;
            }
            for (int n = 0; n < HALVES; n++) {
                float middle = (low + high) / 2f;
                if (AirTime(hold: middle, rise: rise) < air_time) {
                    low = middle;
                } else {
                    high = middle;
                }
            }
            return (low + high) / 2f;
        }
    }
}
