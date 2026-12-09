using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Services;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface IAdminRolesService
    {
        Task<List<RoleDto>> GetAllAsync();
        Task<RoleDto?> GetRolesByIdAsync(int roleId);

    }
}