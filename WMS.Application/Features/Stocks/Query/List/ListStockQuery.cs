using Mediator;
using WMS.Application.common.Models;
using WMS.Application.Features.Stocks.Dtos;
using WMS.Core.Common;

namespace WMS.Application.Features.Stocks.Query.List
{
    public sealed record ListStockQuery(
        int Page = 1,
        int PageSize = 20,
        string? Search = null,
        int? MinQuantity = null,
        string? SortBy = null,
        bool Descending = false) : IQuery<Result<PagedResult<StockDto>>>;
}
