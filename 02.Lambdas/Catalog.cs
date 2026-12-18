namespace Shop;

internal class Catalog
{
    private Product[] products;

    public Catalog(Product[] products)
    {
        this.products = products;
    }

    // Той самий Show, що в 01, але власний делегат ProductFilter не потрібен: Func<Product, bool> — готовий делегат .NET
    // «приймає Product, повертає bool»
    public void Show(string title, Func<Product, bool> filter)
    {
        Console.WriteLine($"{title}:");
        int found = 0;
        foreach (Product product in this.products)
        {
            if (filter.Invoke(product))
            {
                Console.WriteLine($"   {product}");
                found++;
            }
        }
        if (found == 0)
        {
            Console.WriteLine("   нічого не знайдено");
        }
    }
}
