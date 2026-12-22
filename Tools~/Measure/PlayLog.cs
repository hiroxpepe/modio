// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using Modio.Core.Route;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Reads the frames of a move log of the NPC (docs/npc_log_spec.md) with all that the body of the desk needs to act
    /// them again: the time, the place, the way faced, the speeds, the ground and the buttons given.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayLog {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The marks between the records of a line.</summary>
        const string JOIN = " ; ";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the frames of the log, in the order of the log.</summary>
        public static PlayFrame[] Frames(string[] lines) {
            var frames = new List<PlayFrame>();
            foreach (string line in lines) {
                if (!line.StartsWith("n", StringComparison.Ordinal)) {
                    continue;
                }
                foreach (string part in line.Split(new[] { JOIN }, StringSplitOptions.RemoveEmptyEntries)) {
                    frames.Add(read(text: part));
                }
            }
            return frames.ToArray();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>One frame from the words of a record.</summary>
        static PlayFrame read(string text) {
            int number = 0;
            float time = 0f, x = 0f, y = 0f, z = 0f, heading = 0f, speed_across = 0f, speed_up = 0f, speed_ahead = 0f;
            bool grounded = false;
            WalkButtons given = WalkButtons.None;
            foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries)) {
                if (word.StartsWith("dt", StringComparison.Ordinal)) {
                    time = RunLog.Number(text: word.Substring(2));
                    continue;
                }
                string rest = word.Substring(1);
                switch (word[0]) {
                    case 'f':
                        number = int.Parse(rest, CultureInfo.InvariantCulture);
                        break;
                    case 'p':
                        string[] place = rest.Split(',');
                        x = RunLog.Number(text: place[0]);
                        y = RunLog.Number(text: place[1]);
                        z = RunLog.Number(text: place[2]);
                        break;
                    case 'h':
                        heading = RunLog.Number(text: rest);
                        break;
                    case 'u':
                        speed_up = RunLog.Number(text: rest);
                        break;
                    case 'y':
                        string[] speed = rest.Split(',');
                        speed_across = RunLog.Number(text: speed[0]);
                        speed_ahead = RunLog.Number(text: speed[1]);
                        break;
                    case 'g':
                        grounded = rest == "1";
                        break;
                    case 'b':
                        given = buttons(text: rest.Split('/')[0]);
                        break;
                }
            }
            return new PlayFrame(number: number, time: time, x: x, y: y, z: z, heading: heading, speed_across: speed_across, speed_up: speed_up, speed_ahead: speed_ahead, grounded: grounded, given: given);
        }

        /// <summary>The buttons from their names, joined with a plus, or none.</summary>
        static WalkButtons buttons(string text) {
            WalkButtons held = WalkButtons.None;
            foreach (string name in text.Split('+')) {
                if (name != "none") {
                    held |= (WalkButtons)Enum.Parse(typeof(WalkButtons), name, ignoreCase: true);
                }
            }
            return held;
        }
    }
}
