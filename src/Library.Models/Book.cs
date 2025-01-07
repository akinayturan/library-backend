namespace Library.Models;

public record Book
{
    public int? id { get; init; }

    public string name { get; init; }

    public string? author { get; init; }
    
    public string? year { get; init; }
    
    public string? barcode { get; init; }

    public string? ean { get; init; }

    public string? isbn { get; init; }
    
    public string? issn { get; init; }
    
    public string? website { get; init; }

    public DateTimeOffset? created_at { get; init; }

    public DateTimeOffset? updated_at { get; init; }
    
    public int? active_borrow_count { get; init; }
}