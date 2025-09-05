using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessInCSharp;

[Table("LineItem")]
[Index("ItemId", Name = "IX_LineItem_ItemId")]
[Index("OrderId", Name = "IX_LineItem_OrderId")]
[Index("ShippingProviderId", Name = "IX_LineItem_ShippingProviderId")]
public partial class LineItem
{
    [Key]
    public Guid Id { get; set; }

    public Guid ItemId { get; set; }

    public int Quantity { get; set; }

    public Guid? OrderId { get; set; }

    public Guid? ShippingProviderId { get; set; }

    [ForeignKey("ItemId")]
    [InverseProperty("LineItems")]
    public virtual Item Item { get; set; } = null!;

    [ForeignKey("OrderId")]
    [InverseProperty("LineItems")]
    public virtual Order? Order { get; set; }

    [ForeignKey("ShippingProviderId")]
    [InverseProperty("LineItems")]
    public virtual ShippingProvider? ShippingProvider { get; set; }
}
