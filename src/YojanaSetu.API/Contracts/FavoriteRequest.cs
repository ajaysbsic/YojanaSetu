namespace YojanaSetu.API.Contracts;

public sealed class FavoriteRequest
{
    public Guid UserId { get; init; }
    public Guid SchemeId { get; init; }
}
