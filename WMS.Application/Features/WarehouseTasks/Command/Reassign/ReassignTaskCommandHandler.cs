using Mediator;
using Microsoft.Extensions.Logging;
using WMS.Application.common.Helper;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using WMS.Core.Entities;

namespace WMS.Application.Features.WarehouseTasks.Command.Reassign
{
    public class ReassignTaskCommandHandler(
        IUnitOfWork unitOfWork,
        IWorkerDirectory workerDirectory,
        ILogger<ReassignTaskCommandHandler> logger)
        : ICommandHandler<ReassignTaskCommand, Result<bool>>
    {
        public async ValueTask<Result<bool>> Handle(ReassignTaskCommand command, CancellationToken cancellationToken)
        {
            WarehouseTask? task = await unitOfWork.Warehouse.GetByIdAsync(command.Id, cancellationToken);
            if(task is null)
            {
                logger.LogInformation("Task {TaskId} not exists", command.Id);
                return Errors<WarehouseTask>.ObjectNotExists(command.Id);
            }

            var workers = await workerDirectory.GetActiveWarehousemenIdsAsync(cancellationToken);

            if(!workers.Contains(command.UserId))
                return Errors.WorkerNotAvailable(command.UserId);

            var result = AssignUserToTaskHelper.AssignTo(command.UserId, task);
            if(!result.IsSuccess)
            {
                logger.LogInformation(
                    "Task {TaskId} cannot be reassigned to User: {UserId}",
                    task.Id,
                    command.UserId
                    );
                return result.Error!;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "User: {UserId} was successfully reassigned to Task: {TaskId}",
                command.UserId,
                task.Id);

            return true;
        }
    }
}
