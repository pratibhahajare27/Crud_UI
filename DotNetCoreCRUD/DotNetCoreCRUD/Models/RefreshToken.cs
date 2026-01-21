using System;
using System.ComponentModel.DataAnnotations;



namespace DotNetCoreCRUD.Models
{
    public class RefreshToken
    {
        [Key]
        public int TokenId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Token { get; set; }  // matches your OnModelCreating

        [Required]
        [MaxLength(50)]
        public string Username { get; set; }
    }
}
