using FluentValidation;
using Mediator;
using Microsoft.Extensions.Logging;
using WMS.Application.Features.GoodsReceived.Dto;
using WMS.Application.Interfaces.GoodsReceipts;
using WMS.Application.Interfaces.Import;
using WMS.Core.Common;

namespace WMS.Application.Features.GoodsReceived.Commands.ImportFileGoodsReceived
{
    public class ImportFileGoodsReceivedCommandHandler(
        IProductImportFileAdapterFactory productAdapterFactory,
        IGoodsReceivedProcess processor,
        IValidator<ProductReceived> validator,
        ILogger<ImportFileGoodsReceivedCommandHandler> logger) :
        ICommandHandler<ImportFileGoodsReceivedCommand, Result<bool>>
    {
        public async ValueTask<Result<bool>> Handle(
            ImportFileGoodsReceivedCommand command,
            CancellationToken cancellationToken)
        {
            var adapter = productAdapterFactory.Create(command.Format);

            if(adapter is null)
            {
                logger.LogInformation("Import rejected: unsupported file format {Format}", command.Format);
                return Errors.InvalidFileFormat(command.Format);
            }

            IReadOnlyCollection<ProductReceived> importedItems = await adapter.ParseAsync(command.FileStream);

            (bool IsSuccess, string Error) validData = await ValidDataAsync(importedItems, cancellationToken);
            if (!validData.IsSuccess)
            {
                logger.LogInformation("Import file has unsupported data");
                return Errors<GoodsReceviedValidator>.ValidationProductFailure(validData.Error);
            }

            GoodsReceivedNote goodsReceivedNote = new(importedItems,command.Information);

            var result = await processor.ProcessAsync(goodsReceivedNote, cancellationToken);
            if (!result)
                return false;

            logger.LogInformation("The data was successfully imported from the {Format} file", command.Format);

            return true;
        }
        private async Task<(bool,string)> ValidDataAsync(IEnumerable<ProductReceived> items,CancellationToken ct)
        {
            foreach (var item in items)
            {
                var validationResult = await validator.ValidateAsync(item, ct);
                if (!validationResult.IsValid)
                {
                    var message = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    return (false, message);
                }
            }
            return (true,string.Empty);
        }
    }
}
