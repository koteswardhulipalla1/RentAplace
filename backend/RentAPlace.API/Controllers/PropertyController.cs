using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentAPlace.API.Data;
using RentAPlace.API.Data.DTOs;
using RentAPlace.API.Models;
using System.Security.Claims;

namespace RentAPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyController : ControllerBase
    {
        private readonly RentAPlaceDbContext _context;

        public PropertyController(RentAPlaceDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProperties([FromQuery] string? location, [FromQuery] string? type)
        {
            var query = _context.Properties.Include(p => p.Images).AsQueryable();

            if (!string.IsNullOrEmpty(location))
                query = query.Where(p => p.Location.Contains(location));
                
            if (!string.IsNullOrEmpty(type))
                query = query.Where(p => p.PropertyType == type);

            var properties = await query.ToListAsync();
            return Ok(properties);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProperty(int id)
        {
            var property = await _context.Properties
                .Include(p => p.Images)
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (property == null) return NotFound();

            // Hide owner's password hash
            if (property.Owner != null)
                property.Owner.PasswordHash = string.Empty;

            return Ok(property);
        }

        [HttpPost]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> CreateProperty([FromBody] PropertyCreateDto dto)
        {
            // OwnerID from JWT token
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            if (userIdClaim == null) return Unauthorized();

            int ownerId = int.Parse(userIdClaim);

            var property = new Property
            {
                OwnerId = ownerId,
                Title = dto.Title,
                Description = dto.Description,
                Location = dto.Location,
                PropertyType = dto.PropertyType,
                PricePerNight = dto.PricePerNight,
                MaxGuests = dto.MaxGuests,
                Bedrooms = dto.Bedrooms,
                Bathrooms = dto.Bathrooms,
                HasPool = dto.HasPool,
                IsBeachFacing = dto.IsBeachFacing,
                HasGarden = dto.HasGarden,
                HasWiFi = dto.HasWiFi,
                HasKitchen = dto.HasKitchen,
                HasParking = dto.HasParking,
                HasAirConditioning = dto.HasAirConditioning,
                Category = dto.Category
            };

            _context.Properties.Add(property);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProperty), new { id = property.Id }, property);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> UpdateProperty(int id, [FromBody] PropertyUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            if (property.OwnerId.ToString() != userIdClaim) return Forbid(); // Only owner can update

            property.Title = dto.Title;
            property.Description = dto.Description;
            property.Location = dto.Location;
            property.PropertyType = dto.PropertyType;
            property.PricePerNight = dto.PricePerNight;
            property.MaxGuests = dto.MaxGuests;
            property.Bedrooms = dto.Bedrooms;
            property.Bathrooms = dto.Bathrooms;
            property.HasPool = dto.HasPool;
            property.IsBeachFacing = dto.IsBeachFacing;
            property.HasGarden = dto.HasGarden;
            property.HasWiFi = dto.HasWiFi;
            property.HasKitchen = dto.HasKitchen;
            property.HasParking = dto.HasParking;
            property.HasAirConditioning = dto.HasAirConditioning;
            property.Category = dto.Category;
            property.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> DeleteProperty(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            if (property.OwnerId.ToString() != userIdClaim && !User.IsInRole("Admin")) return Forbid();

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Image Upload Endpoint
        [HttpPost("{id}/images")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> UploadImage(int id, IFormFile file)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null) return NotFound();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            if (property.OwnerId.ToString() != userIdClaim) return Forbid();

            if (file == null || file.Length == 0) return BadRequest("File is empty");

            // Define server folder
            var folderName = Path.Combine("wwwroot", "Images", "Properties");
            var directory = Path.Combine(Directory.GetCurrentDirectory(), folderName);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

            // Generate unique name
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var fullPath = Path.Combine(directory, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Save to DB
            var imageUrl = $"/Images/Properties/{fileName}";
            var image = new PropertyImage
            {
                PropertyId = id,
                ImageUrl = imageUrl,
                IsPrimary = false // Handle primary later or via separate endpoint
            };

            _context.PropertyImages.Add(image);
            await _context.SaveChangesAsync();

            return Ok(new { ImageUrl = imageUrl });
        }
    }
}
