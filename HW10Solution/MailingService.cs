namespace Shop;

// Рівень 1
internal static class MailingService
{
    //  1. Що дає те, що MailingService.Send отримує умову параметром, а не перевіряє покупців сам?
    //  2. Що означають Customer і bool у типі Func<Customer, bool>?
    //  4. Чому для параметра condition взято Func, а не оголошено власний делегат, як ProductFilter на уроці?
    public static int Send(Customer[] customers, Func<Customer, bool> condition, string text)
    {
        int sent = 0;
        foreach (Customer customer in customers)
        {
            if (condition.Invoke(customer))
            {
                Console.WriteLine($"Лист для {customer.Name} ({customer.City}): {text}");
                sent++;
            }
        }
        return sent;
    }
}
