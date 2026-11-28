using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace WMS.Application.Features.Reports.Query.ListWorkerPerformance
{
    public class ListWorkerPerformanceQueryValidator : AbstractValidator<ListWorkerPerformanceQuery>
    {
        public ListWorkerPerformanceQueryValidator()
        {
            RuleFor(q => q.To)
                .GreaterThan(q => q.From);

            RuleFor(q => q)
                .Must(q => (q.To - q.From).TotalDays <= 366)
                .WithMessage("The report can cover at most one year.");
        }
    }
}