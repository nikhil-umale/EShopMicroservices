namespace Catalog.API.Products.DeleteProduct
{
    public record DeleteProductRequest(Guid Id);
    public record DeleteProductResponse(bool IsSuccess);
    public class DeleteProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapDelete("/products/{id:guid}",
                async (Guid id, ISender sender) =>
                {
                    var command = new DeleteProductCommand(id);
                    var result = await sender.Send(command);
                    var response = result.Adapt<DeleteProductResponse>();
                    return Results.Ok(response);
                })
                .WithName("DeleteProduct")
                .Produces<DeleteProductResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .WithSummary("Deletes a product by its ID.")
                .WithDescription("Deletes a product by its ID. Returns a success response if the product was deleted successfully, " +
                "or an error response if the product was not found or could not be deleted.");
        }
    }
}
