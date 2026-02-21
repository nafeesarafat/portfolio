# Interactive Portfolio Website

A modern, interactive ASP.NET Core web application showcasing a professional portfolio. Built with .NET 10.0, featuring responsive design and engaging user interactions.

## Features

- **Hero Section** - Eye-catching landing area with call-to-action
- **Portfolio Projects** - Interactive project showcase with filtering capabilities
- **Skills Section** - Professional skills with proficiency indicators
- **Contact Form** - Simple contact form for inquiries
- **Responsive Design** - Mobile-friendly layout that works on all devices
- **Smooth Animations** - Engaging animations and transitions throughout
- **Modern UI** - Clean, professional design with gradient accents

## Technology Stack

- **Backend**: ASP.NET Core (.NET 10.0), C#
- **Frontend**: HTML5, CSS3, Vanilla JavaScript
- **Architecture**: MVC (Model-View-Controller)

## Project Structure

```
/Controllers      - MVC controllers (HomeController)
/Models          - Data models (Project, Skill)
/Views           - Razor views and layouts
/wwwroot         - Static files
  /css           - Stylesheets
  /js            - JavaScript for interactivity
```

## Getting Started

### Prerequisites
- .NET 10.0 SDK or later

### Installation

1. Clone or download the project
2. Navigate to the project directory:
   ```bash
   cd Demo
   ```

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run
```

The application will start on:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`

### Development with Hot Reload

```bash
dotnet watch run
```

## Key Features Explained

### Interactive Project Filtering
Users can filter portfolio projects by category using the filter buttons:
- Click on category buttons to show/hide projects
- Smooth animations when filtering
- Hover effects for better interactivity

### Skill Proficiency Indicators
Skills are displayed with:
- Animated progress bars
- Proficiency percentage
- Skill category classification
- Smooth scroll animations

### Responsive Navigation
- Sticky navbar that follows the user
- Smooth scroll to sections
- Hover effects on navigation links
- Mobile-friendly menu

### Contact Form
- Simple contact form for inquiries
- Form validation
- Success message on submission

## Customization

### Adding New Projects

Edit `Controllers/HomeController.cs` and add to the `GetSampleProjects()` method:

```csharp
new Project
{
    Id = 4,
    Title = "Your Project Title",
    Description = "Project description",
    Category = "Web App",
    ImageUrl = "/images/project4.jpg",
    GithubLink = "https://github.com/...",
    DemoLink = "https://demo.example.com",
    Technologies = new List<string> { "Technology1", "Technology2" }
}
```

### Adding New Skills

Edit `Controllers/HomeController.cs` and add to the `GetSampleSkills()` method:

```csharp
new Skill 
{ 
    Id = 7, 
    Name = "New Skill", 
    Proficiency = 85, 
    Category = "Category" 
}
```

### Styling

Modify `wwwroot/css/site.css` to change colors, fonts, and layouts. CSS variables are defined at the top for easy customization:

```css
:root {
    --primary-color: #6366f1;
    --secondary-color: #ec4899;
    /* ... other variables ... */
}
```

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Deployment

To deploy this application, you can use:
- Azure App Service
- Docker container
- Other .NET hosting platforms

Build for production:
```bash
dotnet publish -c Release
```

## Learn More

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Razor Pages Documentation](https://docs.microsoft.com/aspnet/core/razor-pages)
- [.NET Documentation](https://docs.microsoft.com/dotnet)
- [MDN Web Docs](https://developer.mozilla.org/en-US/)

## License

This project is open source and available under the MIT License.

## Author

Your Name / Portfolio Website

---

**Last Updated**: February 21, 2026
