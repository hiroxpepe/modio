// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using NUnit.Framework;

using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Tests.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The memory of the tops that the body has stood on (docs/modio_spec.md 13.41; TASK-139): the set of keys, the stops of
    /// <see cref="Tops"/>, and the first calls of the guide.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class StoodTopsTests {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        const float REACH = 40f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The set

        [Test]
        public void Has_AfterSet_IsTrue_AndForAnotherKeyIsFalse() {
            var set = new TopSet();
            set.Set(key: 7);
            Assert.That(set.Has(key: 7), Is.True);
            Assert.That(set.Has(key: 8), Is.False);
            Assert.That(set.Count, Is.EqualTo(1));
        }

        [Test]
        public void Set_AKeyOfZero_IsNotKept() {
            var set = new TopSet();
            set.Set(key: 0);
            Assert.That(set.Has(key: 0), Is.False);
            Assert.That(set.Count, Is.EqualTo(0));
        }

        [Test]
        public void Set_TheSameKeyTwice_IsKeptOnce() {
            var set = new TopSet();
            set.Set(key: 5);
            set.Set(key: 5);
            Assert.That(set.Count, Is.EqualTo(1));
        }

        [Test]
        public void Set_WhenFull_KeepsTheOldKeys_AndTakesNoNewOne() {
            var set = new TopSet();
            for (int key = 1; key <= TopSet.ROOM; key++) {
                set.Set(key: key);
            }
            set.Set(key: TopSet.ROOM + 1);
            Assert.That(set.Count, Is.EqualTo(TopSet.ROOM));
            Assert.That(set.Has(key: 1), Is.True);
            Assert.That(set.Has(key: TopSet.ROOM), Is.True);
            Assert.That(set.Has(key: TopSet.ROOM + 1), Is.False);
        }

        [Test]
        public void Set_AKeyThatIsNegative_IsKeptAndFound() {
            var set = new TopSet();
            set.Set(key: -9);
            Assert.That(set.Has(key: -9), Is.True);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The stops on tops

        [Test]
        public void Find_BeforeAnyStand_FindsATop() {
            using var rig = new TopRig();
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.True);
        }

        [Test]
        public void Find_ATopThatWasStoodOn_IsNotAStop_FromAnyLeafOfIt() {
            using var rig = new TopRig();
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out int goal), Is.True);
            rig.Trail.StoodTops.Set(key: rig.Tree.TopKey(leaf: goal));
            Assert.That(rig.Tops.Find(leaf: rig.Body, goal: out _), Is.False);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // The calls of the guide

        [Test]
        public void Next_OnTheFloor_KeepsTheKeyOfItsTop_ThoughTheCallIsMadeAgain() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.0);
            Assert.That(guide.StoodTops.Count, Is.EqualTo(1));
            guide.Next(x: 0.5f, y: 1.055f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: true, time: 0.02);
            Assert.That(guide.StoodTops.Count, Is.EqualTo(1));
        }

        [Test]
        public void Next_InTheAir_KeepsNoKey() {
            float[,] boxes = { { 0f, 0f, 20f, 6f, 1f, 40f } };
            Known know = GuideMindTests.Make(boxes: boxes);
            var guide = new Guide(known: know);
            know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 90f, half_pitch: 45f);
            guide.Next(x: 0.5f, y: 3f, z: 2.5f, heading: 0f, speed: 0f, speed_up: 0f, grounded: false, time: 0.0);
            Assert.That(guide.StoodTops.Count, Is.EqualTo(0));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The floor of the start with the body on it, and a floor behind it that is a stop.</summary>
        sealed class TopRig : System.IDisposable {
            public Tree Tree { get; }
            public Trail Trail { get; }
            public Tops Tops { get; }
            public int Body { get; }

            public TopRig() {
                Known know = GuideMindTests.Make(boxes: new float[,] { { 0f, 0f, 2.5f, 6f, 1f, 5f }, { 0f, 0f, -4f, 6f, 1f, 5f } });
                know.Look(eye_x: 0.5f, eye_y: 2.655f, eye_z: 2.5f, heading_degrees: 0f, reach: REACH, half_yaw: 180f, half_pitch: 45f);
                Tree = know.Truth;
                var joins = new Joins(tree: Tree);
                var search = new Search(tree: Tree, table: new StepTable(tree: Tree, ways: new Ways(tree: Tree, joins: joins)), seen: know.Seen);
                Trail = new Trail(tree: Tree, known: know);
                Tops = new Tops(trail: Trail, tree: Tree, search: search);
                Body = joins.NearFloor(x: 0.5f, feet: 1f, z: 2.5f);
            }

            public void Dispose() {
            }
        }
    }
}
