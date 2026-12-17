// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The log of the moves of the body, to see why it turns in jerks (docs/modio_spec.md 13.17; TASK-118).
    /// One line for every fifth frame; and, when the heading changes by 20 degrees or more in one frame, the three frames before it,
    /// that frame, and the three frames after it. No Unity, and no garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class MoveLog {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room of the text: seven lines of about 150 letters, so that it never grows.</summary>
        const int ROOM = 2048;

        /// <summary>The start of every line.</summary>
        const string MARK = "[Modio Move] ";

        /// <summary>The numbers kept for a frame: place (3), heading, change, speed, goal (2), far, off.</summary>
        const int NUMBERS = 10;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A line is made for every this many frames.</summary>
        public const int EVERY = 5;

        /// <summary>A change of the heading in one frame of this many degrees or more is a turn.</summary>
        public const float TURN_LIMIT = 20f;

        /// <summary>How many frames before and after a turn are made as lines.</summary>
        public const int AROUND = 3;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The text of the lines of the last frame.</summary>
        readonly System.Text.StringBuilder _text = new System.Text.StringBuilder(ROOM);

        /// <summary>The times of the last frames and of this one, in a ring.</summary>
        readonly double[] _times = new double[AROUND + 1];

        /// <summary>The numbers of those frames: NUMBERS for each.</summary>
        readonly float[] _numbers = new float[(AROUND + 1) * NUMBERS];

        /// <summary>The buttons of those frames.</summary>
        readonly WalkButtons[] _buttons = new WalkButtons[AROUND + 1];

        /// <summary>True for a frame that was on the ground.</summary>
        readonly bool[] _grounded = new bool[AROUND + 1];

        /// <summary>True for a place of the ring that holds a frame.</summary>
        readonly bool[] _held = new bool[AROUND + 1];

        /// <summary>True for a frame that was made as a line already.</summary>
        readonly bool[] _made = new bool[AROUND + 1];

        /// <summary>The place in the ring of this frame.</summary>
        int _at;

        /// <summary>How many frames were taken.</summary>
        int _frames;

        /// <summary>How many frames after a turn are still to be made as lines.</summary>
        int _after;

        /// <summary>The heading of the last frame.</summary>
        float _last_heading;

        /// <summary>True when there was a last frame.</summary>
        bool _have;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How long the text of the lines of the last frame is.</summary>
        public int Length => _text.Length;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes one frame: makes the lines of it, if there are any.</summary>
        public void Next(double time, float x, float y, float z, float heading, float speed, bool grounded, WalkButtons buttons, float goal_x, float goal_z, float far, float off) {
            _text.Clear();
            float change = _have ? wrap(value: heading - _last_heading) : 0f;
            _frames++;
            _at = (_at + 1) % (AROUND + 1);
            int to = _at * NUMBERS;
            _times[_at] = time;
            _numbers[to] = x;
            _numbers[to + 1] = y;
            _numbers[to + 2] = z;
            _numbers[to + 3] = heading;
            _numbers[to + 4] = change;
            _numbers[to + 5] = speed;
            _numbers[to + 6] = goal_x;
            _numbers[to + 7] = goal_z;
            _numbers[to + 8] = far;
            _numbers[to + 9] = off;
            _buttons[_at] = buttons;
            _grounded[_at] = grounded;
            _held[_at] = true;
            _made[_at] = false;
            if (System.Math.Abs(change) >= TURN_LIMIT) {
                if (_after == 0) {
                    putBefore();
                }
                put(at: _at, tag: "turn");
                _after = AROUND;
            } else if (_after > 0) {
                put(at: _at, tag: "after");
                _after--;
            } else if (_frames % EVERY == 0) {
                put(at: _at, tag: "tick");
            }
            _last_heading = heading;
            _have = true;
        }

        /// <summary>The text of the lines of the last frame, with a new line between them.</summary>
        public override string ToString() {
            return _text.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The change from one heading to another, in degrees, the short way round: from -180 to 180.
        static float wrap(float value) {
            float change = value % 360f;
            if (change > 180f) {
                change -= 360f;
            }
            if (change < -180f) {
                change += 360f;
            }
            return change;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Makes the frames before a turn that were not made yet, the oldest first.
        void putBefore() {
            for (int step = 1; step <= AROUND; step++) {
                int at = (_at + step) % (AROUND + 1);
                if (_held[at] && !_made[at]) {
                    put(at: at, tag: "before");
                }
            }
        }

        // Makes the line of a frame.
        void put(int at, string tag) {
            int from = at * NUMBERS;
            _made[at] = true;
            if (_text.Length > 0) {
                _text.Append('\n');
            }
            _text.Append(MARK).Append(tag);
            _text.Append(" t="); putNumber(value: _times[at]);
            _text.Append(" p=("); putNumber(value: _numbers[from]); _text.Append(','); putNumber(value: _numbers[from + 1]); _text.Append(','); putNumber(value: _numbers[from + 2]);
            _text.Append(") h="); putNumber(value: _numbers[from + 3]);
            _text.Append(" dh="); putNumber(value: _numbers[from + 4]);
            _text.Append(" v="); putNumber(value: _numbers[from + 5]);
            _text.Append(" g=").Append(_grounded[at] ? '1' : '0');
            _text.Append(" b="); putButtons(buttons: _buttons[at]);
            _text.Append(" goal=("); putNumber(value: _numbers[from + 6]); _text.Append(','); putNumber(value: _numbers[from + 7]);
            _text.Append(") far="); putNumber(value: _numbers[from + 8]);
            _text.Append(" off="); putNumber(value: _numbers[from + 9]);
        }

        // Puts a number with two digits after the point, with no string made.
        void putNumber(double value) {
            if (double.IsNaN(value) || double.IsInfinity(value)) {
                _text.Append("nan");
                return;
            }
            long scaled = (long)System.Math.Round(System.Math.Abs(value) * 100.0);
            if (value < 0.0 && scaled > 0) {
                _text.Append('-');
            }
            long whole = scaled / 100;
            long place = 1;
            while (whole / place >= 10) {
                place *= 10;
            }
            while (place > 0) {
                _text.Append((char)('0' + (int)((whole / place) % 10)));
                place /= 10;
            }
            _text.Append('.');
            _text.Append((char)('0' + (int)((scaled / 10) % 10)));
            _text.Append((char)('0' + (int)(scaled % 10)));
        }

        // Puts the names of the buttons that are held, joined with a plus, or none.
        void putButtons(WalkButtons buttons) {
            if (buttons == WalkButtons.None) {
                _text.Append("none");
                return;
            }
            bool first = true;
            first = putButton(buttons: buttons, button: WalkButtons.Up, name: "up", first: first);
            first = putButton(buttons: buttons, button: WalkButtons.Down, name: "down", first: first);
            first = putButton(buttons: buttons, button: WalkButtons.Left, name: "left", first: first);
            first = putButton(buttons: buttons, button: WalkButtons.Right, name: "right", first: first);
            first = putButton(buttons: buttons, button: WalkButtons.Run, name: "run", first: first);
            putButton(buttons: buttons, button: WalkButtons.Jump, name: "jump", first: first);
        }

        // Puts the name of a button if it is held; gives false when a name was put, or the old value of first.
        bool putButton(WalkButtons buttons, WalkButtons button, string name, bool first) {
            if ((buttons & button) == 0) {
                return first;
            }
            if (!first) {
                _text.Append('+');
            }
            _text.Append(name);
            return false;
        }
    }
}
