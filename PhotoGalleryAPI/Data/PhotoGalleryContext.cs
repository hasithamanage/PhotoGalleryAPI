using Microsoft.EntityFrameworkCore;
using PhotoGalleryAPI.Models;

namespace PhotoGalleryAPI.Data
{
    // Inherits from DbContext to manage sessions with the database
    public class PhotoGalleryContext : DbContext
    {
        // Constructor to receive configuration options (like the connection string)
        public PhotoGalleryContext(DbContextOptions<PhotoGalleryContext> options) : base(options)
        {
        }

        // Represents the Photo table in the database
        public DbSet<Photo> Photos { get; set; }

        // Represents the Album table in the database
        public DbSet<Album> Albums { get; set; }

        // Optional: API configuration for relationships
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure the one-to-many relationship: One Album has many Photos
            modelBuilder.Entity<Photo>()
                .HasOne(p => p.Album)          // A Photo has one Album
                .WithMany(a => a.Photos)       // An Album has many Photos
                .HasForeignKey(p => p.AlbumId); // The foreign key column
        }
    }
}