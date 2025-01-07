
using EntityFrameworkCore.Projectables;
using Library.Models;
using Library.Storage;

namespace Library.Query.Projections;

public static class CustomBrokerExtensions
{    
    [Projectable]
    public static CustomBroker ToCustomBroker(this custom_broker a) => new CustomBroker
    {
        name = a.name,
        address = a.address,
        email = a.email,
        company_name = a.company_name,
        phone = a.phone
    };
    
    public static custom_broker ToCustomBroker(this CustomBroker a) => new custom_broker
    {
        name = a.name,
        address = a.address,
        email = a.email,
        company_name = a.company_name,
        phone = a.phone
    };
}
