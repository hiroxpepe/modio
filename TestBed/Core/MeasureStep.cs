// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Globalization;

namespace Modio.TestBed.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One step of the measure: where the body is put, what is pressed, and what has to come of it. A game writes it as one line of a table.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class MeasureStep {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How many parts a line has.
        /// </summary>
        const int PARTS = 7;

        /// <summary>
        /// The word for a step in which what does harm to the body is on.
        /// </summary>
        const string DANGER = "danger";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes a step. Read does this.
        /// </summary>
        MeasureStep(string name) {
            Name = name;
            Place = Array.Empty<float>();
            Buttons = ButtonPlan.Read(text: string.Empty, index: x => -1);
            Moves = MoveWants.Read(text: string.Empty);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets its name.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets where the body is put: to the right, up, away, and which way it looks in degrees.
        /// </summary>
        public float[] Place { get; private set; }

        /// <summary>
        /// Gets how long it is measured.
        /// </summary>
        public float Seconds { get; private set; }

        /// <summary>
        /// Gets what is pressed.
        /// </summary>
        public ButtonPlan Buttons { get; private set; }

        /// <summary>
        /// Gets what has to be done in it, one bit for each event of the game.
        /// </summary>
        public int Events { get; private set; }

        /// <summary>
        /// Gets what the numbers of the move have to be.
        /// </summary>
        public MoveWants Moves { get; private set; }

        /// <summary>
        /// Gets a value indicating whether what does harm to the body is on.
        /// </summary>
        public bool Danger { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Reads a step from a line: `name | x y z yaw | seconds | buttons | events | moves | danger`. The last four may be empty.
        /// </summary>
        /// <param name="line">The line.</param>
        /// <param name="events">The names of the events of the game, one for each bit.</param>
        /// <param name="index">Gives the number of a button for its name, or -1.</param>
        public static MeasureStep Read(string line, string[] events, Func<string, int> index) {
            string[] parts = Array.ConvertAll(array: line.Split('|'), converter: x => x.Trim());
            if (parts.Length != PARTS || parts[0].Length == 0) {
                throw wrong(line: line, why: $"it has not {PARTS} parts and a name");
            }
            float[] place = readNumbers(line: line, text: parts[1]);
            float[] seconds = readNumbers(line: line, text: parts[2]);
            if (place.Length != 4 || seconds.Length != 1 || seconds[0] <= 0f) {
                throw wrong(line: line, why: "its place is 4 numbers, and its time is one over 0");
            }
            if (parts[6] is not ("" or DANGER)) {
                throw wrong(line: line, why: $"its last part is '{DANGER}' or empty");
            }
            try {
                return new MeasureStep(name: parts[0]) {
                    Place = place, Seconds = seconds[0], Buttons = ButtonPlan.Read(text: parts[3], index: index),
                    Events = readEvents(line: line, text: parts[4], events: events), Moves = MoveWants.Read(text: parts[5]), Danger = parts[6] == DANGER
                };
            } catch (FormatException error) when (!error.Message.Contains(value: line)) {
                throw wrong(line: line, why: error.Message);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Reads numbers with a space between them.
        /// </summary>
        static float[] readNumbers(string line, string text) {
            string[] words = text.Split(' ');
            var numbers = new float[words.Length];
            for (int i = 0; i < words.Length; i++) {
                if (!float.TryParse(s: words[i], style: NumberStyles.Float, provider: CultureInfo.InvariantCulture, result: out numbers[i])) {
                    throw wrong(line: line, why: $"'{words[i]}' is no number");
                }
            }
            return numbers;
        }

        /// <summary>
        /// Reads the names of events, and gives one bit for each.
        /// </summary>
        static int readEvents(string line, string text, string[] events) {
            int bits = 0;
            foreach (string name in text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) {
                int place = Array.IndexOf(array: events, value: name);
                if (place < 0) {
                    throw wrong(line: line, why: $"the game has no event '{name}'");
                }
                bits |= 1 << place;
            }
            return bits;
        }

        /// <summary>
        /// Makes the error for a line that is no step.
        /// </summary>
        static FormatException wrong(string line, string why) {
            return new FormatException(message: $"'{line}' is no step of a measure: {why}");
        }
    }
}
