using System.Diagnostics;
using DX.Cli.UI;
using DX.Core.Interfaces;
using DX.Infrastructure.DataSources;

namespace DX.Cli.Commands;

public class CommandHandler
{
    private readonly DataSourceManager _manager;
    private readonly List<IDataSource> _registeredSources = new();

    public CommandHandler(DataSourceManager manager)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
    }

    public void RegisterDataSource(IDataSource dataSource)
    {
        _registeredSources.Add(dataSource);
        _manager.Register(dataSource);
    }

    public async Task HandleTestConnectionAsync(CancellationToken ct = default)
    {
        if (_registeredSources.Count == 0)
        {
            MenuRenderer.ShowError("Geen data sources beschikbaar. Voeg eerst een data source toe.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Beschikbare data sources:");
        for (int i = 0; i < _registeredSources.Count; i++)
        {
            var ds = _registeredSources[i];
            Console.WriteLine($"  {i + 1}. {ds.Name} (State: {ds.State})");
        }

        var selection = UserInputHelper.ReadInt("Selecteer data source", 1, _registeredSources.Count, 1);
        var dataSource = _registeredSources[selection - 1];

        Console.WriteLine();
        MenuRenderer.ShowInfo($"Verbinding maken met '{dataSource.Name}'...");

        var sw = Stopwatch.StartNew();
        try
        {
            var result = await dataSource.ConnectAsync(ct);
            sw.Stop();

            ResultFormatter.FormatSingleResult(dataSource.Name, result, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            MenuRenderer.ShowError($"Exception: {ex.Message}");
        }
    }

    public async Task HandleQueryAllAsync(CancellationToken ct = default)
    {
        if (_registeredSources.Count == 0)
        {
            MenuRenderer.ShowError("Geen data sources beschikbaar. Voeg eerst een data source toe.");
            return;
        }

        Console.WriteLine();
        var defaultQuery = GetDefaultQuery();
        var query = UserInputHelper.ReadNonEmptyString("Voer query in", defaultQuery);

        Console.WriteLine();
        MenuRenderer.ShowInfo($"Query uitvoeren op {_registeredSources.Count} data source(s)...");

        var stopwatches = new Dictionary<string, Stopwatch>();
        foreach (var ds in _registeredSources)
        {
            stopwatches[ds.Name] = Stopwatch.StartNew();
        }

        var results = await _manager.ExecuteOnAllAsync(query, ct);

        foreach (var (name, sw) in stopwatches)
        {
            sw.Stop();
        }

        var resultsWithTiming = results.ToDictionary(
            kvp => kvp.Key,
            kvp => (kvp.Value, stopwatches[kvp.Key].ElapsedMilliseconds)
        );

        ResultFormatter.FormatResults(resultsWithTiming);
    }

    public async Task HandleQueryWithRetryAsync(CancellationToken ct = default)
    {
        if (_registeredSources.Count == 0)
        {
            MenuRenderer.ShowError("Geen data sources beschikbaar. Voeg eerst een data source toe.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Beschikbare data sources:");
        for (int i = 0; i < _registeredSources.Count; i++)
        {
            var ds = _registeredSources[i];
            Console.WriteLine($"  {i + 1}. {ds.Name} (State: {ds.State})");
        }

        var selection = UserInputHelper.ReadInt("Selecteer data source", 1, _registeredSources.Count, 1);
        var dataSource = _registeredSources[selection - 1];

        var defaultQuery = GetDefaultQueryForSource(dataSource);
        var query = UserInputHelper.ReadNonEmptyString("Voer query in", defaultQuery);
        var maxRetries = UserInputHelper.ReadInt("Aantal retries", 1, 10, 3);

        Console.WriteLine();
        MenuRenderer.ShowInfo($"Query uitvoeren met retry decorator (max {maxRetries} retries)...");
        Console.WriteLine();

        var retryDecorator = new RetryDataSourceDecorator(dataSource, maxRetries);

        var sw = Stopwatch.StartNew();
        try
        {
            var result = await retryDecorator.GetDataAsync(query, ct);
            sw.Stop();

            ResultFormatter.FormatSingleResult(dataSource.Name, result, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            sw.Stop();
            MenuRenderer.ShowError($"Exception na alle retries: {ex.Message}");
        }
    }

    public Task HandleShowReportAsync()
    {
        if (_registeredSources.Count == 0)
        {
            MenuRenderer.ShowError("Geen data sources beschikbaar. Voeg eerst een data source toe.");
            return Task.CompletedTask;
        }

        MenuRenderer.ShowInfo("Rapport genereren...");
        var report = _manager.GenerateReportAsync();
        ResultFormatter.FormatReport(report);
        return Task.CompletedTask;
    }

    private string GetDefaultQuery()
    {
        if (_registeredSources.Count == 0)
            return "SELECT * FROM Users";

        return GetDefaultQueryForSource(_registeredSources[0]);
    }

    private string GetDefaultQueryForSource(IDataSource dataSource)
    {
        return dataSource switch
        {
            SqlDataSource => "SELECT * FROM Users",
            ApiDataSource => "/users",
            FileDataSource => "header",
            _ => "test query"
        };
    }
}
