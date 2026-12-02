using Mediator;
using System.Globalization;
using WMS.Application.common.Models;
using WMS.Application.Features.GoodsReceived.Dto;
using WMS.Core.Common;

namespace WMS.Application.Features.GoodsReceived.Query.List
{
    public sealed record ListGoodsReceivedQuery(
        int Page = 1,
        int PageSize = 20,
        string? MinDate = null,
        string? MaxDate = null,
        string? Status = null,
        string? Search = null,
        string? SortBy = null,
        bool Descending = false) : IQuery<Result<PagedResult<GoodsReceivedDto>>>
    {
        public DateTime? GetMaxDate => ParseDate(MaxDate);

        public DateTime? GetMinDate => ParseDate(MinDate);
        public static DateTime? ParseDate(string? value) =>
            DateTime.TryParseExact(
                value,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime resultDate) ? resultDate : null;
    }
}
