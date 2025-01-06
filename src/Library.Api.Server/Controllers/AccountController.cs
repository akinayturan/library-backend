
using Grosshandel.Services;
using JustAuthenticator.Token;
using Library.Models;
using Library.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tamturk;
using Tamturk.AspNetCore;

namespace Library.Api.Controllers;

public class PasswordUpdateModel
{
    public string current_password { get; set; }

    public string new_password { get; set; }
}

public class AccountController : ControllerBase
{
    private readonly AppDbContext db;
    private readonly IPasswordProvider passwordProvider;
    private readonly MailService mailService;

    public AccountController(AppDbContext db, IPasswordProvider passwordProvider, MailService mailService)
    {
        this.db = db;
        this.passwordProvider = passwordProvider;
        this.mailService = mailService;
    }
    
    [HttpPost("user/me/password")]
    [Authorize]
    public async Task UpdatePassword([FromBody] PasswordUpdateModel request)
    {
        int user_id = int.Parse(this.User.FindFirst("user_id").Value);
        var user = await db.users.Where(a => a.id == user_id).SingleAsync();

        if (user.password_set_at != null && !passwordProvider
                .Generate(request.current_password)
                .Compare(user.password))
        {
            throw new Exception("PASSWORD.INVALID");
        }

        user.password = passwordProvider
            .Generate(request.new_password)
            .Hashed;
        user.password_set_at = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync();
    }

    [HttpGet("reset")]
    public Task Reset()
    {
        Request.ValidateRequest();
        Response.StatusCode = 204;
        return Task.CompletedTask;
    }

    [HttpPost("reset")]
    public async Task<string> Reset([FromBody] User body, [FromQuery] string email,
        [FromServices] IRequestSigning ss)
    {
        body = body with
        {
            email = body.email.ToLowerInvariant()
        };

        user user = await db.users.FirstOrDefaultAsync(a => a.email == body.email);
        if (user == null)
        {
            throw new Exception("You don't have an account. You can sign up from the registration page.");
        }

        if (email != null)
        {
            if (!Request.TryValidateRequest() || email != body.email)
            {
                throw new Exception("Invalid verification code: Please try again.");
            }

            user.password = passwordProvider.Generate(body.password).Hashed;

            await db.SaveChangesAsync();
            return "Ok";
        }

        int code = new Random().Next(10000, 99999);

        var signature = ss.SignRequest("GET,POST", "/reset", new Dictionary<string, string>
        {
            {"email", body.email}
        }, DateTimeOffset.UtcNow.AddHours(1), new Dictionary<string, string>
        {
            {"code", code.ToString()}
        });
        
        await mailService.SendTemplateMail(new VerificationEmail(
            first_name: user.first_name,
            last_name: user.last_name,
            email: body.email,
            code: code
        ));

        return signature;
    }
}