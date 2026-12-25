// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the two choices of the editor give to a play that watches the NPC (docs/modio_spec.md 13.39). No Unity.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct WatchPlan {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The folder of the repository that holds the logs of the days of watching.</summary>
        public const string ROOT = "Measures~";

        /// <summary>The end of the name of the folder of a day.</summary>
        public const string TAIL = "_watch";

        /// <summary>The seconds that a clear waits for the scene to change.</summary>
        public const float WAIT = 5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>True when this play is a watch run: NPC play is on and the NPC part was not there before.</summary>
        readonly bool _watch;

        /// <summary>True when NPC log is on.</summary>
        readonly bool _log;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        WatchPlan(bool watch, bool log) {
            _watch = watch;
            _log = log;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Properties [noun, adjective]

        /// <summary>The plan that changes nothing: no watch run, no panels, a limit as it is, the log where it was.</summary>
        public static WatchPlan None => default;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when this play is a watch run (the mode puts the NPC part on, and takes it off at the end).</summary>
        public bool Watch => _watch;

        /// <summary>True when the panels of the way are shown.</summary>
        public bool Panels => _watch;

        /// <summary>True when the run has no limit of seconds.</summary>
        public bool NoLimit => _watch;

        /// <summary>True when the log is written into the folder of the repository.</summary>
        public bool LogToRepository => _watch && _log;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The plan for the two choices, for whether the NPC part was on the body before the play, and for whether the test bed plays the game.</summary>
        public static WatchPlan Of(bool play, bool log, bool present, bool measured) {
            return new WatchPlan(watch: play && !present && !measured, log: log);
        }

        /// <summary>
        /// True when a watch run is to end: the tick of NPC play is off, or the NPC part is gone, or the run has ended. A clear (end 1) waits until
        /// the scene changes (the NPC part is gone), and at most <see cref="WAIT"/> seconds, so that the NPC presses Start by itself.
        /// </summary>
        public static bool Over(bool ended, int end, bool play, bool part_gone, float waited) {
            if (!play || part_gone) {
                return true;
            }
            if (!ended) {
                return false;
            }
            return end != 1 || waited >= WAIT;
        }

        /// <summary>The folder of the day of the clock (in ticks of the local time).</summary>
        public static string Folder(long clock) {
            return ROOT + "/" + new System.DateTime(clock).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + TAIL;
        }
    }
}
