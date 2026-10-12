# Meeting Demo — 5 to 7 minutes

This is the shortest path through the repository if I need to present it live.

## 1. Start with the big picture

Open the root `README.md` and show the Mermaid EF Core pipeline.

Say:

> C# works with objects; PostgreSQL works with relational data and SQL. EF Core builds a model describing the mapping. Reads go through LINQ/IQueryable and query translation; writes go through the Change Tracker and SaveChanges; schema changes go through migrations.

## 2. Show one runnable query lab

Open:

```text
labs/EfCoreLabs/Labs/Lab01_QueryPipeline.cs
```

Point out:

```csharp
var query = context.Products
    .Where(p => p.Price > 100)
    .OrderBy(p => p.Price)
    .Select(...);
```

Then show `ToQueryString()` and `ToListAsync()`.

Key sentence:

> The query is composed before execution. `ToListAsync()` is the boundary that executes and materializes this query.

## 3. Show Change Tracking

Open `Lab02_ChangeTracking.cs`.

Show the state lifecycle:

```text
query → Unchanged
modify + detect → Modified
save → Unchanged
remove → Deleted
save → Detached
```

## 4. Show the two less-obvious database problems

### Transactions

Open `Lab05_Transactions.cs`.

Key sentence:

> Multiple SaveChanges calls can be kept inside one explicit database transaction so a later failure can roll back the earlier save.

### Concurrency

Open `Lab06_Concurrency.cs`.

Key sentence:

> A transaction protects atomicity. A concurrency token protects against stale writes/lost updates. They solve different problems.

## 5. Show GameHub

Open:

```text
src/GameHub/GameHub.Infrastructure/Data/GameHubDbContext.cs
src/GameHub/GameHub.API/Controllers/MatchesController.cs
src/GameHub/GameHub.API/Controllers/PlayersController.cs
```

Explain:

- `MatchPlayer` is an explicit many-to-many join entity.
- result submission updates a Match and Player statistics inside one transaction.
- Player updates use a `Version` concurrency token.
- listing players uses projection + pagination + no-tracking through a domain-focused repository.

## 6. Finish with the learning system

```text
Notion  → theory and mental models
Labs    → isolated proof
GameHub → integrated application
```

That is the purpose of this repository: not to duplicate notes, but to prove that the concepts can be executed and combined.
