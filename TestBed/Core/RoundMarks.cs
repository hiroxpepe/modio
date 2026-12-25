// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.TestBed.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Whether each step was good, in each round. A step that is good in one round and not in another says that the game or the measure goes by chance.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class RoundMarks {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The names of the steps.
        /// </summary>
        readonly string[] _names;

        /// <summary>
        /// How many rounds each step was good in.
        /// </summary>
        readonly int[] _good;

        /// <summary>
        /// How many rounds each step was played in.
        /// </summary>
        readonly int[] _played;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes an empty list.
        /// </summary>
        /// <param name="names">The names of the steps.</param>
        public RoundMarks(string[] names) {
            _names = names;
            _good = new int[names.Length];
            _played = new int[names.Length];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Takes one step of one round.
        /// </summary>
        /// <param name="step">The number of the step.</param>
        /// <param name="good">If it was good.</param>
        public void Add(int step, bool good) {
            _played[step]++;
            _good[step] += good ? 1 : 0;
        }

        /// <summary>
        /// Gives the names of the steps that were not the same in all rounds.
        /// </summary>
        public List<string> Changed() {
            var names = new List<string>();
            for (int i = 0; i < _names.Length; i++) {
                if (_good[i] > 0 && _good[i] < _played[i]) {
                    names.Add(item: $"{_names[i]} {_good[i]} of {_played[i]}");
                }
            }
            return names;
        }

        /// <summary>
        /// Gives how many steps were good in all rounds.
        /// </summary>
        public int Good() {
            int number = 0;
            for (int i = 0; i < _names.Length; i++) {
                number += _played[i] > 0 && _good[i] == _played[i] ? 1 : 0;
            }
            return number;
        }
    }
}
