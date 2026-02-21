# Interactive Portfolio Website

A modern, enterprise-grade ASP.NET Core web application showcasing a professional portfolio. Built with .NET 10.0, featuring database support, authentication, API endpoints, comprehensive logging, and responsive design.

## Features

### Core Features
- **Hero Section** - Eye-catching landing area with call-to-action
- **Portfolio Projects** - Interactive project showcase with filtering and database storage
- **Skills Section** - Professional skills with proficiency indicators
- **Contact Form** - Functional contact form with email notifications
- **Responsive Design** - Mobile-friendly layout using Bootstrap 5
- **Smooth Animations** - Engaging animations and transitions throughout
- **Modern UI** - Clean, professional design with gradient accents
- **SEO Optimized** - Meta tags and structured data for search engines

### Advanced Features
- **Entity Framework Core** - Database support for projects, skills, and contacts
- **Identity & Authentication** - Admin login system for content management
- **Email Service** - SendGrid integration for contact form notifications
- **RESTful API** - Complete API endpoints for CRUD operations
- **Logging** - Serilog integration for comprehensive error tracking
- **Unit Tests** - xUnit test project with sample test cases
- **Docker Support** - Containerization for easy deployment
- **Admin Dashboard** - Manage portfolio content (authentication required)

## Technology Stack

- **Backend**: 
  - ASP.NET Core (.NET 10.0)
  - C# 13
  - Entity Framework Core with SQLite
  - ASP.NET Identity
  - Serilog for logging
  - SendGrid for email
  
- **Frontend**: 
  - HTML5
  - CSS3 (Custom + Bootstrap 5)
  - Vanilla JavaScript
  - Font Awesome icons

- **Architecture**: 
  - MVC (Model-View-Controller)
  - RESTful API
  - Dependency Injection

- **DevOps**:
  - Docker & Docker Compose
  - Automated logging

## Project Structure

```
/Controllers           - API and MVC controllers
/Data                  - Database context and migrations
/Models                - Entity models (Project, Skill, Contact)
/Services              - Business services (EmailService)
/Views                 - Razor views and layouts
/wwwroot               - Static files
  /css                 - Stylesheets
  /js                  - JavaScript (contact-form.js)
/Demo.Tests            - Unit tests
Dockerfile             - Docker configuration
docker-compose.yml     - Docker Compose orchestration
.env.example           - Environment variables template
```

## Getting Started

### Prerequisites
- .NET 10.0 SDK or later
- (Optional) Docker Desktop for containerization
- (Optional) SendGrid account for email functionality

### Installation

1. Clone or download the project
2. Navigate to the project directory:
   ```bash
   cd Demo
   ```

3. Restore dependencies:
   ```bash
   dotnet restore
   ```

### Configuration

1. Update `appsettings.json` with your SendGrid API key:
   ```json
   "SendGrid": {
     "ApiKey": "YOUR_SENDGRID_API_KEY",
     "FromEmail": "noreply@yourportfolio.com",
     "FromName": "Your Portfolio"
   }
   ```

2. (Optional) Create `.env` file from `.env.example` for Docker

### Build

```bash
dotnet build
```

### Database Setup

The application uses SQLite and will automatically create the database on first run. To manually create migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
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

### Run Tests

```bash
dotnet test Demo.Tests/Demo.Tests.csproj
```

## API Endpoints

### Projects
- `GET /api/projects` - Get all projects
- `GET /api/projects/{id}` - Get project by ID
- `POST /api/projects` - Create new project (requires auth)
- `PUT /api/projects/{id}` - Update project (requires auth)
- `DELETE /api/projects/{id}` - Delete project (requires auth)

### Skills
- `GET /api/skills` - Get all skills
- `GET /api/skills/{id}` - Get skill by ID
- `POST /api/skills` - Create new skill (requires auth)
- `PUT /api/skills/{id}` - Update skill (requires auth)
- `DELETE /api/skills/{id}` - Delete skill (requires auth)

### Contacts
- `GET /api/contacts` - Get all contact submissions (requires auth)
- `POST /api/contacts` - Submit contact form
- `PUT /api/contacts/{id}/read` - Mark as read (requires auth)
- `DELETE /api/contacts/{id}` - Delete contact (requires auth)

## Docker Deployment

### Build Docker Image

```bash
docker build -t portfolio:latest .
```

### Run with Docker Compose

```bash
docker-compose up -d
```

Access the application at `http://localhost:5000`

### Environment Variables for Docker

Create a `.env` file:
```
SENDGRID_API_KEY=your_api_key
SENDGRID_FROM_EMAIL=noreply@yourportfolio.com
ASPNETCORE_ENVIRONMENT=Production
```

## Customization

### Adding New Projects

Use the API endpoint:
```bash
curl -X POST https://localhost:5001/api/projects \
  -H "Content-Type: application/json" \
  -d '{
    "title": "New Project",
    "description": "Description",
    "category": "Web App",
    "imageUrl": "/images/project.jpg",
    "githubLink": "https://github.com/...",
    "demoLink": "https://demo.example.com",
    "technologies": ["Tech1", "Tech2"]
  }'
```

Or add to database through admin dashboard after authentication.

### Adding New Skills

Similar to projects, use:
```bash
curl -X POST https://localhost:5001/api/skills \
  -H "Content-Type: application/json" \
  -d '{
    "name": "New Skill",
    "proficiency": 85,
    "category": "Language"
  }'
```

### Styling

Modify `wwwroot/css/site.css` to change colors, fonts, and layouts. CSS variables are defined at the top for easy customization:

```css
:root {
    --primary-color: #007bff;
    --secondary-color: #6c757d;
    /* ... other variables ... */
}
```

## Logging

Logs are stored in the `logs/` directory as rolling daily files. Configure in `appsettings.json`:

```json
"Serilog": {
  "MinimumLevel": "Information",
  "WriteTo": [
    { "Name": "Console" },
    { "Name": "File", "Args": { "path": "logs/portfolio-.txt" } }
  ]
}
```

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Deployment Options

### Azure App Service
```bash
dotnet publish -c Release -o ./publish
# Upload to Azure App Service
```

### Docker
See Docker Deployment section above

### Traditional Hosting
```bash
dotnet publish -c Release
# Copy 'publish' folder to hosting server
```

## Testing

Run all tests:
```bash
dotnet test
```

Run specific test file:
```bash
dotnet test Demo.Tests/UnitTests.cs
```

## Troubleshooting

### Database Issues
```bash
# Reset database
rm portfolio.db
dotnet ef database update
```

### Port Already in Use
```bash
# Use different ports
dotnet run --urls="http://localhost:5002"
```

### SendGrid Email Not Working
- Verify API key in `appsettings.json`
- Check SendGrid account status and API key validity
- Review logs in `logs/` directory

## Learn More

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [ASP.NET Identity](https://docs.microsoft.com/aspnet/core/security/authentication/identity)
- [Serilog Documentation](https://serilog.net/)
- [Docker Documentation](https://docs.docker.com/)
- [SendGrid Documentation](https://sendgrid.com/docs/)

## Contributing

Contributions are welcome! Please feel free to submit pull requests or open issues.

## License

This project is open source and available under the MIT License.

## Author

Nafis Arafat - [GitHub](https://github.com/nafeesarafat)

---

**Last Updated**: February 21, 2026
