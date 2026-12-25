// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.IO;
using NUnit.Framework;

namespace Modio.Tests.Core {
    /// <summary>
    /// The test bed is not in a game that is sold: Unity leaves out the whole of it.
    /// </summary>
    [TestFixture]
    public class TestBedKeptOutTests {
        static readonly string ROOT = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../.."));

        [Test]
        public void Assembly_IsOnlyInTheEditorAndInABuildForTests() {
            Assert.That(File.ReadAllText(Path.Combine(ROOT, "TestBed/Modio.TestBed.asmdef")), Does.Contain("\"UNITY_EDITOR || DEVELOPMENT_BUILD\""));
        }

        [TestCase("Scripts/Modio.asmdef")]
        [TestCase("Runtime/Modio.Runtime.asmdef")]
        public void Rest_DoesNotKnowTheTestBed(string file) {
            Assert.That(File.ReadAllText(Path.Combine(ROOT, file)), Does.Not.Contain("TestBed"));
        }
    }
}
