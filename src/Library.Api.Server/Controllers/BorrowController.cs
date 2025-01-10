using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Server.Controllers;

[Route("borrow")]
public class BorrowController : ControllerBase
{
    private readonly AppDbContext db;

    public BorrowController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<Borrow>> All(bool? enabled = null, int? member_id = null, int? book_id = null, string? query = null)
    {
        return this.Paginate(
            db.borrows
                .Where(a => enabled == null || a.end == null == enabled)
                .Where(a => member_id == null || a.member_id == member_id)
                .Where(a => book_id == null || a.book_id == book_id)
                .Where(a => query == null
                            || EF.Functions.Like(a.member.name, $"%{query}%")
                            || EF.Functions.Like(a.member.email, $"%{query}%")
                            || EF.Functions.Like(a.member.phone, $"%{query}%")
                            || EF.Functions.Like(a.book.name, $"%{query}%")
                            || EF.Functions.Like(a.book.author, $"%{query}%")
                            || EF.Functions.Like(a.book.isbn, $"%{query}%")
                )
            , a => a.Select(a => a.ToBorrow())
        );
    }

    [HttpGet("{id}")]
    public async Task<Borrow> get(int id)
    {
        return await db.borrows
            .Where(a => a.id == id)
            .Select(a => a.ToBorrow())
            .SingleAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task delete(int id)
    {
        await db.borrows
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<Borrow> upsert(int? id, [FromBody] Borrow Borrow)
    {
        borrow borrow;

        if (id == null)
        {
            borrow = new borrow()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.borrows.Add(borrow);
        }
        else
        {
            borrow = await db.borrows
                .SingleAsync(a => a.id == id);

            borrow.updated_at = DateTimeOffset.UtcNow;
        }

        borrow.start = Borrow.start;
        borrow.end = Borrow.end;
        borrow.book_id = Borrow.book?.id
                         ?? throw new ArgumentNullException(nameof(Borrow.book.id));
        borrow.member_id = Borrow.member?.id
                           ?? throw new ArgumentNullException(nameof(Borrow.member.id));

        await db.SaveChangesAsync();

        return await get(borrow.id);
    }
}