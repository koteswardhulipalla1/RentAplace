using System.ComponentModel.DataAnnotations;

namespace RentAPlace.API.Data.DTOs
{
    public class MessageCreateDto
    {
        [Required]
        public int ReceiverId { get; set; }
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public int? PropertyId { get; set; } // Context context
    }
}
