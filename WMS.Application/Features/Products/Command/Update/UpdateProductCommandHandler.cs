using Mapster;
using Mediator;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using WMS.Application.Interfaces.Infrastructure;
using WMS.Core.Common;
using WMS.Core.Entities;

namespace WMS.Application.Features.Products.Command.Update
{
    public class UpdateProductCommandHandler(
        IUnitOfWork unitOfWorks,
        ILogger<UpdateProductCommandHandler> logger)
        : ICommandHandler<UpdateProductCommand, Result<bool>>
    {
        public async ValueTask<Result<bool>> Handle(
            UpdateProductCommand command,
            CancellationToken cancellationToken)
        {
            var product = await unitOfWorks.Product.GetByIdAsync(command.Id, cancellationToken);
            if (!await ExistsProduct(product!)) 
            {
                logger.LogWarning("The product Id: {ProductId} cannot be change. The target Product is already exists",
                    command.Id);
                return Errors<Product>.ObjectNotExists(command.Id); ;
            }

            command.Adapt(product);
            unitOfWorks.Product.SetExpectedVersion(product!, command.Version);
            
            await UpdateProductAsync(product!, cancellationToken);

            return true;
        }

        private async Task<bool> ExistsProduct(Product product)
        {
            return product is not null;
        }
        private async Task UpdateProductAsync(Product product, CancellationToken ct)
        {
            unitOfWorks.Product.Update(product!);
            await unitOfWorks.SaveChangesAsync(ct);
        }
    }
}
