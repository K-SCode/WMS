using Dapper;
using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.GoodsReceived.Dto;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WMS.Application.Features.GoodsReceived.Query.List
{
    public class ListGoodsReceivedQueryHandler(
        ISqlConnectionFactory connectionFactory
        )
        : IQueryHandler<ListGoodsReceivedQuery, Result<PagedResult<GoodsReceivedDto>>>
    {
        private const string WhereSql = """
            WHERE (@Search IS NULL OR g.InvoiceNumber LIKE @Search OR g.GRNNumber LIKE @Search OR g.SupplierNip LIKE @Search)
                AND (@MinDate IS NULL OR CAST(g.ReceivedAtUtc AS date) >= @MinDate)
                AND (@MaxDate IS NULL OR CAST(g.ReceivedAtUtc AS date) <= @MaxDate)
                AND (@Status IS NULL OR g.Status LIKE @Status)
            """;
        public async ValueTask<Result<PagedResult<GoodsReceivedDto>>> Handle(
            ListGoodsReceivedQuery query,
            CancellationToken cancellationToken)
        {
            string Sql = $"""
            SELECT 
                COUNT(*)
            FROM [GoodsReceipt] g
            {WhereSql};

            SELECT
                g.Id,
                g.InvoiceNumber,
                g.GRNNumber,
                g.DateOfIssue,
                g.SupplierNip,
                g.Status
            FROM [GoodsReceipt] g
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
                Status = query.Status,
                Skip = (query.Page - 1) * query.PageSize,
                PageSize = query.PageSize,
            };
            var command = new CommandDefinition(Sql, parameters, cancellationToken:  cancellationToken);
            using var connection = connectionFactory.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(command);

            int totalCount =await multi.ReadSingleAsync<int>();
            var goodsReceipts = (await multi.ReadAsync<GoodsReceivedDto>()).AsList();
            return new PagedResult<GoodsReceivedDto>(goodsReceipts, query.Page, query.PageSize, totalCount);

        }

        private string OrderBy(ListGoodsReceivedQuery query)
        {
            string column = query.SortBy?.ToLowerInvariant() switch
            {
                "invoicenumber" => "g.InvoiceNumber",
                "grnnumber" => "g.GRNNumber",
                "dateofissue" => "g.DateOfIssue",
                _ => "g.ReceivedAtUtc"
            };
            return $"{column} {(query.Descending ? "DESC" : "ASC")}, g.Id";
        }
    }
}
