using JustAuthenticator.Abstractions;
using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Server.Controllers;

[Authorize]
[Route("user")]
public class UserController : ControllerBase
{
    private readonly AppDbContext db;
    private readonly IPasswordProvider passwordProvider;

    private int UserId => int.Parse(User.FindFirst("user_id").Value);
    private int? CompanyId => User.FindFirst("company_id")?.Value is { } strCompanyId ? int.Parse(strCompanyId) : null;

    public UserController(AppDbContext db, IPasswordProvider passwordProvider)
    {
        this.db = db;
        this.passwordProvider = passwordProvider;
    }

    [HttpGet]
    public async Task<Pagination<User>> all(string? query = null)
    {
        return await this.Paginate(db.users
                .Where(a => query == null || EF.Functions.ILike(a.first_name + " " + a.last_name, $"%{query}%")
                                          || EF.Functions.ILike(a.email, $"%{query}%"))
            , a => a.Select(a => a.ToUser()));
    }

    [HttpGet("me")]
    [HttpGet("{id}")]
    public async Task<User> single_user(int? id)
    {
        id ??= UserId;

        return await db.users
            .Where(a => a.id == id)
            .Select(a => a.ToUser())
            .SingleAsync();
    }

    [HttpDelete("{id}")]
    public async Task delete_user(int? id)
    {
        await db.users
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<User> update_user(int? id, [FromBody] User User)
    {
        user user;

        if (id == null)
        {
            user = new user
            {
                created_at = DateTimeOffset.UtcNow,
                type = User.type.Value
            };

            db.users.Add(user);
        }
        else
        {
            var canSeeOtherUsers = this.User.IsInRole("Admin") || this.User.IsInRole("Manager") || this.User.IsInRole("Accountant");
            var type = (UserType)int.Parse(this.User.FindFirst("type")!.Value);

            user = await db.users
                .SingleAsync(a => a.id == id);
            user.updated_at = DateTimeOffset.UtcNow;

            if (User.type != null)
            {
                user.type = User.type.Value;
            }
        }

        user.first_name = User.first_name;
        user.last_name = User.last_name;
        user.email = User.email;

        if (User.password != null)
        {
            user.password = this.passwordProvider.Generate(User.password).Hashed;
            user.password_set_at = user.created_at;
        }

        await db.SaveChangesAsync();

        return await db.users
            .Where(a => a.id == user.id)
            .Select(a => a.ToUser())
            .SingleAsync();
    }
}