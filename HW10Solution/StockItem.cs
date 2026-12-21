namespace Shop;

// Рівень 2
internal class StockItem
{
    public string Name { get; }
    public int Stock { get; }
    public int SoldPerWeek { get; }

    public int WeeksLeft => this.Stock / this.SoldPerWeek;   // цілочисельне ділення — лише повні тижні

    public StockItem(string name, int stock, int soldPerWeek)
    {
        this.Name = name;
        this.Stock = stock;
        this.SoldPerWeek = soldPerWeek;
    }

    public override string ToString() => $"{this.Name}: залишок {this.Stock} шт., вистачить на {this.WeeksLeft} тиж.";
}
