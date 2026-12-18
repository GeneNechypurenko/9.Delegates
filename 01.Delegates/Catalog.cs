namespace Shop;

internal class Catalog
{
    private Product[] products;

    public Catalog(Product[] products)
    {
        this.products = products;
    }

    // Catalog знає, ЯК показати товари, а ЯКІ саме — вирішує той, хто викликає: він передає умову параметром
    public void Show(string title, ProductFilter filter)
    {
        Console.WriteLine($"{title}:");
        int found = 0;
        foreach (Product product in this.products)
        {
            if (filter.Invoke(product))               // виклик делегата: спрацює той метод, який передали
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
