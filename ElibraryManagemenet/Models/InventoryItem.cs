using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ElibraryManagemenet.Models;

[Table("inventory_items")]
[Index("Sku", Name = "inventory_items_sku_unique", IsUnique = true)]
public partial class InventoryItem
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("name")]
    [StringLength(255)]
    public string Name { get; set; } = null!;

    [Column("sku")]
    [StringLength(255)]
    public string Sku { get; set; } = null!;

    [Column("price", TypeName = "decimal(10, 2)")]
    public decimal? Price { get; set; }

    [Column("description")]
    [StringLength(255)]
    public string Description { get; set; } = null!;

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("InventoryItem")]
    public virtual ICollection<StockTransfer> StockTransfers { get; set; } = new List<StockTransfer>();

    [InverseProperty("InventoryItem")]
    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
