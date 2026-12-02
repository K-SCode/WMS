using FluentValidation;

namespace WMS.Application.Features.Stocks.Query.List
{
    public class ListStockQueryValidator : AbstractValidator<ListStockQuery>
    {
        private readonly string[] _sortColumns = ["quantity", "maxQuantity"];
        public ListStockQueryValidator()
        {
            RuleFor(q => q.Page)
                .GreaterThanOrEqualTo(1);
            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, 100);
            RuleFor(q => q.Search)
                .MaximumLength(100);
            RuleFor(q => q.MinQuantity)
                .GreaterThan(0);
           
            RuleFor(q => q.SortBy)
                .Must(s => s is null || _sortColumns.Contains(s.ToLowerInvariant()));
        }
    }
}
