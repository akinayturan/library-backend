using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class LibExtensions
{
    [Projectable(NullConditionalRewriteSupport = NullConditionalRewriteSupport.Rewrite)]
    public static Lib ToLib(this lib a) => new Lib
    {
        id = a.id,
        enabled = a.enabled,
        delivery_date_start = a.delivery_date_start,
        delivery_date_end = a.delivery_date_end,
        custom_broker = a.custom_broker?.ToCustomBroker(),
        book = a.book?.ToBook(),
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}