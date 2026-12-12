using EfCoreLabs.Labs;

var connectionString = Environment.GetEnvironmentVariable("LABS_CONNECTION_STRING")
    ?? throw new InvalidOperationException("Set LABS_CONNECTION_STRING before running the labs.");

var lab = args.FirstOrDefault()?.ToLowerInvariant() ?? "help";

var runners = new Dictionary<string, Func<string, Task>>
{
    ["01"] = Lab01_QueryPipeline.RunAsync,
    ["02"] = Lab02_ChangeTracking.RunAsync,
    ["03"] = Lab03_RelatedData.RunAsync,
    ["04"] = Lab04_Relationships.RunAsync,
    ["05"] = Lab05_Transactions.RunAsync,
    ["06"] = Lab06_Concurrency.RunAsync,
    ["07"] = Lab07_Performance.RunAsync,
};

if (lab == "all")
{
    foreach (var runner in runners.OrderBy(x => x.Key))
        await runner.Value(connectionString);

    return;
}

if (runners.TryGetValue(lab, out var selected))
{
    await selected(connectionString);
    return;
}

Console.WriteLine("EF Core Labs");
Console.WriteLine("Usage: dotnet run -- <01|02|03|04|05|06|07|all>");
