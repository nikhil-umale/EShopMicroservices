namespace Basket.API.Models
{
    public class ShoppingCart
    {
        public string UserName { get; set; } = default!;
        public List<ShoppingCartIteam> Items { get; set; } = new ();
        public decimal TotalPrice => Items.Sum(i => i.Price * i.Quantity);

        public ShoppingCart(string userName)
        {
            UserName = userName;
        }

        //Required for mapping
        public ShoppingCart()
        {
        }

    }
}
