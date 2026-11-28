using Mediator;
using WMS.Application.Features.Reports.Dto;
using WMS.Core.Common;

namespace WMS.Application.Features.Reports.Query.ListWorkerPerformance
{
    public sealed record ListWorkerPerformanceQuery(
        DateTime From,
        DateTime To)
        : IQuery<Result<IReadOnlyCollection<ListWorkerPerformanceDto>>>;
}
