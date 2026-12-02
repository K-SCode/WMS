using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMS.Api.Extensions;
using WMS.Application.common.Models;
using WMS.Application.Features.GoodsReceived.Commands.GoodsReceived;
using WMS.Application.Features.GoodsReceived.Commands.ImportFileGoodsReceived;
using WMS.Application.Features.GoodsReceived.Dto;
using WMS.Application.Features.GoodsReceived.Query.Get;
using WMS.Application.Features.GoodsReceived.Query.List;
using WMS.Core.Common;

namespace WMS.Api.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public class GoodsReceivedController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Receive a delivery
        /// </summary>
        /// <remarks>
        /// Adds delivered products to stock. Overflow and unknown products create warehouse tasks.
        /// </remarks>
        [HttpPost("[action]")]
        [Authorize(Policy = Policy.ManagerOrWarehouseman)]
        [ProducesResponseType<bool>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GoodsReceived([FromBody] GoodsReceivedCommand goodsReceived, CancellationToken cancellationToken)
        {
            var goodReceiptConfirmation = await sender.Send(goodsReceived, cancellationToken);

            return goodReceiptConfirmation.ToOkOrProblem();
        }

        /// <summary>
        /// Receive a delivery from a file
        /// </summary>
        /// <remarks>
        /// Products are read from a CSV or XML file (columns: Barcode, Quantity, UnitQuantity, PurchasePrice).
        /// Document and supplier data are sent as form dields
        /// </remarks>
        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        [Authorize(Policy = Policy.ManagerOrWarehouseman)]
        [ProducesResponseType<bool>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ImportGoodsRecived([FromForm] DocumentInformation information, IFormFile file, CancellationToken cancellationToken)
        {

            string extension = Path.GetExtension(file.FileName).TrimStart('.').ToLowerInvariant();
            await using Stream fileStream = file.OpenReadStream();
            
            ImportFileGoodsReceivedCommand command = new(fileStream, extension,information);
            var result = await sender.Send(command, cancellationToken);

            return result.ToOkOrProblem();
        }

        /// <summary>
        /// List goods receipts
        /// </summary>
        /// <remarks>
        /// Dates minDate / maxDate use the dd-MM-yyyy format.
        /// </remarks>
        [HttpGet()]
        [Authorize(Roles = Roles.Manager)]
        [ProducesResponseType<PagedResult<GoodsReceivedDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAll(
            [FromQuery] ListGoodsReceivedQuery query,
            CancellationToken cancellationToken)
        {
            var goodsReceiveds = await sender.Send(query, cancellationToken);
            return goodsReceiveds.ToOkOrProblem(); 
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = Roles.Manager)]
        [ProducesResponseType<GoodsReceivedDetailsDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get([FromRoute] GetGoodsReceivedQuery query, CancellationToken cancellationToken)
        {
            var goodsReceived = await sender.Send(query, cancellationToken);
            return goodsReceived.ToOkOrProblem();
        }
    }
}
