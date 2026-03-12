using Hangfire;
using Hangfire.PostgreSql;
using YojanaSetu.Application.Services.Notifications;
using YojanaSetu.DataIngestion.Crawlers;
using YojanaSetu.DataIngestion.Jobs;
using YojanaSetu.DataIngestion.Parsers;
using YojanaSetu.DataIngestion.Services;
using YojanaSetu.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddScoped<INotificationTriggerService, NotificationTriggerService>();

builder.Services.AddHttpClient("IngestionHttpClient", client =>
{
	client.DefaultRequestHeaders.UserAgent.ParseAdd("YojanaSetuDataIngestionBot/1.0 (+https://www.myscheme.gov.in)");
	client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddSingleton<HtmlSchemeParser>();
builder.Services.AddSingleton<JsonSchemeParser>();

builder.Services.AddScoped<MySchemeCrawler>();
builder.Services.AddScoped<DataGovCrawler>();
builder.Services.AddScoped<StateSchemeCrawler>();

builder.Services.AddScoped<SchemeNormalizationService>();
builder.Services.AddScoped<SchemeDeduplicationService>();
builder.Services.AddScoped<IngestionObservabilityService>();

builder.Services.AddScoped<WeeklyIngestionJob>();
builder.Services.AddScoped<DataGovCrawlerJob>();
builder.Services.AddScoped<StatePortalCrawlerJob>();
builder.Services.AddScoped<NotificationTriggerJob>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
	?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddHangfire(config => config
	.UseSimpleAssemblyNameTypeSerializer()
	.UseRecommendedSerializerSettings()
	.UsePostgreSqlStorage(options => options.UseNpgsqlConnection(connectionString)));

builder.Services.AddHangfireServer();
builder.Services.AddHostedService<RecurringJobsRegistrar>();

var host = builder.Build();

if (TryGetRunOnceJob(args, out var jobKey))
{
	await RunOnceAsync(host.Services, jobKey);
	return;
}

host.Run();

static bool TryGetRunOnceJob(string[] args, out string jobKey)
{
	jobKey = string.Empty;
	var runOnceIndex = Array.FindIndex(args, x => string.Equals(x, "--run-once", StringComparison.OrdinalIgnoreCase));
	if (runOnceIndex < 0)
	{
		return false;
	}

	jobKey = runOnceIndex + 1 < args.Length
		? args[runOnceIndex + 1]
		: "myscheme";

	return true;
}

static async Task RunOnceAsync(IServiceProvider services, string jobKey)
{
	using var scope = services.CreateScope();
	var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RunOnce");

	logger.LogInformation("Run-once ingestion invoked for job key: {JobKey}", jobKey);

	switch (jobKey.Trim().ToLowerInvariant())
	{
		case "myscheme":
		case "myscheme-weekly":
			await scope.ServiceProvider.GetRequiredService<WeeklyIngestionJob>().RunAsync();
			break;
		case "datagov":
		case "datagov-daily":
			await scope.ServiceProvider.GetRequiredService<DataGovCrawlerJob>().RunAsync();
			break;
		case "state":
		case "stateportal":
		case "stateportal-monthly":
			await scope.ServiceProvider.GetRequiredService<StatePortalCrawlerJob>().RunAsync();
			break;
		case "notify-new":
		case "notifications-new-schemes":
			await scope.ServiceProvider.GetRequiredService<NotificationTriggerJob>().RunNewSchemeAsync();
			break;
		case "notify-deadline":
		case "notifications-deadline-nearing":
			await scope.ServiceProvider.GetRequiredService<NotificationTriggerJob>().RunDeadlineNearingAsync();
			break;
		case "notify-state":
		case "notifications-state-release":
			await scope.ServiceProvider.GetRequiredService<NotificationTriggerJob>().RunStateReleaseAsync();
			break;
		default:
			logger.LogError("Unknown run-once job key: {JobKey}", jobKey);
			throw new InvalidOperationException($"Unknown run-once job key '{jobKey}'. Use myscheme, datagov, stateportal, notify-new, notify-deadline, or notify-state.");
	}

	logger.LogInformation("Run-once ingestion completed for job key: {JobKey}", jobKey);
}
