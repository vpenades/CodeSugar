using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Text;
using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace CodeSugar
{
    
    public abstract class CodeInjectorGenerator : IIncrementalGenerator
    {
        // https://mstack.nl/blogs/source-generators-incremental/

        #region lifecycle
        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            // triggers | todo: get frameworks  
            var withLanguageDataProvider = context.GetLanguageVersionProvider();
            var withRootNamespace = context.GetRootNamespaceProvider();
            var withNugetPackages = context.GetPackageReferencesProvider();

            // combined triggers
            var provider = withRootNamespace
                .Combine(withLanguageDataProvider)
                .Combine(withNugetPackages);

            // executed on any triggers signal
            context.RegisterSourceOutput(provider,
                (ctx, args) =>
                {
                    var (rns, lang, nugets) = IncrementalValueProviders.Untangle(args);

                    _TryInjectSources(ctx, rns, lang, nugets);
                });
        }        

        #endregion

        #region API

        private void _TryInjectSources(SourceProductionContext context, string? rootNamespace, LanguageVersion lang, Dictionary<string,string> nupkgs)
        {
            var ns = rootNamespace?.Trim();

            if (string.IsNullOrWhiteSpace(ns))
            {                
                var ddd = new DiagnosticDescriptor("CSUGAR1000", "RootNamespace required.", "Define a <RootNamespace>namespace</RootNamespace> in the project.", "CodeSugar", DiagnosticSeverity.Error, true);
                context.ReportDiagnostic(Diagnostic.Create(ddd, null));
                return;
            }

            if (nupkgs.Count == 0) return;

            var cgc = new CodeGenerationContext(ns!, lang, nupkgs);

            InjectSources(context, cgc);
        }        

        protected abstract void InjectSources(SourceProductionContext context, CodeGenerationContext cgc);

        #endregion

        #region diagnostics

        protected static readonly DiagnosticDescriptor LogInfo1 = new DiagnosticDescriptor(
            id: "LOG001",
            title: "Generator Log",
            messageFormat: "Log del generador: {0}",
            category: "SourceGenerator",
            defaultSeverity: DiagnosticSeverity.Info,
            isEnabledByDefault: true);

        #endregion
    }

    public record CodeGenerationContext
    {
        public CodeGenerationContext(string? rootNameSpace, LanguageVersion langVersion, IReadOnlyDictionary<string, string> nugetPackages)
        {
            RootNameSpace = rootNameSpace?.Trim() ?? "CodeSugar";
            LangVersion = langVersion.MapSpecifiedToEffectiveVersion();            
            NugetPackages = nugetPackages;
        }

        public string RootNameSpace { get; }
        public LanguageVersion LangVersion { get; }        
        public IReadOnlyDictionary<string, string> NugetPackages { get; }

        public bool LangSupportsNullable => LangVersion >= LanguageVersion.CSharp8;
        public bool LangSupportsGenericAttrs => LangVersion >= LanguageVersion.CSharp11;

        /// <summary>
        /// Checks if the source code begins with a "// GENERATOR_REQUIRES: x x x" line with package requirements
        /// </summary>
        /// <param name="sourceCode"></param>
        /// <returns></returns>
        public bool CheckCodeRequirements(string sourceCode)
        {
            var commentLines = new List<string>();

            ReadOnlySpan<char> chars = sourceCode;

            while(chars.Length > 0)
            {
                if (char.IsWhiteSpace(chars[0]))
                {
                    chars = chars.Slice(1);
                    continue;
                }

                if (!chars.StartsWith("//")) break;

                var idx = chars.IndexOf('\n');
                if (idx < 0) break;

                var line = chars.Slice(0, idx).Trim();
                commentLines.Add(line.ToString());

                chars = chars.Slice(idx + 1);
            }

            // check nuget package requirements

            const string genr = "// GENERATOR_REQUIRES: ";

            foreach(var line in commentLines)
            {
                if (line.StartsWith(genr))
                {
                    var requiredPackages = line
                        .Substring(genr.Length)
                        .Split(null)
                        .Where(item => !string.IsNullOrWhiteSpace(item))
                        .ToList();

                    foreach(var rp in requiredPackages)
                    {
                        if (!NugetPackages.ContainsKey(rp)) return false;
                    }
                }
            }

            return true;
        }
    }

    record SemanticVersion : IComparable<SemanticVersion>
    {
        public static bool TryParse(string fullVersion, out SemanticVersion sv)
        {
            if (string.IsNullOrEmpty(fullVersion))
            {
                sv = Default100;
                return false;
            }

            var suffix = string.Empty;

            var sidx = fullVersion.IndexOf('-');
            if (sidx >= 0)
            {
                suffix = fullVersion.Substring(sidx + 1);
                fullVersion = fullVersion.Substring(0, sidx);
            }

            if (!Version.TryParse(fullVersion, out var version))
            {
                sv = Default100;
                return false;
            }

            sv = new SemanticVersion(version, suffix);
            return true;
        }

        private static readonly SemanticVersion Default100 = new SemanticVersion(new Version(1, 0, 0), string.Empty);

        private SemanticVersion(Version version, string suffix)
        {
            Version = version;
            Suffix = suffix;
        }

        public Version Version { get; } = new Version(1, 0, 0);

        public string Suffix { get; } = string.Empty;

        public int CompareTo(SemanticVersion other)
        {
            var r = this.Version.CompareTo(other.Version);
            if (r != 0) return r;

            var thisHasPrefix = !string.IsNullOrEmpty(this.Suffix);
            var otherHasPrefix = !string.IsNullOrEmpty(other.Suffix);
            if (!thisHasPrefix && !otherHasPrefix) return 0;

            r = thisHasPrefix.CompareTo(otherHasPrefix);
            if (r != 0) return r;

            // suffix rule comparison are tricky, but generally we're going to work with full versions

            return this.Suffix.CompareTo(other.Suffix, StringComparison.OrdinalIgnoreCase);
        }
    }

}
