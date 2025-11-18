using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhotoGalleryAPI.Models
{
    [Table("Photo")]
    public class Photo
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Required]
        [Column("PhotoName")]
        public string Name { get; set; }

        public string FilePath { get; set; } // Path or URL to the image file

        public DateTime UploadDate { get; set; }

        [Column("PhotoSize")]
        public decimal Size { get; set; } // Use decimal for precise size in bytes/KB

        // Foreign Key property for the Album
        public int AlbumId { get; set; }

        // Navigation property: The Album this Photo belongs to (Nullable)
        public Album? Album { get; set; }
    }
}