// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The note of a guide: what it did at the last call, written with no string made after the start (a whole
    /// number is put digit by digit).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Note {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room of a note.</summary>
        const int ROOM = 256;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly System.Text.StringBuilder _text = new System.Text.StringBuilder(ROOM);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How long the note is.</summary>
        public int Length => _text.Length;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Makes the note empty.</summary>
        public void Clear() {
            _text.Clear();
        }

        /// <summary>Writes a text at the end of the note.</summary>
        public void Write(string text) {
            _text.Append(text);
        }

        /// <summary>Writes a letter at the end of the note.</summary>
        public void Write(char letter) {
            _text.Append(letter);
        }

        /// <summary>Puts a whole number in the note, with no string made.</summary>
        public void Put(long value) {
            long rest = value;
            if (rest < 0) {
                _text.Append('-');
                rest = -rest;
            }
            long place = 1;
            while (rest / place >= 10) {
                place *= 10;
            }
            while (place > 0) {
                _text.Append((char)('0' + (int)((rest / place) % 10)));
                place /= 10;
            }
        }

        /// <summary>The text of the note.</summary>
        public override string ToString() {
            return _text.ToString();
        }
    }
}
