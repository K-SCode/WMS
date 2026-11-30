using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace WMS.Application.Features.Products.Query.List
{
    public class ListProductQueryValidator : AbstractValidator<ListProductQuery>
    {
        private static readonly string[] _sortColumns = [ "name", "price"]; 
        public ListProductQueryValidator()
        {
            RuleFor(q => q.Page)
                .GreaterThanOrEqualTo(1);
            RuleFor(q => q.PageSize)
                .InclusiveBetween(1, 100);
            RuleFor(q => q.Search)
                .MaximumLength(100);
            RuleFor(q => q.MaxPrice)
                .GreaterThan(q => q.MinPrice)
                .When(q => q.MinPrice is not null && q.MaxPrice is not null);
            RuleFor(q => q.SortBy)
                .Must(s => s is null || _sortColumns.Contains(s.ToLowerInvariant()));
        }
    }
}
