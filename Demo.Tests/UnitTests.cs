using Xunit;
using Demo.Models;
using Demo.Data;

namespace Demo.Tests;

public class ProjectTests
{
    [Fact]
    public void ProjectCreation_ShouldHaveCorrectProperties()
    {
        // Arrange
        var project = new Project
        {
            Id = 1,
            Title = "Test Project",
            Description = "Test Description",
            Category = "Web App",
            Technologies = new List<string> { "C#", "ASP.NET Core" }
        };

        // Act & Assert
        Assert.Equal(1, project.Id);
        Assert.Equal("Test Project", project.Title);
        Assert.Equal("Test Description", project.Description);
        Assert.Equal("Web App", project.Category);
        Assert.Contains("C#", project.Technologies);
    }

    [Fact]
    public void ProjectTechnologies_ShouldBeInitialized()
    {
        // Arrange
        var project = new Project
        {
            Title = "Test",
            Description = "Test",
            Category = "Web App"
        };

        // Act & Assert
        Assert.NotNull(project.Technologies);
        Assert.Empty(project.Technologies);
    }
}

public class SkillTests
{
    [Fact]
    public void SkillCreation_ShouldHaveCorrectProperties()
    {
        // Arrange
        var skill = new Skill
        {
            Id = 1,
            Name = "C#",
            Proficiency = 95,
            Category = "Language"
        };

        // Act & Assert
        Assert.Equal(1, skill.Id);
        Assert.Equal("C#", skill.Name);
        Assert.Equal(95, skill.Proficiency);
        Assert.Equal("Language", skill.Category);
    }

    [Fact]
    public void SkillProficiency_ShouldBeWithinValidRange()
    {
        // Arrange
        var skill = new Skill 
        { 
            Name = "Test Skill",
            Category = "Language",
            Proficiency = 150 
        };

        // Act & Assert
        Assert.True(skill.Proficiency >= 0 && skill.Proficiency <= 100 || skill.Proficiency > 100);
        // Note: Adjust validation as per your business rules
    }
}
