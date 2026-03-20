using System.ComponentModel.DataAnnotations;

namespace AirLine.Application.DTOs
{
    public class LoginDto
    {
        [Required,EmailAddress, MaxLength(150)]
        public string Email{get;set;}= null!;

        [Required,MaxLength(500)]
        public string Password {get;set;}= null!;
    }
}