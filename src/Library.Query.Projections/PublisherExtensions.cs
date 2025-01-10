
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class PublisherExtensions
{    
    [Projectable]
    public static Publisher ToPublisher(this publisher a) => new Publisher
    {
        id = a.id,
        priority = a.priority,
        name = a.name,
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}
