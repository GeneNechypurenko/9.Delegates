namespace Shop;

// Умови відбору товарів. Кожен метод підходить під делегат ProductFilter: приймає Product, повертає bool
internal static class Filters
{
    public static bool IsInStock(Product product) => product.Stock > 0;

    public static bool IsCheap(Product product) => product.Price < 1000;

    public static bool IsPremium(Product product) => product.Price >= 20000;
}
