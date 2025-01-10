
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class BarcodeExtensions
{    
    [Projectable]
    public static Barcode ToBarcode(this barcode a) => new Barcode
    {
        id = a.id,
        priority = a.priority,
        name = a.name.ToMultiString(),
        created_at = a.created_at,
        updated_at = a.updated_at,
    };
}
