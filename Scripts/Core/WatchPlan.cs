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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>True when NPC play is on.</summary>
        readonly bool _play;

        /// <summary>True when NPC log is on.</summary>
        readonly bool _log;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        WatchPlan(bool play, bool log) {
            _play = play;
            _log = log;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when the panels of the way are shown.</summary>
        public bool Panels => _play;

        /// <summary>True when the run has no limit of seconds.</summary>
        public bool NoLimit => _play;

        /// <summary>True when the log is written into the folder of the repository.</summary>
        public bool LogToRepository => _log;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The plan for the two choices.</summary>
        public static WatchPlan Of(bool play, bool log) {
            return new WatchPlan(play: play, log: log);
        }

        /// <summary>The folder of the day of the clock (in ticks of the local time).</summary>
        public static string Folder(long clock) {
            return ROOT + "/" + new System.DateTime(clock).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) + TAIL;
        }
    }
}
