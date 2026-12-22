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
        /// <summary>
        /// The frames of the jump whose window ends at a frame of the game: for each, the body of the PC, the body of the
        /// desk, the gap across and of the height, and the buttons given.
        /// </summary>
        public static string Track(string[] lines, int frame, int late) {
            PlayFrame[] frames = PlayLog.Frames(lines: lines);
            var play = new PlayAgain(boxes: RunLog.Boxes(lines: lines), frames: frames);
            var into = new PlayStep[frames.Length];
            int count = play.Track(frame: frame, late: late, into: into);
            var text = new System.Text.StringBuilder();
            for (int n = 0; n < count; n++) {
                PlayStep desk = into[n];
                PlayFrame real = frames[desk.At];
                float x = desk.X - real.X, z = desk.Z - real.Z;
                float across = (float)Math.Sqrt((x * x) + (z * z));
                text.Append(FormattableString.Invariant($"f{real.Number} dt={real.Time:F4} across={across:F3} height={desk.Y - real.Y:F3}"));
                text.Append(FormattableString.Invariant($" pc p={real.X:F3},{real.Y:F3},{real.Z:F3} v={real.SpeedAcross:F3},{real.SpeedUp:F3},{real.SpeedAhead:F3} h={real.Heading:F3} g={(real.Grounded ? 1 : 0)}"));
                text.Append(FormattableString.Invariant($" desk p={desk.X:F3},{desk.Y:F3},{desk.Z:F3} v={desk.SpeedAcross:F3},{desk.SpeedUp:F3},{desk.SpeedAhead:F3} h={desk.Heading:F3} g={(desk.Grounded ? 1 : 0)}"));
                text.Append(FormattableString.Invariant($" b={real.Given}\n"));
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
