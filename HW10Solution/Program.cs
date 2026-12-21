/*
    ======================================================================================================================================
                                           ДОМАШНЄ ЗАВДАННЯ 09 тема: делегати, лямбда-вирази, Func
    ======================================================================================================================================
*/

using Shop;                                           // Customer, MailingService і StockItem — в окремих файлах

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ===================================== РІВЕНЬ 1 =====================================

Customer[] customers =
{
    new Customer("Олена", "Київ", 35000, 12),
    new Customer("Андрій", "Львів", 4200, 120),
    new Customer("Ірина", "Київ", 800, 200),
    new Customer("Максим", "Одеса", 21500, 95),
    new Customer("Світлана", "Львів", 15000, 30)
};

// Один метод Send — різні умови: кому писати, вирішує код, що викликає
int sent = MailingService.Send(customers, customer => customer.TotalSpent >= 20000, "Знижка 15 % для постійних покупців");
Console.WriteLine($"Надіслано листів: {sent}");
Console.WriteLine();

sent = MailingService.Send(customers, customer => customer.DaysSinceLastOrder > 90, "Ми сумуємо! Промокод BACK10 на знижку 10 %");
Console.WriteLine($"Надіслано листів: {sent}");
Console.WriteLine();

Console.Write("Місто для розсилки: ");
string city = (Console.ReadLine() ?? "").Trim();
if (city == "")
{
    Console.WriteLine("Місто не вказано");
}
else
{
    //  3. Як лямбда для розсилки за містом дізнається, яке місто ввів менеджер?
    sent = MailingService.Send(customers, customer => string.Equals(customer.City, city, StringComparison.OrdinalIgnoreCase),
        "Відкриваємо магазин у вашому місті!");
    if (sent == 0)
    {
        Console.WriteLine("У цьому місті покупців немає");
    }
    else
    {
        Console.WriteLine($"Надіслано листів: {sent}");
    }
}

// ===================================== РІВЕНЬ 2 =====================================

Console.WriteLine();
StockItem[] items =
{
    new StockItem("Мишка Logitech", 12, 10),
    new StockItem("Навушники Sony", 40, 5),
    new StockItem("Клавіатура Logitech", 3, 4),
    new StockItem("Монітор Dell", 18, 3),
    new StockItem("Кабель USB-C", 45, 20)
};

//  5. (Рівень 2) Що поверне Array.FindAll, якщо жоден товар не підходить під умову?
StockItem[] toOrder = Array.FindAll(items, item => item.WeeksLeft < 3);   // постачальник везе 3 тижні
if (toOrder.Length == 0)
{
    Console.WriteLine("Дозамовляти нічого не треба");
}
else
{
    //  6. (Рівень 2) Як змінити лямбду в Array.Sort, щоб першими йшли товари, яких вистачить надовше?
    Array.Sort(toOrder, (a, b) => a.WeeksLeft.CompareTo(b.WeeksLeft));
    Console.WriteLine("Дозамовити:");
    foreach (StockItem item in toOrder)
    {
        Console.WriteLine(item);
    }
}

/*
    1. Що дає те, що MailingService.Send отримує умову параметром, а не перевіряє покупців сам?
    2. Що означають Customer і bool у типі Func<Customer, bool>?
    3. Як лямбда для розсилки за містом дізнається, яке місто ввів менеджер?
    4. Чому для параметра condition взято Func, а не оголошено власний делегат, як ProductFilter на уроці?
    5. (Рівень 2) Що поверне Array.FindAll, якщо жоден товар не підходить під умову?
    6. (Рівень 2) Як змінити лямбду в Array.Sort, щоб першими йшли товари, яких вистачить надовше?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. 

    2. 

    3. 

    4. 

    5. 

    6. 

*/
