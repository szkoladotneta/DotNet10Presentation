namespace DotNet10Presentation.Models;

public class Feature
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Highlights { get; set; } = new();
    public List<CodeSample> CodeSamples { get; set; } = new();
    public bool ShowPlayground {get;set;} = true;
    public string? DemoComponent { get; set; }
    public bool IsNew { get; set; }
    public string? ExecutableCode { get; set; }
    public string? DemoUrl { get; set; }
    public string? DemoLabel { get; set; }
}
