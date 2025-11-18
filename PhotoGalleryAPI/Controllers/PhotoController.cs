using Microsoft.AspNetCore.Mvc;
using PhotoGalleryAPI.Models;
using PhotoGalleryAPI.Repositories;

namespace PhotoGalleryAPI.Controllers
{
    // Sets the base route for this controller: api/Photo
    [Route("api/[controller]")]
    [ApiController]
    public class PhotoController : ControllerBase
    {
        // Private field to hold the injected repository instance
        private readonly IPhotoRepository _photoRepository;

        // Constructor Injection: The system provides an instance of IPhotoRepository
        public PhotoController(IPhotoRepository photoRepository)
        {
            _photoRepository = photoRepository;
        }

        // --- (Read) ---
        // GET: api/Photo
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Photo>>> GetPhotos()
        {
            var photos = await _photoRepository.GetAllPhotosAsync();
            return Ok(photos); // HTTP 200 OK
        }

        // GET: api/Photo/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Photo>> GetPhoto(int id)
        {
            var photo = await _photoRepository.GetPhotoByIdAsync(id);

            if (photo == null)
            {
                return NotFound(); // HTTP 404 Not Found
            }

            return Ok(photo); // HTTP 200 OK
        }

        // --- (Create) ---
        // POST: api/Photo
        [HttpPost]
        public async Task<ActionResult<Photo>> PostPhoto([FromBody] Photo photo)
        {
            // Set the upload date automatically
            photo.UploadDate = DateTime.UtcNow;

            var addedPhoto = await _photoRepository.AddPhotoAsync(photo);

            // HTTP 201 CreatedAtAction: Returns the newly created resource and its URI
            return CreatedAtAction(nameof(GetPhoto), new { id = addedPhoto.Id }, addedPhoto);
        }

        // --- (Update) ---
        // PUT: api/Photo/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPhoto(int id, [FromBody] Photo photo)
        {
            if (id != photo.Id)
            {
                return BadRequest("Photo ID mismatch."); // HTTP 400 Bad Request
            }

            // Check if the photo exists before attempting update
            if (await _photoRepository.GetPhotoByIdAsync(id) == null)
            {
                return NotFound(); // HTTP 404 Not Found
            }

            // Note: The repository implementation handles the EF Core update logic
            await _photoRepository.UpdatePhotoAsync(photo);

            return NoContent(); // HTTP 204 No Content (Standard for successful PUT/UPDATE)
        }

        // --- (Delete) ---
        // DELETE: api/Photo/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            await _photoRepository.DeletePhotoAsync(id);
            // HTTP 204 No Content is returned even if the item didn't exist (idempotence)
            return NoContent();
        }

        // --- Bonus (Search) ---
        // GET: api/Photo/search?criteria=beach
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Photo>>> SearchPhotos([FromQuery(Name = "criteria")] string q)
        {
            if (string.IsNullOrEmpty(q))
            {
                // If criteria is empty, just return all photos (or a BadRequest)
                return await GetPhotos();
            }
            var photos = await _photoRepository.SearchPhotosAsync(q);
            return Ok(photos);
        }
    }
}