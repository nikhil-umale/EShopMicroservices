namespace Catalog.API.Products.GetProductById
{
    //public record GetProductByIdRequest();
    public record GetProductByIdResponse(Product Products);

    public class GetProductByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products/{productId:guid}",
                async (Guid productId, ISender sender) =>
                {
                    var result = await sender.Send(new GetProductByIdQuery(productId));
                    var response = result.Adapt<GetProductByIdResponse>();
                    return Results.Ok(response);
                })
                .WithName("GetProductById")
                .Produces<GetProductByIdResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Retrieves a product by its ID")
                .WithDescription("Retrieves a product from the catalog based on the provided product ID.");
        }
    }
}
