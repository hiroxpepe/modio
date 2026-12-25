// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Text;

namespace Modio.TestBed.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The size of the cat, where its hand takes hold, and the names of its bones. Two bodies that go by these are the
    /// same to a level. The numbers are those of docs/testbed_spec.md, section 2.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class BodyRules {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How high the body is.
        /// </summary>
        const float HIGH = 0.8f;

        /// <summary>
        /// How far it is from its middle to its side.
        /// </summary>
        const float SIDE = 0.15f;

        /// <summary>
        /// How high over the feet a hand takes hold.
        /// </summary>
        const float HAND_HIGH = 0.4f;

        /// <summary>
        /// How far a hand gets from the middle of the body.
        /// </summary>
        const float HAND_OUT = 0.29f;

        /// <summary>
        /// How near a number has to be.
        /// </summary>
        const float NEAR = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>
        /// The names of the bones.
        /// </summary>
        public static readonly string[] BONES = {
            "Hips", "Spine", "Head", "Ear_L", "Ear_R", "UpperArm_L", "LowerArm_L", "Hand_L", "UpperArm_R", "LowerArm_R", "Hand_R",
            "UpperLeg_L", "LowerLeg_L", "Foot_L", "UpperLeg_R", "LowerLeg_R", "Foot_R", "Tail_1", "Tail_2"
        };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Says what of a body is not right, one line for each. It is empty when all is.
        /// </summary>
        /// <param name="high">How high it is.</param>
        /// <param name="side">How far it is from its middle to its side.</param>
        /// <param name="hand_high">How high over the feet a hand takes hold.</param>
        /// <param name="hand_out">How far a hand gets from the middle.</param>
        /// <param name="bones">The names of all that hangs under the body.</param>
        public static string Misses(float high, float side, float hand_high, float hand_out, string[] bones) {
            var text = new StringBuilder();
            look(on: text, name: "body high", number: high, want: HIGH);
            look(on: text, name: "body side", number: side, want: SIDE);
            look(on: text, name: "hand high", number: hand_high, want: HAND_HIGH);
            look(on: text, name: "hand out", number: hand_out, want: HAND_OUT);
            foreach (string bone in BONES) {
                if (Array.IndexOf(array: bones, value: bone) < 0) {
                    text.Append(value: "no bone ").Append(value: bone).Append(value: '\n');
                }
            }
            return text.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Writes a line when a number is not what it has to be.
        /// </summary>
        static void look(StringBuilder on, string name, float number, float want) {
            if (Math.Abs(value: number - want) > NEAR) {
                on.Append(value: FormattableString.Invariant(formattable: $"{name} {number:0.000} and not {want:0.000}\n"));
            }
        }
    }
}
