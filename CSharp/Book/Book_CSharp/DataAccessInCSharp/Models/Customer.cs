using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessInCSharp;

public partial class Customer
{
    [Key]
    public Guid Id { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual string Address { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    // ---------------------------------------------------------------------------------------
    //-----------------------------Lazy Loading Here------------------------------------------
    //[NotMapped] 
    //private byte[]? _logo;

    //[NotMapped]
    //private Func<Customer, byte[]>? _logoLoader;

    //[NotMapped]
    //public byte[]? Logo
    //{
    //    get
    //    {
    //        if (_logo == null && _logoLoader != null)
    //        {
    //            _logo = _logoLoader(this);
    //        }
    //        return _logo;
    //    }
    //}

    //public void SetLogoLoader(Func<Customer, byte[]> loader)
    //{
    //    _logoLoader = loader;
    //}

    // ---------------------------------------------------------------------------------------
    //-----------------------------Value Holder & Proxy------------------------------------------
    
    [NotMapped]
    public Lazy<byte[]>? LogoValueHolder { get; set; }

    //public virtual byte[]? Logo => LogoValueHolder?.Value;   -- Value Holder
    [NotMapped]
    public virtual byte[]? Logo { get; set; }  // Virtual Proxy


    [InverseProperty("Customer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

}
