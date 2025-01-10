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
[Route("book_language")]
public class BookLanguageController : ControllerBase
{
    private readonly AppDbContext db;

    public BookLanguageController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<BookLanguage>> All(string? query = null)
    {
        return this.Paginate(
            db.book_languages
                .Where(a => query == null || a.name.Like($"%{query}%"))
            , a => a.Select(a => a.ToBookLanguage())
        );
    }

    [HttpGet("{id}")]
    public async Task<BookLanguage> get(int id)
    {
        return await db.book_languages
            .Where(a => a.id == id)
            .Select(a => a.ToBookLanguage())
            .SingleAsync();
    }

    [HttpDelete("{id}")]
    public async Task delete(int? id)
    {
        await db.book_languages
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<BookLanguage> upsert(int? id, [FromBody] BookLanguage BookLanguage)
    {
        book_language book_language;

        if (id == null)
        {
            book_language = new book_language()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.book_languages.Add(book_language);
        }
        else
        {
            book_language = await db.book_languages
                .SingleAsync(a => a.id == id);

            book_language.updated_at = DateTimeOffset.UtcNow;
        }

        book_language.priority = BookLanguage.priority ?? 0;
        book_language.name = BookLanguage.name.ToMultiString();

        await db.SaveChangesAsync();

        return await get(book_language.id);
    }
}