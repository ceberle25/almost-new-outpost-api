using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Entities;


namespace AlmostNewOutpost.Api.Services
{
    public class AdminRolesService : IAdminRolesService
    {
        private readonly IAdminRolesRepository _roles;
        public AdminRolesService(IAdminRolesRepository roles)
        {
            _roles = roles;
        }
        public async Task<List<RoleDto>> GetAllAsync()
        {
            return await _roles.GetAllAsync();
        }

        public async Task<RoleDto?> GetRolesByIdAsync(int roleId)
        {
            return await _roles.GetRolesByIdAsync(roleId);
        }


        public async Task<List<AdminUserDto>?> GetActiveUsersByRoleAsync(int roleId)
        {
            RoleDto? role = await _roles.GetRolesByIdAsync(roleId);
            if (role == null)
            {
                return null;
            }

            return await _roles.GetActiveUsersByRoleAsync(roleId);
        }

    }
}
