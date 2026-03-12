using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaSetu.API.Contracts;
using YojanaSetu.Application.Features.Notifications;
using YojanaSetu.Application.Features.Notifications.Commands.RegisterDeviceToken;
using YojanaSetu.Application.Features.Notifications.Commands.TriggerNotifications;
using YojanaSetu.Application.Features.Notifications.Dtos;
using YojanaSetu.Application.Features.Notifications.Queries.GetUserNotifications;

namespace YojanaSetu.API.Endpoints;

public static class NotificationsEndpoints
{
    public static IEndpointRouteBuilder MapNotificationsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notifications").WithTags("Notifications");

        group.MapPost("/device-token", async ([FromBody] RegisterDeviceTokenRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            await sender.Send(new RegisterDeviceTokenCommand
            {
                UserId = request.UserId,
                Token = request.Token,
                Platform = request.Platform
            }, cancellationToken);

            return Results.Ok();
        })
        .WithName("RegisterDeviceToken")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/user/{userId:guid}", async ([FromRoute] Guid userId, [FromQuery] int? take, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetUserNotificationsQuery
            {
                UserId = userId,
                Take = take is > 0 and <= 100 ? take.Value : 20
            }, cancellationToken);

            return Results.Ok(result);
        })
        .WithName("GetUserNotifications")
        .Produces<List<UserNotificationDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/triggers/run", async ([FromQuery] string type, ISender sender, CancellationToken cancellationToken) =>
        {
            var created = await sender.Send(new TriggerNotificationsCommand
            {
                TriggerType = type
            }, cancellationToken);

            return Results.Ok(new
            {
                TriggerType = type,
                CreatedCount = created
            });
        })
        .WithName("RunNotificationTrigger")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/triggers", () => Results.Ok(new[]
        {
            NotificationTriggerType.NewScheme,
            NotificationTriggerType.DeadlineNearing,
            NotificationTriggerType.StateRelease
        }))
        .WithName("GetNotificationTriggerTypes")
        .Produces<List<string>>(StatusCodes.Status200OK);

        return app;
    }
}