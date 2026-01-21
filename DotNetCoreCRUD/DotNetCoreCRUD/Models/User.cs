using System.ComponentModel.DataAnnotations;

namespace DotNetCoreCRUD.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(50)]
        public string Password { get; set; }

        [MaxLength(50)]
        public string Role { get; set; }
    }
}
