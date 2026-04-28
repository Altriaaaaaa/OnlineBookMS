using System.ComponentModel.DataAnnotations;

namespace OnlineBookMS.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string UserName { get; set; } = "";

        [Required, MaxLength(100)]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [MaxLength(50)]
        public string? NickName { get; set; }

        public string Role { get; set; } = "User"; // "User" or "Admin"

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}