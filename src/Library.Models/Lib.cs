namespace Library.Models;

public record Lib
{
    public int? id { get; init; }

    public bool? enabled { get; init; }
    
    public DateOnly delivery_date_start { get; init; }
    
    public DateOnly delivery_date_end { get; init; }

    public Book? book { get; set; }
    public CustomBroker? custom_broker { get; set; }

    public DateTimeOffset? created_at { get; init; }

    public DateTimeOffset? updated_at { get; init; }
}