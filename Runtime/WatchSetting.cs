// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_EDITOR
using UnityEditor;
using Modio.Core;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The two choices of the mode to watch the NPC (docs/modio_spec.md 13.39), kept in the preferences of the editor.
    /// For the editor only; a build does not have this part. The menu is in the folder Editor.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class WatchSetting {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The names of the two choices in the preferences.</summary>
        const string PLAY_KEY = "Modio.Watch.Play", LOG_KEY = "Modio.Watch.Log";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The limit of seconds that a play had before NPC play took it away; valid when <see cref="_limit_kept"/> is true.</summary>
        static float _limit_before;

        /// <summary>True when the limit of seconds was taken away and is to be put back.</summary>
        static bool _limit_kept;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Properties [noun, adjective]

        /// <summary>True when NPC play is on.</summary>
        public static bool Play {
            get => EditorPrefs.GetBool(PLAY_KEY, false);
            set => EditorPrefs.SetBool(PLAY_KEY, value);
        }

        /// <summary>True when NPC log is on.</summary>
        public static bool Log {
            get => EditorPrefs.GetBool(LOG_KEY, false);
            set => EditorPrefs.SetBool(LOG_KEY, value);
        }

        /// <summary>What the two choices give now.</summary>
        public static WatchPlan Plan => WatchPlan.Of(play: Play, log: Log);

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// At the start of a play: with NPC play on the limit of seconds is taken away; with it off the limit that was there before is put back.
        /// </summary>
        public static void Begin() {
            if (Plan.NoLimit) {
                if (!_limit_kept) {
                    _limit_before = RunMark.Limit;
                    _limit_kept = true;
                }
                RunMark.Limit = 0f;
            } else if (_limit_kept) {
                RunMark.Limit = _limit_before;
                _limit_kept = false;
            }
        }

        /// <summary>
        /// The folder where the log of this run is written: the folder of the day in the repository of the package when NPC log is on,
        /// and the folder of the project that is given when it is off. The folder is made.
        /// </summary>
        public static string LogFolder(string project_folder) {
            string folder = project_folder;
            if (Plan.LogToRepository) {
                UnityEditor.PackageManager.PackageInfo? package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(WatchSetting).Assembly);
                if (package != null && !string.IsNullOrEmpty(package.resolvedPath)) {
                    folder = System.IO.Path.Combine(package.resolvedPath, WatchPlan.Folder(clock: System.DateTime.Now.Ticks));
                }
            }
            System.IO.Directory.CreateDirectory(folder);
            return folder;
        }
    }
}
#endif
