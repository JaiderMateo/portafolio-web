namespace Portfolio.Domain.Entities;

public class Project
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LongDescription { get; set; } = string.Empty;
    public List<string> TechStack { get; set; } = [];
    public string? GitHubUrl { get; set; }
    public string? DemoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public bool Featured { get; set; }
    public int OrderIndex { get; set; }
    public DateTime CreatedAt { get; set; }
}
