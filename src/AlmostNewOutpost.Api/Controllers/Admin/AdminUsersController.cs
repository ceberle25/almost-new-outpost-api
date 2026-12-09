using AlmostNewOutpost.Api.Models.Requests;
using AlmostNewOutpost.Api.Models.Responses;
using AlmostNewOutpost.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AlmostNewOutpost.Api.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/users")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public AdminUsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<List<AdminUserDto>>> GetAll(
            [FromQuery] bool includeArchived = false)
        {
            List<AdminUserDto> users = await _userService.GetAllAsync(includeArchived);
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AdminUserDto>> GetById([FromRoute] int id)
        {
            AdminUserDto? adminuser = await _userService.FindUserAsync(id);

            if (adminuser == null)
            {
                return Problem(
                    title: "User not found.",
                    statusCode: StatusCodes.Status404NotFound);
            }

            return Ok(adminuser);
        }

        [HttpPost]
        public async Task<ActionResult<AdminUserDto>> Create(CreateUserRequest request)
        {
            UserOperationResult result = await _userService.CreateAsync(request);
            switch (result.Status)
            {
                case UserOperationStatus.Success:
                    return CreatedAtAction(
                        nameof(GetById),
                        new { id = result.User!.Id },
                        result.User);
                case UserOperationStatus.NameTaken:
                    return Problem(
                        title: "That username is already taken.",
                        statusCode: StatusCodes.Status409Conflict);
                case UserOperationStatus.RoleNotFound:
                    ModelState.AddModelError(
                        nameof(CreateUserRequest.RoleId),
                        "Choose a role that exists.");
                    return ValidationProblem(ModelState);
                default:
                    return Problem(
                        title: "Something went wrong.",
                        statusCode: StatusCodes.Status500InternalServerError);
            }
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<AdminUserDto>> Update(
            [FromRoute] int id,
            UpdateUserRequest request)
        {
            UserOperationResult result = await _userService.UpdateAsync(id, request);
            switch (result.Status)
            {
                case UserOperationStatus.Success:
                    return Ok(result.User);
                case UserOperationStatus.NotFound:
                    return Problem(
                        title: "User not found.",
                        statusCode: StatusCodes.Status404NotFound);
                case UserOperationStatus.NameTaken:
                    return Problem(
                        title: "That username is already taken.",
                        statusCode: StatusCodes.Status409Conflict);
                case UserOperationStatus.RoleNotFound:
                    ModelState.AddModelError(
                        nameof(UpdateUserRequest.RoleId),
                        "Choose a role that exists.");
                    return ValidationProblem(ModelState);
                default:
                    return Problem(
                        title: "Something went wrong.",
                        statusCode: StatusCodes.Status500InternalServerError);
            }
        }


        [HttpPost("{id:int}/archive")]
        public async Task<IActionResult> Archive(int id)
        {
            UserOperationStatus status = await _userService.ArchiveAsync(id);
            switch (status)
            {
                case UserOperationStatus.Success:
                    return NoContent();
                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.",
                    statusCode: StatusCodes.Status404NotFound);
                case UserOperationStatus.AlreadyArchived:
                    return Problem(title: "This user is already archived.",
                    statusCode: StatusCodes.Status409Conflict);
                default:
                    return Problem(title: "Something went wrong.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            UserOperationStatus status = await _userService.RestoreAsync(id);
            switch (status)
            {
                case UserOperationStatus.Success:
                    return NoContent();
                case UserOperationStatus.NotFound:
                    return Problem(title: "User not found.",
                    statusCode: StatusCodes.Status404NotFound);
                case UserOperationStatus.NotArchived:
                    return Problem(title: "This user is not archived.",
                    statusCode: StatusCodes.Status409Conflict);
                default:
                    return Problem(title: "Something went wrong.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}