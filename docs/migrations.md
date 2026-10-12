# Migrations Lab

Migrations are best learned with the EF CLI because the point is the **difference between code model, snapshot, migration files, and actual database schema**.

From `src/GameHub`:

```bash
dotnet ef migrations add InitialCreate \
  -p GameHub.Infrastructure \
  -s GameHub.API
```

At this point:

```text
Current EF model      = current code
Model Snapshot        = updated to new migration model
Migration files       = created
Actual PostgreSQL DB  = still unchanged
```

Then:

```bash
dotnet ef database update \
  -p GameHub.Infrastructure \
  -s GameHub.API
```

Now the database schema and `__EFMigrationsHistory` are updated.

## Follow-up experiment

1. Add a `Description` property to `Tournament`.
2. Generate `AddTournamentDescription`.
3. Inspect `Up()` / `Down()` before applying.
4. Apply it.
5. Run a rollback to `InitialCreate`.
6. Inspect the database and `__EFMigrationsHistory`.

The key lesson is that **generating a migration is not the same as applying it**.
