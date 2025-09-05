using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class LineItemRepository : Repository<LineItem>
    {
        public LineItemRepository(WareHouseDbContext context) : base(context) { }
    }
}
