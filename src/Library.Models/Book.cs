namespace Library.Models;

public record Book
{
    public int? id { get; init; }

    public MultiString name { get; init; }

    public string? book_writer { get; init; }
    
    public string? year { get; init; }
    
    public string? barcode { get; init; }

    public string? ean { get; init; }

    public string? isbn { get; init; }
    
    public string? issn { get; init; }
    
    public string? website { get; init; }

    public DateTimeOffset? created_at { get; init; }

    public DateTimeOffset? updated_at { get; init; }
}