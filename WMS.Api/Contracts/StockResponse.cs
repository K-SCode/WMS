namespace WMS.Api.Contracts
{
    public sealed record StockResponse(int Id, int LocationId, int ProductId,string ProductName, decimal Quantity, int MaxQuantity);
}
