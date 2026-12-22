// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One frame of one watched NPC, as numbers only: no text and no reference (docs/npc_log_spec.md 3; TASK-124).
    /// It has no goal: what an NPC wants is its wish, a number that the role of the NPC gives.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public struct MoveRecord {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The event of the frame in which a fall was counted.</summary>
        public const int EVENT_FELL = 1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of the NPC.</summary>
        public int Npc { get; set; }

        /// <summary>The number of the role of the NPC.</summary>
        public int Role { get; set; }

        /// <summary>The number of the frame.</summary>
        public int Frame { get; set; }

        /// <summary>How long the frame was, in seconds.</summary>
        public float Seconds { get; set; }

        /// <summary>The seconds of the frame by the clock that has no upper limit and no scale (docs/modio_spec.md 13.60.5).</summary>
        public float RealSeconds { get; set; }

        /// <summary>The place of the body, across.</summary>
        public float X { get; set; }

        /// <summary>The place of the body, up.</summary>
        public float Y { get; set; }

        /// <summary>The place of the body, ahead.</summary>
        public float Z { get; set; }

        /// <summary>The heading of the body, in degrees.</summary>
        public float Heading { get; set; }

        /// <summary>The speed of the body over the ground.</summary>
        public float Speed { get; set; }

        /// <summary>The speed of the body up.</summary>
        public float SpeedUp { get; set; }

        /// <summary>The speed of the body across (the speed up is <see cref="SpeedUp"/>).</summary>
        public float SpeedAcross { get; set; }

        /// <summary>The speed of the body ahead.</summary>
        public float SpeedAhead { get; set; }

        /// <summary>The id of the piece that the body stands on; 0 when none.</summary>
        public int Standing { get; set; }

        /// <summary>How many pieces the body is against.</summary>
        public int Against { get; set; }

        /// <summary>The id of the box under the body (the one it stands on, or the one below it in the air); 0 when none.</summary>
        public int UnderID { get; set; }

        /// <summary>How far the feet are over the top of that box.</summary>
        public float UnderGap { get; set; }

        /// <summary>How far the body is from the low edge of the top of that box, across (a number under 0 is off the box).</summary>
        public float EdgeLowAcross { get; set; }

        /// <summary>The same for the high edge, across.</summary>
        public float EdgeHighAcross { get; set; }

        /// <summary>The same for the low edge, ahead.</summary>
        public float EdgeLowAhead { get; set; }

        /// <summary>The same for the high edge, ahead.</summary>
        public float EdgeHighAhead { get; set; }

        /// <summary>How far the body goes on the top of that box in the way of its speed before the edge; -1 when it does not move.</summary>
        public float EdgeAlong { get; set; }

        /// <summary>How many leaves the NPC has seen (docs/modio_spec.md 13.60).</summary>
        public int SeenLeaves { get; set; }

        /// <summary>The leaf number of the floor near the feet in what is known; -1 when there is none.</summary>
        public int FeetLeaf { get; set; }

        /// <summary>1 when the leaf under the feet is seen, 0 when it is not.</summary>
        public int FeetSeen { get; set; }

        /// <summary>The cap of the speed at the landing of the jump now (docs/modio_spec.md 13.24); 0 when there is none.</summary>
        public float Cap { get; set; }

        /// <summary>The event of the frame: 0 none, <see cref="EVENT_FELL"/> when a fall was counted in it.</summary>
        public int Event { get; set; }

        /// <summary>1 when the body is on the ground, 0 when it is in the air.</summary>
        public int Ground { get; set; }

        /// <summary>The buttons that the NPC gave.</summary>
        public WalkButtons Given { get; set; }

        /// <summary>The buttons that the body took.</summary>
        public WalkButtons Taken { get; set; }

        /// <summary>The letter of the part that gave the buttons (<c>W</c> for the walk); 0 when none.</summary>
        public char Part { get; set; }

        /// <summary>The state of that part, as a number.</summary>
        public int State { get; set; }

        /// <summary>The code of the place that gave the buttons; 0 when there is no reason.</summary>
        public int Code { get; set; }

        /// <summary>The value that was read.</summary>
        public float Value { get; set; }

        /// <summary>The limit that it was set against.</summary>
        public float Limit { get; set; }

        /// <summary>The kind of the step: 0 none, 1 run, 2 jump, 3 climb, 4 drop.</summary>
        public int Kind { get; set; }

        /// <summary>The number of the step in the way.</summary>
        public int StepAt { get; set; }

        /// <summary>The number of steps in the way.</summary>
        public int StepCount { get; set; }

        /// <summary>The seconds since the body last moved.</summary>
        public float Stopped { get; set; }

        /// <summary>The way gone from the start of the step.</summary>
        public float Gone { get; set; }

        /// <summary>1 when there is no target; the numbers of the target are 0 then.</summary>
        public int NoTarget { get; set; }

        /// <summary>The target, across.</summary>
        public float TargetX { get; set; }

        /// <summary>The target, ahead.</summary>
        public float TargetZ { get; set; }

        /// <summary>The leaf number of the target.</summary>
        public int Leaf { get; set; }

        /// <summary>How far the target is.</summary>
        public float Far { get; set; }

        /// <summary>The degrees to turn to face the target.</summary>
        public float Turn { get; set; }

        /// <summary>The wish of the NPC: a number that its role gives; 0 for a role with no table.</summary>
        public int Wish { get; set; }

        /// <summary>The first value of the wish.</summary>
        public float WishFirst { get; set; }

        /// <summary>The second value of the wish.</summary>
        public float WishSecond { get; set; }
    }
}
