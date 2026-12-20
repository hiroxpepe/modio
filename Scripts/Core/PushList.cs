// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The new logs that the push window lists (docs/modio_spec.md 13.39.12), read from the lines of the short status of the repository. No Unity.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PushList {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The folder of the repository that holds the logs; a path starts with it.</summary>
        public const string ROOT = "Measures~/";

        /// <summary>The first text of the message of the commit. The hook of the repository has the last word on it.</summary>
        public const string MESSAGE = "chore: Add the new move logs of a watch run on the levels";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The paths of the new files under the folder of the logs, from the lines of the short status (not tracked yet, or added), with no meta file, in the order of the lines.</summary>
        public static List<string> Of(string status) {
            var paths = new List<string>();
            int start = 0;
            while (start < status.Length) {
                int stop = status.IndexOf('\n', start);
                if (stop < 0) {
                    stop = status.Length;
                }
                string? path = pathOf(line: status.Substring(start, stop - start).TrimEnd('\r'));
                if (path != null) {
                    paths.Add(path);
                }
                start = stop + 1;
            }
            return paths;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The path of a line of the short status when the line is a new file under the folder of the logs; null when not.
        static string? pathOf(string line) {
            if (line.Length < 4 || line[2] != ' ') {
                return null;
            }
            bool fresh = (line[0] == '?' && line[1] == '?') || (line[0] == 'A' && line[1] == ' ');
            if (!fresh) {
                return null;
            }
            string path = line.Substring(3);
            if (path.Length >= 2 && path[0] == '"' && path[path.Length - 1] == '"') {
                path = path.Substring(1, path.Length - 2);
            }
            bool wanted = path.StartsWith(ROOT, System.StringComparison.Ordinal)
                && !path.EndsWith("/", System.StringComparison.Ordinal)
                && !path.EndsWith(".meta", System.StringComparison.Ordinal);
            return wanted ? path : null;
        }
    }
}
