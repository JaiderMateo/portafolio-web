namespace Portfolio.Domain.Entities;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public SkillCategory Category { get; set; }
    public string IconName { get; set; } = string.Empty;
    public int Proficiency { get; set; }
    public int OrderIndex { get; set; }
}
