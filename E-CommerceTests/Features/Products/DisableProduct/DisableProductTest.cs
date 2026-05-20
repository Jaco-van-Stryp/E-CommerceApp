using Bogus;
using E_Commerce.Data;
using E_Commerce.Features.Products.DisableProduct;
using E_Commerce.Infrastructure.Exceptions;
using E_CommerceTests.Factory;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceTests.Features.Products.DeleteProduct;

public class DisableProductTest
{
    private readonly AppDbContext _database = DbContextFactory.CreateDatabase();

    private async Task SeedDatabase(Guid Id)
    {
        var faker = new Faker();
        var firstIdUsed = false;
        List<E_Commerce.Data.Entities.Products> products = [];
        for (var i = 0; i < 5; i++)
        {
            var product = new E_Commerce.Data.Entities.Products
            {
                Id = firstIdUsed ? faker.Random.Guid() : Id,
                ProductCategory = faker.Commerce.Categories(1)[0],
                ProductName = faker.Commerce.ProductName(),
                ProductDescription = faker.Commerce.ProductDescription(),
                ProductImageFileName = faker.Random.Guid(),
                ProductPrice = decimal.Parse(faker.Commerce.Price()),
                Active = true,
            };
            products.Add(product);
            firstIdUsed = true;
        }
        await _database.Products.AddRangeAsync(products);
        await _database.SaveChangesAsync();
    }

    [Fact]
    public async Task GivenValidProductId_WhenDisableProduct_ThenProductDisabled()
    {
        var productId = Guid.NewGuid();
        await SeedDatabase(productId);
        var command = new DisableProductCommand(productId);
        var handler = new DisableProductHandler(_database);
        var preResults = await _database.Products.FirstOrDefaultAsync(x => x.Id == productId);
        preResults.Should().NotBeNull();
        preResults.Active.Should().Be(true);

        await handler.Handle(command, cancellationToken: CancellationToken.None);

        var postResults = await _database.Products.FirstOrDefaultAsync(x => x.Id == productId);
        postResults.Should().NotBeNull();
        postResults.Active.Should().Be(false);
    }

    [Fact]
    public async Task GivenInvalidProductId_WhenDisableProduct_ThenThrowNotFoundException()
    {
        var productId = Guid.NewGuid();
        await SeedDatabase(productId);
        var command = new DisableProductCommand(Guid.NewGuid()); //Random guid different from ProductId
        var handler = new DisableProductHandler(_database);
        var act = async () =>
            await handler.Handle(command, cancellationToken: CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
