using AlmostNewOutpost.Api.Data;
using AlmostNewOutpost.Api.Repositories;
using Microsoft.EntityFrameworkCore;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Models.Entities;

namespace AlmostNewOutpost.Api.Repositories
{
    public interface IAdminRolesService
    {
        Task<List<RoleDto>> GetAllAsync();


    }
}