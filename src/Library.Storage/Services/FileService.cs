using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;

namespace Library.Storage.Services;

public class FileService
{
    private readonly AppDbContext db;
    
    public FileService(AppDbContext db)
    {
        this.db = db;
    }

#pragma warning disable CA1822 // Mark members as static
    public async Task<vfile> OpenRead(int fileId)
#pragma warning restore CA1822 // Mark members as static
    {
        return await db.files.AsNoTracking().Where(a => a.id == fileId).SingleAsync();
    }
    
#pragma warning disable CA1822 // Mark members as static
    public Task<Stream> OpenRead(vfile file)
#pragma warning restore CA1822 // Mark members as static
    {
        return Task.FromResult<Stream>(File.OpenRead(Path.Combine("../uploads/", file.id.ToString(), file.name)));
    }

#pragma warning disable CA1822 // Mark members as static
    public Stream OpenReadSync(vfile file)
#pragma warning restore CA1822 // Mark members as static
    {
        return File.OpenRead(Path.Combine("../uploads/", file.id.ToString(), file.name));
    }
    
#pragma warning disable CA1822 // Mark members as static
    public Stream OpenReadSync(Models.File file)
#pragma warning restore CA1822 // Mark members as static
    {
        return File.OpenRead(Path.Combine("../uploads/", file.id.ToString(), file.name));
    }
    
    public async Task<vfile> UploadByUrl(Uri url)
    {
        using var client = new HttpClient();
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        using var body = await response.Content.ReadAsStreamAsync();

        return await upload(body, Path.GetFileName(url.AbsolutePath), response.Content.Headers.ContentLength,
            response.Content.Headers.ContentType.MediaType);
    }

    public async Task<vfile> upload(Stream data, string filename, long? size = null, string mime = null,
        CancellationToken ct = default)
    {
        if (size == null)
        {
            size = data.Length;
        }

        await using var tran = await db.Database.BeginTransactionAsync(ct);

        var file = new vfile()
        {
            name = filename,
            size = size.Value,
            content_type = mime,
            created_at = DateTimeOffset.UtcNow
        };

        db.files.Add(file);

        await db.SaveChangesAsync(ct);

        Directory.CreateDirectory("../uploads/" + file.id);

        await using var _file = File.Create(Path.Combine("../uploads/", file.id.ToString(), file.name));

        await data.CopyToAsync(_file, ct);

        await db.SaveChangesAsync(ct);

        await tran.CommitAsync();
        return file;
    }
}