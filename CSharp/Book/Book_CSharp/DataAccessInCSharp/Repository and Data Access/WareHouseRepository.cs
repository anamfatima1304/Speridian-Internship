using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{ 
    public class WarehouseRepository : Repository<Warehouse>
    {
        public WarehouseRepository(WareHouseDbContext context) : base(context) { }
    }
}
