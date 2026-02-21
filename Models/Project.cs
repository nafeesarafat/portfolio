namespace Demo.Models;

public class Project
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public string? ImageUrl { get; set; }
    public string? GithubLink { get; set; }
    public string? DemoLink { get; set; }
    public List<string> Technologies { get; set; } = new();
}
