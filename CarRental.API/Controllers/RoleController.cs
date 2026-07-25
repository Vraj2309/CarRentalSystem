using CarRental.Business.Interfaces;
using CarRental.Models.DTOs.Role;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;

        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }

        // Get all roles
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _roleService.GetAllRolesAsync();
            return Ok(roles);
        }

        // Create a role
        [HttpPost]
        public async Task<IActionResult> Create(CreateRoleDto dto)
        {
            await _roleService.CreateRoleAsync(dto);
            return Ok("Role created successfully.");
        }

        // Assign role to a user
        [HttpPost("assign")]
        public async Task<IActionResult> AssignRole(AssignRoleDto dto)
        {
            await _roleService.AssignRoleAsync(dto);
            return Ok("Role assigned successfully.");
        }
    }
}