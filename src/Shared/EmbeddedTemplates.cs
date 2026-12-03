using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.CodeAnalysis;

namespace CodeSugar
{
    static class EmbeddedTemplates
    {
        public static string[] GetEmbeddedTemplates(string name, Predicate<string> fileSelector)
        {
            var selfAssembly = typeof(EmbeddedTemplates).Assembly;

            var files = new List<string>();

            var globals = GetEmbeddedGlobalUsings();

            foreach (var resPath in selfAssembly.GetManifestResourceNames())
            {
                if (!resPath.EndsWith(".cs")) continue;

                if (resPath.EndsWith("GlobalUsings.cs")) continue; // special case

                if (!fileSelector(resPath)) continue;

                var code = _ReadCode(selfAssembly, resPath);

                code = _InjectGlobals(code, globals);

                files.Add(code);
            }

            return files.ToArray();
        }        


        private static string _InjectGlobals(string code, string globals)
        {
            if (string.IsNullOrWhiteSpace(globals)) globals = "// no Global usings found";
            else globals = "// Global Usings:\r\n\r\n" + globals;

            globals += "\r\n\r\n";

            var idx = code.IndexOf("namespace __CODESUGAR_ROOTNAMESPACE__");
            if (idx >= 0)
            {                
                code = code.Insert(idx, globals);
                return code;
            }

            code = globals + "\r\n\r\n" + code;

            return code;
        }


        private static string GetEmbeddedGlobalUsings()
        {
            try
            {
                var selfAssembly = typeof(EmbeddedTemplates).Assembly;

                var refPath = selfAssembly.GetManifestResourceNames().FirstOrDefault(item => item.EndsWith("GlobalUsings.cs"));
                if (string.IsNullOrWhiteSpace(refPath)) return string.Empty;

                var code = _ReadCode(selfAssembly, refPath);

                code = code.Replace("global ", "");

                return code;
            }
            catch (Exception ex)
            {
                return "// failed to parse GlobalUsings.cs";
            }
        }

        private static string _ReadCode(System.Reflection.Assembly selfAssembly, string resPath)
        {
            using (var s = selfAssembly.GetManifestResourceStream(resPath))
            {
                using (var t = new System.IO.StreamReader(s))
                {
                    return t.ReadToEnd();
                }
            }
        }
    }


}