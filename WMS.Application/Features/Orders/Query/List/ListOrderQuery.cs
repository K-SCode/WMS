using Mediator;
using Microsoft.VisualBasic;
using System.Globalization;
using WMS.Application.common.Models;
using WMS.Application.Features.Orders.Dto;
using WMS.Core.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WMS.Application.Features.Orders.Query.List
{
    public record ListOrderQuery(
        int Page = 1,
        int PageSize = 20,
        string? Search = null,
        string? MinDate = null,
        string? MaxDate = null,
        string? SortBy = null,
        bool Descending = false) : IQuery<Result<PagedResult<OrderDto>>>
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
