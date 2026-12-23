// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Reads a move log of the NPC as the game wrote it (docs/npc_log_spec.md): the line of the boxes of the level, and the records.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class RunLog {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The numbers of one box in the line of the boxes: the base and the size, across, up and ahead.</summary>
        const int BOX_NUMBERS = 6;

        /// <summary>The start of the line of the boxes, and the start of the head, of the end line and of the line of marks.</summary>
        const string BOXES = "boxes ", HEAD = "head ", END = "end ", MARKS = "marks ";

        /// <summary>The start of the buttons of a record when the NPC gave none, and the word for a mark that is not there.</summary>
        const string NO_BUTTON = "bnone", NONE = "none";

        /// <summary>The marks between the records of a line, and between the boxes.</summary>
        const string JOIN = " ; ";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the boxes of the log, in the order by ahead, then across, then up, as one row of six numbers for each box.</summary>
        public static float[,] Boxes(string[] lines) {
            var boxes = new List<float[]>();
            foreach (string line in lines) {
                if (!line.StartsWith(BOXES, StringComparison.Ordinal)) {
                    continue;
                }
                string[] parts = line.Split(new[] { JOIN }, StringSplitOptions.RemoveEmptyEntries);
                for (int at = 1; at < parts.Length; at++) {
                    boxes.Add(box(text: parts[at]));
                }
            }
            boxes.Sort((first, second) => first[2] != second[2] ? first[2].CompareTo(second[2]) : first[0] != second[0] ? first[0].CompareTo(second[0]) : first[1].CompareTo(second[1]));
            var table = new float[boxes.Count, BOX_NUMBERS];
            for (int row = 0; row < boxes.Count; row++) {
                for (int column = 0; column < BOX_NUMBERS; column++) {
                    table[row, column] = boxes[row][column];
                }
            }
            return table;
        }

        /// <summary>Gives the records of the log, in the order of the frames.</summary>
        public static List<TraceRecord> Records(string[] lines) {
            var records = new List<TraceRecord>();
            foreach (string line in lines) {
                if (line.StartsWith(BOXES, StringComparison.Ordinal) || line.StartsWith(HEAD, StringComparison.Ordinal) || line.StartsWith(END, StringComparison.Ordinal) || line.StartsWith(MARKS, StringComparison.Ordinal)) {
                    continue;
                }
                foreach (string part in line.Split(new[] { JOIN }, StringSplitOptions.RemoveEmptyEntries)) {
                    TraceRecord? record = read(text: part);
                    if (record != null) {
                        records.Add(record);
                    }
                }
            }
            return records;
        }

        /// <summary>Gives the marks of the log, or null when it has no such line.</summary>
        public static RunMarks? Marks(string[] lines) {
            foreach (string line in lines) {
                if (!line.StartsWith(MARKS, StringComparison.Ordinal)) {
                    continue;
                }
                var parts = new Dictionary<string, string>();
                foreach (string word in line.Split(' ', StringSplitOptions.RemoveEmptyEntries)) {
                    int at = word.IndexOf('=');
                    if (at > 0) {
                        parts[word.Substring(0, at)] = word.Substring(at + 1);
                    }
                }
                return new RunMarks(leaves: int.Parse(parts["leaves"], CultureInfo.InvariantCulture), seconds: number(text: parts["seconds"]), home: numbers(text: parts["home"]), found: numbers(text: parts["found"]),
                    seed: parts.TryGetValue("seed", out string? seed) && seed != NONE ? uint.Parse(seed, CultureInfo.InvariantCulture) : null, mind: parts.TryGetValue("mind", out string? mind) ? numbers(text: mind) : null);
            }
            return null;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>The numbers of a mark, or null for one that is not there.</summary>
        static float[]? numbers(string text) {
            return text == NONE ? null : Array.ConvertAll(text.Split(','), part => number(text: part));
        }

        /// <summary>One box from "id:x,y,z,sx,sy,sz".</summary>
        static float[] box(string text) {
            string[] numbers = text.Substring(text.IndexOf(':') + 1).Split(',');
            var values = new float[BOX_NUMBERS];
            for (int at = 0; at < BOX_NUMBERS; at++) {
                values[at] = number(text: numbers[at]);
            }
            return values;
        }

        /// <summary>One record from its words, or null when the words are not a record of a frame.</summary>
        static TraceRecord? read(string text) {
            float time = 0f, speed = 0f, heading = 0f, speed_up = 0f;
            float[]? place = null;
            bool grounded = false, given = false;
            float real = 0f;
            string code = "", wish = "";
            foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries)) {
                if (word.StartsWith("dt", StringComparison.Ordinal)) {
                    time = number(text: word.Substring(2));
                } else if (word.Length > 1 && word[0] == 'p') {
                    string[] parts = word.Substring(1).Split(',');
                    place = new[] { number(text: parts[0]), number(text: parts[1]), number(text: parts[2]) };
                } else if (word.Length > 1 && word[0] == 'v') {
                    speed = number(text: word.Substring(1));
                } else if (word.Length > 1 && word[0] == 'b') {
                    given = !word.StartsWith(NO_BUTTON, StringComparison.Ordinal);
                } else if (word.Length > 1 && word[0] == 'x') {
                    wish = word.Substring(1);
                } else if (word.Length > 1 && word[0] == 'h') {
                    heading = number(text: word.Substring(1));
                } else if (word.Length > 1 && word[0] == 'u') {
                    speed_up = number(text: word.Substring(1));
                } else if (word.Length > 1 && word[0] == 'D') {
                    real = number(text: word.Substring(1));
                } else if (word.Length > 1 && word[0] == 'g') {
                    grounded = word.Substring(1) == "1";
                } else if (word.Length > 1 && (word[0] == 'W' || word[0] == 'G') && char.IsDigit(word[1])) {
                    code = word;
                }
            }
            return place == null ? null : new TraceRecord(time: time, x: place[0], y: place[1], z: place[2], grounded: grounded, speed: speed, code: code, given: given, real: real, wish: wish, heading: heading, speed_up: speed_up);
        }

        /// <summary>A number as the log writes it, with a point.</summary>
        static float number(string text) {
            return float.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
        }
    }
}
