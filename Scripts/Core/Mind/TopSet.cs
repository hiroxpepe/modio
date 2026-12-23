// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The keys of the tops that the body has stood on in a run (docs/modio_spec.md 13.41): a fixed array, no garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class TopSet {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many keys the set holds at most.</summary>
        public const int ROOM = 64;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly int[] _keys = new int[ROOM];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many keys are kept.</summary>
        public int Count { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the key is kept.</summary>
        public bool Has(int key) {
            for (int at = 0; at < Count; at++) {
                if (_keys[at] == key) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Keeps the key. A key of 0, a key that is kept already, and a key when the set is full change nothing.</summary>
        public void Set(int key) {
            if (key == 0 || Count == ROOM || Has(key: key)) {
                return;
            }
            _keys[Count++] = key;
        }

        /// <summary>Forgets every key.</summary>
        public void Clear() {
            Count = 0;
        }
    }
}
