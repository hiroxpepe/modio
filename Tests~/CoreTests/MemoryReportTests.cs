// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;
using Modio.TestBed.Editor.Core;

namespace Modio.Tests.Core {
    /// <summary>
    /// What the measure in Unity writes down.
    /// </summary>
    [TestFixture]
    public class MemoryReportTests {
        const string STACK = "0x000001 (Unity) scripting_gc_alloc\n0x000002 (Mono JIT Code) [ObservableUpdateTrigger.cs:20] UniRx.Triggers.ObservableUpdateTrigger:Update ()\n0x000003 (Mono JIT Code) [Human.cs:413] Germio.Players.Human:<Start>b__1 (UniRx.Unit)\n";

        [Test]
        public void PlaceOf_IsTheFirstLineOfOurOwn() {
            Assert.That(MemoryReport.PlaceOf(stack: STACK), Is.EqualTo("[Human.cs:413] Germio.Players.Human:<Start>b__1 (UniRx.Unit)"));
        }

        [Test]
        public void PlaceOf_WithNoLineOfOurOwn_IsTheFirstWithAFile() {
            Assert.That(MemoryReport.PlaceOf(stack: "0x1 (Unity) a\n0x2 (Mono JIT Code) [Text.cs:9] UnityEngine.UI.Text:Go ()"), Is.EqualTo("[Text.cs:9] UnityEngine.UI.Text:Go ()"));
        }

        [TestCase("", "no place is known")]
        [TestCase("0x1 (Unity) a", "0x1 (Unity) a")]
        public void PlaceOf_WithNoFile_IsWhatThereIs(string stack, string want) {
            Assert.That(MemoryReport.PlaceOf(stack: stack), Is.EqualTo(want));
        }

        [TestCase("PlayerLoop/Update.ScriptRunBehaviourUpdate/BehaviourUpdate/Bullets.Update() [Invoke]", "Bullets.Update() [Invoke]")]
        [TestCase("PlayerLoop/Clock.Update() [Invoke]/Instantiate/Life.Awake() [Invoke]/Mesh.Make", "Life.Awake() [Invoke]")]
        [TestCase("PlayerLoop/PostLateUpdate/Canvas.BuildBatch", "Canvas.BuildBatch")]
        [TestCase("", "no place is known")]
        public void ScriptOf_IsTheInnermostCallOfAScript_OrTheLastName(string path, string want) {
            Assert.That(MemoryReport.ScriptOf(path: path.Split('/', System.StringSplitOptions.RemoveEmptyEntries)), Is.EqualTo(want));
        }

        [TestCase("at System.Linq.Enumerable.First () [0x0] in <8056>:0\nat UnityEditor.Search.SearchInit.IndexationOnStartup () [0x0000c] in <a16a>:0", true)]
        [TestCase("GameDev.Cannon:Update () (at Assets/Scripts/Levels/Cannon.cs:90)", false)]
        [TestCase("GameDev.Editor.Maker:Go () (at Assets/Editor/Maker.cs:9)\nUnityEditor.EditorApplication:Call ()", false)]
        [TestCase("UnityEngine.Rigidbody:set_linearVelocity (UnityEngine.Vector3)", false)]
        [TestCase("", false)]
        public void IsOfEditor_WhenOnlyTheEditorIsInIt(string stack, bool want) {
            Assert.That(MemoryReport.IsOfEditor(stack: stack), Is.EqualTo(want));
        }

        [Test]
        public void ToText_WithNothing_IsOk() {
            MemoryReport report = new(names: new[] { "stand", "walk" });
            report.AddFrame(step: 0);
            report.AddFrame(step: 1);
            Assert.That(report.ToText(missing: ""), Does.StartWith("OK 0 bytes at rest and 0 with a press, in 2 frames"));
        }

        [Test]
        public void ToText_SaysWhichStepAndWhichPlace() {
            MemoryReport report = new(names: new[] { "stand", "walk" });
            for (int i = 0; i < 3; i++) { report.AddFrame(step: 1); }
            report.Add(step: 1, frame: 7, place: "[B.cs:2] b", size: 40, pressed: false);
            report.Add(step: 1, frame: 7, place: "[A.cs:1] a", size: 100, pressed: false);
            report.Add(step: 1, frame: 8, place: "[A.cs:1] a", size: 60, pressed: false);
            string text = report.ToText(missing: "");
            Assert.That(text, Does.StartWith("NG 200 bytes at rest and 0 with a press, in 3 frames"));
            Assert.That(text, Does.Contain("walk\t3\t2\t140\t200"));
            Assert.That(text, Does.Contain("stand\t0\t0\t0\t0"));
            Assert.That(text.IndexOf("160\t2\twalk\t[A.cs:1] a"), Is.LessThan(text.IndexOf("40\t1\twalk\t[B.cs:2] b")).And.GreaterThan(0));
        }

        [Test]
        public void ToText_KeepsWhatAPressMakesApart() {
            MemoryReport report = new(names: new[] { "stand" });
            report.AddFrame(step: 0);
            report.Add(step: 0, frame: 7, place: "[A.cs:1] a", size: 40, pressed: true);
            Assert.That(report.ToText(missing: ""), Does.StartWith("NG 0 bytes at rest and 40 with a press, in 1 frames"));
        }

        [Test]
        public void ToText_AStepThatWasNotMeasuredOrNotDone_IsNotOk() {
            MemoryReport report = new(names: new[] { "stand", "walk" });
            report.AddFrame(step: 0);
            Assert.That(report.ToText(missing: ""), Does.StartWith("NG"), "walk has no frame");
            report.AddFrame(step: 1);
            string text = report.ToText(missing: "walk: Climbed");
            Assert.That(text, Does.StartWith("NG"));
            Assert.That(text, Does.Contain("walk: Climbed"));
        }
    }
}
