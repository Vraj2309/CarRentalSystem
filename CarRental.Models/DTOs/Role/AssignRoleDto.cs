using System.ComponentModel.DataAnnotations;

namespace CarRental.Models.DTOs.Role
{
    public class AssignRoleDto
    {
        [Required]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}