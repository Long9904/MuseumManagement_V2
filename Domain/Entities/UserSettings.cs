
namespace Domain.Entities
{
    public class UserSettings
    {
        public required string Id { get; set; }
        public  string? UserId { get; set; }
        public required string Language { get; set; } = "en-US"; 
        public required string TimeZone { get; set; } = "UTC+7"; 
        public bool ReceiveNotifications { get; set; } = true; 
        public bool DarkMode { get; set; } = false; 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
        
        public User? User { get; set; } 
    }
}
