using AlmostNewOutpost.Api.Models.Responses;

namespace AlmostNewOutpost.Api.Services
{
    public class UserOperationResult
    {
        public UserOperationStatus Status { get; init; }
        public AdminUserDto? User { get; init; }
    }
}
