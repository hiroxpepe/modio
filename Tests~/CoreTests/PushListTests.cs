// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Linq;

using NUnit.Framework;

using Modio.Core;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The new logs that the push window lists (docs/modio_spec.md 13.39.12).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PushListTests {
        const string LOG = "Measures~/2026-12-20_watch/modio_move_20261220_014337.log";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        [Test]
        public void Of_AnUntrackedLog_IsListed() {
            Assert.That(PushList.Of(status: "?? " + LOG + "\n"), Is.EqualTo(new[] { LOG }));
        }

        [Test]
        public void Of_AnAddedLog_IsListed() {
            Assert.That(PushList.Of(status: "A  " + LOG + "\n"), Is.EqualTo(new[] { LOG }));
        }

        [Test]
        public void Of_TwoLogs_KeepTheOrderOfTheLines() {
            string one = "Measures~/2026-12-20_watch/b.log";
            string two = "Measures~/2026-12-20_watch/a.log";
            Assert.That(PushList.Of(status: "?? " + one + "\n?? " + two + "\n"), Is.EqualTo(new[] { one, two }));
        }

        [Test]
        public void Of_MetaFiles_AreLeftOut() {
            Assert.That(PushList.Of(status: "?? " + LOG + ".meta\n?? Editor.meta\n"), Is.Empty);
        }

        [Test]
        public void Of_FilesOfOtherFolders_AreLeftOut() {
            Assert.That(PushList.Of(status: "?? Runtime/WatchRun.cs\n?? docs/new.md\n?? Measures~x/a.log\n"), Is.Empty);
        }

        [Test]
        public void Of_ALogThatIsOnlyChanged_IsLeftOut() {
            Assert.That(PushList.Of(status: " M Measures~/2026-12-19_1/README.md\nM  " + LOG + "\n"), Is.Empty);
        }

        [Test]
        public void Of_AFolderLine_IsLeftOut() {
            Assert.That(PushList.Of(status: "?? Measures~/2026-12-20_watch/\n"), Is.Empty);
        }

        [Test]
        public void Of_ARenamedLine_IsLeftOut() {
            Assert.That(PushList.Of(status: "R  Measures~/a.log -> Measures~/b.log\n"), Is.Empty);
        }

        [Test]
        public void Of_AQuotedPath_IsGivenWithNoQuotes() {
            string spaced = "Measures~/2026-12-20_watch/a b.log";
            Assert.That(PushList.Of(status: "?? \"" + spaced + "\"\n"), Is.EqualTo(new[] { spaced }));
        }

        [Test]
        public void Of_LinesWithAReturn_AreRead() {
            Assert.That(PushList.Of(status: "?? " + LOG + "\r\n?? Editor.meta\r\n"), Is.EqualTo(new[] { LOG }));
        }

        [TestCase("")]
        [TestCase("\n")]
        [TestCase("??")]
        public void Of_NoUsableLine_GivesAnEmptyList(string status) {
            Assert.That(PushList.Of(status: status), Is.Empty);
        }

        [Test]
        public void Message_FitsTheRulesOfTheHook() {
            string message = PushList.MESSAGE;
            Assert.That(message.Length, Is.InRange(57, 61), "the length");
            Assert.That(message, Does.StartWith("chore: Add "));
            Assert.That(message.Any(char.IsDigit), Is.False, "no digit");
            Assert.That(message.Skip("chore: A".Length).Any(char.IsUpper), Is.False, "only the first word has a capital");
        }
    }
}
