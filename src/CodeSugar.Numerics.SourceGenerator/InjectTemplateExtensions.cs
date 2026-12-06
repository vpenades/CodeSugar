using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.CodeAnalysis;

namespace CodeSugar
{
    [Generator]
    public sealed class NumericsGenerator : CodeInjectorGenerator
    {
        protected override void InjectSources(SourceProductionContext context, CodeGenerationContext cgc)
        {
            ProcessTemplates(context, cgc,"Vectors", n => n.Contains(".Templates.Vectors."));
            ProcessTemplates(context, cgc,"Matrices", n => n.Contains(".Templates.Matrices."));

            ProcessTemplates(context, cgc,"NCalc", n => n.Contains(".Templates.NCalc."));

            ProcessTemplates(context, cgc, "Tensors", n => n.Contains(".Templates.Tensors."));
            ProcessTemplates(context, cgc, "OnnxRuntime", n => n.Contains(".Templates.OnnxRuntime."));            
        }

        private int _TemplateIndex = 0;

        private void ProcessTemplates(SourceProductionContext context, CodeGenerationContext cgc, string name, Predicate<string> nameChecker)
        {
            var processor = new TemplateCodeProcessor(cgc);

            processor.UsesNuget("System.Numerics.Tensors");
            processor.UsesNuget("Microsoft.ML.OnnxRuntime.Managed");
            processor.UsesNuget("MathNet.Numerics");
            processor.UsesNuget("NCalc");            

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
