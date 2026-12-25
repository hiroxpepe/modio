// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.TestBed {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// What the test bed asks of a game. A game has one class of this kind, with a table of steps, and no more.
    /// The class goes with the same mark as the test bed: it is not in a game that is sold.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface IGameFacing {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Properties [noun, adjective]

        /// <summary>
        /// Gets the file of the scene that is played, from the folder of the project.
        /// </summary>
        string Scene { get; }

        /// <summary>
        /// Gets the steps, one line for each, as MeasureStep reads them.
        /// </summary>
        string[] Steps { get; }

        /// <summary>
        /// Gets the names of the events of the game, one for each bit of Done.
        /// </summary>
        string[] Events { get; }

        /// <summary>
        /// Gets what was done since Hear, one bit for each event. It is read in each frame, so it makes nothing in memory.
        /// </summary>
        int Done { get; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Is called when the scene is there and nothing in it has begun. What goes by chance is made the same for each round.
        /// </summary>
        /// <param name="danger">If what does harm to the body is on.</param>
        void Load(bool danger);

        /// <summary>
        /// Is called before the body is put at its place. The game begins to hear its events, with nothing done till then.
        /// </summary>
        void Hear();
    }
}
