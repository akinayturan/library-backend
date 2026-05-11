using System.Globalization;
using System.Linq.Expressions;
using System.Net.Mail;
using System.Text;
using Laraue.EfCoreTriggers.Common.Extensions;
using Laraue.Linq2Triggers.Core.Extensions;
using Library.Models;
using Library.Storage;
using Library.Storage.Services;
using Microsoft.EntityFrameworkCore;
using Scriban;
using Scriban.Runtime;

namespace Grosshandel.Services;

public record EmailModel(
    User? user = null,
    int? code = null,
    int? days = null);

public record EmailModelBuilderBase(MailTemplateType type)
{
    public virtual EmailModel Model
        => throw new NotImplementedException();

    public virtual IEnumerable<int?> Files(mail_template template)
        => Enumerable.Empty<int?>();

    public virtual IEnumerable<MailAddress> To
        => Enumerable.Empty<MailAddress>();

    public virtual Expression<Func<mail_template, bool>> Predicate
        => a => true;
}

public record VerificationEmail(string first_name, string last_name, string email, int code)
    : EmailModelBuilderBase(MailTemplateType.ACCOUNT_OTP)
{
    public override EmailModel Model
        => new(
            user: new User()
            {
                first_name = first_name,
                last_name = last_name,
                email = email
            },
            code: code
        );

    public override IEnumerable<MailAddress> To => new[]
    {
        new MailAddress(email, first_name + " " + last_name)
    };
}

public class MailService
{
    private readonly MailAddress fromAddress;
    private readonly SmtpClient smtpClient;
    private readonly AppDbContext db;
    private readonly FileService _fs;

    public MailService(FileService fs, AppDbContext db, MailAddress fromAddress, SmtpClient smtpClient)
    {
        this.db = db;
        this._fs = fs;
        this.fromAddress = fromAddress;
        this.smtpClient = smtpClient;
    }

    private async Task<MailMessage> BuildMailTemplate(mail_template template, EmailModelBuilderBase builder,
        IReadOnlyDictionary<string, object>? fields = null)
    {
        var context = new TemplateContext();
        context.PushCulture(CultureInfo.CurrentCulture);

        var obj = new PandaScriptObject();
        obj.Import(builder.Model);

        if (fields is not null)
        {
            obj.Import(fields);
        }

        context.PushGlobal(obj);

        var subject = await Template.Parse(template.subject.en)
            .RenderAsync(context);

        var body = await Template.Parse(template.body_html.en)
            .RenderAsync(context);

        var alternateView = AlternateView.CreateAlternateViewFromString(GetTemplate(body), Encoding.UTF8, "text/html");

        alternateView.LinkedResources
            .Add(new LinkedResource("logo.png", "image/png")
            {
                ContentId = "logo"
            });

        var message = new MailMessage()
        {
            From = fromAddress,
            Subject = subject,
            AlternateViews =
            {
                alternateView
            }
        };

        message.Bcc.AddRange(
            template.send_copy_users
                .Select(a => new MailAddress(a.user.email, $"{a.user.first_name} {a.user.last_name}"))
        );

        return message;
    }

    public async Task SendTemplateMail(int templateId, EmailModelBuilderBase data,
        IReadOnlyDictionary<string, object> fields = null)
    {
        var template = await db.mail_templates
            .Include(a => a.attachments)
            .ThenInclude(a => a.file)
            .Include(a => a.send_copy_users)
            .ThenInclude(a => a.user)
            .Where(a => a.id == templateId)
            .SingleAsync();

        var message = await BuildMailTemplate(template, data, fields);

        message.To.AddRange(data.To);

        foreach (var file in template.attachments)
        {
            var fileStream = await _fs.OpenRead(file.file);
            message.Attachments.Add(
                new Attachment(fileStream, file.file.name, file.file.content_type)
            );
        }

        foreach (var FileId in data.Files(template))
        {
            if (FileId is not { } fileId)
                continue;

            var file = await _fs.OpenRead(fileId);
            var fileStream = await _fs.OpenRead(file);

            message.Attachments.Add(
                new Attachment(fileStream, file.name, file.content_type)
            );
        }

        await smtpClient.SendMailAsync(message);
    }

    public async Task SendTemplateMail(EmailModelBuilderBase data,
        IReadOnlyDictionary<string, object> fields = null)
    {
        var templateIds = await db.mail_templates
            .Where(a => a.enabled && a.type == data.type)
            .Where(data.Predicate)
            .Select(a => a.id)
            .ToListAsync();

        foreach (var id in templateIds)
        {
            await this.SendTemplateMail(id, data, fields);
        }
    }

    public class PandaScriptObject : ScriptObject
    {
    }

    #region MAIL TEMPLATE

