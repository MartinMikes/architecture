# Architecture overview - default dotnet templates

Comparison of different dotnet web app architecture templates.

## Version 2026 — dotnet 10 + Ardalis Clean Architecture templates

First, install dotnet 10 and the [Ardalis Clean Architecture](https://github.com/ardalis/cleanarchitecture) templates from NuGet:

```powershell
# Full Clean Architecture template
dotnet new install Ardalis.CleanArchitecture.Template

# Minimal Clean Architecture template  
dotnet new install Ardalis.MinimalClean.Template
```

If needed, list all available templates:

```powershell
# List all available templates
dotnet new list
```

All projects in folder 2026 were initialized using commands:

```powershell
dotnet new clean-arch -o Ardalis.CleanArchitecture
dotnet new min-clean -o Ardalis.MinimalClean
dotnet new web -o ASP.NET.Core.Empty
dotnet new webapiaot -o ASP.NET.Core.Web.API.Native.AOT
dotnet new blazorwasm -o Blazor.WebAssembly
dotnet new grpc -o ASP.NET.Core.gRPC.Service
dotnet new mvc -o ASP.NET.Core.MVC
dotnet new webapp -o ASP.NET.Core.Razor
dotnet new webapi -o ASP.NET.Core.WebApi
```
