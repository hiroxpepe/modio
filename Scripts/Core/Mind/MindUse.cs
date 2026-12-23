// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the guide takes from the mind at each call: the time that has gone by goes to the mind, the way to look round
    /// is taken from the seed, and the want of the top from the curiosity and the fatigue. The first call writes them in the note.
    /// No string is made.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class MindUse {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        bool _timed, _logged;
        double _last_time;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The way of the habit for the look round (0 to 3).</summary>
        public int LookWay { get; private set; }

        /// <summary>True when the mind wants the top.</summary>
        public bool WantsTop { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes what the mind gives at this time, and writes the first call in the note.</summary>
        public void Take(IRouteMind mind, double time, Note note) {
            if (_timed && time > _last_time) {
                mind.Pass(seconds: (float)(time - _last_time));
            }
            _last_time = time;
            _timed = true;
            LookWay = Habit.Of(seed: mind.Seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS);
            WantsTop = TopWay.Wants(curiosity: mind.Doors.Curiosity, fatigue: mind.Doors.Fatigue);
            if (_logged) {
                return;
            }
            _logged = true;
            note.Write(text: "doors fear ");
            note.Put(value: (int)((mind.Doors.Fear * 100f) + 0.5f));
            note.Write(text: " fatigue ");
            note.Put(value: (int)((mind.Doors.Fatigue * 100f) + 0.5f));
            note.Write(text: "; ");
            if (mind.Seed != 0u) {
                note.Write(text: "seed ");
                note.Put(value: mind.Seed);
                note.Write(text: "; ");
            }
            note.Write(text: "habit ");
            note.Put(value: LookWay);
            note.Write(text: "; curiosity ");
            note.Put(value: (int)((mind.Doors.Curiosity * 100f) + 0.5f));
            note.Write(text: "; ");
        }
    }
}
