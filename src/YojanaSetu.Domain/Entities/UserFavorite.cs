namespace YojanaSetu.Domain.Entities;

public sealed class UserFavorite : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid SchemeId { get; set; }
    public Scheme Scheme { get; set; } = null!;
}
