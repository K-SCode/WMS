using Dapper;
using Mediator;
using WMS.Application.Features.Reports.Dto;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using WMS.Core.Common.Enum;

namespace WMS.Application.Features.Reports.Query.ListWorkerPerformance
{
    internal class ListWorkerPerformanceQueryHandler(
        ISqlConnectionFactory connectionFactory)
        : IQueryHandler<ListWorkerPerformanceQuery, Result<IReadOnlyCollection<ListWorkerPerformanceDto>>>
    {
        private const string WorkersSql = $"""
            SELECT
                u.Id AS UserId,
                u.FirstName + ' ' + u.LastName AS FullName
            FROM [AspNetUsers] u
            JOIN [AspNetUserRoles] ur ON ur.UserId = u.Id
            JOIN [AspNetRoles] r ON r.Id = ur.RoleId
            WHERE r.Name = '{Roles.Warehouseman}';
            """;

        private const string CompletedSql = $"""
            SELECT
                t.AssignedUserId AS UserId,
                COUNT(*) AS CompletedTasks,
                AVG(CAST(DATEDIFF(minute, t.AssignedAt, t.CompletedAt) AS decimal(18, 2))) AS AverageMinutesToComplete,
                AVG(CAST(DATEDIFF(minute, t.StartedAt,  t.CompletedAt) AS decimal(18, 2))) AS AverageMinutesOfWork
            FROM [WarehouseTask] t
            WHERE t.Status = '{nameof(WarehouseStatus.Completed)}'
              AND t.CompletedAt >= @From
              AND t.CompletedAt <  @To
            GROUP BY t.AssignedUserId;
            """;
        private const string OpenSql = $"""
            SELECT
                t.AssignedUserId AS UserId,
                COUNT(*) AS OpenTasks
            FROM [WarehouseTask] t
            WHERE t.Status IN ('{nameof(WarehouseStatus.Assigned)}', '{nameof(WarehouseStatus.InProgress)}')
            GROUP BY t.AssignedUserId;
            """;

        public async ValueTask<Result<IReadOnlyCollection<ListWorkerPerformanceDto>>> Handle(
            ListWorkerPerformanceQuery query,
            CancellationToken cancellationToken)
        {
            using var connection = connectionFactory.CreateConnection();

            var workersCommand = new CommandDefinition(WorkersSql, cancellationToken: cancellationToken);
            var workers = await connection.QueryAsync<WorkerRow>(workersCommand);

            var completedCommand = new CommandDefinition(CompletedSql, new { query.From, query.To }, cancellationToken: cancellationToken);
            var completed = (await connection.QueryAsync<CompletedRow>(completedCommand))
                .ToDictionary(row => row.UserId);

            var openCommand = new CommandDefinition(OpenSql, cancellationToken: cancellationToken);
            var open = (await connection.QueryAsync<OpenRow>(openCommand))
                .ToDictionary(row => row.UserId);

            decimal days = (decimal)(query.To - query.From).TotalDays;
            DateTimeOffset now = DateTimeOffset.UtcNow;

            List<ListWorkerPerformanceDto> report = workers
                .Select(worker =>
                {
                    completed.TryGetValue(worker.UserId, out var done);
                    open.TryGetValue(worker.UserId, out var waiting);

                    return new ListWorkerPerformanceDto(
                        worker.UserId,
                        worker.FullName,
                        done?.CompletedTasks ?? 0,
                        Math.Round((done?.CompletedTasks ?? 0) / days, 2),
                        done?.AverageMinutesToComplete,
                        done?.AverageMinutesOfWork,
                        waiting?.OpenTasks ?? 0);
                       
                })
                .OrderByDescending(worker => worker.CompletedTasks)
                .AsList();

            return report;
        }

        private sealed record WorkerRow(int UserId, string FullName);
        private sealed record CompletedRow(int UserId, int CompletedTasks, decimal? AverageMinutesToComplete, decimal? AverageMinutesOfWork);
        private sealed record OpenRow(int UserId, int OpenTasks);
    }
}
