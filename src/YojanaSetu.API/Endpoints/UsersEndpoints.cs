using MediatR;
using Microsoft.AspNetCore.Mvc;
using YojanaSetu.API.Contracts;
using YojanaSetu.Application.Features.Users.Commands.CreateUser;
using YojanaSetu.Application.Features.Users.Commands.UpsertUserProfile;
using YojanaSetu.Application.Features.Users.Dtos;
using YojanaSetu.Application.Features.Users.Queries.GetUserProfile;

namespace YojanaSetu.API.Endpoints;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users").WithTags("Users");

        group.MapPost("/", async ([FromBody] CreateUserRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            var user = await sender.Send(new CreateUserCommand
            {
                PhoneNumber = request.PhoneNumber,
                State = request.State
            }, cancellationToken);

            return Results.Ok(user);
        })
        .WithName("CreateUser")
        .Produces<UserDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/{userId:guid}/profile", async (Guid userId, ISender sender, CancellationToken cancellationToken) =>
        {
            if (userId == Guid.Empty)
            {
                return Results.BadRequest(new { message = "User id must be a valid GUID." });
            }

            var profile = await sender.Send(new GetUserProfileQuery { UserId = userId }, cancellationToken);

            return profile is null
                ? Results.NotFound(new { message = "User profile not found." })
                : Results.Ok(profile);
        })
        .WithName("GetUserProfile")
        .Produces<UserProfileDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{userId:guid}/profile", async (Guid userId, [FromBody] UpsertUserProfileRequest request, ISender sender, CancellationToken cancellationToken) =>
        {
            if (userId == Guid.Empty)
            {
                return Results.BadRequest(new { message = "User id must be a valid GUID." });
            }

            var profile = await sender.Send(new UpsertUserProfileCommand
            {
                UserId = userId,
                Age = request.Age,
                Income = request.Income,
                Occupation = request.Occupation,
                Gender = request.Gender,
                Category = request.Category,
                IsFarmer = request.IsFarmer,
                IsStudent = request.IsStudent,
                IsDisabled = request.IsDisabled,
                IsBusinessOwner = request.IsBusinessOwner
            }, cancellationToken);

            return Results.Ok(profile);
        })
        .WithName("UpsertUserProfile")
        .Produces<UserProfileDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        return app;
    }
}
