using Mediator;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using WMS.Core.Entities;

namespace WMS.Application.Features.Locations.Command.Delete
{
    public sealed class DeleteLocationCommandHandler(
        IUnitOfWork unitOfWorks,
        ILogger<DeleteLocationCommandHandler> logger) : ICommandHandler<DeleteLocationCommand, Result<bool>>
    {
        public async ValueTask<Result<bool>> Handle(DeleteLocationCommand command, CancellationToken cancellationToken)
        {

            if (!await LocationExistsAsync(command.Id, cancellationToken))
            {
                logger.LogInformation(
                    "Location (Id: {LocationId}) not exists",
                    command.Id);

                return Errors<Location>.ObjectNotExists(command.Id);
            }

            await DeleteLocationAsync(command.Id, cancellationToken);

            return true;
        }
        private async Task<bool> LocationExistsAsync(int id, CancellationToken ct)
        {
            var location = await unitOfWorks.Location.GetByIdAsync(id, ct);
            return location is not null;
        }
        private async Task DeleteLocationAsync(int id, CancellationToken ct)
        {
            var location = await unitOfWorks.Location.GetByIdAsync(id, ct);
            unitOfWorks.Location.Delete(location!, ct);
            await unitOfWorks.SaveChangesAsync(ct);
        }
    }
}
