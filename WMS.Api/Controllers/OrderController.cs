using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Api.Extensions;
using WMS.Application.common.Models;
using WMS.Application.Features.Orders.Command.CancelOrder;
using WMS.Application.Features.Orders.Command.CreateOrder;
using WMS.Application.Features.Orders.Command.ReturnOrder;
using WMS.Application.Features.Orders.Command.ShippedOrder;
using WMS.Application.Features.Orders.Dto;
using WMS.Application.Features.Orders.Query.Get;
using WMS.Application.Features.Orders.Query.List;
using WMS.Core.Common;
namespace WMS.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Policy.ManagerOrWarehouseman)]
    public class OrderController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Create an order
        /// </summary>
        /// <remarks>
        /// Reserves stock and creates picking tasks. The order starts as "New".
        /// </remarks>
        [HttpPost("[action]")]
        [ProducesResponseType<int>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody]CreateOrderCommand command,CancellationToken cancellationToken)
        {
            var id = await sender.Send(command, cancellationToken);
            return id.ToOkOrProblem();
        }

        /// <summary>
        /// Cancel an order
        /// </summary>
        /// <remarks>
        /// Returns reserved items to stock.
        /// </remarks>
        [HttpPut("[action]")]
        [ProducesResponseType<bool>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Cancel(CancelOrderCommand command,CancellationToken cancellationToken)
        {
            var isCancel = await sender.Send(command, cancellationToken);
            return isCancel.ToOkOrProblem();
        }

        /// <summary>
        /// Mark an order as shipped
        /// </summary>
        [HttpPut("[action]")]
        [ProducesResponseType<bool>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Shipped(ShippedOrderCommand command, CancellationToken cancellationToken)
        {
            var changeToShipped = await sender.Send(command, cancellationToken);

            return changeToShipped.ToOkOrProblem();
        }

        /// <summary>
        /// Register a customer return
        /// </summary>
        [HttpPut("[action]")]
        [ProducesResponseType<bool>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Returned(ReturnOrderCommand command, CancellationToken cancellationToken)
        {
            var changeToReturned = await sender.Send(command, cancellationToken);
            return changeToReturned.ToOkOrProblem();
        }


        /// <summary>
        /// List orders
        /// </summary>
        /// <remarks>
        /// Dates "minDate" / "maxDate" use the dd-MM-yyyy format.
        /// </remarks>
        [HttpGet()]
        [ProducesResponseType<PagedResult<OrderDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll(
            [FromQuery] ListOrderQuery query,
            CancellationToken cancellationToken)
        {
            var orders = await sender.Send(query, cancellationToken);
            return orders.ToOkOrProblem();
        }

        /// <summary>
        /// Get order details
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType<OrderDetailsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get([FromRoute] GetOrderQuery query, CancellationToken cancellationToken)
        {
            var order = await sender.Send(query, cancellationToken);
            return order.ToOkOrProblem();
        }
    }
}