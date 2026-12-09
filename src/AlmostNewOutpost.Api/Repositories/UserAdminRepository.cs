using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.EntityFrameworkCore;
using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Models.Entities;

namespace AlmostNewOutpost.Api.Repositories
{
    public class UserAdminRepository : IUserAdminRepository
    {
        private readonly OutpostDbContext _db;

        public UserAdminRepository(OutpostDbContext db)
        {
            _db = db;
        }
        public async Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            List<AdminUserDto> users = await (
                from user in _db.Users
                join role in _db.Roles on user.RoleId equals role.RoleId
                where includeArchived || user.ArchivedAtUtc == null
                orderby user.Username
                select new AdminUserDto
                {
                    Id = user.UserId,
                    Username = user.Username,
                    RoleId = role.RoleId,
                    Role = role.RoleName,
                    ArchivedAtUtc = user.ArchivedAtUtc,
                }).ToListAsync();
            return users;
        }
        public async Task<User?> FindByIdAsync(int userId)
        {
            return await _db.Users.FindAsync(userId);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
        public async Task<AdminUserDto?> FindUserAsync(int id)
        {
            AdminUserDto? adminuser = await (
                 from user in _db.Users
                 join role in _db.Roles on user.RoleId equals role.RoleId
                 where user.UserId == id
                 select new AdminUserDto
                 {
                     Id = user.UserId,
                     Username = user.Username,
                     RoleId = role.RoleId,
                     Role = role.RoleName,
                     ArchivedAtUtc = user.ArchivedAtUtc
                 }).FirstOrDefaultAsync();

            return adminuser;
        }

        public async Task<bool> UsernameExistsAsync(string username, int? excludeUserId = null)
        {
            return await _db.Users.AnyAsync(user =>
                user.Username == username &&
                (excludeUserId == null || user.UserId != excludeUserId.Value));
        }
        public async Task<bool> RoleExistsAsync(int roleId)
        {
            return await _db.Roles.AnyAsync(role => role.RoleId == roleId);
        }

        public void Add(User user)
        {
            _db.Users.Add(user);
        }

        public async Task<bool> TrySaveChangesAsync()
        {
            try
            {
                await _db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException exception)
                when (DatabaseErrors.GetErrorNumber(exception) == DatabaseErrors.DuplicateKey)
            {
                return false;
            }
        }

    }
}
