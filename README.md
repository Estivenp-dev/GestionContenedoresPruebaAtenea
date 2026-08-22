# Container Flow Management

Workflow-based container tracking system built with ASP.NET Core MVC, Entity Framework Core and SQL Server.

## Overview

Container Flow Management is a web application designed to manage and track containers throughout a controlled and sequential logistics workflow.

Each container maintains its current workflow step and overall execution status, while associated subprocesses provide additional operational tracking and traceability.

The application enforces the defined workflow rules at the application layer, keeping business logic separated from the presentation layer.

## Key Features

* Container management
* Sequential workflow management
* Current workflow step tracking
* Subprocess registration for each workflow step
* Dynamic workflow progress tracking
* Container detail view
* Controlled workflow advancement
* Business rule validation
* Entity Framework Core database migrations

## Business Rules

The application enforces the following workflow constraints:

* Containers can only advance to the next defined step.
* Workflow steps cannot be skipped.
* Completed workflow steps cannot be reverted.
* Completed workflows cannot be modified.
* Subprocesses are associated with the current workflow step.
* Workflow validation is handled in the application layer rather than in the presentation layer.

## Architecture

The project follows a layered architecture inspired by Clean Architecture principles.

```text
┌─────────────────────────────────────┐
│          Web / Presentation         │
│     Controllers · Views · ViewModels│
└──────────────────┬──────────────────┘
                   │
                   ▼
┌─────────────────────────────────────┐
│             Application             │
│   Use Cases · Services · Contracts  │
│          Business Rules             │
└──────────────────┬──────────────────┘
                   │
                   ▼
┌─────────────────────────────────────┐
│               Domain                │
│       Business Entities & Rules     │
└──────────────────┬──────────────────┘
                   ▲
                   │
┌─────────────────────────────────────┐
│           Infrastructure            │
│      EF Core · SQL Server · Data    │
└─────────────────────────────────────┘
```

### Domain

Contains the core business entities and concepts involved in the container workflow.

### Application

Contains application services, workflow logic and business rule validation.

### Infrastructure

Contains persistence-related implementations and Entity Framework Core configuration.

### Web

Contains the ASP.NET Core MVC presentation layer, including controllers, views and view models.

## Workflow Model

The container lifecycle is represented as an ordered sequence of workflow steps.

```text
Container
   │
   ▼
Current Step
   │
   ├── Subprocesses
   │
   ▼
Next Step
   │
   ▼
Next Step
   │
   ▼
Completed
```

A container can only advance to the next valid step in the workflow.

This prevents invalid transitions and maintains consistency throughout the process.

## Subprocesses

Each workflow step can contain one or more subprocesses.

Subprocesses represent validations, confirmations or operational activities associated with the current workflow step.

They are registered for control and traceability without preventing the main workflow from progressing.

## User Interface

The application provides:

* Container listing
* Container creation
* Container detail view
* Current workflow step visualization
* Overall process status
* Workflow progress indicator
* Subprocess registration
* Workflow advancement

The progress indicator is calculated dynamically based on the container's current position within the workflow.

## Technology Stack

| Category             | Technology                                           |
| -------------------- | ---------------------------------------------------- |
| Language             | C#                                                   |
| Framework            | ASP.NET Core MVC                                     |
| Runtime              | .NET                                                 |
| ORM                  | Entity Framework Core                                |
| Database             | SQL Server                                           |
| Views                | Razor Views                                          |
| UI                   | HTML, CSS, Bootstrap                                 |
| Dependency Injection | ASP.NET Core built-in DI                             |
| Architecture         | Layered Architecture / Clean Architecture principles |
| Patterns             | Repository Pattern, Application Services             |

## Project Structure

```text
container-flow-management/
│
├── SeguimientoContenedores.Application/
│   └── Application services and business logic
│
├── SeguimientoContenedores.Domain/
│   └── Core business entities
│
├── SeguimientoContenedores.web/
│   └── ASP.NET Core MVC presentation layer
│
├── SeguiminetoContenedores.Infrastructure/
│   └── Persistence and infrastructure implementations
│
├── .gitignore
└── README.md
```

## Database

The application uses SQL Server as its persistence layer and Entity Framework Core for data access and database migrations.

The database includes the main container information and related subprocess records required to track the workflow.

## Getting Started

### Prerequisites

Before running the application, make sure you have:

* .NET SDK installed
* SQL Server or SQL Server Express
* Visual Studio or another compatible .NET IDE

### Clone the Repository

```bash
git clone https://github.com/Estivenp-dev/container-flow-management.git
cd container-flow-management
```

### Configure the Database

Configure the SQL Server connection string in the web project's application configuration.

### Restore Dependencies

```bash
dotnet restore
```

### Apply Entity Framework Core Migrations

From the appropriate project/solution context, run:

```bash
dotnet ef database update
```

If the Entity Framework Core CLI is not installed:

```bash
dotnet tool install --global dotnet-ef
```

### Run the Application

```bash
dotnet run
```

Alternatively, open the solution in Visual Studio and run the web project.

## Design Principles

The project applies several software engineering principles:

* Separation of concerns
* Business logic isolated from presentation
* Repository contracts for data access abstraction
* Application services for use-case orchestration
* View models for presentation concerns
* Dependency injection
* Centralized workflow definitions
* Validation of business rules at the application layer

## What This Project Demonstrates

This project demonstrates practical experience with:

* C# and .NET
* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* Layered architecture
* Clean Architecture principles
* Repository Pattern
* Application Services
* Dependency Injection
* Workflow and state management
* Domain-specific business rules
* Separation of business logic from presentation

## Project Status

This repository represents a technical case study focused on backend architecture, workflow modeling and business rule implementation using the .NET ecosystem.

## Author

**Estiven Parra**

Software Developer | Full Stack & Backend

* LinkedIn: https://www.linkedin.com/in/estivenparradev/
* GitHub: https://github.com/Estivenp-dev
* Email: [estiven.parra.dev@gmail.com](mailto:estiven.parra.dev@gmail.com)
