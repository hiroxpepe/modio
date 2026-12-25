// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.TestBed.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Adds up what is measured in play: the memory that is made in each frame, and how long a frame is.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class PlayMeasure {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// How long one measure is.
        /// </summary>
        readonly float _seconds;

        /// <summary>
        /// How many frames are left out at its start.
        /// </summary>
        readonly int _skip;

        /// <summary>
        /// How many frames are still to be left out.
        /// </summary>
        int _left_out;

        /// <summary>
        /// The time till now.
        /// </summary>
        float _time;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>
        /// Makes a measure.
        /// </summary>
        /// <param name="seconds">How long it is.</param>
        /// <param name="skip">How many frames are left out at its start, since the words of the last one make memory.</param>
        public PlayMeasure(float seconds, int skip) {
            _seconds = seconds;
            _skip = skip;
            Clear();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets how many frames there were.
        /// </summary>
        public int Frames { get; private set; }

        /// <summary>
        /// Gets how many of them made memory.
        /// </summary>
        public int Dirty { get; private set; }

        /// <summary>
        /// Gets the most that one frame made, in bytes.
        /// </summary>
        public long Most { get; private set; }

        /// <summary>
        /// Gets all that was made, in bytes.
        /// </summary>
        public long Total { get; private set; }

        /// <summary>
        /// Gets how long the longest frame was, in seconds.
        /// </summary>
        public float Slowest { get; private set; }

        /// <summary>
        /// Gets how many frames there are in a second.
        /// </summary>
        public float Rate { get => _time > 0f ? Frames / _time : 0f; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Takes one frame.
        /// </summary>
        /// <param name="seconds">How long it was.</param>
        /// <param name="made">How much memory it made.</param>
        /// <returns>True when the measure is at its end.</returns>
        public bool Step(float seconds, long made) {
            if (_left_out > 0) {
                _left_out--;
                return false;
            }
            Frames++;
            _time += seconds;
            Total += made;
            Dirty += made > 0 ? 1 : 0;
            Most = made > Most ? made : Most;
            Slowest = seconds > Slowest ? seconds : Slowest;
            return _time >= _seconds;
        }

        /// <summary>
        /// Begins again.
        /// </summary>
        public void Clear() {
            Frames = Dirty = 0;
            Most = Total = 0;
            _time = Slowest = 0f;
            _left_out = _skip;
        }
    }
}
