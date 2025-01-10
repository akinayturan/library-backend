namespace Library.Models;

public record Book
{
    public int? id { get; init; }

    public string name { get; init; }

    public string? author { get; init; }
    
    public string? location { get; set; }
    
    public string? fixture { get; set; }
    
    public string? page_count { get; set; }
    
    public string? year { get; init; }
    
    public Barcode? barcode { get; init; }
    
    public Category? category { get; set; }
    
    public Publisher? publisher { get; set; }
    
    public BookLanguage? book_language { get; set; }

    public string? ean { get; init; }

    public string? isbn { get; init; }
    
    public string? issn { get; init; }
    
    public string? website { get; init; }
    
    public bool photocopy { get; set; }
    
    public bool loan { get; set; }
    
    public bool vip { get; set; }

    public DateTimeOffset? created_at { get; init; }

    public DateTimeOffset? updated_at { get; init; }
    
    public int? active_borrow_count { get; init; }
}