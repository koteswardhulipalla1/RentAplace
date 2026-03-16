using System.ComponentModel.DataAnnotations;

namespace RentAPlace.API.Data.DTOs
{
    public class ReservationCreateDto
    {
        [Required]
        public int PropertyId { get; set; }
        
        [Required]
        public DateTime CheckInDate { get; set; }
        
        [Required]
        public DateTime CheckOutDate { get; set; }
        
        [Required]
        [Range(1, 1000000)]
        public decimal TotalPrice { get; set; }
    }

    public class ReservationUpdateStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // Confirmed, Rejected, Cancelled
    }
}
