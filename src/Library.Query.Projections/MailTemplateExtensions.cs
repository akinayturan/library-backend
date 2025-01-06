using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class MailTemplateExtensions
{
    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public static MailTemplate ToMailTemplate(this mail_template a) => new MailTemplate
    {
        id = a.id,
        type = a.type,
        enabled = a.enabled,
        payment_days = a.payment_days,
        name = a.name,
        body_html = a.body_html.ToMultiString(),
        subject = a.subject.ToMultiString(),
        attachments = a.attachments
            .Select(b => b.file.ToFile())
            .ToList(),
        send_copy_users = a.send_copy_users
            .Select(a => a.user.ToUser())
            .ToList(),
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}
