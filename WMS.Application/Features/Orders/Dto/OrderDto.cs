namespace WMS.Application.Features.Orders.Dto
{
    public record OrderDto(
        int Id,
        string InvoiceNumber,
        string Status,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        string UserEmail,
        string FirstName,
        string LastName,
        string Phone);
}
