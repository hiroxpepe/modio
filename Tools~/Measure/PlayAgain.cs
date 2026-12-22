// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using Modio.Core.Route;
using Modio.Tests.Core;

namespace Modio.Measure {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>The gap between the body of the desk and the body on the PC, over the windows of one kind.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public struct PlayGap {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Fields

        /// <summary>How many windows were measured, and the frame of the greatest gap across the ground.</summary>
        public int Windows, MostAt;

        /// <summary>The mean and the greatest gap across the ground, and of the height, at the end of a window (m).</summary>
        public float AcrossMean, AcrossMost, HeightMean, HeightMost;
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Puts the body of the desk at a state of a run on the PC, gives it the buttons and the frame times of the log, and
    /// measures the gap at the end of each window. A window starts on the ground and never goes over a lost frame.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class PlayAgain {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most seconds of one jump.</summary>
        const float JUMP_MOST = 3f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The frames of the run.</summary>
        readonly PlayFrame[] _frames;

        /// <summary>The time kept for the next force step at each frame, as it adds up from the first frame.</summary>
        readonly float[] _kept;

        /// <summary>The one body that is put again for each window.</summary>
        readonly DeskHuman _body;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the measure of a run over the boxes of its level.</summary>
        public PlayAgain(float[,] boxes, PlayFrame[] frames) {
            _frames = frames;
            _kept = new float[frames.Length];
            for (int at = 1; at < frames.Length; at++) {
                float kept = _kept[at - 1] + frames[at].Time;
                while (kept >= DeskHuman.FORCE_STEP) {
                    kept -= DeskHuman.FORCE_STEP;
                }
                _kept[at] = kept;
            }
            _body = new DeskHuman(boxes: boxes, x: 0f, y: 0f, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Windows of a time, one after the other; with 0 seconds each window is one frame. The body acts on the buttons
        /// given the number of frames "late" before. No garbage.
        /// </summary>
        public PlayGap Timed(float seconds, int late) {
            var gap = new PlayGap();
            int at = 0;
            while (at + 1 < _frames.Length) {
                if (!_frames[at].Grounded || !follows(at: at)) {
                    at++;
                    continue;
                }
                put(at: at, late: late);
                int end = at;
                float time = 0f;
                do {
                    time += step(at: end, late: late);
                    end++;
                } while (time < seconds && follows(at: end));
                if (time < seconds) {
                    at++;
                    continue;
                }
                add(gap: ref gap, at: end);
                at = end;
            }
            return close(gap: gap);
        }

        /// <summary>One window for each jump, from the press on the ground to the ground again. No garbage.</summary>
        public PlayGap Jumps(int late) {
            var gap = new PlayGap();
            int at = 0;
            while (at + 1 < _frames.Length) {
                int end = jump(at: at, late: late, into: null, count: out _, down: out bool down);
                if (down) {
                    add(gap: ref gap, at: end);
                }
                at = end > at ? end : at + 1;
            }
            return close(gap: gap);
        }

        /// <summary>
        /// The body of the desk at each frame of the jump whose window ends at a frame of the game, from the press on.
        /// Gives how many were written, as many as fit. No garbage.
        /// </summary>
        public int Track(int frame, int late, PlayStep[] into) {
            int at = 0;
            while (at + 1 < _frames.Length) {
                int end = jump(at: at, late: late, into: null, count: out _, down: out bool down);
                if (down && _frames[end].Number == frame) {
                    jump(at: at, late: late, into: into, count: out int count, down: out _);
                    return count;
                }
                at = end > at ? end : at + 1;
            }
            return 0;
        }

        /// <summary>One window from the first frame on the ground to the end, or to the first lost frame. No garbage.</summary>
        public PlayGap Whole(int late) {
            var gap = new PlayGap();
            int at = 0;
            while (at + 1 < _frames.Length && (!_frames[at].Grounded || !follows(at: at))) {
                at++;
            }
            if (at + 1 >= _frames.Length) {
                return gap;
            }
            put(at: at, late: late);
            int end = at;
            while (follows(at: end)) {
                step(at: end, late: late);
                end++;
            }
            add(gap: ref gap, at: end);
            return close(gap: gap);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Makes the means from the sums.
        static PlayGap close(PlayGap gap) {
            if (gap.Windows > 0) {
                gap.AcrossMean /= gap.Windows;
                gap.HeightMean /= gap.Windows;
            }
            return gap;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // True when there is a next frame and no frame is lost between.
        bool follows(int at) {
            return at + 1 < _frames.Length && _frames[at + 1].Number == _frames[at].Number + 1;
        }

        // The buttons of a frame; none before the start of the log.
        WalkButtons given(int at) {
            return at < 0 ? WalkButtons.None : _frames[at].Given;
        }

        // The jump that starts at a frame: gives the last frame it came to, or the start when no jump starts there.
        // With an array, the state of the body at each frame is written into it, as many as fit.
        int jump(int at, int late, PlayStep[]? into, out int count, out bool down) {
            count = 0;
            down = false;
            bool press = (given(at: at - late) & WalkButtons.Jump) != 0 && (given(at: at - late - 1) & WalkButtons.Jump) == 0;
            if (!_frames[at].Grounded || !press) {
                return at;
            }
            put(at: at, late: late);
            keep(at: at, into: into, count: ref count);
            int end = at;
            float time = 0f;
            bool air = false;
            while (!down && time < JUMP_MOST && follows(at: end)) {
                time += step(at: end, late: late);
                end++;
                keep(at: end, into: into, count: ref count);
                air |= !_frames[end].Grounded;
                down = air && _frames[end].Grounded;
            }
            return end;
        }

        // Writes the state of the body at a frame, when there is room.
        void keep(int at, PlayStep[]? into, ref int count) {
            if (into == null || count >= into.Length) {
                return;
            }
            into[count++] = new PlayStep { At = at, X = _body.X, Y = _body.Y, Z = _body.Z, SpeedAcross = _body.SpeedAcross, SpeedUp = _body.SpeedUp, SpeedAhead = _body.SpeedAhead, Heading = _body.Heading, Grounded = _body.Grounded };
        }

        // Puts the body at the state of a frame.
        void put(int at, int late) {
            PlayFrame frame = _frames[at];
            _body.Put(x: frame.X, y: frame.Y, z: frame.Z, heading: frame.Heading, speed_x: frame.SpeedAcross, speed_y: frame.SpeedUp, speed_z: frame.SpeedAhead, grounded: frame.Grounded, before: given(at: at - late - 1), kept: _kept[at]);
        }

        // Moves the body from one frame to the next, and gives the seconds of it.
        float step(int at, int late) {
            float time = _frames[at + 1].Time;
            _body.Step(held: given(at: at - late), time: time);
            return time;
        }

        // Adds the gap of the end of a window.
        void add(ref PlayGap gap, int at) {
            PlayFrame frame = _frames[at];
            float x = _body.X - frame.X, z = _body.Z - frame.Z;
            float across = (float)Math.Sqrt((x * x) + (z * z)), height = Math.Abs(_body.Y - frame.Y);
            if (gap.Windows == 0 || across > gap.AcrossMost) {
                gap.AcrossMost = across;
                gap.MostAt = frame.Number;
            }
            gap.HeightMost = Math.Max(gap.HeightMost, height);
            gap.AcrossMean += across;
            gap.HeightMean += height;
            gap.Windows++;
        }
    }
}
