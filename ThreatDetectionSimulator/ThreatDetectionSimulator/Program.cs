using Microsoft.Extensions.DependencyInjection;
using ThreatDetectionSimulator.Data;
using ThreatDetectionSimulator.Interfaces;
using ThreatDetectionSimulator.Services;
using ThreatDetectionSimulator.UI;

namespace ThreatDetectionSimulator;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Data.DapperConfig.Configure();

        var services = new ServiceCollection();
        ConfigureServices(services);

        using var provider = services.BuildServiceProvider();

        var dbInit = provider.GetRequiredService<DatabaseInitializer>();
        dbInit.Initialize();

        var mainForm = provider.GetRequiredService<MainForm>();
        Application.Run(mainForm);
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        var dbPath = Path.Combine(AppContext.BaseDirectory, "threat_simulator.db");
        var connectionString = $"Data Source={dbPath}";

        services.AddSingleton<DatabaseInitializer>(_ => new DatabaseInitializer(connectionString));

        // Repositories — registered per story (US1+)
        services.AddSingleton<ISystemEventRepository>(
            _ => new SystemEventRepository(connectionString));
        services.AddSingleton<IAlertRepository>(
            _ => new AlertRepository(connectionString));

        // Rules
        services.AddSingleton<IThreatRule, Rules.ConsecutiveFailedLoginsRule>();
        services.AddSingleton<IThreatRule, Rules.ExcessiveActionsRule>();
        services.AddSingleton<IThreatRule, Rules.EventFloodRule>();

        // Services
        services.AddSingleton<IThreatDetectionService, ThreatDetectionService>();
        services.AddSingleton<IEventLogService, EventLogService>();

        services.AddTransient<MainForm>();
    }
}
