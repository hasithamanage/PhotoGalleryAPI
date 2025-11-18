using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PhotoGalleryAPI.Models
{
    [Table("Album")]
    public class Album
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        // Navigation property: A collection of Photos in this Album

        [JsonIgnore] // JsonIgnore tells the serializer NOT to follow this property, breaking the cycle
        public ICollection<Photo> Photos { get; set; } = new List<Photo> ();
    }
}
