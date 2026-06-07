# TaskFlow — Task Management Web App

A full-featured task management application built with **ASP.NET Core 8 MVC**, demonstrating clean architecture, Identity authentication, and Entity Framework Core with SQLite.

## Features

- **User Authentication** — Register, login, and logout using ASP.NET Core Identity
- **Task CRUD** — Create, read, update, and delete tasks
- **Priority Levels** — Low / Medium / High with visual color coding
- **Status Tracking** — To Do → In Progress → Done
- **Due Dates** — Overdue detection with visual alerts
- **Categories** — Custom color-coded categories per user
- **Dashboard** — Real-time stats and recent task overview
- **Responsive UI** — Bootstrap 5 with sidebar navigation

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 MVC |
| ORM | Entity Framework Core 8 |
| Database | SQLite (easy local setup) |
| Auth | ASP.NET Core Identity |
| Frontend | Bootstrap 5, Font Awesome |
| Architecture | Service Layer + Repository Pattern |

## Project Structure

```
TaskManagerApp/
├── Controllers/         # MVC Controllers
│   ├── HomeController.cs
│   ├── TasksController.cs
│   └── AuthController.cs
├── Models/              # Domain models
├── ViewModels/          # Form/display view models
├── Services/            # Business logic layer
│   └── TaskService.cs
├── Data/                # DbContext
│   └── AppDbContext.cs
├── Views/               # Razor views
│   ├── Home/
│   ├── Tasks/
│   └── Auth/
└── wwwroot/             # Static assets
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run Locally

```bash
# Clone the repository
git clone https://github.com/Mahmood-Alduhoun/TaskManagerApp.git
cd TaskManagerApp

# Restore dependencies
dotnet restore

# Run (migrations apply automatically on startup)
dotnet run
```

Open your browser at `https://localhost:5001`

### First Use

1. Click **Get Started** to register a new account
2. Create your first task from the dashboard
3. Use filters to view tasks by status

## Screenshots

> Dashboard with task stats and recent activity

> Task list with priority color coding and filters

> Clean login/register pages

## Author

**Mahmood Alduhoun**  
Master's Student in Computer Science — Warsaw University of Technology  
[LinkedIn](https://www.linkedin.com/in/mahmood-alduhoun) | [GitHub](https://github.com/Mahmood-Alduhoun)

## License

MIT License
