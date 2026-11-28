using FluentValidation;

namespace WMS.Application.Features.Reports.Query.LowStockReport
{
    public class ListLowStockReportQueryValidator : AbstractValidator<ListLowStockReportQuery>
    {
        public ListLowStockReportQueryValidator() 
        {
            RuleFor(q => q.SalesDays).InclusiveBetween(1, 365);
            RuleFor(q => q.MinFillPercent).InclusiveBetween(1, 100);
            RuleFor(q => q.MinDaysLeft).InclusiveBetween(1, 365);
        }
    }
}
