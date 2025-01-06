using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Library.Storage.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Server.Controllers;

[Authorize(Roles = "Admin")]
[Route("mail-template")]
public class MailTemplateController : ControllerBase
{
    private readonly AppDbContext db;

    public MailTemplateController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<MailTemplate>> All(string? query = null)
    {
        return this.Paginate(
            db.mail_templates
                .Where(a => query == null || a.subject.Like($"%{query}%"))
                , a => a.Select(a => a.ToMailTemplate())
        );
    }

    [HttpGet("{id}")]
    public async Task<MailTemplate> get(int id)
    {
        return await db.mail_templates
            .Where(a => a.id == id)
            .Select(a => a.ToMailTemplate())
            .SingleAsync();
    }

    [HttpDelete("{id}")]
    public async Task delete(int? id)
    {
        await db.mail_templates
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<MailTemplate> upsert(int? id, [FromBody] MailTemplate MailTemplate)
    {
        mail_template mail_template;

        if (id == null)
        {
            mail_template = new mail_template()
            {
                attachments = new List<mail_template_attachment>(),
                send_copy_users = new List<mail_template_user>(),
                created_at = DateTimeOffset.UtcNow
            };

            db.mail_templates.Add(mail_template);
        }
        else
        {
            mail_template = await db.mail_templates
                .Include(a => a.attachments)
                .Include(a => a.send_copy_users)
                .SingleAsync(a => a.id == id);

            mail_template.updated_at = DateTimeOffset.UtcNow;
        }

        mail_template.type = MailTemplate.type.Value;
        mail_template.enabled = MailTemplate.enabled ?? false;
        mail_template.name = MailTemplate.name;
        mail_template.subject = MailTemplate.subject?.ToMultiString();
        mail_template.body_html = MailTemplate.body_html?.ToMultiString();
        mail_template.payment_days = MailTemplate.payment_days;

        if (MailTemplate.attachments is not null)
        {
            mail_template.attachments.RemoveAll(a => !MailTemplate.attachments.Any(b => b.id == a.file_id));
            mail_template.attachments.AddRange(MailTemplate.attachments
                .Where(a => !mail_template.attachments.Any(b => b.file_id == a.id))
                .Select(a => new mail_template_attachment()
                {
                    file_id = a.id.Value
                }));
        }

        if (MailTemplate.send_copy_users is not null)
        {
            mail_template.send_copy_users.RemoveAll(a => !MailTemplate.send_copy_users.Any(b => b.id == a.user_id));
            mail_template.send_copy_users.AddRange(MailTemplate.send_copy_users
                .Where(a => !mail_template.send_copy_users.Any(b => b.user_id == a.id))
                .Select(a => new mail_template_user()
                {
                    user_id = a.id.Value
                }));
        }

        await db.SaveChangesAsync();

        return await get(mail_template.id);
    }
}