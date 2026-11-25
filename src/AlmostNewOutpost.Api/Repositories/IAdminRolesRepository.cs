using AlmostNewOutpost.Api.Models.Entities;
using AlmostNewOutpost.Api.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Repositories
{
        public interface IAdminRolesRepository
        {
            Task<List<RoleDto>> GetAllAsync();

        }
    }
