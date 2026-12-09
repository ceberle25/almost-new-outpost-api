using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Controllers.Admin
{

    /// <summary>
    /// Controller for managing admin roles, including listing all roles and is
    /// intended for administrative use only and should be secured appropriately.
    /// </summary>


    [ApiController]
    [Route("api/admin/roles")]
    public class AdminRolesController : ControllerBase
    {
        private readonly IAdminRolesService _roles;

        public AdminRolesController(IAdminRolesService rolesService)
        {
            _roles = rolesService;
        }

        [HttpGet]
        public async Task<ActionResult<List<RoleDto>>> GetAll()
        {
            List<RoleDto> roles = await _roles.GetAllAsync();
          
            return Ok(roles);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<RoleDto?>> GetRolesByIdAsync(int id)
        {
            RoleDto? role = await _roles.GetRolesByIdAsync(id);
            if (role == null)
            {
                return Problem(title: "Role not found.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(role);
        }


        [HttpGet("{id:int}/users")]
        public async Task<ActionResult<List<AdminUserDto>>> GetActiveUsersByRoleAsync(int id)
        {
            List<AdminUserDto>? users = await _roles.GetActiveUsersByRoleAsync(id);
            if (users == null)
            {
                return Problem(title: "Role not found.", statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(users);
        }

    }
}

