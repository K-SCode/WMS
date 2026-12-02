namespace WMS.Application.Features.Stocks.Dtos
{
    public sealed record StockDto(int Id, int LocationId, int ProductId,string ProductName, decimal Quantity, int MaxQuantity, byte[] Version);
}
