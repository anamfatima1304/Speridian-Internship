using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    //public class CustomerRepository : Repository<Customer>
    //{
    //    public CustomerRepository(WareHouseDbContext context) : base(context) { }
    //}
    //For Value Holder
    public class CustomerRepository : Repository<Customer>
    {
        private readonly LogoService _logoService;

        public CustomerRepository(WareHouseDbContext context, LogoService logoService)
            : base(context)
        {
            _logoService = logoService;
        }

        public IEnumerable<Customer> GetCustomersWithLazyLogos()
        {
            var customers = _dbSet.ToList();

            foreach (var customer in customers)
            {
                customer.LogoValueHolder = new Lazy<byte[]>(() =>
                    _logoService.GetLogo(customer.Name));
            }

            return customers;
        }
        public IEnumerable<Customer> GetCustomerProxies()
        {
            var customers = _dbSet.ToList();
            var proxies = new List<Customer>();

            foreach (var c in customers)
            {
                var proxy = new CustomerProxy(_logoService)
                {
                    Id = c.Id,
                    Name = c.Name,
                    Address = c.Address,
                    PhoneNumber = c.PhoneNumber,
                    Country = c.Country,
                    PostalCode = c.PostalCode
                };

                proxies.Add(proxy);
            }

            return proxies;
        }

        public CustomerGhost GetGhost(Guid id)
        {
            var ghost = new CustomerGhost { Id = id };
            ghost.SetLoader(LoadFromDb);
            return ghost;
        }

        private Customer LoadFromDb(Guid id)
        {
            return _dbSet.First(c => c.Id == id);
        }


    }
}
