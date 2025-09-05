using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessInCSharp;

[Index("CustomerId", Name = "IX_Orders_CustomerId")]
[Index("ShippingProviderId", Name = "IX_Orders_ShippingProviderId")]
public partial class Order
{
    [Key]
    public Guid Id { get; set; }

    public Guid CustomerId { get; set; }

    public Guid ShippingProviderId { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Orders")]
    public virtual Customer Customer { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();

    [ForeignKey("ShippingProviderId")]
    [InverseProperty("Orders")]
    public virtual ShippingProvider ShippingProvider { get; set; } = null!;
}
