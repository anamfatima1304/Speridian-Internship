using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessInCSharp;

public partial class ShippingProvider
{
    [Key]
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal FreightCost { get; set; }

    [InverseProperty("ShippingProvider")]
    public virtual ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();

    [InverseProperty("ShippingProvider")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
