using Microsoft.EntityFrameworkCore;
using PhotoGalleryAPI.Data;
using PhotoGalleryAPI.Models;

namespace PhotoGalleryAPI.Repositories
{
    public class PhotoRepository : IPhotoRepository
    {
        // Dependency Injection: The DbContext instance will be provided here.
        private readonly PhotoGalleryContext _context;

        public PhotoRepository(PhotoGalleryContext context)
        {
            _context = context;
        }

        // Implementation of CRUD methods using Entity Framework Core

        public async Task<IEnumerable<Photo>> GetAllPhotosAsync()
        {
            // Includes the Album information in the query result (eager loading)
            return await _context.Photos.Include(p => p.Album).ToListAsync();
        }

        public async Task<Photo?> GetPhotoByIdAsync(int id)
        {
            // FirstOrDefaultAsync returns null if no match is found (safe handling)
            return await _context.Photos
                                 .Include(p => p.Album)
                                 .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Photo> AddPhotoAsync(Photo photo)
        {
            _context.Photos.Add(photo);
            await _context.SaveChangesAsync();
            return photo;
        }

        public async Task<Photo> UpdatePhotoAsync(Photo photo)
        {
            // Ensure no other instance is currently tracked with the same Id.

            // 1. Check if the entity is already tracked
            var trackedEntity = _context.Photos.Local.FirstOrDefault(p => p.Id == photo.Id);

            if (trackedEntity != null)
            {
                // 2. If tracked, detach it (stop tracking the original instance)
                _context.Entry(trackedEntity).State = EntityState.Detached;
            }

            // 3. Attach the new instance and mark it as Modified
            _context.Entry(photo).State = EntityState.Modified;

            await _context.SaveChangesAsync();
            return photo;
        }

        public async Task DeletePhotoAsync(int id)
        {
            var photo = await _context.Photos.FindAsync(id);
            if (photo != null)
            {
                _context.Photos.Remove(photo);
                await _context.SaveChangesAsync();
            }
        }

        // Bonus: Search Implementation
        public async Task<IEnumerable<Photo>> SearchPhotosAsync(string criteria)
        {
            return await _context.Photos
                .Where(p => p.Name.Contains(criteria) ||
                            p.FilePath.Contains(criteria)) // Simplified search criteria
                .ToListAsync();
        }
    }
}