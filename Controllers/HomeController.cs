using Microsoft.AspNetCore.Mvc;
using Demo.Models;

namespace Demo.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var projects = GetSampleProjects();
        var skills = GetSampleSkills();
        
        var viewModel = new { Projects = projects, Skills = skills };
        return View(viewModel);
    }

    private List<Project> GetSampleProjects()
    {
        return new List<Project>
        {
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
            },
            new Project
            {
                Id = 3,
                Title = "Analytics Dashboard",
                Description = "Interactive data visualization and analytics dashboard",
                Category = "Dashboard",
                ImageUrl = "/images/project3.jpg",
                GithubLink = "https://github.com",
                DemoLink = "https://demo.example.com",
                Technologies = new List<string> { "ASP.NET Core", "D3.js", "MongoDB" }
            }
        };
    }

    private List<Skill> GetSampleSkills()
    {
        return new List<Skill>
        {
            new Skill { Id = 1, Name = "C#", Proficiency = 95, Category = "Backend" },
            new Skill { Id = 2, Name = "ASP.NET Core", Proficiency = 90, Category = "Backend" },
            new Skill { Id = 3, Name = "JavaScript", Proficiency = 85, Category = "Frontend" },
            new Skill { Id = 4, Name = "React", Proficiency = 80, Category = "Frontend" },
            new Skill { Id = 5, Name = "SQL Server", Proficiency = 88, Category = "Database" },
            new Skill { Id = 6, Name = "Git", Proficiency = 92, Category = "Tools" }
        };
    }
}
