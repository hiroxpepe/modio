// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Globalization;
using System.Text;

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
        /// What stands before the name of an event that is not to be done.
        /// </summary>
        const char NOT = '!';

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes a step. Read does this.
        /// </summary>
        MeasureStep(string name) {
            Name = name;
            Start = string.Empty;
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
        /// Gets what is not to be done in it, one bit for each event of the game.
        /// </summary>
        public int NotWanted { get; private set; }

        /// <summary>
        /// Gets what the numbers of the move have to be.
        /// </summary>
        public MoveWants Moves { get; private set; }

        /// <summary>
        /// Gets the word for the state in which the level begins. It is empty for the level as it is, with nothing that does harm to the body.
        /// </summary>
        public string Start { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Reads a step from a line: `name | x y z yaw | seconds | buttons | events | moves | start`. The last four may be empty.
        /// </summary>
        /// <param name="line">The line.</param>
        /// <param name="events">The names of the events of the game, one for each bit.</param>
        /// <param name="starts">The words that the game knows for a state in which the level begins.</param>
        /// <param name="index">Gives the number of a button for its name, or -1.</param>
        public static MeasureStep Read(string line, string[] events, string[] starts, Func<string, int> index) {
            string[] parts = Array.ConvertAll(array: line.Split('|'), converter: x => x.Trim());
            if (parts.Length != PARTS || parts[0].Length == 0) {
                throw wrong(line: line, why: $"it has not {PARTS} parts and a name");
            }
            float[] place = readNumbers(line: line, text: parts[1]);
            float[] seconds = readNumbers(line: line, text: parts[2]);
            if (place.Length != 4 || seconds.Length != 1 || seconds[0] <= 0f) {
                throw wrong(line: line, why: "its place is 4 numbers, and its time is one over 0");
            }
            if (parts[6].Length > 0 && Array.IndexOf(array: starts, value: parts[6]) < 0) {
                throw wrong(line: line, why: $"the game does not know the start '{parts[6]}'");
            }
            int wanted = readEvents(line: line, text: parts[4], events: events, wanted: true);
            int not_wanted = readEvents(line: line, text: parts[4], events: events, wanted: false);
            if ((wanted & not_wanted) != 0) {
                throw wrong(line: line, why: "one event is to be done and not to be done");
            }
            try {
                return new MeasureStep(name: parts[0]) {
                    Place = place, Seconds = seconds[0], Buttons = ButtonPlan.Read(text: parts[3], index: index),
                    Events = wanted, NotWanted = not_wanted, Moves = MoveWants.Read(text: parts[5]), Start = parts[6]
                };
            } catch (FormatException error) when (!error.Message.Contains(value: line)) {
                throw wrong(line: line, why: error.Message);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Says what was to be done and was not, and what was done and was not to be. It is empty when all is right.
        /// </summary>
        /// <param name="done">What was done, one bit for each event.</param>
        /// <param name="events">The names of the events.</param>
        public string Misses(int done, string[] events) {
            var text = new StringBuilder();
            for (int i = 0; i < events.Length; i++) {
                if ((Events & ~done & 1 << i) != 0) {
                    text.Append(value: "no ").Append(value: events[i]).Append(value: ' ');
                }
            }
            for (int i = 0; i < events.Length; i++) {
                if ((NotWanted & done & 1 << i) != 0) {
                    text.Append(value: events[i]).Append(value: " was not to be ");
                }
            }
            return text.ToString();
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
        /// Reads the names of events, and gives one bit for each of those that are to be done, or of those that are not to be.
        /// </summary>
        static int readEvents(string line, string text, string[] events, bool wanted) {
            int bits = 0;
            foreach (string name in text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) {
                int place = Array.IndexOf(array: events, value: name.TrimStart(trimChar: NOT));
                if (place < 0) {
                    throw wrong(line: line, why: $"the game has no event '{name}'");
                }
                bits |= name[0] != NOT == wanted ? 1 << place : 0;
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
