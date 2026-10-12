# EF Core Labs

One small console project hosts seven isolated experiments. Each lab resets and reseeds only the disposable `efcore_labs` database.

```bash
docker compose up -d postgres
cd labs/EfCoreLabs
dotnet run -- 01
```

Use `all` to run every lab.

The connection string can be overridden:

```bash
export LABS_CONNECTION_STRING='Host=localhost;Port=5432;Database=efcore_labs;Username=efcore;Password=efcore'
```
