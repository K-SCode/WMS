using FluentValidation;

namespace WMS.Application.Features.Orders.Query.List
{
    public class ListOrderQueryValidator : AbstractValidator<ListOrderQuery>
    {
        private readonly string[] _sortColumns = ["status", "createdat","updatedat"];
        public ListOrderQueryValidator()
        {
            RuleFor(q => q.Page)
              .GreaterThanOrEqualTo(1);
            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, 100);
            RuleFor(q => q.Search)
                .MaximumLength(100);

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
