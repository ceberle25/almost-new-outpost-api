using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services
{
    public interface IUserService
    {
        Task<List<AdminUserDto>> GetAllAsync(bool includeArchived);
        Task<UserOperationStatus> ArchiveAsync(int userId);
        Task<UserOperationStatus> RestoreAsync(int userId);
        Task<AdminUserDto?> FindUserAsync(int id); 
    }
}
