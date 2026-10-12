# GameHub

Small integrated EF Core practice API.

## Projects

```text
GameHub.Core            domain entities, API contracts, repository interface
GameHub.Infrastructure  EF Core DbContext, Fluent API configurations, repository implementation
GameHub.API             HTTP controllers and dependency injection
```

## Concept map

| Endpoint / file | EF Core concept |
| --- | --- |
| `GET /api/players` | projection, pagination, AsNoTracking |
| `GET /api/players/{id}/matches` | relationship projection |
| `GET /api/tournaments/{id}` | Include, ThenInclude, AsSplitQuery |
| `POST /api/matches` | relationship creation + explicit join entity |
| `POST /api/matches/{id}/result` | explicit transaction + multiple SaveChanges |
| `PUT /api/players/{id}` | optimistic concurrency token |
| `PlayerConfiguration` | unique index + concurrency token |
| `MatchPlayerConfiguration` | composite key + many-to-many join entity |

## Migrations

```bash
dotnet ef migrations add InitialCreate \
  -p GameHub.Infrastructure \
  -s GameHub.API

dotnet ef database update \
  -p GameHub.Infrastructure \
  -s GameHub.API
```
