using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirLine.Application.DTOs
{
    public class UpdateProfileDto
    {
        [Required]
        public DateTime DateOfBirth {get;set;}

        [Required, MaxLength(20)]
        public string Gender {get;set;}= null!;

        [Required,MaxLength(50)]
        public string PassportNumber {get;set;}= null!;

        [Required,MaxLength(100)]
        public string Nationality {get;set;}= null!;

        [Required,MaxLength(200)]
        public string Address{get;set;}= null!;

        [Required]
        public string City { get; set; }= null!;

        [Required]
        public string Country { get; set; }= null!;

    }
}