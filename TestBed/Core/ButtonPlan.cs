// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Globalization;

namespace Modio.TestBed.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Which buttons are down at which time. It is written as `up 0-3, b 1-1.2`: a button, and from when to when, in seconds.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class ButtonPlan {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Each time that a button is down.
        /// </summary>
        readonly (int Button, float From, float To)[] _parts;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes a plan.
        /// </summary>
        /// <param name="parts">Each time that a button is down.</param>
        ButtonPlan((int Button, float From, float To)[] parts) {
            _parts = parts;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Reads a plan.
        /// </summary>
        /// <param name="text">The plan as it is written.</param>
        /// <param name="index">Gives the number of a button for its name, or -1.</param>
        public static ButtonPlan Read(string text, Func<string, int> index) {
            string[] all = text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var parts = new (int Button, float From, float To)[all.Length];
            for (int i = 0; i < all.Length; i++) {
                string[] words = all[i].Trim().Split(' ');
                string[] times = words.Length == 2 ? words[1].Split('-') : new string[0];
                int button = index(words[0]);
                if (button < 0 || times.Length != 2 || !readTime(text: times[0], time: out float from) || !readTime(text: times[1], time: out float to) || to < from) {
                    throw new FormatException($"'{all[i].Trim()}' is no part of a plan of buttons");
                }
                parts[i] = (button, from, to);
            }
            return new ButtonPlan(parts: parts);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Gives the buttons that are down, one bit for each.
        /// </summary>
        /// <param name="time">The time from the start, in seconds.</param>
        public int Held(float time) {
            int held = 0;
            for (int i = 0; i < _parts.Length; i++) {
                if (time >= _parts[i].From && time < _parts[i].To) {
                    held |= 1 << _parts[i].Button;
                }
            }
            return held;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Reads a time.
        /// </summary>
        static bool readTime(string text, out float time) {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out time);
        }
    }
}
