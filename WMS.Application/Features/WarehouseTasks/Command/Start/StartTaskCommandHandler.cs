using Mediator;
using Microsoft.Extensions.Logging;
using WMS.Application.common.Helper;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using WMS.Core.Entities;

namespace WMS.Application.Features.WarehouseTasks.Command.Start
{
    public class StartTaskCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        ILogger<StartTaskCommandHandler> logger)
        : ICommandHandler<StartTaskCommand, Result<bool>>
    {
        public async ValueTask<Result<bool>> Handle(StartTaskCommand command, CancellationToken cancellationToken)
        {
            WarehouseTask? task = await unitOfWork.Warehouse.GetByIdAsync(command.Id, cancellationToken);
            if(task is null)
            {
                logger.LogInformation("Task {TaskId} not exists", command.Id);
                return Errors<WarehouseTask>.ObjectNotExists(command.Id);
            }

            var result = AssignUserToTaskHelper.Start(currentUser.UserId,task);
            if (!result.IsSuccess)
            {
                logger.LogInformation(
                   "Task {TaskId} cannot be started by User: {UserId}",
                   task.Id,
                   currentUser.UserId
                   );
                return result.Error!;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "User: {UserId} was successfully started Task: {TaskId}",
                currentUser.UserId,
                task.Id);
            return result.IsSuccess;
        }
    }
}
