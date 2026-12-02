using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using WMS.Api.Extensions;
using WMS.Application.Features.Auth.command.Login;
using WMS.Application.Features.Auth.command.Register;
using WMS.Application.Features.Auth.Dtos;
using WMS.Core.Common;

namespace WMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public class AuthController(
        ISender sender) : ControllerBase
    {

        /// <summary>
        /// Register a new employee
        /// </summary>
        /// <remarks>
        /// The account is created without a role.
        /// </remarks>
        [HttpPost("[action]")]
        [Authorize(Roles = Roles.Manager)]
        [ProducesResponseType<bool>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
        {
            var result = await sender.Send(command, cancellationToken);

            return result.ToOkOrProblem();
        }

        //// <summary>Log in</summary>
        /// <remarks>
        /// Returns a JWT. Send it as Authorization: Bearer token.
        /// 5 failed attempts lock the account for 3 minutes.
        /// </remarks>
        [AllowAnonymous]
        [HttpPost("[action]")]
        [ProducesResponseType<LoginDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new LoginCommand(request.Email, request.Password), cancellationToken);

            return result.ToOkOrProblem();
        }

        
    }
}
