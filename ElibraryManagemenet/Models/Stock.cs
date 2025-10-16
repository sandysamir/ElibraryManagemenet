using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ElibraryManagemenet.Models;

[Table("stocks")]
[Index("WarehouseId", "InventoryItemId", Name = "stocks_warehouse_id_inventory_item_id_unique", IsUnique = true)]
public partial class Stock
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("warehouse_id")]
    public long WarehouseId { get; set; }

    [Column("inventory_item_id")]
    public long InventoryItemId { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("reorder_threshold")]
    public int ReorderThreshold { get; set; }

    [ForeignKey("InventoryItemId")]
    [InverseProperty("Stocks")]
    public virtual InventoryItem InventoryItem { get; set; } = null!;

    [ForeignKey("WarehouseId")]
    [InverseProperty("Stocks")]
    public virtual Warehouse Warehouse { get; set; } = null!;
}
