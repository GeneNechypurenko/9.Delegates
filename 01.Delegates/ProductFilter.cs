namespace Shop;

// Делегат — тип «метод, який приймає Product і повертає bool». Тіла немає: це лише опис, яким має бути метод.
// Змінній типу ProductFilter можна присвоїти будь-який метод з такими самими параметрами й типом результату
internal delegate bool ProductFilter(Product product);