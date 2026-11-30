using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Products.Dtos;
using WMS.Core.Common;

namespace WMS.Application.Features.Products.Query.List
{
    public sealed record ListProductQuery(
        int Page = 1,
        int PageSize = 20,
        string? Search = null,
        decimal? MinPrice = null,
        decimal? MaxPrice = null,
        string? SortBy = null,
        bool Descending = false) : IQuery<Result<PagedResult<ProductDto>>>;
}
