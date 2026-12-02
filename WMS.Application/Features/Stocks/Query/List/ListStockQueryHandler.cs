using Dapper;
using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Stocks.Dtos;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;

namespace WMS.Application.Features.Stocks.Query.List
{
    public class ListStockQueryHandler(ISqlConnectionFactory connectionFactory) : IQueryHandler<ListStockQuery, Result<PagedResult<StockDto>>>
    {
        private const string WhereSql = """
            WHERE (@Search IS NULL OR p.Name LIKE @Search)
                AND (@MinQuantity IS NULL OR s.Quantity >= @MinQuantity)

            """;
        public async ValueTask<Result<PagedResult<StockDto>>> Handle(ListStockQuery query, CancellationToken cancellationToken)
        {
            string sql = $"""
            SELECT
                Count(*)
            FROM [Stocks] s
            JOIN [Products] p ON p.Id = s.ProductId
            {WhereSql}

            SELECT
                s.Id,
                s.LocationId,
                s.ProductId,
                p.Name AS ProductName,
                s.Quantity,
                s.MaxQuantity,
                s.RowVersion AS Version
            FROM [Stocks] s
            JOIN [Products] p ON p.Id = s.ProductId
            {WhereSql}
            ORDER BY {OrderBy(query)}
            OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY
            """;
            using var connection = connectionFactory.CreateConnection();

            var parameters = new
            {
                Search = string.IsNullOrWhiteSpace(query.Search)
                ? null
                : $"%{query.Search.Trim()}%",
                MinQuantity = query.MinQuantity,
                Skip = (query.Page - 1) * query.PageSize,
                @PageSize = query.PageSize,
            };

            var command = new CommandDefinition(
                sql,
                parameters,
                cancellationToken: cancellationToken);

            using var multi = await connection.QueryMultipleAsync(command);
            int totalCount = await multi.ReadSingleAsync<int>();

            var stocks = (await multi.ReadAsync<StockDto>()).AsList();
            return new PagedResult<StockDto>(stocks, query.Page, query.PageSize, totalCount);
        }

        private string OrderBy(ListStockQuery query)
        {
            string column = query.SortBy?.ToLowerInvariant() switch
            {
                "maxquantity" => "s.MaxQuantity",
                _ => "s.Quantity"
            };
            return $"{column} {(query.Descending ? "DESC" : "ASC")}, s.Id";
        }
    }
}
