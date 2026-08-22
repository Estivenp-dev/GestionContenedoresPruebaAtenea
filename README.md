# Container Flow Management

Workflow-based container tracking system built with ASP.NET Core MVC, Entity Framework Core and SQL Server.

The application models a controlled logistics workflow where containers move through a predefined sequence of operational steps, with sub-process tracking and business rules enforced at the application layer.

## Overview

The system allows users to create and monitor containers throughout their operational lifecycle.

Each container maintains:

- Its current workflow step.
- Its overall process status.
- The sub-processes associated with the current step.
- Its progress through the defined workflow.

The main goal is to ensure that the workflow is executed consistently while keeping business rules separated from the presentation layer.

## Key Features

- Container creation and management.
- Sequential workflow management.
- Current-step tracking.
- Sub-process registration for each workflow step.
- Dynamic workflow progress indicator.
- Container detail view.
- Workflow advancement.
- Business rule validation at the application layer.
- Entity Framework Core database migrations.

## Business Rules

The application enforces the following workflow constraints:

- A container can only advance to the next defined step.
- Workflow steps cannot be skipped.
- Completed workflow steps cannot be reverted.
- Completed workflows cannot be modified.
- Sub-processes are associated with the current workflow step.
- Workflow validation is handled outside the presentation layer.

These rules are implemented in the application layer rather than directly in the UI.

## Architecture

The project follows a layered architecture inspired by Clean Architecture principles.

```text
┌──────────────────────────────┐
│        Web / Presentation    │
│ Controllers · Views · ViewModels │
└──────────────┬───────────────┘
               │
┌──────────────▼───────────────┐
│          Application         │
│ Use Cases · Business Rules   │
│ Services · Repository Contracts │
└──────────────┬───────────────┘
               │
┌──────────────▼───────────────┐
│            Domain            │
│     Business Entities        │
└──────────────▲───────────────┘
               │
┌──────────────┴───────────────┐
│        Infrastructure        │
│ EF Core · SQL Server · Data  │
└──────────────────────────────┘
