namespace Portfolio.Domain.Entities;

public class Experience
{
    public int Id { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool Current { get; set; }
    public List<string> TechStack { get; set; } = [];
    public int OrderIndex { get; set; }
}
