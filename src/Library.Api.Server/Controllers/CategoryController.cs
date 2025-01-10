using Library.Api.Server.Utils;
using Library.Models;
using Library.Query.Projections;
using Library.Storage;
using Library.Storage.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Server.Controllers;

[Authorize(Roles = "Admin,Manager")]
[Route("category")]
public class CategoryController : ControllerBase
{
    private readonly AppDbContext db;

    public CategoryController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<Category>> All(string? query = null)
    {
        return this.Paginate(
            db.categories
                .Where(a => query == null || a.name.Like($"%{query}%"))
            , a => a.Select(a => a.ToCategory())
        );
    }

    [HttpGet("{id}")]
    public async Task<Category> get(int id)
    {
        return await db.categories
            .Where(a => a.id == id)
            .Select(a => a.ToCategory())
            .SingleAsync();
    }

    [HttpDelete("{id}")]
    public async Task delete(int? id)
    {
        await db.categories
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<Category> upsert(int? id, [FromBody] Category Category)
    {
        category category;

        if (id == null)
        {
            category = new category()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.categories.Add(category);
        }
        else
        {
            category = await db.categories
                .SingleAsync(a => a.id == id);

            category.updated_at = DateTimeOffset.UtcNow;
        }

        category.priority = Category.priority ?? 0;
        category.name = Category.name.ToMultiString();

        await db.SaveChangesAsync();

        return await get(category.id);
    }
}