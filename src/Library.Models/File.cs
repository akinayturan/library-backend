namespace Library.Models;

public record File
{
    public int? id { get; init; }

    public string? name { get; init; }
    
    public long? size { get; init; }

    public string access_url => $"/uploads/{id}/{name}";
}
