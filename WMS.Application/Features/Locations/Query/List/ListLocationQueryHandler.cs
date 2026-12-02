using Dapper;
using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.GoodsReceived.Query.List;
using WMS.Application.Features.Locations.Dtos;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WMS.Application.Features.Locations.Query.List
{
    public sealed class ListLocationQueryHandler(
        ISqlConnectionFactory connectionFactory)
        : IQueryHandler<ListLocationQuery, Result<PagedResult<LocationDto>>>
    {
        private const string WhereSql = """
            WHERE (@Sector IS NULL OR l.Sector LIKE @Sector)
                AND (@Number IS NULL OR l.Number LIKE @Number)
                AND (@Rack IS NULL OR l.Rack LIKE @Rack)
            """;
        
        public async ValueTask<Result<PagedResult<LocationDto>>> Handle(
            ListLocationQuery query,
            CancellationToken cancellationToken)
        {
            string sql = $"""
            SELECT
                COUNT(*)
            FROM [Locations] l
            {WhereSql};

            SELECT
                l.Id,
                l.Sector,
                l.Rack,
                l.Number,
                l.RowVersion AS Version
            FROM [Locations] l
            {WhereSql}
            ORDER BY {OrderBy(query)}
            OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

            var parameters = new
            {
                Sector = query.Sector,
                Number = query.Number,
                Rack = query.Rack,
                Skip = (query.Page - 1) * query.PageSize,
                PageSize = query.PageSize,
            };
            using var connection = connectionFactory.CreateConnection();
            var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);

            using var multi =await connection.QueryMultipleAsync(command);

            int totalCount = await multi.ReadSingleAsync<int>();
            var locations = (await multi.ReadAsync<LocationDto>()).AsList();
            return new PagedResult<LocationDto>(locations, query.Page, query.PageSize, totalCount);
        }
       
        private string OrderBy(ListLocationQuery query)
        {
            string column = query.SortBy?.ToLowerInvariant() switch
            {
                "rack" => "l.Rack",
                "number" => "l.Number",
                _ => "l.Sector"
            };
            return $"{column} {(query.Descending ? "DESC" : "ASC")}, l.Id";
        }
    }
}
