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
[Route("barcode")]
public class BarcodeController : ControllerBase
{
    private readonly AppDbContext db;

    public BarcodeController(AppDbContext db)
    {
        this.db = db;
    }

    [HttpGet]
    public Task<Pagination<Barcode>> All(string? query = null)
    {
        return this.Paginate(
            db.barcodes
                .Where(a => query == null || a.name.Like($"%{query}%"))
            , a => a.Select(a => a.ToBarcode())
        );
    }

    [HttpGet("{id}")]
    public async Task<Barcode> get(int id)
    {
        return await db.barcodes
            .Where(a => a.id == id)
            .Select(a => a.ToBarcode())
            .SingleAsync();
    }

    [HttpDelete("{id}")]
    public async Task delete(int? id)
    {
        await db.barcodes
            .Where(a => a.id == id)
            .ExecuteDeleteAsync();
    }

    [HttpPut]
    [HttpPatch("{id}")]
    public async Task<Barcode> upsert(int? id, [FromBody] Barcode Barcode)
    {
        barcode barcode;

        if (id == null)
        {
            barcode = new barcode()
            {
                created_at = DateTimeOffset.UtcNow
            };

            db.barcodes.Add(barcode);
        }
        else
        {
            barcode = await db.barcodes
                .SingleAsync(a => a.id == id);

            barcode.updated_at = DateTimeOffset.UtcNow;
        }

        barcode.priority = Barcode.priority ?? 0;
        barcode.name = Barcode.name.ToMultiString();

        await db.SaveChangesAsync();

        return await get(barcode.id);
    }
}