namespace Shop;

// Рівень 1
internal class Customer
{
    public string Name { get; }
    public string City { get; }
    public decimal TotalSpent { get; }
    public int DaysSinceLastOrder { get; }

    public Customer(string name, string city, decimal totalSpent, int daysSinceLastOrder)
    {
        this.Name = name;
        this.City = city;
        this.TotalSpent = totalSpent;
        this.DaysSinceLastOrder = daysSinceLastOrder;
    }
}
