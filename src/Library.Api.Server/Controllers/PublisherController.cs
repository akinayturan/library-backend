using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Library.Storage.Extensions;

namespace Library.Api.Server.Controllers;

[Authorize(Roles = "Admin,Manager")]
[Route("publisher")]
public class PublisherController : ControllerBase
{
    private readonly AppDbContext db;

    public PublisherController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<Publisher>> All(string? query = null)
    {
        return this.Paginate(
            db.publishers
                .Where(a => query == null
                            || EF.Functions.Like(a.name, $"%{query}%")
                )
            , a => a.Select(a => a.ToPublisher())
        );
    }

    [HttpGet("{id}")]
    public async Task<Publisher> get(int id)
    {
        return await db.publishers
            .Where(a => a.id == id)
            .Select(a => a.ToPublisher())
            .SingleAsync();
    }

    [HttpDelete("{id}")]
    public async Task delete(int? id)
    {
        await db.publishers
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<Publisher> upsert(int? id, [FromBody] Publisher Publisher)
    {
        publisher publisher;

        if (id == null)
        {
            publisher = new publisher()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.publishers.Add(publisher);
        }
        else
        {
            publisher = await db.publishers
                .SingleAsync(a => a.id == id);

            publisher.updated_at = DateTimeOffset.UtcNow;
        }

        publisher.priority = Publisher.priority ?? 0;
        publisher.name = Publisher.name;

        await db.SaveChangesAsync();

        return await get(publisher.id);
    }
}