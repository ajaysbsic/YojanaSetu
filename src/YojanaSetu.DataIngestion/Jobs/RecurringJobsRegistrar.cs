using Hangfire;

namespace YojanaSetu.DataIngestion.Jobs;

public sealed class RecurringJobsRegistrar : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        RecurringJob.AddOrUpdate<WeeklyIngestionJob>(
            "myscheme-weekly",
            job => job.RunAsync(),
            Cron.Weekly(DayOfWeek.Sunday, 1));

        RecurringJob.AddOrUpdate<DataGovCrawlerJob>(
            "datagov-daily",
            job => job.RunAsync(),
            Cron.Daily(2));

        RecurringJob.AddOrUpdate<StatePortalCrawlerJob>(
            "stateportal-monthly",
            job => job.RunAsync(),
            Cron.Monthly(1, 3));

        RecurringJob.AddOrUpdate<NotificationTriggerJob>(
            "notifications-new-schemes",
            job => job.RunNewSchemeAsync(),
            Cron.Hourly());

        RecurringJob.AddOrUpdate<NotificationTriggerJob>(
            "notifications-deadline-nearing",
            job => job.RunDeadlineNearingAsync(),
            Cron.Daily(8));

        RecurringJob.AddOrUpdate<NotificationTriggerJob>(
            "notifications-state-release",
            job => job.RunStateReleaseAsync(),
            Cron.Daily(9));

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
