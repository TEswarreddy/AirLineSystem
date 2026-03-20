using System.ComponentModel.DataAnnotations;

namespace AirLine.Application.DTOs
{
    public class RegisterDto
    {
        [Required , MaxLength(150)]
        public string FullName {get;set;}= null!;

        [Required,EmailAddress, MaxLength(150)]
        public string Email{get;set;}= null!;

        [Required,Phone]
        public string PhoneNumber{get;set;}= null!;

        [Required,MaxLength(500)]
        public string Password {get;set;}= null!;
    }
}