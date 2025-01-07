namespace Library.Models;

public record CustomBroker
{
    public string? company_name { get; init; }
    
    public string? name { get; init; }
    
    public string? phone { get; init; }
    
    public string? email { get; init; }
    
    public string? address { get; init; }
}