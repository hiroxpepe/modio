// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The lines of the report of one log: for the buttons of the same frame and of one frame before, the gap of one
    /// frame, of half a second, of a jump and of the whole run.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PlayReport {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Gives the report of one log.</summary>
        public static string Text(string name, string[] lines) {
            var play = new PlayAgain(boxes: RunLog.Boxes(lines: lines), frames: PlayLog.Frames(lines: lines));
            var text = new System.Text.StringBuilder();
            for (int late = 0; late <= 1; late++) {
                text.Append(line(name: name, late: late, kind: "frame", gap: play.Timed(seconds: 0f, late: late)));
                text.Append(line(name: name, late: late, kind: "half", gap: play.Timed(seconds: 0.5f, late: late)));
                text.Append(line(name: name, late: late, kind: "jump", gap: play.Jumps(late: late)));
                text.Append(line(name: name, late: late, kind: "whole", gap: play.Whole(late: late)));
            }
            return text.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>One line: the name, late, the kind, the windows, the gaps and the frame of the greatest.</summary>
        static string line(string name, int late, string kind, PlayGap gap) {
            return FormattableString.Invariant($"{name} late={late} {kind} windows={gap.Windows} across={gap.AcrossMean:F3}/{gap.AcrossMost:F3} height={gap.HeightMean:F3}/{gap.HeightMost:F3} at={gap.MostAt}\n");
        }
    }
}
