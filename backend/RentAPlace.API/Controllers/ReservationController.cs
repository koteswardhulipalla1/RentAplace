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
    [Authorize]
    public class ReservationController : ControllerBase
    {
        private readonly RentAPlaceDbContext _context;

        public ReservationController(RentAPlaceDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] ReservationCreateDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            if (userIdClaim == null) return Unauthorized();

            var property = await _context.Properties.FindAsync(dto.PropertyId);
            if (property == null) return NotFound("Property not found");

            var reservation = new Reservation
            {
                PropertyId = dto.PropertyId,
                UserId = int.Parse(userIdClaim),
                CheckInDate = dto.CheckInDate,
                CheckOutDate = dto.CheckOutDate,
                TotalPrice = dto.TotalPrice,
                Status = "Pending"
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            // Here we would normally trigger an email notification to the Owner 
            // (e.g. using an INotificationService)

            return Ok(new { message = "Reservation created successfully", reservationId = reservation.Id });
        }

        [HttpGet("my-reservations")]
        public async Task<IActionResult> GetMyReservations()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            var userId = int.Parse(userIdClaim!);

            var reservations = await _context.Reservations
                .Include(r => r.Property)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            return Ok(reservations);
        }

        [HttpGet("property/{propertyId}")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> GetPropertyReservations(int propertyId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            var property = await _context.Properties.FindAsync(propertyId);
            
            if (property == null) return NotFound();
            if (property.OwnerId.ToString() != userIdClaim) return Forbid();

            var reservations = await _context.Reservations
                .Include(r => r.User)
                .Where(r => r.PropertyId == propertyId)
                .ToListAsync();

            return Ok(reservations);
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> UpdateReservationStatus(int id, [FromBody] ReservationUpdateStatusDto dto)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Property)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null) return NotFound();

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("uid");
            if (reservation.Property?.OwnerId.ToString() != userIdClaim) return Forbid();

            reservation.Status = dto.Status;
            reservation.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Here we would trigger an email notification to the User

            return Ok(new { message = $"Reservation status updated to {dto.Status}" });
        }
    }
}
