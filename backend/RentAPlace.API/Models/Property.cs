namespace RentAPlace.API.Models
{
    public class Property
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;
        public decimal PricePerNight { get; set; }
        public int MaxGuests { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        
        // Amenities
        public bool HasPool { get; set; }
        public bool IsBeachFacing { get; set; }
        public bool HasGarden { get; set; }
        public bool HasWiFi { get; set; }
        public bool HasKitchen { get; set; }
        public bool HasParking { get; set; }
        public bool HasAirConditioning { get; set; }
        
        public string? Category { get; set; } // e.g. "Beachfront", "Cabin"
        public decimal Rating { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public User? Owner { get; set; }
        public ICollection<PropertyImage> Images { get; set; } = new List<PropertyImage>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
