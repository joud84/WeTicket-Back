using Microsoft.AspNetCore.Identity;
using Movie.Data.DTOs;
using System.ComponentModel.DataAnnotations;

namespace WeTicket.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        //public List<RefreshToken>? RefreshTokens { get; set; }
    }
}