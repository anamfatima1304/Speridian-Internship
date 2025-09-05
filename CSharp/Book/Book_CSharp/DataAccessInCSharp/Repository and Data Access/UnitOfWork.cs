using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
    {
    public class UnitOfWork : IUnitOfWork
    {
        private readonly WareHouseDbContext _context;

        public CustomerRepository Customers { get; }
        public ItemRepository Items { get; }
        public OrderRepository Orders { get; }
        public LineItemRepository LineItems { get; }
        public WarehouseRepository Warehouses { get; }
        public ShippingProviderRepository ShippingProviders { get; }

        public UnitOfWork(WareHouseDbContext context)
        {
            _context = context;
            var logoService = new LogoService();
            Customers = new CustomerRepository(_context, logoService);
            Items = new ItemRepository(_context);
            Orders = new OrderRepository(_context);
            LineItems = new LineItemRepository(_context);
            Warehouses = new WarehouseRepository(_context);
            ShippingProviders = new ShippingProviderRepository(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
