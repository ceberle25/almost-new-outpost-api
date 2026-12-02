
using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface IUserAdminRepository
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
        Task<User?> FindByIdAsync(int userId);
        Task SaveChangesAsync();
        Task<AdminUserDto?> FindUserAsync(int id);
    }
}
