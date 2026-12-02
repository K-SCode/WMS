using Dapper;
using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Orders.Query.List;
using WMS.Application.Features.Products.Dtos;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;

namespace WMS.Application.Features.Products.Query.List
{
    public sealed class ListProductQueryHandler(
        ISqlConnectionFactory connectionFactory) : IQueryHandler<ListProductQuery, Result<PagedResult<ProductDto>>>
    {
        private const string WhereSql = """
            WHERE (@Search IS NULL OR p.Name LIKE @Search OR p.Barcode LIKE @Search)
                AND (@MinPrice IS NULL OR p.Price >=@MinPrice)
                AND (@MaxPrice IS NULL OR p.Price <=@MaxPrice)
            """;
        public async ValueTask<Result<PagedResult<ProductDto>>> Handle(
            ListProductQuery query,
            CancellationToken cancellationToken)
        {
            string sql = $"""
            SELECT
                COUNT(*)
            FROM [Products] p
            {WhereSql};

            SELECT
                p.Id,
                p.Name,
                p.Price,
                p.Barcode,
                p.UnitQuantity,
                p.RowVersion AS Version
            FROM [Products] p
            {WhereSql}
            ORDER BY {OrderBy(query)}
            OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

            var parameters = new
            {
                Search = string.IsNullOrWhiteSpace(query.Search)
                ? null
                : $"%{query.Search.Trim()}%", 
                MinPrice = query.MinPrice,
                MaxPrice = query.MaxPrice,
                Skip = (query.Page - 1) * query.PageSize,
                PageSize = query.PageSize,
            };

            using var connection = connectionFactory.CreateConnection();
            var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);

            using var multi = await connection.QueryMultipleAsync(command);

            int totalCount = await multi.ReadSingleAsync<int>();
            var items = (await multi.ReadAsync<ProductDto>()).AsList();

            return new PagedResult<ProductDto>(items, query.Page, query.PageSize, totalCount);

        }
        private static string OrderBy(ListProductQuery query)
        {
            string column = query.SortBy?.ToLowerInvariant() switch
            {
                "price" => "p.Price",
                _ => "p.Name"
            };
            return $"{column} {(query.Descending ? "DESC" : "ASC")}, p.Id";
        }
    }
}
