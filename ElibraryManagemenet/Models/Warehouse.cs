using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ElibraryManagemenet.Models;

[Table("warehouses")]
[Index("Name", Name = "warehouses_name_unique", IsUnique = true)]
public partial class Warehouse
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("name")]
    [StringLength(255)]
    public string Name { get; set; } = null!;

    [Column("location")]
    [StringLength(255)]
    public string? Location { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("flag")]
    public int Flag { get; set; }

    [InverseProperty("FromWarehouse")]
    public virtual ICollection<StockTransfer> StockTransferFromWarehouses { get; set; } = new List<StockTransfer>();

    [InverseProperty("ToWarehouse")]
    public virtual ICollection<StockTransfer> StockTransferToWarehouses { get; set; } = new List<StockTransfer>();

    [InverseProperty("Warehouse")]
    public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}
