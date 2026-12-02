using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace WMS.Api.OpenApi
{
    internal sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
    {
        public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
        {
            document.Info.Title = "WMS API";
            document.Info.Description = """"
            REST API of a **Warehouse Management System**: product catalogue, storage locations, stock levels,
            goods receipts from suppliers, customer orders, tasks for warehousemen and reports.

            **Authentication:** call `POST /api/Auth/Login`, copy the `token` and paste it in *Authentication → Bearer*.
            Development users (password `Qazwsxedc1!`): `Manager@wms.test`, `Warehouseman@wms.test`, `Analyst@wms.test`.

            **Roles:** `Manager` – full access, `Warehouseman` – receipts, orders and own tasks, `Analyst` – reports.

            Errors are returned as Problem Details. Dates in query strings use the `dd-MM-yyyy` format.
            """";

            var tagDescriptions = new Dictionary<string, string>
            {
                ["Auth"] = "Logging in (JWT) and registering employees.",
                ["User"] = "Employee accounts and roles.",
                ["Products"] = "Product catalogue.",
                ["Location"] = "Storage locations: sector / rack / number.",
                ["Stocks"] = "Quantity of product stored in a location.",
                ["GoodsReceived"] = "Receiving of a product stored in a location.",
                ["Order"] = "Customer orders: New -> Shipped / Cancelled -> Returned",
                ["WarehouseTask"] = "Tasks for warehousemen creted by deliveries and orders.",
                ["Report"] = "Sales, stocks and worker performance reports."
            };

            document.Tags = tagDescriptions
              .Select(t => new OpenApiTag { Name = t.Key, Description = t.Value })
              .ToHashSet();

            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            };

            document.Security ??= [];
            document.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });

            return Task.CompletedTask;
        }
    }
}
