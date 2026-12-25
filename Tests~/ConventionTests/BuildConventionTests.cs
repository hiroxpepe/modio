// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
#nullable enable
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Modio.Tests.Convention {
    /// <summary>
    /// The checks of the code that need no engine (docs/modio_spec.md 13.55).
    /// </summary>
    [TestFixture]
    [Category("Convention")]
    public class BuildConventionTests
    {
        [Test]
        public void ScriptsProject_TakesEveryScriptAsCSharpNine()
        {
            var project = File.ReadAllText(Path.Combine(ConventionScan.find_dir("Scripts"), "Modio.csproj"));

            Assert.That(project, Does.Not.Contain("<Compile "), "a list by hand can miss a new script");
            Assert.That(project, Does.Not.Contain("<EnableDefaultItems>false"), "every script is taken");
            Assert.That(project, Does.Contain("<LangVersion>9.0</LangVersion>"), "the C# of Unity 6000.3");
        }

        [TestCase("namespace A { class B : Unknown { void C() { } } }", false)]
        [TestCase("namespace A { class B : Unknown { void C() { var d = 1 } } }", true)]
        [TestCase("#if UNITY_EDITOR\nnamespace A;\nclass B : Unknown { }\n#endif", true)]
        [TestCase("namespace A { class B : Unknown { string C() => \"\"\"d\"\"\"; } }", true)]
        [TestCase("namespace A { record struct B(int C); }", true)]
        public void Read_Source_FindsOnlyFormAndVersionErrors(string source, bool wrong)
        {
            Assert.That(read(source, "mock.cs").Any(), Is.EqualTo(wrong));
        }

        [Test]
        public void EngineSources_ReadAsCSharpNine_HaveNoSyntaxError()
        {
            var files = new List<string>();
            foreach (var folder in new[] { "Runtime", "Editor", "TestBed" })
                files.AddRange(Directory.GetFiles(ConventionScan.find_dir(folder), "*.cs", SearchOption.AllDirectories));

            var found = new List<string>();
            foreach (var path in files)
                found.AddRange(read(File.ReadAllText(path), Path.GetFileName(path)));

            Assert.That(files, Is.Not.Empty);
            Assert.That(found, Is.Empty, string.Join("\n  ", found.Take(40)));
        }

        static IEnumerable<string> read(string source, string name)
        {
            var options = new CSharpParseOptions(
                languageVersion: LanguageVersion.CSharp9,
                preprocessorSymbols: new[] { "UNITY_5_3_OR_NEWER", "UNITY_EDITOR", "DEVELOPMENT_BUILD" });
            var tree = CSharpSyntaxTree.ParseText(source, options, path: name);
            var compilation = CSharpCompilation.Create("probe", new[] { tree },
                new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) },
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
            var form = tree.GetDiagnostics().Select(x => x.Id).ToHashSet();
            return compilation.GetDiagnostics()
                .Where(x => x.Severity == DiagnosticSeverity.Error)
                .Where(x => form.Contains(x.Id) || x.GetMessage(CultureInfo.InvariantCulture).Contains("not available in C# 9.0"))
                .Select(x => $"{name}:{x.Location.GetLineSpan().StartLinePosition.Line + 1} {x.Id}");
        }
    }
}
