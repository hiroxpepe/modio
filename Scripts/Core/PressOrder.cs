// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One press of the Start button in a scene (TASK-067, §11.7).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct Press {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Fields

        /// <summary>The scene where the press is made.</summary>
        public readonly string Scene;

        /// <summary>The signal the press sends.</summary>
        public readonly string Signal;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes one press.</summary>
        public Press(string scene, string signal) {
            Scene = scene;
            Signal = signal;
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The order of the Start presses from Title to Ending (TASK-067, §11.7).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PressOrder {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the 5 Start presses in order, as germio.json has them (TASK-067).</summary>
        public static IReadOnlyList<Press> Plan() {
            return new List<Press> {
                new Press(scene: "title", signal: "signal_btn_start_pressed"),
                new Press(scene: "level_1", signal: "signal_btn_start_pressed"),
                new Press(scene: "level_2", signal: "signal_btn_start_pressed"),
                new Press(scene: "level_3", signal: "signal_btn_start_pressed"),
                new Press(scene: "ending", signal: "signal_btn_start_pressed"),
            };
        }
    }
}
