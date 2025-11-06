namespace DotNet10Presentation.Models;

public class CodeSample
{
    public string Language { get; set; } = "csharp";
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? FileName { get; set; }
}
