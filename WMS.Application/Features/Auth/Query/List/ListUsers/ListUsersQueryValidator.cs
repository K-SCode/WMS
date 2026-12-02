using FluentValidation;

namespace WMS.Application.Features.Auth.Query.List.ListUsers
{
    public class ListUsersQueryValidator : AbstractValidator<ListUsersQuery>
    {
        private readonly string[] _sortColumns = ["role", "lastname", "phonenumber"];
        public ListUsersQueryValidator()
        {
            RuleFor(q => q.Page)
            .GreaterThanOrEqualTo(1);
            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, 100);
            RuleFor(q => q.Search)
                .MaximumLength(100);

            RuleFor(q => q.SortBy)
                .Must(s => s is null || _sortColumns.Contains(s.ToLowerInvariant()));
        }
    }
}
