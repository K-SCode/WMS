using Mapster;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Api.Contracts;
using WMS.Api.Extensions;
using WMS.Application.common.Models;
using WMS.Application.Features.Locations.Command.Create;
using WMS.Application.Features.Locations.Command.Delete;
using WMS.Application.Features.Locations.Command.Update;
using WMS.Application.Features.Locations.Dtos;
using WMS.Application.Features.Locations.Query.Get;
using WMS.Application.Features.Locations.Query.List;
using WMS.Core.Common;

namespace WMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public class LocationController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Create a location
        /// </summary>
        [HttpPost]
        [ProducesResponseType<int>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [Authorize(Roles = Roles.Manager)]
        public async Task<IActionResult> Create(
            [FromBody] CreateLocationCommand request,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(request, cancellationToken);
            return result.ToCreatedAtActionOrProblem(nameof(GetById), nameof(LocationController));
        }

        /// <summary>
        /// Delete a location
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = Roles.Manager)]
        public async Task<IActionResult> Delete(
            [FromRoute] DeleteLocationCommand request,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(request, cancellationToken);
            return result.ToNoContentOrProblem();
        }

        /// <summary>
        /// Update a location
        /// </summary>
        /// <remarks>
        /// Requires the "If-Match" header (ETag from GET). Returns 409 if the location was changed in the meantime.
        /// </remarks>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [Authorize(Policy = Policy.ManagerOrWarehouseman)]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateLocationRequest request,
            [FromHeader(Name = "If-Match")] string? ifMatch,
            CancellationToken cancellationToken)
        {
            var command = new UpdateLocationCommand(
                id,
                request.Sector,
                request.Rack,
                request.Number,
                ETagHelper.Parse(ifMatch));

            var result = await sender.Send(command, cancellationToken);

            return result.ToNoContentOrProblem();
        }

        /// <summary>
        /// Get a location
        /// </summary>
        /// <remarks>
        /// Returns an "ETag" header - send it as "If-Match" when updating.
        /// </remarks>
        [HttpGet("{id:int}")]
        [ProducesResponseType<LocationResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Policy = Policy.ManagerOrWarehouseman)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetLocationQuery(id), cancellationToken);
            if(result.IsSuccess)
            {
                Response.Headers.ETag =
                    ETagHelper.ToEtag(result.Value.Version);
            }

            return result.ToOkOrProblem(l => l.Adapt<LocationResponse>());
        }

        /// <summary>
        /// List locations
        /// </summary>
        [HttpGet()]
        [ProducesResponseType<PagedResult<LocationDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Policy = Policy.ManagerOrWarehouseman)]
        public async Task<IActionResult> GetAll(
            [FromQuery] ListLocationQuery query,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);
            return result.ToOkOrProblem();
        }
    }
}
