using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessInCSharp;

[Table("Warehouse")]
public partial class Warehouse
{
    [Key]
    public Guid Id { get; set; }

    public string Location { get; set; } = null!;

    [ForeignKey("WarehousesId")]
    [InverseProperty("Warehouses")]
    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}
