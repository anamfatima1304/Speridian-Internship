using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class OrderRepository : Repository<Order>
    {
        public OrderRepository(WareHouseDbContext context) : base(context) { }
    }
}
