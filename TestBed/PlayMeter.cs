// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Unity.Profiling;
using UnityEngine;
using Modio.TestBed.Core;

namespace Modio.TestBed {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Writes in the log what the game costs while it is played: the memory that each frame makes, and the
    /// frames in a second. It is only so in the editor and in a build for tests. The editor makes memory of
    /// its own, so the number that counts is the one of a build for tests.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class PlayMeter : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How often a line is written, in seconds.
        /// </summary>
        const float OFTEN = 10f;

        /// <summary>
        /// How many frames are left out after a line, since the line makes memory.
        /// </summary>
        const int SKIP = 3;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// What is added up.
        /// </summary>
        readonly PlayMeasure _measure = new(seconds: OFTEN, skip: SKIP);

        /// <summary>
        /// What Unity says of the last frame.
        /// </summary>
        ProfilerRecorder _memory;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Begins to measure.
        /// </summary>
        void OnEnable() {
            _memory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        }

        /// <summary>
        /// Gives back what Unity holds for it.
        /// </summary>
        void OnDisable() {
            _memory.Dispose();
        }

        /// <summary>
        /// Takes one frame, and writes a line when the time has come.
        /// </summary>
        void Update() {
            if (_measure.Step(seconds: Time.unscaledDeltaTime, made: _memory.LastValue)) {
                write();
                _measure.Clear();
            }
        }

        /// <summary>
        /// Writes one line.
        /// </summary>
        void write() {
            Debug.Log($"[Modio PlayMeter] frames={_measure.Frames} with_memory={_measure.Dirty} most_bytes={_measure.Most} all_bytes={_measure.Total} rate={_measure.Rate:0.0} slowest_ms={_measure.Slowest * 1000f:0.0}");
        }
    }
}
