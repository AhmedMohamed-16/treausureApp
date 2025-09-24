# TreasuryApp

Multi-project solution for Treasury management.

## Projects

- TreasuryApp.Server — ASP.NET Core Web API
- TreasuryApp.Data — EF Core data library
- TreasuryApp.Core — Domain models
- TreasuryApp.Client — Avalonia MVVM desktop app
- TreasuryApp.Tests — xUnit tests

## Quick Start

```bash
# Build all projects
dotnet build

# Run the server
dotnet run --project [TreasuryApp.Server](http://_vscodecontentref_/0)

# Run the desktop client
dotnet run --