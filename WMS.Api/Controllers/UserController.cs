using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Api.Extensions;
using WMS.Application.common.Models;
using WMS.Application.Features.Auth.command.AssignRole;
using WMS.Application.Features.Auth.Dtos;
using WMS.Application.Features.Auth.Query.Get.GetUserDetails;
using WMS.Application.Features.Auth.Query.List.ListUsers;
using WMS.Core.Common;

namespace WMS.Api.Controllers
{
    [Authorize(Roles = Roles.Manager)]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(ISender sender) : Controller
    {

        /// <summary>
        /// Assign a role to an  employee
        /// </summary>
        /// <remarks>
        /// Roles: "Manager", "Warehouseman","Analyst", "User". Takes effect after the user logs in again.
        /// </remarks>
        [HttpPost("[action]")]
        [ProducesResponseType<bool>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignRole([FromBody] AssignRoleCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);

            return result.ToOkOrProblem();
        }

        /// <summary>
        /// List employees
        /// </summary>
        [HttpGet]
        [ProducesResponseType<PagedResult<UserDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll(
            [FromQuery] ListUsersQuery query,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);
            return result.ToOkOrProblem();
        }

        /// <summary>
        /// Get employee details
        /// </summary>
        [HttpGet("{Id:int}")]
        [ProducesResponseType<UserDetailsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserById([FromRoute] GetUserQuery query, CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);
            return result.ToOkOrProblem();
        }
    }
}
