namespace MyGame.Infrastructure.Responses;

public class PaginatedResult<T>
{
    public required ICollection<T> Items { get; set; }
    public required int TotalItemsCount { get; set; }
}
