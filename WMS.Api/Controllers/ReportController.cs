using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using WMS.Api.Contracts;
using WMS.Api.Extensions;
using WMS.Application.Features.Raports.Dto;
using WMS.Application.Features.Raports.Query.GetMostProfitable;
using WMS.Application.Features.Reports.Dto;
using WMS.Application.Features.Reports.Query.ListStockReport;
using WMS.Application.Features.Reports.Query.ListWorkerPerformance;
using WMS.Application.Features.Reports.Query.LowStockReport;
using WMS.Core.Common;

namespace WMS.Api.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    [Authorize(Policy = Policy.ManagerOrAnalysis)]
    public class ReportController(ISender sender) : ControllerBase
    {
        /// <summary>
        /// Most profitable products
        /// </summary>
        /// <remarks>
        /// Dates use the "dd-MM-yyyy" format, max. 730 days. "ReportPeriod", Week or Month.
        /// </remarks>
        [HttpGet("mostProfitable")]
        [ProducesResponseType<IReadOnlyCollection<MostProfitableDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> MostProfitableItems([FromQuery] MostProfitableItemsRequest request, CancellationToken cancellationToken)
        {
            if (TryParseDate(request.FromDate, out DateTime minDate) ||
                TryParseDate(request.ToDate, out DateTime maxDate))
            {
                return Result.Failure(Errors.InvalidDataFormat).ToOkOrProblem();
            }
            var query = new ListMostProfitableQuery(minDate, maxDate);

            var result = await sender.Send(query, cancellationToken);

            return result.ToOkOrProblem();
        }


        /// <summary>
        /// Slow-moving stock
        /// </summary>
        /// <remarks>
        /// Products not sold in the last 30 days, grouped into "deadStock" (never sold) and "stagnantProducts".
        /// </remarks>
        [HttpGet("stockDetails")]
        [ProducesResponseType<Dictionary<string, List<ListStockReportDto>>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> StockReport(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new ListStockReportQuery(), cancellationToken);

            return result.ToOkOrProblem();
        }

        /// <summary>
        /// Low stock
        /// </summary>
        [HttpGet("lowStock")]
        [ProducesResponseType<IReadOnlyCollection<ListLowStockReportDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> LowStock(
            [FromQuery] ListLowStockReportQuery query,
            CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(
                query,
                cancellationToken);

            return result.ToOkOrProblem();
        }


        /// <summary>
        /// Worker performance
        /// </summary>
        /// <remarks>
        /// Dates use the "dd-MM-yyyy" format, max. on year.
        /// </remarks>
        [HttpGet("workerPerformance")]
        [ProducesResponseType<IReadOnlyCollection<ListWorkerPerformanceDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> WorkerPerformance(
            [FromQuery] string from,
            [FromQuery] string to,
            CancellationToken cancellationToken = default)
        {
            TryParseDate(from, out DateTime fromResult);
            TryParseDate(to, out DateTime toResult);
            var result = await sender.Send(new ListWorkerPerformanceQuery(fromResult, toResult), cancellationToken);
            return result.ToOkOrProblem();
        }
        private static bool TryParseDate(string date, out DateTime resultDate)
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
