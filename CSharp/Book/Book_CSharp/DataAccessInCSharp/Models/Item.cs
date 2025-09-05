using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessInCSharp;

public partial class Item
{
    [Key]
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    public int InStock { get; set; }

    [InverseProperty("Item")]
    public virtual ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();

    [ForeignKey("ItemsId")]
    [InverseProperty("Items")]
    public virtual ICollection<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
}
