namespace YojanaSetu.Domain.Entities;

public sealed class SchemeView : BaseEntity
{
    public Guid SchemeId { get; set; }
    public Scheme Scheme { get; set; } = null!;
    public DateOnly Date { get; set; }
    public int Count { get; set; }
}
