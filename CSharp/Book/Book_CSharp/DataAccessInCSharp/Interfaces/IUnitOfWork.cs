using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public interface IUnitOfWork : IDisposable
    {
        CustomerRepository Customers { get; }
        ItemRepository Items { get; }
        OrderRepository Orders { get; }
        LineItemRepository LineItems { get; }
        WarehouseRepository Warehouses { get; }
        ShippingProviderRepository ShippingProviders { get; }

        int Complete(); // Equivalent to SaveChanges()
    }
}

