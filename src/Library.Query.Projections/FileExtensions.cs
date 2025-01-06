using EntityFrameworkCore.Projectables;
using Library.Storage;
using File = Library.Models.File;

namespace Library.Query.Projections;

public static class FileExtensions
{
    [Projectable]
    public static File ToFile(this vfile a) => new File
    {
        id = a.id,
        name = a.name,
        size = a.size,
    };
}