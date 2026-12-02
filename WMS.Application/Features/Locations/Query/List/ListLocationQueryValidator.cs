using FluentValidation;

namespace WMS.Application.Features.Locations.Query.List
{
    public class ListLocationQueryValidator : AbstractValidator<ListLocationQuery>
    {
        private readonly string[] _sortColumns = ["sector", "number", "rack"];
        public ListLocationQueryValidator() 
        {
            RuleFor(q => q.Page)
             .GreaterThanOrEqualTo(1);
            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(q => q.Number)
                .GreaterThan(0);

            RuleFor(q => q.Sector)
                .MaximumLength(1);
            RuleFor(q => q.Rack)
                .GreaterThan(0);

            RuleFor(q => q.SortBy)
                .Must(s => s is null || _sortColumns.Contains(s.ToLowerInvariant()));
        }
    }
}
