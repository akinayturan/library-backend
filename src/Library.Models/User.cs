using System;

namespace Library.Models;

public record User
{
    public int? id { get; init; }

    public string first_name { get; init; }
    
    public string last_name { get; init; }

    public string email { get; init; }

    public bool? is_password_present { get; init; }

    public string? password { get; init; }

    public DateTimeOffset? password_updated_at { get; init; }
    
    public UserType? type { get; init; }

    public DateTimeOffset? created_at { get; init; }
}