    public string GetTemplate(string body)
    {
        return $$"""
                     <!doctype html>
                             <html>
                             <head>
                                 <meta charset="UTF-8">
                                 <meta content="width=device-width, initial-scale=1.0" name="viewport"/>
                                 <style>
                                     * {
                                         box-sizing: border-box;
                                     }
                     
                                     body {
                                         margin: 0;
                                         padding: 0;
                                     }
                     
                                     a[x-apple-data-detectors] {
                                         color: inherit !important;
                                         text-decoration: inherit !important;
                                     }
                     
                                     #MessageViewBody a {
                                         color: inherit;
                                         text-decoration: none;
                                     }
                     
                                     p {
                                         line-height: inherit
                                     }
                     
                                     .desktop_hide,
                                     .desktop_hide table {
                                         mso-hide: all;
                                         display: none;
                                         max-height: 0px;
                                         overflow: hidden;
                                     }
                     
                                     @@media (max-width:620px) {
                     			        .desktop_hide table.icons-inner {
                     				        display: inline-block !important;
                     			        }
                     
                     			        .icons-inner {
                     				        text-align: center;
                     			        }
                     
                     			        .icons-inner td {
                     				        margin: 0 auto;
                     			        }
                     
                     			        .row-content {
                     				        width: 100% !important;
                     			        }
                     
                     			        .mobile_hide {
                     				        display: none;
                     			        }
                     
                     			        .stack .column {
                     				        width: 100%;
                     				        display: block;
                     			        }
                     
                     			        .mobile_hide {
                     				        min-height: 0;
                     				        max-height: 0;
                     				        max-width: 0;
                     				        overflow: hidden;
                     				        font-size: 0px;
                     			        }
                     
                     			        .desktop_hide,
                     			        .desktop_hide table {
                     				        display: table !important;
                     				        max-height: none !important;
                     			        }
                     		        }
                                 </style>
                             </head>
                     
                     
                             <body style="background-color: #eef7e2; margin: 0; padding: 0; -webkit-text-size-adjust: none; text-size-adjust: none;">
                             <table border="0" cellpadding="0" cellspacing="0" class="nl-container" role="presentation"
                                    style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #eef7e2;" width="100%">
                                 <tbody>
                                 <tr>
                                     <td>
                                         <table align="center" border="0" cellpadding="0" cellspacing="0" class="row row-1" role="presentation"
                                                style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #eef7e2;" width="100%">
                                             <tbody>
                                             <tr>
                                                 <td>
                                                     <table align="center" border="0" cellpadding="0" cellspacing="0" class="row-content stack"
                                                            role="presentation"
                                                            style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 600px;"
                                                            width="600">
                                                         <tbody>
                                                         <tr>
                                                             <td class="column column-1"
                                                                 style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; vertical-align: top; padding-top: 5px; padding-bottom: 5px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;"
                                                                 width="100%">
                                                                 <table border="0" cellpadding="0" cellspacing="0" class="image_block block-1"
                                                                        role="presentation" style="mso-table-lspace: 0pt; mso-table-rspace: 0pt;"
                                                                        width="100%">
                                                                     <tr>
                                                                         <td class="pad" style="width:100%;padding-right:0px;padding-left:0px;">
                                                                             <div align="center" class="alignment" style="line-height:10px">
                                                                                 <img src="cid:logo" width="350" alt="Goran-Tee Großhandel GmbH & Co. KG."
                                                                                      style="display: block; height: auto; border: 0; width: 240px; max-width: 100%;" />
                                                                             </div>
                                                                         </td>
                                                                     </tr>
                                                                 </table>
                                                             </td>
                                                         </tr>
                                                         </tbody>
                                                     </table>
                                                 </td>
                                             </tr>
                                             </tbody>
                                         </table>
                                         <table align="center" border="0" cellpadding="0" cellspacing="0" class="row row-2" role="presentation"
                                                style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #eef7e2; background-size: auto;"
                                                width="100%">
                                             <tbody>
                                             <tr>
                                                 <td>
                                                     <table align="center" border="0" cellpadding="0" cellspacing="0" class="row-content stack"
                                                            role="presentation"
                                                            style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-size: auto; background-color: #ffffff; color: #000000; border-top: 20px solid transparent; border-bottom: 20px solid transparent; width: 600px;"
                                                            width="600">
                                                         <tbody>
                                                         <tr>
                                                             <td class="column column-1"
                                                                 style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; padding-left: 50px; padding-right: 50px; vertical-align: top; padding-top: 15px; padding-bottom: 15px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;"
                                                                 width="100%">
                                                                 <table border="0" cellpadding="10" cellspacing="0" class="text_block block-1"
                                                                        role="presentation"
                                                                        style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;"
                                                                        width="100%">
                                                                     <tr>
                                                                         <td class="pad">{{body}}</td>
                                                             </tr>
                                                         </table>
                                                     </td>
                                                 </tr>
                                                 </tbody>
                                             </table>
                                         </td>
                                     </tr>
                                     </tbody>
                                 </table>
                                 <table align="center" border="0" cellpadding="0" cellspacing="0" class="row row-3" role="presentation"
                                        style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; background-color: #eef7e2;" width="100%">
                                     <tbody>
                                     <tr>
                                         <td>
                                             <table align="center" border="0" cellpadding="0" cellspacing="0" class="row-content stack"
                                                    role="presentation"
                                                    style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; color: #000000; width: 600px;"
                                                    width="600">
                                                 <tbody>
                                                 <tr>
                                                     <td class="column column-1"
                                                         style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; font-weight: 400; text-align: left; padding-left: 10px; padding-right: 10px; vertical-align: top; padding-top: 10px; padding-bottom: 20px; border-top: 0px; border-right: 0px; border-bottom: 0px; border-left: 0px;"
                                                         width="100%">
                                                         <table border="0" cellpadding="10" cellspacing="0" class="image_block block-1"
                                                                role="presentation" style="mso-table-lspace: 0pt; mso-table-rspace: 0pt;"
                                                                width="100%">
                                                             <tr>
                                                                 <td class="pad">
                                                                     <div align="center" class="alignment" style="line-height:10px">
                                                                         <a
                                                                             href="https://grosshandel.goran-tee.de/" style="outline:none"
                                                                             tabindex="-1" target="_blank">
                                                                             <img alt="Goran-Tee Großhandel GmbH & Co. KG."
                                                                                  src="cid:logo"
                                                                                  style="display: block; height: auto; border: 0; width: 174px; max-width: 100%;"
                                                                                  width="174"/>
                                                                         </a>
                                                                     </div>
                                                                 </td>
                                                             </tr>
                                                         </table>
                                                         <table border="0" cellpadding="10" cellspacing="0" class="text_block block-3"
                                                                role="presentation"
                                                                style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;"
                                                                width="100%">
                                                             <tr>
                                                                 <td class="pad">
                                                                     <div style="font-family: sans-serif">
                                                                         <div class="txtTinyMce-wrapper"
                                                                              style="font-size: 14px; mso-line-height-alt: 16.8px; color: #898d7e; line-height: 1.2; font-family: Helvetica Neue, Helvetica, Arial, sans-serif;">
                                                                             <p style="margin: 0; font-size: 14px; text-align: center;">
                                                                                 Goran Tee Großhandel GmbH & Co. KG<br />
                                                                                 Tel: <a href="tel:004903323460934">+ 49 (0) 33 234 60 934</a> | Fax: + 49 (0) 33 234 60 939
                                                                                 <br />
                                                                                 Mobile :+ 49 (0) 178 269 60 91
                                                                                 <br />
                                                                                <a
                                                                                    href="mailto:info@goran-tee.de"
                                                                                    rel="noopener"
                                                                                    style="text-decoration: underline; color: #63675a;"
                                                                                    target="_blank">
                                                                                    info@goran-tee.de
                                                                                </a> | www.goran-tee.de
                                                                                <br />
                                                                                Adresse :Gewerbering 16 | 14656 Brieselang
                                                                             </p>
                                                                         </div>
                                                                     </div>
                                                                 </td>
                                                             </tr>
                                                         </table>
                                                         <table border="0" cellpadding="10" cellspacing="0" class="text_block block-5"
                                                                role="presentation"
                                                                style="mso-table-lspace: 0pt; mso-table-rspace: 0pt; word-break: break-word;"
                                                                width="100%">
                                                             <tr>
                                                                 <td class="pad">
                                                                     <div style="font-family: sans-serif">
                                                                         <div class="txtTinyMce-wrapper"
                                                                              style="font-size: 14px; mso-line-height-alt: 16.8px; color: #898d7e; line-height: 1.2; font-family: Helvetica Neue, Helvetica, Arial, sans-serif;">
                                                                             <p style="margin: 0; text-align: center; font-size: 12px;">
                                                                                 <span
                                                                                     style="font-size:12px;">
                                                                                     Copyright© 2024 Goran-Tee Großhandel GmbH & Co. KG.
                                                                                 </span>
                                                                             </p>
                                                                             
                                                                         </div>
                                                                     </div>
                                                                 </td>
                                                             </tr>
                                                         </table>
                                                     </td>
                                                 </tr>
                                                 </tbody>
                                             </table>
                                         </td>
                                     </tr>
                                     </tbody>
                                 </table>
                             </td>
                         </tr>
                         </tbody>
                     </table>
                     </body>
                     </html>
                 """;
    }

    #endregion
}