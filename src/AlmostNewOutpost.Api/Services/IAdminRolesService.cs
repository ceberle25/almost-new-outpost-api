using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Repositories;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface IAdminRolesService
    {
        Task<List<RoleDto>> GetAllAsync();
        Task<RoleDto?> GetRolesByIdAsync(int roleId);
        Task<List<AdminUserDto>?> GetActiveUsersByRoleAsync(int roleId);
    }
}