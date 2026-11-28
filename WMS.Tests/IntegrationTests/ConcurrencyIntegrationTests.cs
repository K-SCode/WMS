using Microsoft.Extensions.Logging.Abstractions;
using Serilog.Core;
using Shouldly;
using WMS.Application.common.Exceptions;
using WMS.Core.Entities;
using WMS.Infrastructure.Data;
using WMS.Infrastructure.Repositories;
using Xunit;

namespace WMS.Tests.IntegrationTests
{
    [Collection("SqlServer")]
    public class ConcurrencyIntegrationTests(SqlServerDatabaseFixture database)
        :IClassFixture<SqlServerDatabaseFixture>
    {
        private readonly NullLogger<UnitOfWorks> loggerUOW = NullLogger<UnitOfWorks>.Instance;
        [Fact]
        public async Task TwoUsersChangesSameStock_SecondSaveFails_FirstChangesIsNotOverwritten()
        {
            var ct = TestContext.Current.CancellationToken;
            int stockId = await CreateStockAsync(20, ct);

            await using ApplicationDbContext userAContext = database.CreateContext();
            await using ApplicationDbContext userBContext = database.CreateContext();

            var userA = new UnitOfWorks(userAContext, loggerUOW);
            var userB = new UnitOfWorks(userBContext, loggerUOW);

            Stock stockA = await userA.Stock.GetByIdAsync(stockId, ct);
            Stock stockB = await userB.Stock.GetByIdAsync(stockId, ct);

            stockA.Quantity -= 8;
            await userA.SaveChangesAsync(ct);

            stockB.Quantity -= 3;
            await Should.ThrowAsync<ConcurrencyConflictException>(() => userB.SaveChangesAsync(ct));

            await using ApplicationDbContext check = database.CreateContext();
            Stock saved = await check.Stocks.FindAsync([stockId], ct);
            saved.Quantity.ShouldBe(12);
        }

        [Fact]
        public async Task UpdateWithStaleVersion_FromIfMatch_FailsAndDoesNotOverwriteNewerChange()
        {
            var ct = TestContext.Current.CancellationToken;
            int stockId = await CreateStockAsync(3, ct);
            byte[] versionA;
            await using (ApplicationDbContext getRequest = database.CreateContext())
            {
                Stock stock = await getRequest.Stocks.FindAsync([stockId], ct);
                versionA = stock.RowVersion;
            }

            await using (ApplicationDbContext userBRequest = database.CreateContext())
            {
                var userB = new UnitOfWorks(userBRequest, loggerUOW);
                Stock stock = await userB.Stock.GetByIdAsync(stockId, ct);
                stock.Quantity = 50;
                await userB.SaveChangesAsync(ct);
            }

            await using ApplicationDbContext putRquest = database.CreateContext();
            var userA = new UnitOfWorks(putRquest, loggerUOW);
            Stock stockToUpdate = await userA.Stock.GetByIdAsync(stockId, ct);

            stockToUpdate.Quantity = 20;
            userA.Stock.SetExpectedVersion(stockToUpdate, versionA);
            userA.Stock.Update(stockToUpdate);

            await Should.ThrowAsync<ConcurrencyConflictException>(() =>
                userA.SaveChangesAsync(ct));

            await using ApplicationDbContext check = database.CreateContext();
            Stock saved = await check.Stocks.FindAsync([stockId], ct);
            saved.Quantity.ShouldBe(50);

        }

        private async Task<int> CreateStockAsync(int quantity, CancellationToken ct)
        {
            await using ApplicationDbContext context = database.CreateContext();

            var stock = new Stock
            {
                Product = new Product
                {
                    Name = "Test product",
                    Price = 20m,
                    Barcode = NewBarcode(),
                    UnitQuantity = "szt"
                },
                Localization = new Location
                {
                    Sector = 'T',
                    Rack = Random.Shared.Next(1, 1000),
                    Number = 1
                },
                Quantity = quantity,
                MaxQuantity = 100
            };
            context.Stocks.Add(stock);
            await context.SaveChangesAsync(ct);
            return stock.Id;
        }
        private static string NewBarcode() =>
            string.Concat(Enumerable.Range(0, 13).Select(_ => Random.Shared.Next(0, 10)));
    }
}
