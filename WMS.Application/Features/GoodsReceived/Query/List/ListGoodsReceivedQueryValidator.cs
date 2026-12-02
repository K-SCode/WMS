using FluentValidation;
using WMS.Application.Features.Orders.Query.List;
using WMS.Core.Common.Enum;

namespace WMS.Application.Features.GoodsReceived.Query.List
{
    public class ListGoodsReceivedQueryValidator : AbstractValidator<ListGoodsReceivedQuery>
    {
        private readonly string[] _sortColumns = ["invoicenumber", "grnnumber", "dateofissue", "receivedatutc"];
        public ListGoodsReceivedQueryValidator()
        {
            RuleFor(q => q.Page)
             .GreaterThanOrEqualTo(1);
            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, 100);
            RuleFor(q => q.Search)
                .MaximumLength(100);
            RuleFor(q => q.Status)
                .IsEnumName(typeof(GrnStatus), caseSensitive: false)
                .When(q => q is not null);

            RuleFor(q => q.MinDate)
                .Must(BeValidDate)
                .When(q => !string.IsNullOrWhiteSpace(q.MinDate));
            RuleFor(q => q.MaxDate)
                .Must(BeValidDate)
                .When(q => !string.IsNullOrWhiteSpace(q.MaxDate));
            RuleFor(q => q.GetMaxDate)
                .GreaterThan(q => q.GetMinDate)
                .When(q => q.GetMinDate is not null && q.GetMaxDate is not null);

            RuleFor(q => q.SortBy)
                .Must(s => s is null || _sortColumns.Contains(s.ToLowerInvariant()));
        }
        private static bool BeValidDate(string? value) => ListOrderQuery.ParseDate(value) is not null;
    }
}
