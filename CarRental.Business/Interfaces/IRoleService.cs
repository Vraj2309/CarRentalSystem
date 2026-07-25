using CarRental.Models.DTOs.Role;

namespace CarRental.Business.Interfaces
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllRolesAsync();

        Task CreateRoleAsync(CreateRoleDto dto);

        Task AssignRoleAsync(AssignRoleDto dto);
    }
}