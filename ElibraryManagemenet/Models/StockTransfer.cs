using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ElibraryManagemenet.Models;

[Table("stock_transfers")]
[Index("FromWarehouseId", "ToWarehouseId", Name = "stock_transfers_from_warehouse_id_to_warehouse_id_index")]
public partial class StockTransfer
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("inventory_item_id")]
    public long InventoryItemId { get; set; }

    [Column("from_warehouse_id")]
    public long FromWarehouseId { get; set; }

    [Column("to_warehouse_id")]
    public long ToWarehouseId { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("FromWarehouseId")]
    [InverseProperty("StockTransferFromWarehouses")]
    public virtual Warehouse FromWarehouse { get; set; } = null!;

    [ForeignKey("InventoryItemId")]
    [InverseProperty("StockTransfers")]
    public virtual InventoryItem InventoryItem { get; set; } = null!;

    [ForeignKey("ToWarehouseId")]
    [InverseProperty("StockTransferToWarehouses")]
    public virtual Warehouse ToWarehouse { get; set; } = null!;
}
