using System;
using System.Collections.Generic;

namespace Library.Models;

public enum MailTemplateType
{
    ACCOUNT_OTP = 1,
}

public record MailTemplate
{
    public int id { get; init; }

    public bool? enabled { get; init; }
    
    public MailTemplateType? type { get; init; }
    
    public int[]? payment_days { get; set; }
    
    public string name { get; init; }

    public MultiString subject { get; init; }

    public MultiString body_html { get; init; }

    public DateTimeOffset? created_at { get; init; }

    public DateTimeOffset? updated_at { get; init; }

    public IReadOnlyCollection<File>? attachments { get; init; }
    
    public IReadOnlyCollection<User>? send_copy_users { get; init; }
}
