using MediatR;

namespace E_Commerce.Features.Products.DisableProduct;

public readonly record struct DisableProductCommand(Guid ProductId) : IRequest;
