# EF Core Labs

One small console project hosts seven isolated experiments. Each lab resets and reseeds only the disposable `efcore_labs` database.

Follow [the root setup](../../README.md#start-postgresql) to start PostgreSQL and load your local password. Then run the following from the repository root.

```sh
export LABS_CONNECTION_STRING="Host=127.0.0.1;Port=5432;Database=efcore_labs;Username=efcore;Password=$POSTGRES_PASSWORD"
cd labs/EfCoreLabs
dotnet run -- 01
```

Use `all` to run every lab.
