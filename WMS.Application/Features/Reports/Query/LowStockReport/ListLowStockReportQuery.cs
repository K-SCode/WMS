using Mediator;
using WMS.Application.Features.Reports.Dto;
using WMS.Core.Common;

namespace WMS.Application.Features.Reports.Query.LowStockReport
{
    public sealed record ListLowStockReportQuery(
        int SalesDays = 30,
        int MinFillPercent = 20,
        int MinDaysLeft = 7
        ) : IQuery<Result<IReadOnlyCollection<ListLowStockReportDto>>>;
}
