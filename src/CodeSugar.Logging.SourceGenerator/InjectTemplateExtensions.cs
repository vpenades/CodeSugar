using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.CodeAnalysis;

namespace CodeSugar
{
    [Generator]
    public sealed class LoggingGenerator : CodeInjectorGenerator
    {
        protected override void InjectSources(SourceProductionContext context, CodeGenerationContext cgc)
        {
            ProcessTemplates(context, cgc, "Progress", n => n.Contains(".Progress."));            
        }

        private int _TemplateIndex = 0;

        private void ProcessTemplates(SourceProductionContext context, CodeGenerationContext cgc, string name, Predicate<string> nameChecker)
        {
            var processor = new TemplateCodeProcessor(cgc);

            processor.UsesNuget("log4net");

            foreach (var code in EmbeddedTemplates.GetEmbeddedTemplates(name, nameChecker))
            {
                if (!cgc.CheckCodeRequirements(code)) continue;

                var xcode = processor.ProcessTemplate(code);

                context.AddSource($"CodeSugar.{name}{_TemplateIndex}.g.cs", xcode);
                _TemplateIndex++;
            }
        }
    }
}
