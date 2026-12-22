# Tsebo

**A learning planner and knowledge-discovery platform for aspiring self-taught software engineers.**

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![PostgreSQL 18](https://img.shields.io/badge/PostgreSQL-18-4169E1?logo=postgresql&logoColor=white)
![Tests-xUnit](https://img.shields.io/badge/Testing-xUnit-2D3748)
![Docker](https://img.shields.io/badge/Docker-supported-2496ED?logo=docker&logoColor=white)
![Status](https://img.shields.io/badge/Status-In%20development-orange)

## About

Learning to write code is only one part of becoming a software engineer. Building reliable, maintainable and scalable systems also requires an understanding of computer science, software design, databases, testing, infrastructure, security and the practices that support software throughout its lifecycle.

For self-taught learners, the challenge is often not finding learning resources, but knowing **what to learn in the first place**.

Tsebo aims to address this challenge by providing a structured catalogue of software engineering knowledge alongside a personal learning planner. The catalogue exposes learners to modules, topics and individual concepts they may not otherwise encounter, while the planner allows them to turn those discoveries into manageable learning tasks.

Unlike a general-purpose task manager, Tsebo is designed not only to organise what a learner already knows they want to study, but also to help them discover what they have yet to explore.

The project is also an opportunity for me to deepen my understanding of backend software engineering using C# and the ASP.NET Core ecosystem, while applying the engineering practices that Tsebo is intended to encourage.

## How it works

The intended learning experience is:

1. **Discover** a module and explore its associated topics and concepts.
2. **Select** a concept to study.
3. **Plan** the learning activity by setting a deadline and priority.
4. **Track** progress by updating the task's status.
5. **Explore** further concepts to broaden and deepen understanding.

For example:

```text
Computer Science Fundamentals
└── Computational Complexity
    └── Logarithmic time complexity O(log n)
        └── Learning task
            ├── Deadline: 2027-01-15
            ├── Priority: High
            └── Status: InProgress
```

The knowledge catalogue and learning-task API are already implemented. Catalogue browsing through the API and a learner-facing interface remain future work.

## Knowledge catalogue

The initial catalogue contains **9 modules, 45 distinct topics and 352 concepts**, with 49 module-topic associations defined in the database seeder.

| Module code | Module | Example areas of study |
| --- | --- | --- |
| `CSF` | Computer Science Fundamentals | Data structures, algorithm analysis, complexity, operating systems, networking |
| `PLF` | Programming and Language Fundamentals | Programming paradigms, OOP, memory management, concurrency, type systems |
| `SDA` | Software Design and Architecture | SOLID, design patterns, domain-driven design, distributed systems |
| `DBE` | Database Engineering | Relational modelling, normalisation, SQL, transactions, indexing |
| `SQA` | Software Testing and Quality Assurance | Automated testing, TDD, BDD, test design, quality attributes |
| `DVI` | DevOps and Infrastructure | Git, CI/CD, containers, cloud infrastructure, observability |
| `SEC` | Software Security | Security fundamentals, identity and access management, cryptography, secure development |
| `SEP` | Software Engineering Practices | Requirements, project delivery, collaboration, maintainability, professional ethics |
| `APP` | Application Development | Web fundamentals, API engineering, frontend, backend, integration |

The catalogue is intended to evolve over time. It is a starting point for exploration, not an exhaustive curriculum or a measure of professional competence.

## Current features

- A relational knowledge catalogue with modules, topics and concepts.
- Many-to-many module-topic relationships, allowing topics to be shared across software engineering disciplines.
- Learning tasks associated with individual users and concepts.
- CRUD operations for learning tasks through an ASP.NET Core REST API.
- Optional deadlines, priorities and progress statuses.
- Duplicate-task detection using a composite key and repository-level checks.
- Centralised exception handling with structured `ProblemDetails` responses for missing and duplicate resources.
- Automatic database migrations and initial catalogue seeding on application startup.
- Repository-level and HTTP API integration tests backed by PostgreSQL.
- Docker and Docker Compose configuration for running the API and database together.
- A GitHub Actions workflow configured for build and test automation.

> [!IMPORTANT]
> Tsebo is currently a backend API under active development. Authentication and authorisation have not yet been implemented, and the existing endpoints operate on usernames supplied by callers. Run it only in a trusted local development environment until these features are in place.

## Technology stack

| Area | Technology |
| --- | --- |
| Language | C# |
| Web framework | ASP.NET Core Web API (.NET 10) |
| Data access | Entity Framework Core 10 |
| Database | PostgreSQL 18 (Docker configuration) |
| Database provider | Npgsql |
| Testing | xUnit, ASP.NET Core MVC Testing (`WebApplicationFactory`), Coverlet |
| Containerisation | Docker, Docker Compose |
| Automation | GitHub Actions |

## Architecture

The project currently uses a controller-based API with a repository service abstraction. Dependencies are registered through ASP.NET Core's built-in dependency injection container.

```mermaid
flowchart LR
    Client[HTTP client] --> Controller[UserTasksController]
    Controller --> Interface[IApplicationRepositoryService]
    Interface --> Service[AppRepositoryServiceImpl]
    Service --> Context[ApplicationDbContext]
    Context --> Database[(PostgreSQL)]
```

- **Controllers** handle HTTP requests, responses and routing.
- **DTOs** define the API request and response contracts.
- **Services** expose the repository operations and implement learning-task persistence and validation logic.
- **Entities** represent the domain's relational data model.
- **Repository** contains the EF Core database context, migration startup helper and catalogue seeder.
- **Exceptions** contains application-specific exceptions and the global exception handler.

### Data model

```mermaid
erDiagram
    Modules ||--o{ ModuleTopics : contains
    Topics ||--o{ ModuleTopics : belongs_to
    Topics ||--o{ Concepts : contains
    Users ||--o{ UserTasks : creates
    Concepts ||--o{ UserTasks : scheduled_as

    Modules {
        string ModuleCode PK
        string ModuleName
    }
    Topics {
        string TopicCode PK
        string TopicName
    }
    ModuleTopics {
        string ModuleCode PK,FK
        string TopicCode PK,FK
    }
    Concepts {
        string ConceptCode PK
        string ConceptName
        string TopicCode FK
    }
    Users {
        string Username PK
        string FirstName
        string LastName
    }
    UserTasks {
        string Username PK,FK
        string ConceptCode PK,FK
        date Deadline
        string Status
        string Priority
    }
```

A topic can belong to multiple modules through the `ModuleTopics` junction table, but each concept belongs to one topic. This prevents the need to duplicate a topic and its concepts when they are relevant to multiple disciplines.

The shared knowledge catalogue is separate from user-specific learning tasks. Each task has a composite primary key consisting of `Username` and `ConceptCode`, which allows different users to study the same concept independently while preventing a user from creating duplicate tasks for that concept.

## Getting started

### Prerequisites

- .NET 10 SDK
- A running PostgreSQL instance and a database for local development
- Git
- Docker and Docker Compose (optional alternative to running the application and database directly)

Clone the repository and run the following commands from its root directory.

### Option 1: Run locally with .NET

**1. Restore dependencies**

```bash
dotnet restore Tsebo.slnx
```

**2. Configure the PostgreSQL connection**

Create a PostgreSQL database named `TseboPrimaryDb`, then configure the connection string using .NET user secrets. Replace the placeholder credentials with your own local database credentials.

```bash
dotnet user-secrets set "ConnectionStrings:TseboPrimaryDb" "Host=localhost;Port=5432;Database=TseboPrimaryDb;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD" --project Tsebo/Tsebo.csproj
```

The database account must have permission to apply EF Core migrations. Keep real credentials out of source control.

**3. Run the API**

```bash
dotnet run --project Tsebo/Tsebo.csproj --launch-profile http
```

The API listens at `http://localhost:5041` with the HTTP launch profile.

On startup, the application applies its migrations and seeds the initial knowledge catalogue into empty catalogue tables. No separate seed script is required for a fresh database.

### Option 2: Run with Docker Compose

Docker Compose builds the API container and starts a PostgreSQL 18 container.

Before starting, review the development-only connection and database settings in [compose.yaml](compose.yaml). Use matching local database credentials for both services; do not reuse development credentials in production.

```bash
docker compose up --build
```

The API is exposed at `http://localhost:8080`.

PostgreSQL must be ready before the API can apply migrations. If the API starts before the database is ready, wait for PostgreSQL to initialise and restart the API service:

```bash
docker compose restart tseboapi
```

To stop the services:

```bash
docker compose down
```

See [README.Docker.md](README.Docker.md) for additional container-related notes.

## API reference

The current API exposes learning-task operations under `/tasks`.

| Method | Endpoint | Description | Success status |
| --- | --- | --- | --- |
| GET | `/tasks/{username}` | Retrieve all tasks for an existing user | 200 OK |
| GET | `/tasks?username={username}&conceptcode={conceptcode}` | Retrieve a particular learning task | 200 OK |
| POST | `/tasks` | Create a new learning task | 201 Created |
| PUT | `/tasks?username={username}&conceptcode={conceptcode}` | Update an existing learning task | 204 No Content |
| DELETE | `/tasks?username={username}&conceptcode={conceptcode}` | Delete a particular learning task | 204 No Content |
| DELETE | `/tasks/{username}` | Delete all tasks belonging to an existing user | 204 No Content |

The API returns `404 Not Found` for missing tasks or unknown users where explicitly checked, and `409 Conflict` when attempting to create a duplicate task.

### Example: Create a learning task

User registration is not yet available through the API. For a local demonstration, first insert a sample user into the development database after the application has applied its migrations:

```sql
INSERT INTO "Users" ("Username", "FirstName", "LastName")
VALUES ('learner@example.com', 'Demo', 'Learner')
ON CONFLICT ("Username") DO NOTHING;
```

Then use an existing concept code from the catalogue to create a task:

```bash
curl -i -X POST http://localhost:5041/tasks \
  -H "Content-Type: application/json" \
  -d '{
    "username": "learner@example.com",
    "conceptCode": "CSF-CX-C005",
    "deadline": "2027-01-15",
    "status": "InProgress",
    "priority": "High"
  }'
```

Retrieve the newly created task:

```bash
curl "http://localhost:5041/tasks?username=learner%40example.com&conceptcode=CSF-CX-C005"
```

Example response to the GET request:

```json
{
  "username": "learner@example.com",
  "conceptName": "Logarithmic time complexity O(log n)",
  "topicName": "Computational Complexity",
  "deadline": "2027-01-15",
  "status": "InProgress",
  "priority": "High"
}
```

When updating a task, keep the username and concept code in the request body consistent with the query parameters. The `deadline`, `status` and `priority` fields are optional; status and priority are currently stored as strings rather than enforced enumerations.

For a Docker-based run, substitute port `8080` in these requests.

## Testing

The [Tsebo.Tests](Tsebo.Tests/) project contains database-backed repository tests and HTTP integration tests. The API tests use a custom `WebApplicationFactory<Program>` to exercise the endpoints with an in-process test host.

The tests insert and remove fixture data, so configure a **separate, disposable PostgreSQL database** (for example, `TseboTestDb`). Do not use the development or production database for testing.

Set the test connection string through an environment variable.

Bash:

```bash
export ConnectionStrings__TseboTestDb="Host=localhost;Port=5432;Database=TseboTestDb;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD"
```

PowerShell:

```powershell
$env:ConnectionStrings__TseboTestDb = "Host=localhost;Port=5432;Database=TseboTestDb;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD"
```

Run the test project directly:

```bash
dotnet test Tsebo.Tests/Tsebo.Tests.csproj
```

Test scenarios include:

- Creating, retrieving, updating and deleting learning tasks.
- Retrieving and deleting all tasks for a user.
- Rejecting duplicate learning tasks.
- Handling requests for nonexistent users or tasks.
- Verifying HTTP status codes and persisted task data.

The repository includes a [GitHub Actions workflow](.github/workflows/ci-cd.yaml) for restoring, building and testing with a PostgreSQL service. The root solution currently references only the API project, so the workflow should be updated to explicitly run the test project or include it in the root solution.

## Repository structure

```text
Tsebo/
├── .github/
│   └── workflows/
│       └── ci-cd.yaml
├── Tsebo/
│   ├── Controllers/       # HTTP request handling
│   ├── DTOs/              # Request and response contracts
│   ├── Entities/          # Relational data models
│   ├── Exceptions/        # Application exception handling
│   ├── Migrations/        # EF Core database migrations
│   ├── Repository/        # DbContext, seeding and migration helper
│   ├── Services/          # Repository service interface and implementation
│   ├── Program.cs         # Application startup and configuration
│   └── Tsebo.csproj
├── Tsebo.Tests/           # Repository and HTTP API integration tests
├── Dockerfile
├── compose.yaml
├── Tsebo.slnx
└── README.md
```

## Roadmap

The following are planned directions for the project, rather than features of the current release.

- [ ] User registration, authentication and resource-level authorisation.
- [ ] Catalogue API endpoints for discovering and browsing modules, topics and concepts.
- [ ] A learner-facing interface for catalogue exploration and task management.
- [ ] Further expansion and refinement of the knowledge catalogue.
- [ ] Concept prerequisites and relationships to support discovery of related knowledge.
- [ ] Recommended learning resources and guided learning pathways.
- [ ] Progress tracking beyond task completion, including practice and understanding.
- [ ] Improved validation, API documentation, test coverage and deployment configuration.

## Project status

Tsebo is an early-stage personal software engineering project with a working foundation for knowledge modelling and learning-task management. Its long-term goal is to help self-directed learners navigate the wider discipline of software engineering and take greater ownership of their professional development.
