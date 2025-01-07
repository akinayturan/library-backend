using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;

namespace Library.Api.Server.Controllers;

[Route("lib")]
public class LibController : ControllerBase
{
    private readonly AppDbContext db;

    public LibController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<Lib>> All(bool? enabled = null, string? query = null)
    {
        return this.Paginate(
            db.libs
                .Where(a => enabled == null || a.enabled == enabled)
                .Where(a => query == null )
            , a => a.Select(a => a.ToLib())
        );
    }

    [HttpGet("{id}")]
    public async Task<Lib> get(int id)
    {
        return await db.libs
            .Where(a => a.id == id)
            .Select(a => a.ToLib())
            .SingleAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task delete(int id)
    {
        await db.libs
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<Lib> upsert(int? id, [FromBody] Lib Lib)
    {
        lib lib;

        if (id == null)
        {
            lib = new lib()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.libs.Add(lib);
        }
        else
        {
            lib = await db.libs
                .SingleAsync(a => a.id == id);

            lib.updated_at = DateTimeOffset.UtcNow;
        }

        lib.enabled = Lib.enabled ?? false;
        lib.delivery_date_start = lib.delivery_date_start;
        lib.delivery_date_end = lib.delivery_date_end;
        
        lib.book = lib.book?.ToBook();
        lib.custom_broker = lib.custom_broker?.ToCustomBroker();

        await db.SaveChangesAsync();

        return await get(lib.id);
    }
}