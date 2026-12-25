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

        /// <summary>The name under which the editor knows that the test bed plays.</summary>
        const string MEASURE_KEY = "Modio.TestBed.Measure";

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

        /// <summary>True while the test bed plays the game: no NPC is put on the body then. It stays when the code is read again, and is gone when the editor is closed.</summary>
        public static bool Measured {
            get => SessionState.GetBool(MEASURE_KEY, false);
            set => SessionState.SetBool(MEASURE_KEY, value);
        }

        /// <summary>What the choices gave at the start of this play (nothing changes before the first play, and for a tool run).</summary>
        public static WatchPlan Run { get; private set; } = WatchPlan.None;

        /// <summary>True when the watch run was ended by the tick of NPC play being taken off; the log tells it (13.39.11).</summary>
        public static bool TickOff { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// At the start of a play, after the scene is loaded: the plan of this play from the two choices and from whether the NPC part was on the body before
        /// (docs/modio_spec.md 13.39.4). It is kept in <see cref="Run"/> until the next play.
        /// </summary>
        public static WatchPlan Decide(bool present) {
            TickOff = false;
            Run = WatchPlan.Of(play: Play, log: Log, present: present, measured: Measured);
            return Run;
        }

        /// <summary>The start of a play with no NPC part to put on (no body found): nothing is changed.</summary>
        public static void Clear() {
            TickOff = false;
            Run = WatchPlan.None;
        }

        /// <summary>The folder of the repository of modio (found from the package of the code), or null when it is not found.</summary>
        public static string? RepositoryFolder() {
            UnityEditor.PackageManager.PackageInfo? package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(WatchSetting).Assembly);
            return package != null && !string.IsNullOrEmpty(package.resolvedPath) ? package.resolvedPath : null;
        }

        /// <summary>
        /// The folder where the log of this run is written: the folder of the day in the repository of the package when NPC log is on,
        /// and the folder of the project that is given when it is off. The folder is made.
        /// </summary>
        public static string LogFolder(string project_folder) {
            string folder = project_folder;
            if (Run.LogToRepository) {
                string? repository = RepositoryFolder();
                if (repository != null) {
                    folder = System.IO.Path.Combine(repository, WatchPlan.Folder(clock: System.DateTime.Now.Ticks));
                } else {
                    UnityEngine.Debug.LogWarning("[Modio Watch] The folder of the repository is not found; the log goes to the folder of the project.");
                }
            }
            System.IO.Directory.CreateDirectory(folder);
            return folder;
        }
    }
}
#endif
