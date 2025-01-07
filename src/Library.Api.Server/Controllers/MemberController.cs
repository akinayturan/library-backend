using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Library.Storage.Extensions;

namespace Library.Api.Server.Controllers;

[Route("member")]
public class MemberController : ControllerBase
{
    private readonly AppDbContext db;

    public MemberController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<Member>> All(bool? enabled = null, string? query = null)
    {
        return this.Paginate(
            db.members
                .Where(a => enabled == null )
                .Where(a => query == null
                    || EF.Functions.Like(a.name, $"%{query}%")
                    || EF.Functions.Like(a.email, $"%{query}%")
                    || EF.Functions.Like(a.phone, $"%{query}%")
                )
            , a => a.Select(a => a.ToMember())
        );
    }

    [HttpGet("{id}")]
    public async Task<Member> get(int id)
    {
        return await db.members
            .Where(a => a.id == id)
            .Select(a => a.ToMember())
            .SingleAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task delete(int id)
    {
        await db.members
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<Member> upsert(int? id, [FromBody] Member Member)
    {
        member member;

        if (id == null)
        {
            member = new member()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.members.Add(member);
        }
        else
        {
            member = await db.members
                .SingleAsync(a => a.id == id);

            member.updated_at = DateTimeOffset.UtcNow;
        }

        member.name = Member.name;
        member.email = Member.email;
        member.phone = Member.phone;
        member.address = Member.address;
        
        await db.SaveChangesAsync();

        return await get(member.id);
    }
}