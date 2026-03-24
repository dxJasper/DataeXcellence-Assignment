using DX.Cli.Commands;
using DX.Cli.Factories;
using DX.Cli.UI;
using DX.Infrastructure.DataSources;

MenuRenderer.ShowHeader();
MenuRenderer.ShowInfo("DXMS Data Source Demo - Polymorfisme in actie!");
MenuRenderer.ShowInfo("Deze applicatie demonstreert het Result pattern, async programming en resource management.");
UserInputHelper.WaitForKey();

await using var manager = new DataSourceManager();
var commandHandler = new CommandHandler(manager);
var cts = new CancellationTokenSource();

Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    MenuRenderer.ShowInfo("Afsluiten aangevraagd...");
};

bool running = true;

while (running && !cts.Token.IsCancellationRequested)
{
    try
    {
        MenuRenderer.ShowHeader();
        MenuRenderer.ShowMenu();

        var choice = UserInputHelper.ReadInt("Selecteer optie", 1, 8);

        switch (choice)
        {
            case 1:
                try
                {
                    var sqlDs = DataSourceFactory.CreateSqlDataSource();
                    commandHandler.RegisterDataSource(sqlDs);
                    MenuRenderer.ShowSuccess($"SQL Data Source '{sqlDs.Name}' toegevoegd");
                }
                catch (Exception ex)
                {
                    MenuRenderer.ShowError($"Fout bij toevoegen: {ex.Message}");
                }
                UserInputHelper.WaitForKey();
                break;

            case 2:
                try
                {
                    var apiDs = DataSourceFactory.CreateApiDataSource();
                    commandHandler.RegisterDataSource(apiDs);
                    MenuRenderer.ShowSuccess($"API Data Source '{apiDs.Name}' toegevoegd");
                }
                catch (Exception ex)
                {
                    MenuRenderer.ShowError($"Fout bij toevoegen: {ex.Message}");
                }
                UserInputHelper.WaitForKey();
                break;

            case 3:
                try
                {
                    var fileDs = DataSourceFactory.CreateFileDataSource();
                    commandHandler.RegisterDataSource(fileDs);
                    MenuRenderer.ShowSuccess($"File Data Source '{fileDs.Name}' toegevoegd");
                }
                catch (Exception ex)
                {
                    MenuRenderer.ShowError($"Fout bij toevoegen: {ex.Message}");
                }
                UserInputHelper.WaitForKey();
                break;

            case 4:
                await commandHandler.HandleTestConnectionAsync(cts.Token);
                UserInputHelper.WaitForKey();
                break;

            case 5:
                await commandHandler.HandleQueryAllAsync(cts.Token);
                UserInputHelper.WaitForKey();
                break;

            case 6:
                await commandHandler.HandleQueryWithRetryAsync(cts.Token);
                UserInputHelper.WaitForKey();
                break;

            case 7:
                await commandHandler.HandleShowReportAsync();
                UserInputHelper.WaitForKey();
                break;

            case 8:
                running = false;
                MenuRenderer.ShowInfo("Applicatie wordt afgesloten...");
                MenuRenderer.ShowInfo("Data sources worden opgeruimd (await using)...");
                break;
        }
    }
    catch (OperationCanceledException)
    {
        running = false;
        MenuRenderer.ShowInfo("Operatie geannuleerd.");
    }
    catch (Exception ex)
    {
        MenuRenderer.ShowError($"Onverwachte fout: {ex.Message}");
        UserInputHelper.WaitForKey();
    }
}

Console.WriteLine();
MenuRenderer.ShowSuccess("Applicatie afgesloten. Tot ziens!");
Console.WriteLine();
