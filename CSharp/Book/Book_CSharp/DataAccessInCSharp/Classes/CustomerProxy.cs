using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class CustomerProxy : Customer
    {
        private readonly LogoService _logoService;
        private byte[]? _logo;

        public CustomerProxy(LogoService logoService)
        {
            _logoService = logoService;
        }

        public override byte[]? Logo
        {
            get
            {
                if (_logo == null)
                {
                    _logo = _logoService.GetLogo(Name);
                }
                return _logo;
            }
            set
            {
                _logo = value;
            }
        }
    }

}
