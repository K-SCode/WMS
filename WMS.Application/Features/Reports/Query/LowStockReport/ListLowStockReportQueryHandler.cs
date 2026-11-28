using Dapper;
using Mediator;
using WMS.Application.Features.Reports.Dto;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using WMS.Core.Common.Enum;

namespace WMS.Application.Features.Reports.Query.LowStockReport
{
    public class ListLowStockReportQueryHandler(ISqlConnectionFactory connectionFactory)
        : IQueryHandler<ListLowStockReportQuery, Result<IReadOnlyCollection<ListLowStockReportDto>>>
    {
        private const string StockSql = """
            SELECT
                p.Id AS ProductId,
                p.Name,
                p.UnitQuantity AS Unit,
                SUM(s.Quantity) AS Quantity,
                SUM(s.MaxQuantity) AS MaxQuantity
            FROM [Products] p
            JOIN [Stocks] s On s.ProductId = p.Id
            GROUP BY p.Id, p.Name, p.UnitQuantity;
            """;
        private const string SalesSql = $"""
            SELECT 
                i.ProductId,
                SUM(i.Quantity) AS Sold
            FROM [OrderItem] i 
            JOIN [Order] o ON o.Id = i.OrderId
            WHERE o.Status NOT IN ('{nameof(OrderStatus.Cancelled)}','{nameof(OrderStatus.Returned)}')
                AND o.CreatedAt >= DATEADD(day, -@Days, SYSDATETIMEOFFSET())
            GROUP BY i.ProductId;
            """;

        public async ValueTask<Result<IReadOnlyCollection<ListLowStockReportDto>>> Handle(
            ListLowStockReportQuery query,
            CancellationToken cancellationToken)
        {
            using var connection = connectionFactory.CreateConnection();

            var stockCommand = new CommandDefinition(StockSql, cancellationToken: cancellationToken);
            var stock = await connection.QueryAsync<StockRow>(stockCommand);

            var soldCommand = new CommandDefinition(SalesSql, new { Days = query.SalesDays},cancellationToken: cancellationToken);
            var sold = (await connection.QueryAsync<SalesRow>(soldCommand)).ToDictionary(r => r.ProductId, r => r.Sold);

            var list = stock.Select(
                product => Calculate(
                    product, sold.GetValueOrDefault(
                        product.ProductId),
                    query))
                .Where(product => product.BelowFillThreshold || product.RunningOut)
                .OrderBy(product => product.DaysLeft ?? decimal.MaxValue)
                .ThenBy(product => product.FillPercent)
                .ToList();
            return list;


        }

        private static ListLowStockReportDto Calculate(
            StockRow product,
            decimal soldInPeroid,
            ListLowStockReportQuery query)
        {
            decimal fillPercent = product.MaxQuantity > 0 
                ? product.Quantity / product.MaxQuantity * 100 
                : 0;

            decimal averageDailySels = soldInPeroid / query.SalesDays;

            decimal? daysLeft = averageDailySels > 0
                ? product.Quantity / averageDailySels
                : null;

            return new ListLowStockReportDto(
                product.ProductId,
                product.Name,
                product.Unit,
                product.Quantity,
                product.MaxQuantity,
                Math.Round(fillPercent, 1),
                Math.Round(averageDailySels, 2),
                daysLeft is null ? null : Math.Round(daysLeft.Value, 1),
                fillPercent < query.MinFillPercent,
                daysLeft < query.MinDaysLeft);
        }
        private sealed record StockRow(int ProductId, string Name, string Unit, decimal Quantity, int MaxQuantity);
        private sealed record SalesRow(int ProductId, decimal Sold);
    }
}
