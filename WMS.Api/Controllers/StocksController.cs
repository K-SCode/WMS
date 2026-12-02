using Mapster;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Api.Contracts;
using WMS.Api.Extensions;
using WMS.Application.common.Models;
using WMS.Application.Features.Stocks.Command.Create;
using WMS.Application.Features.Stocks.Command.Delete;
using WMS.Application.Features.Stocks.Command.Update;
using WMS.Application.Features.Stocks.Dtos;
using WMS.Application.Features.Stocks.Query.Get;
using WMS.Application.Features.Stocks.Query.List;
using WMS.Core.Common;

namespace WMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StocksController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Create a stock
        /// </summary>
        [HttpPost]
        [ProducesResponseType<int>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [Authorize(Roles = Roles.Manager)]
        public async Task<IActionResult> Create(
           [FromBody] CreateStockCommand request,
           CancellationToken cancellationToken)
        {
            var result = await sender.Send(request, cancellationToken);

            return result.ToCreatedAtActionOrProblem(nameof(GetById), nameof(StocksController));
        }

        /// <summary>
        /// Delete a stock
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Roles = Roles.Manager)]
        public async Task<IActionResult> Delete(
            [FromRoute] DeleteStockCommand request,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(request, cancellationToken);

            return result.ToNoContentOrProblem();
        }


        /// <summary>
        /// Update a stock
        /// </summary>
        /// <remarks>
        /// Requires the "If-Match" header (EtAg from Get). Returns 409 if the stock was changed in the meantime.
        /// </remarks>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [Authorize(Roles = Roles.Manager)]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromBody] UpdateStockRequest request,
            [FromHeader(Name = "If-Match")] string? ifMatch,
            CancellationToken cancellationToken)
        {
            var command = new UpdateStockCommand(
                id,
                request.LocationId,
                request.ProductId,
                request.Quantity,
                request.MaxQuantity,
                ETagHelper.Parse(ifMatch));

            var result = await sender.Send(command, cancellationToken);
            return result.ToNoContentOrProblem();
        }


        /// <summary>
        /// Get a stock
        /// </summary>
        /// <remarks>
        /// Returns an "ETag header - send it as "If-Match" when updating.
        /// </remarks>
        [HttpGet("{id:int}")]
        [ProducesResponseType<StockResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Authorize(Policy = Policy.ManagerOrWarehouseman)]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetStockQuery(id), cancellationToken);
            
            if(result.IsSuccess)
            {
                Response.Headers.ETag = ETagHelper.ToEtag(result.Value.Version);
            }

            return result.ToOkOrProblem(s => s.Adapt<StockResponse>());
        }


        /// <summary>
        /// List stocks
        /// </summary>
        [HttpGet()]
        [ProducesResponseType<PagedResult<StockDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Authorize(Policy = Policy.ManagerOrWarehouseman)]
        public async Task<IActionResult> GetAll(
            [FromQuery] ListStockQuery query,
            CancellationToken cancellationToken)
        {
            var result = await sender.Send(query, cancellationToken);

            return result.ToOkOrProblem();
        }
    }
}
