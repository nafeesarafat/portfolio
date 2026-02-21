namespace Demo.Models;

public class Skill
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Proficiency { get; set; } // 0-100
    public required string Category { get; set; } // Frontend, Backend, Tools, etc
}
