using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using Session01LinqG01.Helper;
using Session01LinqG01.Models;
using static Session01LinqG01.DataSources.Source;

namespace Session01LinqG01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Question 1: Most 3 Expensive Products
            /*var result = ProductList.OrderByDescending(p => p.UnitPrice)
                .Take(3);
            foreach (var product in result)
            {
                Console.WriteLine(product);
            }*/
            #endregion

            #region Question 2: show page 2 of products, with page size = 5 (Take , Skip)

            /*var page2 = ProductList.
                                                Skip((2-1)*5)
                                                .Take(5);
            foreach (var product in page2)
            {
                Console.WriteLine(product);
            }*/

            #endregion

            #region Question 3: Take products from the list as long as Their UnitPrice is less than  $25 (list is ordered by price). (TakeWhile)
                /*var result = ProductList.OrderBy(p => p.UnitPrice)
                    .TakeWhile(p => p.UnitPrice < 25);
                foreach (var product in result)
                {
                    Console.WriteLine(product);
                }*/
            #endregion

            #region Question 4: Check if ALL products in the "Seafood" category are in stock (Where, All)
                /*var result = ProductList
                    .Where(p => p.Category == "Seafood")
                    .All(p => p.UnitsInStock > 0);
                Console.WriteLine(result);*/
            #endregion

            #region Question 5:Check if the ID list contains 9 int[] ids = { 3, 9, 13, 18 };  
                /*int[] ids = { 3, 9, 13, 18 };
                var result = ids.Contains(9);
                Console.WriteLine(result);*/
            #endregion

            #region Question 6: Group all products by Category and print each group  with its product count.

            /*var result = ProductList
                .GroupBy(p => p.Category);
            foreach (var product in result)
            {
                Console.WriteLine($"{product.Key}, {product.Count()}");
            }*/
            #endregion

            #region Question 7: Group products by Category and project only product names  per group 

                /*var result = ProductList
                    .GroupBy(p => p.Category)
                    .Select(g => new
                    {
                        Category = g.Key, 
                        Name = g.Select(p => p.ProductName)
                    });
                foreach (var group in result)
                {
                    Console.WriteLine(group.Category);
                    Console.WriteLine("--------");
                    foreach (var names in group.Name)
                    {
                        Console.WriteLine(names);
                    }

                    Console.WriteLine("---------");
                }*/
            #endregion

            #region Question 8: Find all categories that have MORE THAN 3 products

                /*var result = ProductList
                    .GroupBy(p => p.Category)
                    .Where(g => g.Count() > 3)
                    .Select(g => g.Key);
                foreach (var c in result)
                {
                    Console.WriteLine(c);
                }*/

            #endregion

            #region Question 9: Using QUERY SYNTAX, group customers by Country, and for  each  group select { Country, Count, TotalOrderValue }.

                /*var result = from c in CustomerList
                    group c by c.Country into g
                    select new
                    {
                        g.Key,
                        Count = g.Count(),
                        TotalOrderValue = g
                            .SelectMany(c => c.Orders)
                            .Sum(o => o.Total)
                    };
                foreach (var item in result)
                {
                    Console.WriteLine($"Country: {item.Key}");
                    Console.WriteLine($"Count: {item.Count}");
                    Console.WriteLine($"Total Order Value: {item.TotalOrderValue}");
                    Console.WriteLine();
                }*/
            #endregion

            #region Question 10: Calculate the total number of units in stocks across all product
            /*var result = ProductList.Sum(p => p.UnitsInStock);
                Console.WriteLine(result);*/
            #endregion

            #region Question 11: Find the CHEAPEST and MOST EXPENSIVE product prices
                /*var cheapest = ProductList.Min(p => p.UnitPrice);
                var mostExpensive = ProductList.Max(p => p.UnitPrice);
                Console.WriteLine(cheapest);
                Console.WriteLine(mostExpensive);*/
                
                /*var result = new
                {
                    Cheapest = ProductList.Min(p => p.UnitPrice),
                    MostExpensive = ProductList.Max(p => p.UnitPrice)
                };
                Console.WriteLine($"Cheapest: {result.Cheapest}, Most Expensive: {result.MostExpensive}");*/
            #endregion
            
            #region Question 12: Get a distinct list of all product categories

            /*var result = ProductList.Select(p => p.Category).Distinct();
            foreach (var category in result)
            {
                Console.WriteLine(category);
            }*/
            #endregion

            #region Question 13: find product IDs that are in setA but NOT in setB
                /*int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
                int[] setB = { 3, 6, 9, 12, 15, 13 };
                
                var result = setA.Except(setB);
                foreach (var item in result)
                {
                    Console.WriteLine(item);
                }*/
            #endregion

            #region Question 14: Find countries that  appear in list1 but NOT in list2 (case-insensitive).

                /*string[] list1 = { "Germany", "France", "UK", "Spain" };
                string[] list2 = { "france", "SPAIN", "Italy" };

                var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
                foreach (var item in result)
                {
                    Console.WriteLine(item);
                }*/

            #endregion

            #region Question 15: Build a Dictionary<int, Product> keyed by ProductID. Then retrieve and print the product with ID = 18. 

            /*var result = ProductList.ToDictionary(p => p.ProductID);
            var product = result[18];
            Console.WriteLine(product.ProductName);*/

            #endregion

            #region Question 16: Get the first product whose price is greater than $50.

            /*var result = ProductList
                .First(p => p.UnitPrice > 50);
            
            Console.WriteLine(result.ProductName);*/
            #endregion

            #region Question 17: Try to get the first product with a price > $500.  it returns null instead of throwing.
            /*var result = ProductList
                .FirstOrDefault(p => p.UnitPrice > 500);*/
            #endregion

            #region Question 18: 18. Generate a multiplication table row for 7

            /*var result = Enumerable
                .Range(1, 10)
                .Select(x => 7 * x);
            foreach (var row in result)
            {
                Console.WriteLine(row);
            }*/

            #endregion

            #region Question 19: Generate even numbers between 1 and 30.

            /*var result = Enumerable
                .Range(1, 30)
                .Where(x => x % 2 == 0);
            foreach (var i in result)
            {
                Console.WriteLine(i);
            }*/

            #endregion

            #region Question 20: Concatenate the first 3 product names with the first  3 customer company names into a single sequence.

            /*var result = ProductList
                .Select(p => p.ProductName)
                .Take(3)
                .Concat(
                    CustomerList
                        .Select(c => c.CompanyName)
                        .Take(3)
                );
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }*/

            #endregion

            #region Question 21: Pair each product with a customer (by position)  and produce a string "ProductName sold to CompanyName". 

            /*var result = ProductList
                .Zip(CustomerList,
                    (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
            foreach (var product in result)
            {
                Console.WriteLine(product);
            }*/

            #endregion
        }
        
    }
}
