using MediatR;

namespace E_Commerce.Features.Products.DisableProduct;

public static class DisableProductEndpoint
{
    public static IEndpointRouteBuilder MapDisableProductEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPatch(
                "DisableProduct/{id:guid}",
                async (Guid id, ISender sender) =>
                {
                    var command = new DisableProductCommand(id);
                    await sender.Send(command);
                    return TypedResults.Ok();
                }
            )
            .WithName("DisableProduct");
        return app;
    }
}
