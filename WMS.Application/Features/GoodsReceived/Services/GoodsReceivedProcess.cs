using Microsoft.Extensions.Logging;
using WMS.Application.Features.GoodsReceived.Dto;
using WMS.Application.Interfaces.GoodsReceipts;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Application.Interfaces.Stocks;
using WMS.Application.Interfaces.Warehouse;
using WMS.Core.Common.Enum;
using WMS.Core.Entities;

namespace WMS.Application.Features.GoodsReceived.Services
{
    public class GoodsReceivedProcess(
        IIncreaseQuantity increaseQuantity,
        ISaveGoodsReceipt saveGoodsReceipt,
        ICreateWarehouseTask createWarehouseTask,
        IUnitOfWork unitOfWorks,
        ILogger<GoodsReceivedProcess> logger) : IGoodsReceivedProcess
    {
        public async Task<bool>ProcessAsync(
            GoodsReceivedNote goodsReceived,
            CancellationToken ct)
        {
            await using var transaction = await unitOfWorks.BeginTransactionAsync(ct);
            
            if(goodsReceived.Products.Any(p => p is null))
            {
                return false;
            }
            GoodsReceipt grn = await saveGoodsReceipt.SaveInDatabaseAsync(goodsReceived.Products, goodsReceived.Information, ct);

            await unitOfWorks.SaveChangesAsync(ct);

            var increaseResult =
                await increaseQuantity.IncreaseAsync(
                    goodsReceived.Products,
                    p => p.Barcode,
                    p => p.Quantity,
                    ct);
            if(increaseResult is null)
            {
                return false;
            }

            await createWarehouseTask.CreateTaskAsync(increaseResult!, WarehouseSource.GoodsReceiptOverflow,  grn.Id,ct);

            await unitOfWorks.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            int outOfSpace = increaseResult
                .SelectMany(r => r!.ResolveStatuses)
                .Count(s => s.Status == StockManageStatus.OutOfSapce);

            logger.LogInformation("Goods receipt {GrnNumber} saved with {ProductCount} product(s)",
                grn.GRNNumber, goodsReceived.Products.Count);

            if (outOfSpace > 0)
                logger.LogWarning("Goods receipt {GrnNumber}: {Count} item(s) did not fit in stock locations",
                    grn.GRNNumber, outOfSpace);

            return true;
        }

    }
}
