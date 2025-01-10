namespace Library.Models;

public record Publisher
{
    public int? id { get; init; }
    
    public int? priority { get; init; }
    
    public string name { get; init; }
    
    public DateTimeOffset? created_at { get; init; }
    
    public DateTimeOffset? updated_at { get; init; }
}