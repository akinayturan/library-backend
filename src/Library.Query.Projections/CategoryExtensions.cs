
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class CategoryExtensions
{    
    [Projectable]
    public static Category ToCategory(this category a) => new Category
    {
        id = a.id,
        priority = a.priority,
        name = a.name.ToMultiString(),
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}
