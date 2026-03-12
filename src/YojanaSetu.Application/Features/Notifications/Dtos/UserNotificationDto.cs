namespace YojanaSetu.Application.Features.Notifications.Dtos;

public sealed class UserNotificationDto
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public Guid? SchemeId { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
}