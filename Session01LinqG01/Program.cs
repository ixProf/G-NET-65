using Session01LinqG01.DataSources;
using Session01LinqG01.Models;

#region Exercise 1 : Products from "Seafood" category

Console.WriteLine("Exercise 1 - Seafood Products:");

var seafoodProducts = Source.ProductList
    .Where(p => p.Category == "Seafood");

foreach (var p in seafoodProducts)
{
    Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
}

#endregion


#region Exercise 2 : Only product names

Console.WriteLine("\nExercise 2 - Product Names:");

var productNames = Source.ProductList
    .Select(p => p.ProductName)
    .ToList();

foreach (var name in productNames)
{
    Console.WriteLine(name);
}

#endregion


#region Exercise 3 : Sort by UnitPrice ascending

Console.WriteLine("\nExercise 3 - Sorted by Price (Ascending):");

var sortedByPrice = Source.ProductList
    .OrderBy(p => p.UnitPrice);

foreach (var p in sortedByPrice)
{
    Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
}

#endregion


#region Exercise 4 : UnitPrice between 10 and 30

Console.WriteLine("\nExercise 4 - Price Between 10 and 30:");

var midPriced = Source.ProductList
    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

foreach (var p in midPriced)
{
    Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
}

#endregion


#region Exercise 5 : In stock and "Condiments" category

Console.WriteLine("\nExercise 5 - In-Stock Condiments:");

var inStockCondiments = Source.ProductList
    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

foreach (var p in inStockCondiments)
{
    Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
}

#endregion


#region Exercise 6 : Anonymous type with StockStatus

Console.WriteLine("\nExercise 6 - Anonymous Type with StockStatus:");

var stockStatusList = Source.ProductList
    .Select(p => new
    {
        Name = p.ProductName,
        Price = p.UnitPrice,
        StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
    });

foreach (var item in stockStatusList)
{
    Console.WriteLine($"{item.Name} - {item.Price:C} - {item.StockStatus}");
}

#endregion


#region Exercise 7 : Name with 1-based position

Console.WriteLine("\nExercise 7 - Position and Name:");

var numberedProducts = Source.ProductList
    .Select((p, index) => $"{index + 1}. {p.ProductName}");

Console.WriteLine(string.Join(", ", numberedProducts));

#endregion


#region Exercise 8 : Category ascending, then UnitPrice descending

Console.WriteLine("\nExercise 8 - Category Asc, Price Desc:");

var sortedByCategoryThenPrice = Source.ProductList
    .OrderBy(p => p.Category)
    .ThenByDescending(p => p.UnitPrice);

foreach (var p in sortedByCategoryThenPrice)
{
    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice:C}");
}

#endregion


#region Exercise 9 : "Beverages" sorted by UnitsInStock descending

Console.WriteLine("\nExercise 9 - Beverages by Stock (Descending):");

var beveragesByStock = Source.ProductList
    .Where(p => p.Category == "Beverages")
    .OrderByDescending(p => p.UnitsInStock);

foreach (var p in beveragesByStock)
{
    Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
}

#endregion


#region Exercise 10 : Query syntax, compound from, orders in 1997+

Console.WriteLine("\nExercise 10 - Orders in 1997 or Later:");

// Compound "from" clause: flattens each customer's Orders array
// into a single sequence of (CustomerID, OrderDate) pairs.
var recentOrders =
    from c in Source.CustomerList
    from o in c.Orders
    where o.OrderDate.Year >= 1997
    select new { c.CustomerID, o.OrderDate };

foreach (var order in recentOrders)
{
    Console.WriteLine($"{order.CustomerID} - {order.OrderDate:d}");
}

#endregion


#region Exercise 11 : Position number alongside ProductName

Console.WriteLine("\nExercise 11 - Position and ProductName:");

var positionedNames = Source.ProductList
    .Select((p, index) => new { Position = index + 1, p.ProductName });

foreach (var item in positionedNames)
{
    Console.WriteLine($"{item.Position}. {item.ProductName}");
}

#endregion


#region Exercise 12 : Sort by word length, then case-insensitive alphabetical

Console.WriteLine("\nExercise 12 - Sorted by Length then Alphabetically:");

string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

var sortedWords = Arr
    .OrderBy(word => word.Length)
    .ThenBy(word => word, StringComparer.OrdinalIgnoreCase);

foreach (var word in sortedWords)
{
    Console.WriteLine(word);
}

#endregion


#region Exercise 13 : Words whose second letter is 'i', reversed order

Console.WriteLine("\nExercise 13 - Words with 'i' as Second Letter (Reversed):");

var secondLetterI = Arr
    .Where(word => word.Length > 1 && char.ToLower(word[1]) == 'i')
    .Reverse()
    .ToList();

foreach (var word in secondLetterI)
{
    Console.WriteLine(word);
}

#endregion