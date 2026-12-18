// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
#nullable enable
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Modio.Tests.Convention {
    /// <summary>
    /// Applies the flat-sum rule to the real sources of Route and Mind: the distance and the direction are written only in Flat
    /// (docs/modio_spec.md 13.20). The rule lives in ConventionRules and is verified against mock code in ConventionRulesTests.
    /// </summary>
    [TestFixture]
    [Category("Convention")]
    public class FlatSumConventionTests
    {
        [Test]
        public void RouteAndMind_HaveNoFlatSumWrittenOutAgain()
        {
            var found = new List<string>();
            foreach (var path in ConventionScan.source_files()) {
                var norm = path.Replace(Path.DirectorySeparatorChar, '/');
                if (!norm.Contains("/Core/Route/") && !norm.Contains("/Core/Mind/")) continue;
                found.AddRange(ConventionRules.find_flat_sum_violations(File.ReadAllText(path), Path.GetFileName(path)));
            }

            found.Sort(StringComparer.Ordinal);
            Assert.That(found, Is.Empty,
                $"{found.Count} flat sum(s) written again, use Flat (showing first 40):\n  "
                + string.Join("\n  ", found.Take(40)));
        }
    }
}
