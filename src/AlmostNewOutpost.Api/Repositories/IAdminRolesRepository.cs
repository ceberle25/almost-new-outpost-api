using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using AlmostNewOutpost.Api.Services;

namespace AlmostNewOutpost.Api.Repositories
{
        public interface IAdminRolesRepository
        {
            Task<List<RoleDto>> GetAllAsync();
            Task<RoleDto?> GetRolesByIdAsync(int roleId);
            Task<List<AdminUserDto>> GetActiveUsersByRoleAsync(int roleId);
        }
}
