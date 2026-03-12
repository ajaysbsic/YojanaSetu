using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using YojanaSetu.Application.Common.Behaviors;
using YojanaSetu.Application.Services.Eligibility;
using YojanaSetu.Application.Services.Notifications;
using YojanaSetu.Application.Services.ProfileExtraction;

namespace YojanaSetu.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddAutoMapper(typeof(DependencyInjection).Assembly);

        services.AddScoped<ISchemeEligibilityService, SchemeEligibilityService>();
        services.AddScoped<INotificationTriggerService, NotificationTriggerService>();
        services.AddScoped<IProfileExtractionService, RuleBasedProfileExtractionService>();

        return services;
    }
}
