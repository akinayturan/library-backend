namespace Library.Models;

public record Category
{
    public int? id { get; init; }
    
    public int? priority { get; init; }
    
    public MultiString name { get; init; }
    
    public DateTimeOffset? created_at { get; init; }
    
    public DateTimeOffset? updated_at { get; init; }
}