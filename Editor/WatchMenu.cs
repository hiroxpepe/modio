// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using UnityEditor;
using Modio.Runtime;

namespace Modio.Editor {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The two choices of the mode to watch the NPC in the menu Tools of the editor (docs/modio_spec.md 13.39).
    /// Each has a tick when it is on; the next play uses them.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class WatchMenu {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The paths of the two choices in the menu.</summary>
        const string PLAY_PATH = "Tools/Modio/NPC play", LOG_PATH = "Tools/Modio/NPC log";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        [MenuItem(PLAY_PATH)]
        static void togglePlay() {
            WatchSetting.Play = !WatchSetting.Play;
        }

        [MenuItem(PLAY_PATH, true)]
        static bool tickPlay() {
            Menu.SetChecked(PLAY_PATH, WatchSetting.Play);
            return true;
        }

        [MenuItem(LOG_PATH)]
        static void toggleLog() {
            WatchSetting.Log = !WatchSetting.Log;
        }

        [MenuItem(LOG_PATH, true)]
        static bool tickLog() {
            Menu.SetChecked(LOG_PATH, WatchSetting.Log);
            return true;
        }
    }
}
