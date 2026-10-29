namespace Catalog.API.Products.GetProducts
{
    //public record GetProductsRequest();
    public record GetProductsResponse(IEnumerable<Product> Products);
    public class GetProductsEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products",
                async (ISender sender) =>
                {
                    var resut = await sender.Send(new GetProductsQuery());
                    var response = resut.Adapt<GetProductsResponse>();
                    return Results.Ok(response);
                })
                .WithName("GetProducts")
                .Produces<GetProductsResponse>(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Retrieves a list of products")
                .WithDescription("Retrieves a list of all products available in the catalog.");
        }
    }
}
