using Domain.Enums;

namespace Domain.Entities
{
    public class User
    {
        public required string Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string Email { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public UserRole Role { get; set; } = UserRole.Member;
        public UserStatus Status { get; set; } = UserStatus.Inactive;
        public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
        public DateTime? DeletedAt { get; set; } = null;
        public string? Avatar { get; set; } = null;
        public UserSettings? UserSettings { get; set; } = null;
    }
}
