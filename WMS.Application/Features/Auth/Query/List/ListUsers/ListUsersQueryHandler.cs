using Dapper;
using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Auth.Dtos;
using WMS.Application.Features.Orders.Query.List;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WMS.Application.Features.Auth.Query.List.ListUsers
{
    public class ListUsersQueryHandler(ISqlConnectionFactory connectionFactory) : IQueryHandler<ListUsersQuery, Result<PagedResult<UserDto>>>
    {
        private const string WhereSql = """
            WHERE (@Search IS NULL OR u.Email LIKE @Search OR u.PhoneNumber LIKE @Search OR u.LastName LIKE @Search)
            """;
        public async ValueTask<Result<PagedResult<UserDto>>> Handle(
            ListUsersQuery query,
            CancellationToken cancellationToken)
        {
            string sql = $"""
            SELECT 
                COUNT(*)
            FROM  [AspNetUsers] u
            LEFT JOIN [AspNetUserRoles] ur ON ur.UserId = u.Id
            LEFT JOIN [AspNetRoles] r ON r.Id = ur.RoleId
            {WhereSql};

            SELECT
                u.Id,
                u.Email,
                u.PhoneNumber AS Phone,
                r.Name AS Role,
                u.FirstName,
                u.LastName
            FROM [AspNetUsers] u
            LEFT JOIN [AspNetUserRoles] ur ON ur.UserId = u.Id
            LEFT JOIN [AspNetRoles] r ON r.Id = ur.RoleId
            {WhereSql}
            ORDER BY {OrderBy(query)}
            OFFSET @Skip ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

            var command = new CommandDefinition(
                sql,
                new {
                    Search = string.IsNullOrWhiteSpace(query.Search) 
                    ? null 
                    : $"%{query.Search.Trim()}%",
                    Skip = (query.Page - 1) * query.PageSize,
                    PageSize = query.PageSize,
                },
                cancellationToken: cancellationToken);

            using var connection = connectionFactory.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(command);

            int totalCount = await multi.ReadSingleAsync<int>();

            var users = (await multi.ReadAsync<UserDto>()).AsList();

            return new PagedResult<UserDto>(users, query.Page, query.PageSize, totalCount);
        }
        private static string OrderBy(ListUsersQuery query)
        {
            string column = query.SortBy?.ToLowerInvariant() switch
            {
                "role" => "r.Name",
                "lastname" => "u.LastName",
                "phonenumber" => "u.PhoneNumber",
                _ => "u.CratedAt",
            };
            return $"{column} {(query.Descending ? "DESC" : "ASC")}, u.Id";
        }
    }
}
