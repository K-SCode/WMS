using Mapster;
using Microsoft.Extensions.Logging;
using WMS.Application.common.Service;
using WMS.Application.Features.Orders.Dto;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Application.Interfaces.Orders;
using WMS.Application.Interfaces.Stocks;
using WMS.Application.Interfaces.Warehouse;
using WMS.Core.Common;
using WMS.Core.Common.Enum;
using WMS.Core.Entities;

namespace WMS.Application.Features.Orders.Command.Service
{
    public class CreateOrderProcess(
        IAssignCustomerOrder assignOrderUser,
        IOrderRegistration orderRegistration,
        IAssignOrderItems assignOrderItems,
        IDecreaseQuantity decreaseQuantity,
        ICreateWarehouseTask createWarehouseTask,
        IUnitOfWork unitOfWorks,
        ILogger<CreateOrderProcess> logger) : ICreateOrderProcess
    {
        public async Task<Result<int>> ProcessAsync(
            CustomerInformation customer,
            IReadOnlyCollection<CreateProductOrder> items,
            OrderInformation information,
            CancellationToken ct)
        {
            using var transaction = await unitOfWorks.BeginTransactionAsync(ct);
            var result = await DecreaseStockForOrderAsync(items, ct);
            if (!result.IsSuccess)
            {
                logger.LogInformation("The retrieval of products from inventory failed");
                return result.Error!;
            }

            Order order = await CreateOrderInformation(customer, information, ct);
            await unitOfWorks.SaveChangesAsync(ct);

            var assignResult = await AssignItemsToOrder(items, order, ct);
            if(!assignResult)
            {
                logger.LogInformation("Failed to assign the product to the order");
                return Errors<Product>.NotFound;
            }
            await CreateTask(order, result.Value, ct);

            await unitOfWorks.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            logger.LogInformation(
                "The order id: {OrderId} was successfully created, items in order: {ItemsCount}",
                order.Id,
                items.Count);
            return order.Id;
        }

        private async Task<Result<IReadOnlyList<StockResult>>> DecreaseStockForOrderAsync(
            IReadOnlyCollection<CreateProductOrder> items,
            CancellationToken ct)
        {
            var products =
                await unitOfWorks.Product.GetAllByIdsAsync(
                    [.. items.Select(i => i.ProductId)],
                    ct);

            var lines = BuildOrderLine(items, products);

            if (!lines.IsSuccess)
            {
                return  lines.Error!;
            }

            IReadOnlyCollection<StockResult>  stockResult = await decreaseQuantity.DecreaseAsync(
                lines.Value, p => p.Product!.Barcode,
                p => p.Quantity, ct);
            if (HasUnacceptedStatus(stockResult))
                return Errors<Stock>.InsufficeintQuantity;
            return stockResult.ToList();
        }

        private async Task<Order> CreateOrderInformation(
            CustomerInformation customer,
            OrderInformation information,
            CancellationToken ct)
        {
            Customer assignedCustomer = await AssignCustomer(customer, ct);
            Order registeredOrder = await RegisterOrder(information, assignedCustomer, ct);
            return registeredOrder;
        }

        private Task CreateTask(
            Order registeredOrder,
            IReadOnlyList<StockResult> result,
            CancellationToken ct)
        {
            return createWarehouseTask.CreateTaskAsync(
                result,
                WarehouseSource.NewOrder,
                registeredOrder.Id,
                ct);
        }

        private static bool HasUnacceptedStatus(
            IReadOnlyCollection<StockResult> result)
        {
            return result.Any(
                r => r.ResolveStatuses.Any(
                    s => s.Status != StockManageStatus.Accepted));
        }

        private static Result<List<(Product? Product, decimal Quantity)>> BuildOrderLine(
            IReadOnlyCollection<CreateProductOrder> items,
            IReadOnlyCollection<Product> productsInOrder)
        {
            var productsById = productsInOrder.ToDictionary(p => p.Id);
            List<(Product? Product, decimal Quantity)> lines = [];
            foreach (var item in items)
            {
                if (!productsById.TryGetValue(item.ProductId, out var product))
                    return Errors<Product>.ObjectNotExists(item.ProductId);

                lines.Add((product, item.Quantity));
            }

            return lines;
        }

        private async Task<bool> AssignItemsToOrder(
            IReadOnlyCollection<CreateProductOrder> items,
            Order registeredOrder,
            CancellationToken ct)
        {
            return await assignOrderItems.Assing(
                [.. items.Select(p => p.Adapt<OrderItem>())],
                registeredOrder,
                ct);
        }

        private async Task<Customer> AssignCustomer(
            CustomerInformation customer,
            CancellationToken ct)
        {
            return await assignOrderUser.AssignAsync(
                customer.Adapt<Customer>(),
                ct);
        }

        private async Task<Order> RegisterOrder(
            OrderInformation information,
            Customer assignedCustomer,
            CancellationToken ct)
        {
            return await orderRegistration.RegisterAsync(
                information.Adapt<Order>(),
                assignedCustomer,
                ct);
        }
    }
}

