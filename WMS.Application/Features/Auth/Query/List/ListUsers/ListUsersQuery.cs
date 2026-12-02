using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Auth.Dtos;
using WMS.Core.Common;

namespace WMS.Application.Features.Auth.Query.List.ListUsers
{
    public sealed record ListUsersQuery(int Page = 1,
        int PageSize = 20,
        string? Search = null,
        string? SortBy = null,
        bool Descending = false) : IQuery<Result<PagedResult<UserDto>>>;
}
