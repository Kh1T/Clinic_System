# Clinic System

ASP.NET Core MVC application for managing clinic doctors, patients, and appointments.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Getting Started

Create your local environment file and set the database credentials:

```bash
cp .env.example .env
```

Then restore, build, and run:

```bash
dotnet restore
dotnet build --no-restore
dotnet run
```

Then open the HTTPS URL printed in the console.

## Project Structure

```
Controllers/   MVC controllers (Home, Doctors, Patients, Appointments)
Models/        Domain models
ViewModels/    View-specific models passed to Razor views
Views/         Razor views
wwwroot/       Static assets (CSS, JS, Bootstrap)
```

## Design System

The UI uses a calm, clinical palette built around medical teal with a slate neutral scale. These colors are defined as CSS custom properties in `wwwroot/css/site.css` under `:root`, so views and components should reference the variables rather than hardcoding hex values.


### Usage Guidelines

- Use `var(--app-primary)` for primary actions and active navigation; `var(--app-primary-dark)` only for hover/active states.
- Use `var(--app-accent)` sparingly for secondary actions, badges, and focus rings so teal remains the dominant brand color.
- Keep page backgrounds on `var(--app-bg)` and place content on `var(--app-surface)` cards to create depth without heavy shadows.
- Use `var(--app-border)` for all dividers, table borders, and input outlines.
- Use `var(--app-ink)` for headings and primary data, and `var(--app-muted)` for labels, timestamps, and helper text.

## Testing

```bash
dotnet test
```
