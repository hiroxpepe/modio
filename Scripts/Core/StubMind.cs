// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A stub mind that keeps the two doors of the route and moves them by fixed rules
    /// (docs/route_points_spec.md 5, rule C). It stands in for the mind of animo until that is built.
    ///
    /// Each door lies from 0 to 1 and starts at the middle, 0.5. Running raises Fatigue, a drop or a
    /// fall raises Fear, and time takes each door back toward the middle. See TASK-080 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class StubMind : IMind, IRouteMind {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The middle of a door.</summary>
        const float MIDDLE = 0.5f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far each door goes back toward the middle in one second.</summary>
        public const float SETTLE_PER_SECOND = 0.002f;

        /// <summary>How much Fatigue grows in one second of running.</summary>
        public const float FATIGUE_PER_SECOND = 0.01f;

        /// <summary>How much Fear grows at a drop.</summary>
        public const float FEAR_PER_DROP = 0.05f;

        /// <summary>How much Fear grows at a fall.</summary>
        public const float FEAR_PER_FALL = 0.2f;

        /// <summary>What a climb that is done takes off Curiosity: the fall of `rule_explore` of animo, on a scale of 0 to 1 (TASK-099).</summary>
        public const float CURIOSITY_PER_CLIMB = 0.25f;

        /// <summary>What a climb that is done puts on Fatigue, a first guess, set and not measured (TASK-099).</summary>
        public const float FATIGUE_PER_CLIMB = 0.1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        float _fear = MIDDLE;
        float _fatigue = MIDDLE;
        float _curiosity = MIDDLE;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The door of Fear, from 0 to 1.</summary>
        public float Fear => _fear;

        /// <summary>The door of Fatigue, from 0 to 1.</summary>
        public float Fatigue => _fatigue;

        /// <summary>Curiosity, from 0 to 1.</summary>
        public float Curiosity => _curiosity;

        /// <summary>The doors, for the pick of the next place.</summary>
        public RouteDoors Doors => new RouteDoors(fear: _fear, fatigue: _fatigue, curiosity: _curiosity);

        /// <summary>The stub has no deed, so the text is empty.</summary>
        public string Behavior => "";

        /// <summary>The seed of the run that this mind is in. 0 is no seed (no chance).</summary>
        public uint Seed { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The doors of a first run: four pairs, none at the middle (rule C). The entry is taken as entry and 3.</summary>
        public static RouteDoors StartDoors(int entry) {
            switch (entry & 3) {
                case 0:
                    return new RouteDoors(fear: 0.3f, fatigue: 0.6f, curiosity: 0.7f);
                case 1:
                    return new RouteDoors(fear: 0.9f, fatigue: 0.4f, curiosity: 0.3f);
                case 2:
                    return new RouteDoors(fear: 0.5f, fatigue: 0.85f, curiosity: 0.5f);
                default:
                    return new RouteDoors(fear: 0.7f, fatigue: 0.3f, curiosity: 0.6f);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Sets the doors to the pair of the entry.</summary>
        public void Start(int entry) {
            RouteDoors doors = StartDoors(entry: entry);
            _fear = doors.Fear;
            _fatigue = doors.Fatigue;
            _curiosity = doors.Curiosity;
        }

        /// <summary>The stub has no deed, so there is nothing to hold.</summary>
        public void Lock(float duration, bool soft) {
        }

        /// <summary>
        /// Moves the door of that name (fear or fatigue) by delta and keeps it from 0 to 1. A need of
        /// another name is passed over.
        /// </summary>
        public void Affect(string need, float delta) {
            if (string.Equals(need, "fear", StringComparison.Ordinal)) {
                _fear = keep(value: _fear + delta);
            } else if (string.Equals(need, "fatigue", StringComparison.Ordinal)) {
                _fatigue = keep(value: _fatigue + delta);
            } else if (string.Equals(need, "curiosity", StringComparison.Ordinal)) {
                _curiosity = keep(value: _curiosity + delta);
            }
        }

        /// <summary>Running for some seconds raises Fatigue.</summary>
        public void Run(float seconds) {
            Affect(need: "fatigue", delta: FATIGUE_PER_SECOND * seconds);
        }

        /// <summary>A climb that was done: Curiosity falls by CURIOSITY_PER_CLIMB and Fatigue rises by FATIGUE_PER_CLIMB (TASK-099).</summary>
        public void Climb() {
            Affect(need: "curiosity", delta: -CURIOSITY_PER_CLIMB);
            Affect(need: "fatigue", delta: FATIGUE_PER_CLIMB);
        }

        /// <summary>A drop raises Fear a little.</summary>
        public void Drop() {
            Affect(need: "fear", delta: FEAR_PER_DROP);
        }

        /// <summary>A fall raises Fear more than a drop.</summary>
        public void Fall() {
            Affect(need: "fear", delta: FEAR_PER_FALL);
        }

        /// <summary>A move has ended (rule C).</summary>
        public void Tell(CellMove move, bool failed, float seconds) {
            MindReport.Apply(mind: this, move: move, failed: failed, seconds: seconds);
        }

        /// <summary>Time goes by: each door goes back toward the middle, and never past it.</summary>
        public void Pass(float seconds) {
            float step = SETTLE_PER_SECOND * seconds;
            _fear = settle(value: _fear, step: step);
            _fatigue = settle(value: _fatigue, step: step);
            _curiosity = settle(value: _curiosity, step: step);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static float keep(float value) {
            if (value < 0f) {
                return 0f;
            }
            return value > 1f ? 1f : value;
        }

        static float settle(float value, float step) {
            if (value > MIDDLE) {
                return value - step < MIDDLE ? MIDDLE : value - step;
            }
            return value + step > MIDDLE ? MIDDLE : value + step;
        }
    }
}
