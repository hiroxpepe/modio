// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>The buttons a walk gives (TASK-058): Run is y, Jump is b.</summary>
    [System.Flags]
    public enum WalkButtons { None = 0, Up = 1, Left = 2, Right = 4, Run = 8, Jump = 16, Down = 32 }
}
