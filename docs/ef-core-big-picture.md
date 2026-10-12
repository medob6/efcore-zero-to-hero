# EF Core Big Picture

## Runtime read path

```mermaid
flowchart LR
    A[Controller / Service] --> B[DbContext]
    B --> C[DbSet]
    C --> D[IQueryable]
    D --> E[Expression Tree]
    E --> F[EF Core Query Pipeline]
    F --> G[Npgsql]
    G --> H[(PostgreSQL)]
    H --> I[Rows]
    I --> J[Materialization]
    J --> K[Entity / DTO]
```

## Runtime write path

```mermaid
flowchart LR
    A[Tracked Entity] --> B[Change Tracker]
    B --> C[SaveChangesAsync]
    C --> D[INSERT / UPDATE / DELETE]
    D --> E[Transaction]
    E --> F[(PostgreSQL)]
```

## Schema path

```mermaid
flowchart LR
    A[Entities + Configuration] --> B[Current EF Model]
    B --> C[Compare with Model Snapshot]
    C --> D[Migration]
    D --> E[database update]
    E --> F[(PostgreSQL Schema)]
```

## Concepts that are easy to confuse

| Concept A | Concept B | Difference |
| --- | --- | --- |
| `DbSet<TEntity>` | physical table | DbSet is an EF API; the table exists in PostgreSQL |
| EF Model | Model Snapshot | current runtime metadata vs migration baseline |
| FK | navigation property | scalar relational reference vs C# object navigation |
| `SaveChangesAsync` | migration | data changes vs schema changes |
| transaction | concurrency | atomicity vs stale-write detection |
| `AsNoTracking` | projection | tracking choice vs result shape |
| `Include` | `Select` | load related entities vs shape exactly needed values |
