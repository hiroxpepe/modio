// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;

using NUnit.Framework;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The view of what is not seen stays out of the core: what it reads never goes to the NPC (TASK-074, §11.7.8).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class DebugViewKeptOutTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void NoFileOfCoreNamesTheTint() {
            string? dir = AppContext.BaseDirectory;
            while (dir != null && !Directory.Exists(Path.Combine(dir, "Scripts", "Core"))) {
                dir = Path.GetDirectoryName(dir);
            }
            Assert.That(dir, Is.Not.Null, "the folder Scripts/Core was not found");
            foreach (string file in Directory.GetFiles(Path.Combine(dir!, "Scripts", "Core"), "*.cs")) {
                Assert.That(File.ReadAllText(file), Does.Not.Contain("UnseenTint"), file);
            }
        }
    }
}
