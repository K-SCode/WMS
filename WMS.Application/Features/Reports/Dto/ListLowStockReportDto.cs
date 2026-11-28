
namespace WMS.Application.Features.Reports.Dto
{
    public sealed record ListLowStockReportDto(
        int ProductId,
        string Name,
        string Unit,
        decimal Quantity,
        int MaxQuantity,
        decimal FillPercent,
        decimal AverageDailySales,
        decimal? DaysLeft,
        bool BelowFillThreshold,
        bool RunningOut);
}
