// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The ground of Level_1, Level_2 and Level_3 of stemic, read from their
    /// scene files on 2026-12-12 and put on steps of 0.25 (modio TASK-043).
    /// Each box is the place of its base (x, y, z) and its size (x, y, z).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class DeskLevel {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a level.</summary>
        public DeskLevel(string name, float[,] boxes, float home_x, float home_z, float fall_away) {
            Name = name;
            Boxes = boxes;
            HomeX = home_x;
            HomeZ = home_z;
            FallAway = fall_away;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The name of the scene.</summary>
        public string Name { get; }

        /// <summary>The boxes: base x, y, z, then size x, y, z.</summary>
        public float[,] Boxes { get; }

        /// <summary>Where Home is, across.</summary>
        public float HomeX { get; }

        /// <summary>Where Home is, ahead.</summary>
        public float HomeZ { get; }

        /// <summary>Under this height, a body is taken away.</summary>
        public float FallAway { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The level of the given number, 1 to 3. The start is at x 0, z 0 in each.</summary>
        public static DeskLevel Of(int number) {
            switch (number) {
                case 1:
                    return new DeskLevel(name: "Level_1", boxes: new float[,] {
                { -7.25f, 1f, 12.5f, 5f, 0.5f, 5f },
                { 2f, 0.5f, 15.75f, 1f, 1f, 1f },
                { -0.75f, -0.5f, 21.25f, 2.5f, 0.5f, 2.5f },
                { 0.75f, -0.75f, 12.5f, 2.5f, 0.5f, 2.5f },
                { 2f, 0.75f, 25.75f, 1f, 1f, 1f },
                { -1.5f, 1.25f, 19.75f, 1f, 1f, 1f },
                { -0.25f, -0.5f, 3.75f, 10f, 0.5f, 10f },
                { -3.5f, 0f, 16.25f, 1f, 1f, 1f },
                { -5.75f, 1.5f, 10f, 1f, 1f, 1f },
                { 2.5f, 0f, 4f, 1f, 1f, 1f },
                { -3.5f, 0f, 25.5f, 1f, 1f, 1f },
                { -2.75f, -0.5f, 16.25f, 5f, 0.5f, 5f },
                { 2f, 1f, 6.75f, 1f, 1f, 1f },
                { 2.25f, -0.5f, 16.25f, 5f, 0.5f, 5f },
                { -0.25f, -0.5f, 27.5f, 10f, 0.5f, 10f },
                { -4.75f, 1f, 7.5f, 5f, 0.5f, 5f },
                { -1f, 0f, 2.5f, 1f, 1f, 1f },
                { 2.75f, 0f, 3.25f, 0.5f, 0.5f, 0.5f },
                { -3.25f, -0.5f, 20f, 2.5f, 0.5f, 2.5f },
                { 1.75f, 0f, 30.75f, 1f, 1f, 1f },
                { -2.5f, 1.25f, 30.5f, 1f, 1f, 1f },
                { 3.5f, -0.5f, 10f, 2.5f, 0.5f, 2.5f }
                    }, home_x: 0f, home_z: 28.75f, fall_away: -5f);
                case 2:
                    return new DeskLevel(name: "Level_2", boxes: new float[,] {
                { 1.25f, 0f, 4f, 1f, 1f, 1f },
                { -0.5f, 0f, 2.5f, 1f, 1f, 1f },
                { -4.75f, 1f, 7.5f, 5f, 0.5f, 5f },
                { 2f, 1f, 6.75f, 1f, 1f, 1f },
                { -3.75f, -5f, 28.25f, 1f, 1f, 1f },
                { -0.75f, -4f, 21.25f, 2.5f, 0.5f, 2.5f },
                { -7.25f, 1f, 12.5f, 5f, 0.5f, 5f },
                { 2f, -4f, 20f, 1f, 1f, 1f },
                { 2.75f, -5f, 22f, 1f, 1f, 1f },
                { -2.75f, -3f, 16.25f, 5f, 0.5f, 5f },
                { -3.25f, -1.75f, 20.75f, 2.5f, 0.5f, 2.5f },
                { 3.5f, -0.5f, 10f, 2.5f, 0.5f, 2.5f },
                { 2.5f, -5f, 30.5f, 1f, 1f, 1f },
                { -0.25f, -5f, 24.75f, 1f, 1f, 1f },
                { -0.25f, -0.5f, 3.75f, 10f, 0.5f, 10f },
                { 0.75f, -0.75f, 12.5f, 2.5f, 0.5f, 2.5f },
                { 2.25f, -3f, 16.25f, 5f, 0.5f, 5f },
                { -3f, -1.5f, 12.25f, 1f, 1f, 1f },
                { 1.5f, 0f, 3.25f, 0.5f, 0.5f, 0.5f },
                { -0.25f, -5.5f, 27.5f, 10f, 0.5f, 10f },
                { -5.75f, 1.5f, 10f, 1f, 1f, 1f },
                { -1f, 0f, 10.5f, 1f, 1f, 1f }
                    }, home_x: 0f, home_z: 28.75f, fall_away: -9.5f);
                case 3:
                    return new DeskLevel(name: "Level_3", boxes: new float[,] {
                { 2.25f, 2f, 16.25f, 5f, 0.5f, 5f },
                { 3.5f, 3.5f, 20.75f, 1f, 1f, 1f },
                { 2f, 1f, 6.75f, 1f, 1f, 1f },
                { 1.5f, 0f, 3.25f, 0.5f, 0.5f, 0.5f },
                { -0.75f, 6f, 21.25f, 2.5f, 0.5f, 2.5f },
                { -2.25f, 5f, 30.5f, 1f, 1f, 1f },
                { -1.5f, 7f, 26.75f, 1f, 1f, 1f },
                { 0.75f, 3.25f, 12.5f, 2.5f, 0.5f, 2.5f },
                { -4.75f, 1f, 7f, 5f, 0.5f, 5f },
                { -2.75f, 2f, 16.25f, 5f, 0.5f, 5f },
                { -0.5f, 0f, 2.5f, 1f, 1f, 1f },
                { -0.25f, 4.5f, 27.5f, 10f, 0.5f, 10f },
                { 2f, 2.5f, 19.25f, 1f, 1f, 1f },
                { -0.25f, -0.5f, 3.75f, 10f, 0.5f, 10f },
                { -6.5f, 1f, 12f, 5f, 0.5f, 5f },
                { -1.25f, 2.5f, 16.5f, 1f, 1f, 1f },
                { -5.75f, 1.5f, 9.5f, 1f, 1f, 1f },
                { 1.25f, 0f, 4f, 1f, 1f, 1f },
                { 3.5f, 1.5f, 10f, 2.5f, 0.5f, 2.5f },
                { 2.25f, 5f, 25.25f, 1f, 1f, 1f },
                { -3.25f, 3.25f, 20.25f, 2.5f, 0.5f, 2.5f },
                { -2.75f, 6f, 24.25f, 1f, 1f, 1f }
                    }, home_x: 0f, home_z: 28.75f, fall_away: -5f);
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(number));
            }
        }
    }
}
