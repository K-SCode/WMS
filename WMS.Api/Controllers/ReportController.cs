using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using WMS.Api.Contracts;
using WMS.Api.Extensions;
using WMS.Application.Features.Raports.Query.GetMostProfitable;
using WMS.Application.Features.Reports.Query.ListStockReport;
using WMS.Application.Features.Reports.Query.ListWorkerPerformance;
using WMS.Application.Features.Reports.Query.LowStockReport;
using WMS.Core.Common;

namespace WMS.Api.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    [Authorize(Policy = Policy.ManagerOrAnalysis)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class ReportController(ISender sender) : ControllerBase
    {
        [HttpGet("mostProfitable")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> MostProfitableItems([FromQuery] MostProfitableItemsRequest request, CancellationToken cancellationToken)
        {
            if (GetDate(request.FromDate, out DateTime minDate) ||
                GetDate(request.ToDate, out DateTime maxDate))
            {
                return Result.Failure(Errors.InvalidDataFormat).ToOkOrProblem();
            }
            var query = new ListMostProfitableQuery(minDate, maxDate);

            var result = await sender.Send(query, cancellationToken);

            return result.ToOkOrProblem();
        }

        [HttpGet("stockDetails")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> StockReport(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new ListStockReportQuery(), cancellationToken);

            return result.ToOkOrProblem();
        }

        [HttpGet("lowStock")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> LowStock(
            [FromQuery] int salesDays = 30,
            [FromQuery] int minFillPercent = 20,
            [FromQuery] int minDaysLeft = 7,
            CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(
                new ListLowStockReportQuery(salesDays, minFillPercent, minDaysLeft),
                cancellationToken);

            return result.ToOkOrProblem();
        }

        [HttpGet("workerPerformance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> WorkerPerformance(
            [FromQuery] string from,
            [FromQuery] string to,
            CancellationToken cancellationToken = default)
        {
            GetDate(from, out DateTime fromResult);
            GetDate(to, out DateTime toResult);
            var result = await sender.Send(new ListWorkerPerformanceQuery(fromResult, toResult), cancellationToken);
            return result.ToOkOrProblem();
        }
        private static bool GetDate(string date, out DateTime resultDate)
        {
            return !DateTime.TryParseExact(
                date,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out resultDate);
        }
    }
}
