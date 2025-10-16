using System.ComponentModel.DataAnnotations.Schema;

namespace ElibraryManagemenet.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int PublishedYear { get; set; }
        public int? CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public bool IsAvailable { get; set; }
        public int? SerialNumberId { get; set; }

        public SerialNumber? SerialNumber { get; set; }



    }
    ///items/overview
}
