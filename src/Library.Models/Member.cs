namespace Library.Models;

public record Member
{
    public int? id { get; init; }
    
    public string? name { get; init; }
    
    public string? phone { get; init; }
    
    public string? email { get; init; }
    
    public string? address { get; init; }
    
    public DateTimeOffset? created_at { get; init; }
    
    public DateTimeOffset? updated_at { get; init; }
    
    public int? active_borrow_count { get; init; }
}
