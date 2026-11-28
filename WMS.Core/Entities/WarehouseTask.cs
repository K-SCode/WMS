using WMS.Core.Common.Enum;

namespace WMS.Core.Entities
{
    public class WarehouseTask
    {
        private WarehouseTask() { }
        public WarehouseTask(
            string barcode,
            decimal quantity,
            int documentId,
            WarehouseSource source,
            StockManageStatus stockStatus,
            int? locationId)
        {
            Barcode = barcode;
            Quantity = quantity;
            Source = source;

            if (source == WarehouseSource.GoodsReceiptOverflow)
                GoodsReceiptId = documentId;
            else
                OrderId = documentId;

            StockStatus = stockStatus;
            Status = stockStatus != StockManageStatus.Accepted 
                ? WarehouseStatus.InAnalysis 
                : WarehouseStatus.Pending;

            CreatedAt = DateTimeOffset.UtcNow;
            LocationId = locationId;
        }

        public int Id { get; set; }
        public string Barcode { get; set; } = null!;
        public decimal Quantity { get; set; }

        public int? GoodsReceiptId { get; set; }
        public GoodsReceipt? GoodsReceipt { get; set; }
        public int? OrderId { get; set; }
        public Order? Order { get; set; }


        public WarehouseSource Source { get; set; }
        public WarehouseStatus Status { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }

        public int? LocationId { get; set; }
        public Location? Location { get; set; }
        public StockManageStatus StockStatus { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        public int? AssignedUserId { get; set; }
        public DateTimeOffset AssignedAt { get; set; }
        public DateTimeOffset? StartedAt { get; set; }
        public DateTimeOffset? CompletedAt { get; set; }


    }
}
