using Mediator;
using Microsoft.Extensions.Logging;
using WMS.Application.common.Helper;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using WMS.Core.Common.Enum;
using WMS.Core.Entities;

namespace WMS.Application.Features.Orders.Command.ShippedOrder
{
    public class ShippedOrderHandler(
        IUnitOfWork unitOfWorks,
        ILogger<ShippedOrderHandler> logger) : ICommandHandler<ShippedOrderCommand, Result<bool>>
    {
        public async ValueTask<Result<bool>> Handle(ShippedOrderCommand command, CancellationToken cancellationToken)
        {
            Order? order = await unitOfWorks.Order.GetByIdAsync(command.Id, cancellationToken);
            if (order is null)
            {
                logger.LogInformation("Order Id: {OrderId} not exists", command.Id);
                return Errors<Order>.ObjectNotExists(command.Id);
            }
            if (order.Status == OrderStatus.Cancelled)
            {
                logger.LogInformation("Order Id: {OrderId} is cancelled.Status cannot be changed", command.Id);
                return Errors.CanNotChangeStatus;
            }

            ChangeOrderStatus.ChangeStatus(order, OrderStatus.Shipped);
            await unitOfWorks.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Stotus of Order: {OrderId} changed to Shipped", command.Id);

            return true;
        }
    }
}
