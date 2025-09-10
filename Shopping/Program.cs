using Shopping;

internal class Program
{
    private static void Main(string[] args)
    {
        Product shoes = new Product(1, "Shoes", 2000);
        Product bag = new Product(2, "Bag", 1500);

        ShoppingCart cart = new ShoppingCart();

        cart.AddItem(shoes, 2);   // 2000 × 2
        cart.AddItem(bag, 1);     // 1500 × 1

        cart.DisplayCart();
    }
}