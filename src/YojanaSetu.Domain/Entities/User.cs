namespace YojanaSetu.Domain.Entities;

public sealed class User : BaseEntity
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public UserProfile? Profile { get; set; }
    public ICollection<UserFavorite> Favorites { get; set; } = [];
    public ICollection<UserDeviceToken> DeviceTokens { get; set; } = [];
    public ICollection<UserNotification> Notifications { get; set; } = [];
}
