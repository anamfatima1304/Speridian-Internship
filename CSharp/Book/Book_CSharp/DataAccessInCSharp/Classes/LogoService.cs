using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class LogoService : ILogoService
    {
        public byte[] GetLogo(string customerName)
        {
            // Demo
            return Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAUA");
        }
    }

}
