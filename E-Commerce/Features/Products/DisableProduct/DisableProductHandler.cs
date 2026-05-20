using E_Commerce.Data;
using E_Commerce.Infrastructure.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Features.Products.DisableProduct;

public class DisableProductHandler(AppDbContext context) : IRequestHandler<DisableProductCommand>
{
    public async Task Handle(DisableProductCommand request, CancellationToken cancellationToken)
    {
        var product = await context.Products.FirstOrDefaultAsync(
            x => x.Id == request.ProductId,
            cancellationToken: cancellationToken
        );
        if (product == null)
            throw new NotFoundException();
        product.Active = false;
        await context.SaveChangesAsync(cancellationToken);
    }
}
