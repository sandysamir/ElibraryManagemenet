using ElibraryManagemenet.Models;
using Microsoft.EntityFrameworkCore;

namespace ElibraryManagemenet.Data
{
    public class EMContext : DbContext
    {
        public EMContext(DbContextOptions<EMContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Item>()
                .HasData(
                
                new Item
                {
                    Id = 10,
                    Name = "The Future of sandy",
                    Author = "John sandy",
                    ISBN = "123-4567890123",
                    PublishedYear = 2023,
                    CategoryId = 20,
                    IsAvailable = true,
                    SerialNumberId = 10
                },
                new Item
                {
                    Id = 12,
                    Name = "The Future of AI",
                    Author = "John Doe",
                    ISBN = "123-4567890123",
                    PublishedYear = 2023,
                    CategoryId = 20,
                    IsAvailable = true,
                    SerialNumberId = 10
                },
                new Item
                {
                    Id = 11,
                    Name = "The Future of 11",
                    Author = "John 12",
                    ISBN = "123-4567890123",
                    PublishedYear = 2023,
                    CategoryId = 20,
                    IsAvailable = true,
                    SerialNumberId = 10
                },
                new Item
                {
                    Id = 13,
                    Name = "The Future of 2",
                    Author = "John @",
                    ISBN = "123-4567890123",
                    PublishedYear = 2023,
                    CategoryId = 20,
                    IsAvailable = true,
                    SerialNumberId = 10
                }
                );
            modelBuilder.Entity<SerialNumber>()
                .HasData(
                
                new SerialNumber
                {
                    Id = 10,
                    Name = "SN-001",
                    ItemId=10
                },
                new SerialNumber
                {
                    Id = 11,
                    Name = "SN-001",
                    ItemId=11
                },
                new SerialNumber
                {
                    Id = 12,
                    Name = "SN-001",
                    ItemId=12
                },
                new SerialNumber
                {
                    Id = 13,
                    Name = "SN-001",
                    ItemId=13
                }
                );
            modelBuilder.Entity<Category>()
                .HasData(
                
                new Category
                {
                    Id = 20,
                    Name = "Science Fiction"
                }
                );
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Item> Items { get; set; }
        public DbSet<SerialNumber> SerialNumbers { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
