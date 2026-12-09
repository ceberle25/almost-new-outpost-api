using AlmostNewOutpost.Api.Repositories;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Requests;
using Microsoft.AspNetCore.Identity;

namespace AlmostNewOutpost.Api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserAdminRepository _users;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(IUserAdminRepository users, IPasswordHasher<User> passwordHasher)
        {
            _users = users;
            _passwordHasher = passwordHasher;
        }
        public async Task<List<AdminUserDto>> GetAllAsync(bool includeArchived)
        {
            return await _users.GetAllAsync(includeArchived);
        }
        public async Task<UserOperationStatus> ArchiveAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);
            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }
            if (user.ArchivedAtUtc != null)
            {
                return UserOperationStatus.AlreadyArchived;
            }
            user.ArchivedAtUtc = DateTime.UtcNow;
            await _users.SaveChangesAsync();
            return UserOperationStatus.Success;
        }
        public async Task<UserOperationStatus> RestoreAsync(int userId)
        {
            User? user = await _users.FindByIdAsync(userId);
            if (user == null)
            {
                return UserOperationStatus.NotFound;
            }
            if (user.ArchivedAtUtc == null)
            {
                return UserOperationStatus.NotArchived;
            }
            user.ArchivedAtUtc = null;
            await _users.SaveChangesAsync();
            return UserOperationStatus.Success;
        }
        public async Task<AdminUserDto?> FindUserAsync(int id)
        {
            return await _users.FindUserAsync(id);
        }

        public async Task<UserOperationResult> CreateAsync(CreateUserRequest request)
        {
            string username = request.Username.Trim();
            bool usernameTaken = await _users.UsernameExistsAsync(username);
            if (usernameTaken)
            {
                return new UserOperationResult { Status = UserOperationStatus.NameTaken };
            }

            bool roleExists = await _users.RoleExistsAsync(request.RoleId!.Value);
            if (!roleExists)
            {
                return new UserOperationResult { Status = UserOperationStatus.RoleNotFound };
            }

            string passwordHash = _passwordHasher.HashPassword(new User(), request.Password);
            User user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                RoleId = request.RoleId.Value
            };

            _users.Add(user);
            bool saved = await _users.TrySaveChangesAsync();
            if (!saved)
            {
                return new UserOperationResult { Status = UserOperationStatus.NameTaken };
            }

            AdminUserDto? created = await _users.FindUserAsync(user.UserId);
            return new UserOperationResult { Status = UserOperationStatus.Success, User = created };
        }

        public async Task<UserOperationResult> UpdateAsync(int id, UpdateUserRequest request)
        {
            User? user = await _users.FindByIdAsync(id);
            if (user == null)
            {
                return new UserOperationResult { Status = UserOperationStatus.NotFound };
            }

            string username = request.Username.Trim();
            bool usernameTaken = await _users.UsernameExistsAsync(username, id);
            if (usernameTaken)
            {
                return new UserOperationResult { Status = UserOperationStatus.NameTaken };
            }

            bool roleExists = await _users.RoleExistsAsync(request.RoleId!.Value);
            if (!roleExists)
            {
                return new UserOperationResult { Status = UserOperationStatus.RoleNotFound };
            }

            user.Username = username;
            user.RoleId = request.RoleId.Value;
            bool saved = await _users.TrySaveChangesAsync();
            if (!saved)
            {
                return new UserOperationResult { Status = UserOperationStatus.NameTaken };
            }

            AdminUserDto? updated = await _users.FindUserAsync(id);
            return new UserOperationResult { Status = UserOperationStatus.Success, User = updated };
        }
    }
}
