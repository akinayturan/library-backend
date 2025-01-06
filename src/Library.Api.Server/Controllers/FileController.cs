using Library.Storage.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using File = Library.Models.File;

namespace Library.Api.Controllers;

[Authorize]
public class FileController : ControllerBase
{
    private readonly FileService fs;

    public FileController(FileService fs)
    {
        this.fs = fs;
    }

    [HttpPut("file/{name}")]
    [DisableRequestSizeLimit]
    [AllowAnonymous]
    public async Task<File> upload(string name, CancellationToken ct)
    {
        if (Request.ContentLength == null)
        {
            throw new Exception("partial uploads are not supported");
        }

        var file = await fs.upload(Request.Body, name, Request.ContentLength, Request.Headers["Content-Type"], ct);

        return new File()
        {
            id = file.id,
            name = file.name,
            size = file.size
        };
    }
}