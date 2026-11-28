using Microsoft.Extensions.Logging;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Application.Interfaces.Orders;
using WMS.Application.Interfaces.Stocks;
using WMS.Application.Interfaces.Warehouse;
using WMS.Core.Common.Enum;
using WMS.Core.Entities;

namespace WMS.Application.Features.Orders.Command.Service
{
    internal class OrderRestocking(
        IUnitOfWork unitOfWorks,
        IIncreaseQuantity increaseQuantity,
        ICreateWarehouseTask createWarehouseTask,
        ILogger<OrderRestocking> logger) : IOrderRestocking
    {
        public async Task<bool> Restock(Order order, WarehouseSource source, CancellationToken ct)
        {
            IReadOnlyCollection<OrderItem> items = await unitOfWorks.OrderItems.GetAllByOrderIdAsync(order.Id, ct);

            var increaseStockResult = await increaseQuantity.IncreaseAsync(items, i => i.Product.Barcode, i => i.Quantity, ct);
            if(increaseStockResult is null)
            {
                logger.LogInformation("Increase stock is empty");
                return false;
            }
            await createWarehouseTask.CreateTaskAsync(increaseStockResult!, source, order.Id, ct);
            logger.LogInformation("The restocking was successful, Source: {Source}",source);
            return true;
        }
    }
}
