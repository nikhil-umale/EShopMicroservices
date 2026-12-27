using Marten.Schema;

namespace Catalog.API.Data
{
    public class CatalogInitialData : IInitialData
    {
        public async Task Populate(IDocumentStore store, CancellationToken cancellation)
        {
            var session = store.LightweightSession();

            if (await session.Query<Product>().AnyAsync(cancellation))
            {
                return;
            }

            session.Store<Product>(GetPreconfiguredProducts());
            await session.SaveChangesAsync(cancellation);
        }

        private IEnumerable<Product> GetPreconfiguredProducts()
        {
            var products = new List<Product>
            {
                new Product
                {
                    Id = new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d479"),
                    Name = "IPhone X",
                    Description = "This phone is the company's biggest change to its flagship smartphone in years. It includes a borderless.",
                    Price = 950.00M,
                    ImageFile = "product-1.png",
                    Category= new List<string>
                    {
                        "Smartphones"
                    },
                },
                new Product
                {
                    Id = new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d478"),
                    Name = "Samsung 10",
                    Description = "This phone is the company's biggest change to its flagship smartphone in years. It includes a borderless.",
                    Price = 840.00M,
                    ImageFile = "product-2.png",
                    Category= new List<string>
                    {
                        "Smartphones"
                    },
                },
                new Product
                {
                    Id = new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d417"),
                    Name = "Huawei Plus",
                    Description = "This phone is the company's biggest change to its flagship smartphone in years. It includes a borderless.",
                    Price = 650.00M,
                    ImageFile = "product-3.png",
                    Category= new List<string>
                    {
                        "Smartphones"
                    },
                },
                new Product
                {
                    Id = new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d412"),
                    Name = "Xiaomi Mi 9",
                    Description = "This phone is the company's biggest change to its flagship smartphone in years. It includes a borderless.",
                    Price = 470.00M,
                    ImageFile = "product-4.png",
                    Category= new List<string>
                    {
                        "Smartphones"
                    },
                },
                new Product
                {
                    Id = new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d517"),
                    Name = "Refrigerator",
                    Description = "This is a high-end refrigerator with advanced features.",
                    Price = 380.00M,
                    ImageFile = "product-5.png",
                    Category= new List<string>
                    {
                        "Appliances"
                    },
                },
                new Product
                {
                    Id = new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d518"),
                    Name = "Microwave Oven",
                    Description = "This is a compact microwave oven suitable for small kitchens.",
                    Price = 120.00M,
                    ImageFile = "product-6.png",
                    Category= new List<string>
                    {
                        "Appliances"
                    },
                }
            };
            return products;
        }
    }
}
