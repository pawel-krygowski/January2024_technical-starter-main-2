# Book Management — ASP.NET Core MVC exercise

A historical learning exercise in C# and ASP.NET Core MVC, extending a technical starter solution with a database-backed book catalogue. It is included as a record of technical learning, not as a production-ready portfolio project.

## What the repository contains

- Book catalogue listing
- Create, edit and delete operations for book records
- Model validation and MVC controllers
- Entity Framework Core, SQLite and database migrations

## Technology

| Area | Technology |
| --- | --- |
| Language | C# |
| Web framework | ASP.NET Core MVC |
| Data access | Entity Framework Core |
| Database | SQLite |
| Target framework | .NET 8 |

## Repository structure

- `June2023_technical/Controllers/` — web application and book catalogue actions
- `June2023_technical/Models/` — data models
- `June2023_technical/Data/` and `Migrations/` — database context and migrations
- `June2023_technical/Views/` — Razor views
- `January2024_technical.sln` — solution file

## Local setup (reference)

The solution targets .NET 8. The project file currently references Entity Framework Core 9.0.3 and SQLite. Use an isolated local checkout and a test database when experimenting.

```bash
git clone https://github.com/pawel-krygowski/January2024_technical-starter-main-2.git
cd January2024_technical-starter-main-2
dotnet restore January2024_technical.sln
dotnet build January2024_technical.sln
dotnet run --project June2023_technical/January2024_technical.csproj
```

Open the local address printed by the application, then navigate to `/Books/Index`. If the database schema is missing, review the existing migrations and apply them to a disposable local database using an EF Core CLI version compatible with the project's packages.

These are reference commands inferred from the solution and project files, not a verified installation guide. This historical snapshot has not been built or run again.

## Repository hygiene

A root `.gitignore` now excludes future local IDE files, build output and SQLite database files. Previously tracked generated files remain in the repository history and current snapshot. Do not commit local databases, secrets or generated files when experimenting.

## Status

Historical educational material. The original code and files are preserved. The build, dependency compatibility and runtime behavior have not been re-tested. Generated development files are retained in this snapshot; future cleanup should be performed separately.

Related repository: [technical starter solution](https://github.com/pawel-krygowski/January2024_technical-starter).

[Back to my GitHub profile](https://github.com/pawel-krygowski)
