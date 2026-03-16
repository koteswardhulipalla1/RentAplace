using System.ComponentModel.DataAnnotations;

namespace RentAPlace.API.Data.DTOs
{
    public class PropertyCreateDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string Location { get; set; } = string.Empty;
        [Required]
        public string PropertyType { get; set; } = string.Empty;
        
        [Range(1, 100000)]
        public decimal PricePerNight { get; set; }
        public int MaxGuests { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }

        public bool HasPool { get; set; }
        public bool IsBeachFacing { get; set; }
        public bool HasGarden { get; set; }
        public bool HasWiFi { get; set; }
        public bool HasKitchen { get; set; }
        public bool HasParking { get; set; }
        public bool HasAirConditioning { get; set; }

        public string? Category { get; set; }
    }

    public class PropertyUpdateDto : PropertyCreateDto
    {
        public int Id { get; set; }
    }
}
