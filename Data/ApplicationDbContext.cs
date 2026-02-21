using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Demo.Models;

namespace Demo.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<Skill> Skills { get; set; } = null!;
    public DbSet<Contact> Contacts { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Seed sample data
        builder.Entity<Project>().HasData(
            new Project
            {
                Id = 1,
                Title = "E-Commerce Platform",
                Description = "Full-stack e-commerce application with product catalog and checkout",
                Category = "Web App",
                ImageUrl = "/images/project1.jpg",
                GithubLink = "https://github.com",
                DemoLink = "https://demo.example.com",
                Technologies = new List<string> { "ASP.NET Core", "React", "SQL Server" }
            },
            new Project
            {
                Id = 2,
                Title = "Task Management Tool",
                Description = "Real-time task management application with team collaboration",
                Category = "Web App",
                ImageUrl = "/images/project2.jpg",
                GithubLink = "https://github.com",
                DemoLink = "https://demo.example.com",
                Technologies = new List<string> { "ASP.NET Core", "Vue.js", "PostgreSQL" }
            }
        );

        builder.Entity<Skill>().HasData(
            new Skill { Id = 1, Name = "C#", Proficiency = 95, Category = "Language" },
            new Skill { Id = 2, Name = "ASP.NET Core", Proficiency = 90, Category = "Framework" },
            new Skill { Id = 3, Name = "JavaScript", Proficiency = 85, Category = "Language" }
        );
    }
}
