using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Locations.Dtos;
using WMS.Core.Common;

namespace WMS.Application.Features.Locations.Query.List
{
    public sealed record ListLocationQuery(
        int Page = 1,
        int PageSize = 20,
        string? Sector = null,
        int? Rack = null,
        int? Number = null,
        string? SortBy = null,
        bool Descending = false) : IQuery<Result<PagedResult<LocationDto>>>;
}
