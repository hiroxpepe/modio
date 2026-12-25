// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Modio.TestBed.Editor.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Adds up the memory that was made in play, for each step and for each place of the code, and writes it down.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class MemoryReport {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How many places are written at most.
        /// </summary>
        const int PLACES = 60;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The names of the steps.
        /// </summary>
        readonly string[] _names;

        /// <summary>
        /// How many frames each step has.
        /// </summary>
        readonly int[] _frames;

        /// <summary>
        /// What each frame with memory made, for each step.
        /// </summary>
        readonly Dictionary<int, long>[] _made;

        /// <summary>
        /// What each place made, and how many times, for each step.
        /// </summary>
        readonly Dictionary<(int Step, string Place), (long Bytes, int Times)> _places = new();

        /// <summary>
        /// What was made in the frames in which a button was pressed or let go.
        /// </summary>
        long _pressed;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes a report.
        /// </summary>
        /// <param name="names">The names of the steps.</param>
        public MemoryReport(string[] names) {
            _names = names;
            _frames = new int[names.Length];
            _made = names.Select(x => new Dictionary<int, long>()).ToArray();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Gives the line of the code out of what Unity says of a call: the first of our own, or the first with a file, or the first.
        /// </summary>
        /// <param name="stack">What Unity says, one line for each call, the innermost first.</param>
        public static string PlaceOf(string stack) {
            string[] lines = stack.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string? line = lines.FirstOrDefault(x => x.Contains(".cs:") && (x.Contains(" GameDev.") || x.Contains(" Germio.") || x.Contains(" Modio."))) ?? lines.FirstOrDefault(x => x.Contains(".cs:"));
            if (line == null) {
                return lines.Length > 0 ? lines[0].Trim() : "no place is known";
            }
            int at = line.LastIndexOf(value: '[', startIndex: line.IndexOf(".cs:"));
            return line.Substring(Math.Max(0, at)).Trim();
        }

        /// <summary>
        /// Gives the call of a script that something was made in: the innermost one, or the last name when there is none.
        /// </summary>
        /// <param name="path">The names that the profiler gives, the outermost first.</param>
        public static string ScriptOf(IReadOnlyList<string> path) {
            for (int i = path.Count - 1; i >= 0; i--) {
                if (path[i].Contains("()")) {
                    return path[i];
                }
            }
            return path.Count > 0 ? path[path.Count - 1] : "no place is known";
        }

        /// <summary>
        /// Says if an error came from the editor of Unity itself, with no code of the game in it.
        /// </summary>
        /// <param name="stack">What Unity says, one line for each call.</param>
        public static bool IsOfEditor(string stack) {
            return stack.Contains("UnityEditor.") && !stack.Contains(".cs:");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Takes one frame.
        /// </summary>
        /// <param name="step">The step that it is in.</param>
        public void AddFrame(int step) {
            _frames[step]++;
        }

        /// <summary>
        /// Takes one thing that was made in memory.
        /// </summary>
        /// <param name="step">The step.</param>
        /// <param name="frame">The number of the frame.</param>
        /// <param name="place">The line of the code.</param>
        /// <param name="size">How great it is.</param>
        /// <param name="pressed">If a button was pressed or let go in the frame.</param>
        public void Add(int step, int frame, string place, long size, bool pressed) {
            _pressed += pressed ? size : 0;
            _made[step].TryGetValue(key: frame, value: out long before);
            _made[step][frame] = before + size;
            _places.TryGetValue(key: (step, place), value: out (long Bytes, int Times) all);
            _places[(step, place)] = (all.Bytes + size, all.Times + 1);
        }

        /// <summary>
        /// Writes all down. The first line says if it is good.
        /// </summary>
        /// <param name="missing">What was to be done in a step and was not, or an empty text.</param>
        public string ToText(string missing) {
            long total = _made.Sum(x => x.Values.Sum());
            bool good = total == 0 && missing.Length == 0 && _frames.All(x => x > 0);
            var text = new StringBuilder();
            text.Append($"{(good ? "OK" : "NG")} {total - _pressed} bytes at rest and {_pressed} with a press, in {_frames.Sum()} frames\n");
            if (missing.Length > 0) {
                text.Append($"\nnot done:\n{missing}\n");
            }
            text.Append("\nstep\tframes\tframes with memory\tmost bytes in one\tall bytes\n");
            for (int i = 0; i < _names.Length; i++) {
                text.Append($"{_names[i]}\t{_frames[i]}\t{_made[i].Count}\t{_made[i].Values.DefaultIfEmpty(0).Max()}\t{_made[i].Values.Sum()}\n");
            }
            text.Append("\nbytes\ttimes\tstep\tplace\n");
            foreach (KeyValuePair<(int Step, string Place), (long Bytes, int Times)> one in _places.OrderByDescending(x => x.Value.Bytes).Take(PLACES)) {
                text.Append($"{one.Value.Bytes}\t{one.Value.Times}\t{_names[one.Key.Step]}\t{one.Key.Place}\n");
            }
            return text.ToString();
        }
    }
}
