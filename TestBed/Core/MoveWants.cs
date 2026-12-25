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
    /// What the numbers of a move have to be. It is written as `rise 1.72-1.82, speed 3.2-5.05`: a number, the least and the most.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class MoveWants {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// Each number with its least and its most.
        /// </summary>
        readonly (MoveKind Kind, float Least, float Most)[] _parts;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes the wants.
        /// </summary>
        /// <param name="parts">Each number with its least and its most.</param>
        MoveWants((MoveKind Kind, float Least, float Most)[] parts) {
            _parts = parts;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets how many numbers are asked for.
        /// </summary>
        public int Length { get => _parts.Length; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Reads the wants.
        /// </summary>
        /// <param name="text">The wants as they are written.</param>
        public static MoveWants Read(string text) {
            string[] all = text.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var parts = new (MoveKind Kind, float Least, float Most)[all.Length];
            for (int i = 0; i < all.Length; i++) {
                string one = all[i].Trim();
                string[] words = one.Split(' ');
                string[] sides = words.Length == 2 ? words[1].Split('-') : Array.Empty<string>();
                bool known = Enum.TryParse(value: words[0], ignoreCase: true, result: out MoveKind kind) && Enum.IsDefined(enumType: typeof(MoveKind), value: kind);
                if (!known || sides.Length != 2 || !readNumber(text: sides[0], number: out float least) || !readNumber(text: sides[1], number: out float most) || most < least) {
                    throw new FormatException(message: $"'{one}' is no want of a move");
                }
                parts[i] = (kind, least, most);
            }
            return new MoveWants(parts: parts);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Says which numbers are not as they have to be. It is an empty text when all are.
        /// </summary>
        /// <param name="facts">What the body did.</param>
        public string Misses(MoveFacts facts) {
            var text = new StringBuilder();
            foreach ((MoveKind kind, float least, float most) in _parts) {
                float number = facts.Of(kind: kind);
                if (number < least || number > most) {
                    text.Append(value: text.Length > 0 ? ", " : string.Empty);
                    text.Append(value: FormattableString.Invariant(formattable: $"{kind.ToString().ToLowerInvariant()} {number:0.00} and not {least:0.00}-{most:0.00}"));
                }
            }
            return text.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Reads a number.
        /// </summary>
        static bool readNumber(string text, out float number) {
            return float.TryParse(s: text, style: NumberStyles.Float, provider: CultureInfo.InvariantCulture, result: out number);
        }
    }
}
