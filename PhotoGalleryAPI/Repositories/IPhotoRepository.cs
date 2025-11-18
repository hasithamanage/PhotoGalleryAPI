using PhotoGalleryAPI.Models;

namespace PhotoGalleryAPI.Repositories
{
    // The contract defining all data operations for the Photo entity
    public interface IPhotoRepository
    {
        // Read operations
        Task<IEnumerable<Photo>> GetAllPhotosAsync();
        Task<Photo?> GetPhotoByIdAsync(int id);
        Task<IEnumerable<Photo>> SearchPhotosAsync(string criteria); // Bonus

        // Create operation
        Task<Photo> AddPhotoAsync(Photo photo);

        // Update operation
        Task<Photo> UpdatePhotoAsync(Photo photo);

        // Delete operation
        Task DeletePhotoAsync(int id);
    }
}
