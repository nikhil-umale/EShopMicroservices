namespace Catalog.API.Products.GetProductById
{
    public record GetProductByIdQuery(Guid Id) : IQuery<GetProductByIdResult>;
    public record GetProductByIdResult(Product Products);   
    internal class GetProductByIdQueryHandler
        (IDocumentSession session, ILogger<GetProductByIdQueryHandler> logger) : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductByIdQueryHandler. Handler called with Query: {@Query}", query);
            var product = await session.LoadAsync<Product>(query.Id, cancellationToken);
            if(product == null)
            {
                logger.LogWarning("Product with ID {ProductId} not found.", query.Id);
                throw new ProductNotFoundException();
            }
            return new GetProductByIdResult(product);
        }
    }
}
