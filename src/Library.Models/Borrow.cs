namespace Library.Models;

public record Borrow
{
    public int? id { get; init; }

    public DateOnly start { get; init; }
    
    public DateOnly? end { get; init; }

    public Book? book { get; set; }
    
    public Member? member { get; set; }

    public DateTimeOffset? created_at { get; init; }

    public DateTimeOffset? updated_at { get; init; }
}
