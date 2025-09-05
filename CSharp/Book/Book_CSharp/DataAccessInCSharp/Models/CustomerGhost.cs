using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class CustomerGhost : Customer
    {
        private bool _isLoaded = false;
        private Func<Guid, Customer>? _loader;

        public void SetLoader(Func<Guid, Customer> loader)
        {
            _loader = loader;
        }

        private void Load()
        {
            if (_isLoaded || _loader == null)
                return;

            var loaded = _loader(Id);
            base.Name = loaded.Name;
            base.Address = loaded.Address;
            base.PostalCode = loaded.PostalCode;
            base.Country = loaded.Country;
            base.PhoneNumber = loaded.PhoneNumber;

            _isLoaded = true;
        }

        public override string Name
        {
            get
            {
                Load();
                return base.Name;
            }
            set => base.Name = value;
        }

        public override string Address
        {
            get
            {
                Load();
                return base.Address;
            }
            set => base.Address = value;
        }

    }


}
