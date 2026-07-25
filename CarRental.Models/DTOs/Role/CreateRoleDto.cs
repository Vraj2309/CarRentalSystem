using System.ComponentModel.DataAnnotations;

namespace CarRental.Models.DTOs.Role
{
    public class CreateRoleDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}