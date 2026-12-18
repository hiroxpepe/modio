// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The one log of a whole play (docs/npc_log_spec.md 14; TASK-124): it lives from the start of the play to its end,
    /// so an NPC that is made again (after a fall, say) goes on in the same log. No Unity.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class MoveLogs {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The log of this play; null before the first call.</summary>
        static MoveLog? _log;

        /// <summary>The file name of this play.</summary>
        static string _name = "";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Properties [noun, adjective]

        /// <summary>The name of the file of this play; empty when no log was taken.</summary>
        public static string FileName => _name;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The log of this play. The first call makes it, with the file name from the clock (in ticks); the next calls give the same log.</summary>
        public static MoveLog Take(long clock) {
            if (_log == null) {
                _log = new MoveLog();
                _name = "modio_move_" + new System.DateTime(clock, System.DateTimeKind.Utc).ToString("yyyyMMdd_HHmmss", System.Globalization.CultureInfo.InvariantCulture) + ".log";
            }
            return _log;
        }

        /// <summary>Forgets the log, at the start of a play.</summary>
        public static void Forget() {
            _log = null;
            _name = "";
        }
    }
}
