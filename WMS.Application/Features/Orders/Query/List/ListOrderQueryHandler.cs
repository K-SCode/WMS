using Dapper;
using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Orders.Dto;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace WMS.Application.Features.Orders.Query.List
{
    public class ListOrderQueryHandler(
        ISqlConnectionFactory connectionFactory) : IQueryHandler<ListOrderQuery, Result<PagedResult<OrderDto>>>
    {
        private const string WhereSql = """
            WHERE (@Search IS NULL OR o.InvoiceNumber LIKE @Search OR c.Email LIKE @Search)
                AND (@MinDate IS NULL OR CAST(o.CreatedAt AS date) >= @MinDate)
                AND (@MaxDate IS NULL OR CAST(o.CreatedAt AS date) <= @MaxDate)
            """;
        public async ValueTask<Result<PagedResult<OrderDto>>> Handle(ListOrderQuery query, CancellationToken cancellationToken)
        {
            string sql = $"""
                SELECT
                    COUNT(*)
                FROM [Order] o
                LEFT JOIN [Customer] c ON o.CustomerId = c.id
                {WhereSql};

                SELECT
                    o.Id,
                    o.InvoiceNumber, 
                    o.Status,
                    CAST(o.CreatedAt AS date) AS CreatedAt,
                    CAST(o.UpdatedAt AS date) AS UpdatedAt,
                    c.Email AS UserEmail,
                    c.FirstName,
                    c.LastName, 
                    c.Phone
                FROM [Order] o
                LEFT JOIN [Customer] c ON o.CustomerId = c.id
                {WhereSql}
                ORDER BY {OrderBy(query)}
                OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
                """;

            var parameters = new
            {
                Search = string.IsNullOrWhiteSpace(query.Search)
                ? null
                : $"%{query.Search.Trim()}%",
                MinDate = query.GetMinDate,
                MaxDate = query.GetMaxDate,
                Skip = (query.Page - 1) * query.PageSize,
                PageSize = query.PageSize,
            };
            using var connection = connectionFactory.CreateConnection();

            var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);

            using var multi = await connection.QueryMultipleAsync(command);

            int totalCount = await multi.ReadSingleAsync<int>();

            var orders = (await multi.ReadAsync<OrderDto>()).AsList();
            return new PagedResult<OrderDto>(orders,query.Page,query.PageSize,totalCount);
        }

        private static string OrderBy(ListOrderQuery query)
        {
            string column = query.SortBy?.ToLowerInvariant() switch
            {
                "status" => "o.Status",
                "createdat" => "o.CreatedAt",
                _ => "o.UpdatedAt"
            };
            return $"{column} {(query.Descending ? "DESC" : "ASC")}, o.Id";
        }

    }
}
