// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The tool that measures the runs of the NPC from the move logs. Use: Measure --level Level_1 a.log b.log c.log --level Level_2 d.log e.log, or Measure --play a.log b.log, or Measure --track <frame> <late> a.log
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Program {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Reads the logs of each level and writes the report of each level.</summary>
        public static int Main(string[] words) {
            if (words.Length > 1 && words[0] == "--play") {
                for (int at = 1; at < words.Length; at++) {
                    Console.Write(PlayReport.Text(name: Path.GetFileName(words[at]), lines: File.ReadAllLines(words[at])));
                }
                return 0;
            }
            if (words.Length == 4 && words[0] == "--track") {
                Console.Write(PlayReport.Track(lines: File.ReadAllLines(words[3]), frame: int.Parse(words[1], CultureInfo.InvariantCulture), late: int.Parse(words[2], CultureInfo.InvariantCulture)));
                return 0;
            }
            var levels = new List<LevelRuns>();
            LevelRuns? level = null;
            for (int at = 0; at < words.Length; at++) {
                if (words[at] == "--level" && at + 1 < words.Length) {
                    level = new LevelRuns(name: words[++at]);
                    levels.Add(level);
                } else if (level != null) {
                    level.Add(lines: File.ReadAllLines(words[at]));
                } else {
                    Console.Error.WriteLine("Use: Measure --level <name> <log> <log> ... --level <name> <log> ...");
                    return 1;
                }
            }
            foreach (LevelRuns each in levels) {
                Console.Write(each.Report());
            }
            return levels.Count == 0 ? 1 : 0;
        }
    }
}
