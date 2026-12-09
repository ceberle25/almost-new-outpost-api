using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlmostNewOutpost.Api.Repositories
{
    public class AdminRolesRepository : IAdminRolesRepository
    {
        private readonly OutpostDbContext _db;

        public AdminRolesRepository(OutpostDbContext db)
        {
            _db = db;
        }
        public async Task<List<RoleDto>> GetAllAsync()
        {
            List<RoleDto> roles = await _db.Roles
            .OrderBy(role => role.RoleId)
            .Select(role => new RoleDto
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName
            })
            .ToListAsync();
            return roles;
        }
        public async Task<RoleDto?> GetRolesByIdAsync(int roleId)
        {
            RoleDto? role = await _db.Roles
                .OrderBy(role => role.RoleId)
                .Select(role => new RoleDto { RoleId = role.RoleId, RoleName = role.RoleName })
                .Where(role => role.RoleId == roleId)
                .FirstOrDefaultAsync();
            return role;
        }

        public async Task<List<AdminUserDto>> GetActiveUsersByRoleAsync(int roleId)
        {
            List<AdminUserDto> users = await (
                from user in _db.Users
                join role in _db.Roles on user.RoleId equals role.RoleId
                where user.RoleId == roleId && user.ArchivedAtUtc == null
                orderby user.Username
                select new AdminUserDto
                {
                    Id = user.UserId,
                    Username = user.Username,
                    RoleId = role.RoleId,
                    Role = role.RoleName,
                    ArchivedAtUtc = user.ArchivedAtUtc
                }).ToListAsync();
            return users;
        }
    }
}

