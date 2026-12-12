# EF Core — Zero to Hero

A practical companion to my EF Core learning notes. The Notion page explains the theory; this repository **proves the behavior with runnable experiments** and applies the concepts in a small PostgreSQL-backed API.

> 📘 Theory notes: [EF Core — Zero-to-Hero (Notion)](https://app.notion.com/p/EF-Core-Zero-to-Hero-3e5b71edad8c81859765dd9a334bbdd6?source=copy_link)

## What this repo demonstrates

- EF Core model building and Fluent API
- LINQ → `IQueryable` → SQL translation
- migrations and model snapshots
- change tracking and entity states
- eager/explicit loading and N+1 reasoning
- relationship fixup and FK management
- transactions and atomicity
- optimistic concurrency and lost-update detection
- projection, pagination, no-tracking, split queries, and indexes
- `DbContext` lifetime, repository trade-offs, and production practices

## The mental model

```mermaid
flowchart TD
    A[C# Entities] --> B[EF Core Model]
    C[Conventions] --> B
    D[Fluent API] --> B

    B --> E[DbContext / DbSet]
    E --> F[IQueryable + LINQ]
    F --> G[Expression Tree]
    G --> H[EF Core Query Pipeline]
    H --> I[Npgsql Provider]
    I --> J[(PostgreSQL)]
    J --> K[Rows]
    K --> L[Materialization]
    L --> M[Entities / DTOs]

    E --> N[Change Tracker]
    N --> O[SaveChangesAsync]
    O --> I

    B --> P[Model Snapshot]
    P --> Q[Migrations]
    Q --> J
```

### Three distinct paths

```text
READ
DbSet → IQueryable → expression tree → EF Core + model → Npgsql → PostgreSQL → rows → entities/DTOs

WRITE
tracked entities → change detection → SaveChangesAsync → INSERT/UPDATE/DELETE → transaction → PostgreSQL

SCHEMA
entities/configuration → EF model → snapshot comparison → migration → database update → PostgreSQL schema
```

## Repository map

```text
efcore-zero-to-hero/
├── README.md
├── MEETING-DEMO.md
├── docker-compose.yml
├── docker/
│   └── init/01-create-databases.sql
├── docs/
│   ├── ef-core-big-picture.md
│   └── migrations.md
├── labs/
│   └── EfCoreLabs/
│       ├── Labs/
│       │   ├── Lab01_QueryPipeline.cs
│       │   ├── Lab02_ChangeTracking.cs
│       │   ├── Lab03_RelatedData.cs
│       │   ├── Lab04_Relationships.cs
│       │   ├── Lab05_Transactions.cs
│       │   ├── Lab06_Concurrency.cs
│       │   └── Lab07_Performance.cs
│       └── ...
└── src/
    └── GameHub/
        ├── GameHub.Core/
        ├── GameHub.Infrastructure/
        └── GameHub.API/
```

## Tech stack

- .NET 10
- EF Core 10
- PostgreSQL 17
- Npgsql EF Core provider
- ASP.NET Core Controllers
- Docker Compose

## Start PostgreSQL

From the repository root, copy `.env.example` to an ignored `.env` file and set `POSTGRES_PASSWORD` to a unique local password. For a fresh setup, this example creates the file without printing the password.

```sh
if [ ! -f .env ]; then
    (umask 077; printf 'POSTGRES_PASSWORD=%s\n' "$(openssl rand -hex 24)" > .env)
fi
docker compose up -d postgres
```

The database listens on loopback port 5432 with the local role `efcore`. The init script creates `efcore_labs` for the disposable exercises and `gamehub` for the API. The environment variable initializes new volumes. An existing PostgreSQL volume keeps the role password it already has until you change it in the database.

Load your locally generated value for the shell examples below.

```sh
set -a
. ./.env
set +a
```

## Run the labs

```bash
export LABS_CONNECTION_STRING="Host=127.0.0.1;Port=5432;Database=efcore_labs;Username=efcore;Password=$POSTGRES_PASSWORD"
cd labs/EfCoreLabs
dotnet restore
dotnet run -- 01
```

Available labs:

| Lab | Concept | Main question |
| --- | --- | --- |
| `01` | Query pipeline | When does SQL actually execute? |
| `02` | Change tracking | How do entity states change? |
| `03` | Related data | Include vs explicit loading vs projection |
| `04` | Relationships | How do FK and navigations stay synchronized? |
| `05` | Transactions | How can multiple saves still be one atomic operation? |
| `06` | Concurrency | How does EF detect a stale update? |
| `07` | Performance | How do query shape and indexes affect work? |

Run all labs:

```bash
dotnet run -- all
```

> Each lab resets only the `efcore_labs` database so the experiment is deterministic.

## Run GameHub

```bash
export ConnectionStrings__DefaultConnection="Host=127.0.0.1;Port=5432;Database=gamehub;Username=efcore;Password=$POSTGRES_PASSWORD"
cd src/GameHub

dotnet restore

dotnet ef migrations add InitialCreate \
  -p GameHub.Infrastructure \
  -s GameHub.API

dotnet ef database update \
  -p GameHub.Infrastructure \
  -s GameHub.API

dotnet run --project GameHub.API
```

## Why GameHub?

A todo list would not exercise enough EF Core behavior. GameHub uses a small game/tournament domain:

```mermaid
classDiagram
    Tournament "1" --> "many" Match
    Match "1" --> "many" MatchPlayer
    Player "1" --> "many" MatchPlayer

    class Player {
      int Id
      string Username
      int Wins
      int Losses
      Guid Version
    }

    class Tournament {
      int Id
      string Name
      DateTime StartsAt
    }

    class Match {
      int Id
      int TournamentId
      MatchStatus Status
    }

    class MatchPlayer {
      int MatchId
      int PlayerId
      int Score
      bool IsWinner
    }
```

It demonstrates:

- one-to-many relationships
- explicit many-to-many join entity (`MatchPlayer`)
- composite keys
- DTO projection and pagination
- `AsNoTracking()`
- `Include()` / `ThenInclude()` / `AsSplitQuery()`
- a manual transaction around two `SaveChangesAsync()` calls
- optimistic concurrency with a `Version` token
- a unique index on `Player.Username`

## Important architectural choice

This project **does not create a generic repository around every `DbSet`**. EF Core already provides repository-like behavior through `DbSet<TEntity>` and unit-of-work behavior through `DbContext`.

The custom `IPlayerRepository` is intentionally domain/query-focused. It exists because it adds useful query intent, not because every entity "must have a repository."

## What I would explain in a review

1. **Model:** How entities + conventions + Fluent API become EF metadata.
2. **Query:** Why `Where/Select` build an `IQueryable`, while `ToListAsync` triggers execution.
3. **Tracking:** Why tracked entities move through `Unchanged`, `Modified`, `Deleted`, etc.
4. **Relationships:** Why an FK is not the same thing as a loaded navigation.
5. **Transactions:** Why atomicity protects consistency, not authorization/security.
6. **Concurrency:** Why transactions alone do not prevent lost updates.
7. **Performance:** Why query shape, projections, tracking, Includes, pagination, and indexes all matter.

See [`MEETING-DEMO.md`](MEETING-DEMO.md) for a short presentation path.
