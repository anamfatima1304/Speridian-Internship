using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class ItemRepository : Repository<Item>
    {
        public ItemRepository(WareHouseDbContext context) : base(context) { }
    }
}
