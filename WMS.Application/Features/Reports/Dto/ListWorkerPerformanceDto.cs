namespace WMS.Application.Features.Reports.Dto
{
    public sealed record ListWorkerPerformanceDto(
        int UserId,
        string FullName,
        int CompletedTasks,
        decimal CompletedPerDay,
        decimal? AverageMinutesToComplete,
        decimal? AverageMinutesOfWork,
        int OpenTasks);
}
