using System.Diagnostics;
using System.Text;
using DotNet10Presentation.Models;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace DotNet10Presentation.Services;

public class CodeExecutionService
{
    private readonly ScriptOptions _scriptOptions;

    public CodeExecutionService()
    {
        _scriptOptions = ScriptOptions.Default
            .WithLanguageVersion(LanguageVersion.Preview)
            .AddReferences(
                typeof(Console).Assembly,
                typeof(System.Linq.Enumerable).Assembly,
                typeof(System.Collections.Generic.List<>).Assembly
            )
            .AddImports(
                "System",
                "System.Collections.Generic",
                "System.Linq",
                "System.Text",
                "System.Threading.Tasks"
            );
    }

    public async Task<ExecutionResult> ExecuteAsync(string code)
    {
        var stopwatch = Stopwatch.StartNew();
        var output = new StringBuilder();

        try
        {
            // Redirect Console.WriteLine to capture output
            var originalOut = Console.Out;
            using var stringWriter = new StringWriter(output);
            Console.SetOut(stringWriter);

            try
            {
                var result = await CSharpScript.EvaluateAsync(code, _scriptOptions);

                // If the code returned a value, add it to output
                if (result != null)
                {
                    output.AppendLine(result.ToString());
                }
            }
            finally
            {
                Console.SetOut(originalOut);
            }

            stopwatch.Stop();

            return new ExecutionResult
            {
                Success = true,
                Output = output.ToString(),
                ExecutionTime = stopwatch.Elapsed
            };
        }
        catch (CompilationErrorException ex)
        {
            stopwatch.Stop();
            return new ExecutionResult
            {
                Success = false,
                Error = string.Join("\n", ex.Diagnostics.Select(d => d.ToString())),
                ExecutionTime = stopwatch.Elapsed
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return new ExecutionResult
            {
                Success = false,
                Error = $"{ex.GetType().Name}: {ex.Message}",
                ExecutionTime = stopwatch.Elapsed
            };
        }
    }
}
