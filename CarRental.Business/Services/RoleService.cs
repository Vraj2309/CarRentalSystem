using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Role;
using CarRental.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace CarRental.Business.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleService(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<List<RoleDto>> GetAllRolesAsync()
        {
            return _roleManager.Roles
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name!
                })
                .ToList();
        }

        public async Task CreateRoleAsync(CreateRoleDto dto)
        {
            if (await _roleManager.RoleExistsAsync(dto.Name))
                throw new Exception("Role already exists.");

            await _roleManager.CreateAsync(new IdentityRole(dto.Name));
        }

        public async Task AssignRoleAsync(AssignRoleDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.UserEmail);

            if (user == null)
                throw new Exception("User not found.");

            if (!await _roleManager.RoleExistsAsync(dto.RoleName))
                throw new Exception("Role not found.");

            if (await _userManager.IsInRoleAsync(user, dto.RoleName))
                throw new Exception("User already has this role.");

            await _userManager.AddToRoleAsync(user, dto.RoleName);
        }
    }
}