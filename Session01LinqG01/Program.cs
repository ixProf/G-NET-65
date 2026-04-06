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
            #region Session 01
            #region Var Vs dynamic Vs Object
            //var Name = "Rana";
            ////Name = 99; Compile Time - Still A string
            ////--------------
            //dynamic Value = "Hello";
            //Value = 42;
            //Value = true;
            //Value = new Customer();
            ////---------------
            //object Age = 30;
            ////--------------
            //Console.WriteLine(Name.GetType().Name);
            //Console.WriteLine(Value.GetType().Name);
            //Console.WriteLine(Age.GetType());
            ////-------------------
            //Console.WriteLine(Name.Length);
            //Console.WriteLine(((string)Age).Length);
            #endregion
            #region  Query Syntax  Vs Method Syntax
            //var Students = new List<Student>()
            //{
            //     new() {Name="Sara",Grade= 90, Major="Cs"},
            //     new() {Name="Omar",Grade= 75, Major="Math"},
            //     new() {Name="Nada",Grade= 60, Major="Cs"},


            //};
            //---------------
            /*1- Filter Students With Grade >= 80 And Major in Cs
             *  order By Grade Descending
             *  select Name And Grade
             * */
            #region Query Syntax
            //var Result = from S in Students
            //             where S.Grade >= 80 && S.Major == "Cs"
            //             orderby S.Grade descending
            //             select new { S.Name, S.Grade };


            #endregion
            #region Fluent Syntax
            //var Result = Students.Where(P => P.Grade >= 80 && P.Major == "Cs")
            //    .OrderByDescending(S => S.Grade)
            //    .Select(S => new { S.Name, S.Grade });

            #endregion
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"{item.Name}=> {item.Grade}");
            //}

            #endregion
            #region Anonymous Type
            ////Employee Emp01 = new() { Id = 10, Name = "Rana", Salary = 1000 };
            ////object Emp02 = new Employee() { Id = 20, Name = "Sara", Salary = 5000 };
            ////Console.WriteLine(Emp02.Name);//Invalid
            //var Emp03 = new { Id = 10, Name = "Rana", Salary = 1000, Age = 30 };
            ////Console.WriteLine(Emp03.Salary);
            //Console.WriteLine(Emp03.GetType().Name);
            ////Emp03.Salary = 4000;//Invalid
            ////var Emp04 = new { Id = Emp03.Id, Name = Emp03.Name, Salary = 5000, Age = Emp03.Age };
            ////Console.WriteLine(Emp04.GetType().Name);
            ////var Emp04 = Emp03 with { Salary = 5000 };//c#10
            ////Console.WriteLine(Emp04.GetType().Name);
            ////var Emp04 = new { id = 20, Name = "Hoda", Salary = 5000, Age = 30 };
            //var Emp04 = new { Name = "Hoda",Id = 20 , Salary = 5000, Age = 30 };
            //Console.WriteLine(Emp04.GetType().Name);

            #endregion
            #region Deffered Vs Immediate  Execution
            //var Numbers = new List<int> { 1, 2, 4, 5, 7, 8 };
            // Deffered => Query Is Defined But Nit Executed Yet
            //var Result = Numbers.Where(N =>N% 2 == 0);
            //Numbers.Add(10);
            //Console.WriteLine("After Adding 10");
            //-----------------
            //Immediate=> Execute Right away, Capature snapshot
            //var Result = Numbers.Where(N => N % 2 == 0).ToList();
            //Numbers.Add(6);
            //Console.WriteLine("After Adding 6");


            #endregion
            #region  Filtering - Restriction
            #region  Where
            #region Example 01
            //Out Of Stock Products
            //var Result = ProductList.Where(P => P.UnitsInStock == 0);
            //var Result = from P in ProductList
            //             where P.UnitsInStock == 0
            //             select P; 
            #endregion
            #region Example02
            // In Stock And Price > $20
            // var Result = ProductList.Where(P => P.UnitsInStock > 0 && P.UnitPrice > 20m);
            //var Result = from P in ProductList
            //             where P.UnitsInStock > 0 & P.UnitPrice > 20
            //             select P;

            #endregion
            #endregion
            #region Indexed Where
            // Get Products Out Of Stock In First 20 Product
            // var Result = ProductList.Where((P, I) => P.UnitsInStock == 0 && I < 20);
            #endregion
            #region OfType
            //ArrayList Mixed = new() { 1, "Hello", true, 2.5 };
            //var Result = Mixed.OfType<string>();

            #endregion
            #endregion
            #region Projection
            #region Select
            // Product Names Only
            //var Result = ProductList.Select(P => P.ProductName);

            //Name , Category, Price
            // var Result = ProductList.Select(P => new { Name = P.ProductName, P.Category, Price = P.UnitPrice });

            // indexed OverLoad
            // 0  1  2  3  4  5  6  7
            //int[] Numbers = { 5, 4, 2, 4, 5, 7, 8, 9 };
            //var Result = Numbers.Select((N, I) => new { Number = N, InPlace = N == I });
            #endregion
            #region Selelct Many
            //var Result = CustomerList.Select(C => C.Orders); Invalid
            // var Result = CustomerList.SelectMany(C => C.Orders);

            //SelelctMany With Result Selelctor
            // var Result = CustomerList.SelectMany(C => C.Orders, (C, O) => new { C.CustomerID, O.OrderID, O.Total });
            //--------------------
            //var Result = CustomerList.SelectMany((C, CI) => C.Orders
            //.Select(O => $"Customer #{CI + 1} [{C.CustomerID}]=>OrderId:{O.OrderID}"));

            // Query Syntax
            //Orders With Total <500$
            //var Result = from C in CustomerList
            //             from O in C.Orders
            //             where O.Total < 500m
            //             select new { C.CustomerID, O.OrderID, O.Total };

            #endregion
            #endregion
            #region Ordering
            //Order By(KeySelelctor)
            //var Result = ProductList.OrderBy(P => P.ProductName);
            //Order By (KeySelelctor,Comparer)
            //string[] Words = { "aPPLE", "ABACUS", "bRaNach", "CLOVEr" };
            //var Result = Words.OrderBy(W => W, new StringCaseInsensitiveComparer());


            // Order By Descending
            //  var Result = ProductList.OrderByDescending(P => P.UnitPrice);
            //var Result = Words.OrderByDescending(W => W, new StringCaseInsensitiveComparer());

            // Then By(KeySelelctor)
            // var Result = ProductList.OrderBy(P => P.Category).ThenBy(P => P.ProductName);
            // var Result = ProductList.OrderBy(P => P.Category).ThenByDescending(P => P.UnitPrice);


            // Reverse()
            //string[] Names = { "Aya", "omar", "Amr", "Mohammed", "Ahmed" };
            //var Result = Names.Where(X => X[0] == 'A').Reverse();

            // Query Syntax
            //var Result = from P in ProductList
            //             orderby P.Category, P.UnitPrice descending
            //             select P;


            #endregion
            #endregion
            #region Session 02
            #region Partitioning Operators only in Method Syntax
            //0   1  2  3  4  5  6
            //int[] Numbers = { 5, 4, 1, 2, 8, 7, 9 };

            #region Take-Skip
            #region Take
            // Take First 3  Numbers
            // var Result = Numbers.Take(3);

            // Take 5 Products By Price desc
            //var Result = ProductList.OrderByDescending(P => P.UnitPrice).Take(5);




            #endregion
            #region Skip
            // Skip First 4 numbers
            // var Result = Numbers.Skip(4);
            #endregion
            #endregion
            #region TakeWhile - SkipWhile
            #region TakeWhile
            // Take Number While Less Than 6
            // var Result = Numbers.TakeWhile(N => N < 6);


            //Take While Value >=Position
            // var Result = Numbers.TakeWhile((N, I) => N >= I);



            #endregion
            #region SkipWhile
            //// Skip Number Until Divisible By 3
            //// var Result = Numbers.SkipWhile(N => N % 3 != 0);

            //// Skip While Value>=Position
            //var Result = Numbers.SkipWhile((N, I) => N >= I);
            #endregion
            #endregion
            #region Hybird Syntax[Method Syntax+Query Syntax]
            //// (Query Syntax).LinqOperator
            //// Take First 5 Products By Price desc
            //var Result = ProductList.OrderByDescending(P => P.UnitPrice).Take(5);
            //Result = (from P in ProductList
            //          orderby P.UnitPrice descending
            //          select P).Take(5);

            #endregion
            #endregion
            #region Quantifiers Opertors Only In Method Syntax
            //Any Product Out Of Stock
            //var Result = ProductList.Any(P => P.UnitsInStock == 0);


            // All SeaFood Products In Stock?
            //bool Result = ProductList.Where(P => P.Category == "seafood").All(P => P.UnitsInStock > 0);
            //Console.WriteLine(Result);
            //int[] Numbers = { 2, 3, 4, 5 };
            //Console.WriteLine("Contains(4):" + Numbers.Contains(4));
            //Console.WriteLine("Contains(9):" + Numbers.Contains(9));

            //string[] Fruits = { "Apple", "Banana", "Cherry" };
            //var ContainCherry = Fruits.Contains("cherry", StringComparer.OrdinalIgnoreCase);
            //Console.WriteLine(ContainCherry);

            #endregion
            #region Let And Into [Valid With Query Syntax Only]
            #region Let
            //var Result = from P in ProductList
            //             where P.UnitPrice * 0.9M < 10
            //             select new
            //             {
            //                 P.ProductName,
            //                 P.UnitPrice,
            //                 PriceAfterDisc = P.UnitPrice * 0.9M
            //             };
            //Let=> Continue Query With New Temp Variable
            //var Result = from P in ProductList
            //             let DiscPrice = P.UnitPrice * 0.9M
            //             where DiscPrice < 10
            //             select new
            //             {
            //                 P.ProductName,
            //                 P.UnitPrice,
            //                 PriceAfterDisc = DiscPrice
            //             };
            #endregion
            #region Into
            //Into=>Restart Query With New Range Variable
            //Used With Group By
            //var Result = from P in ProductList
            //             select P.UnitPrice * 0.9M
            //              into DiscPrice
            //             where DiscPrice < 10
            //             select DiscPrice;
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item); 
            //}

            #endregion
            #endregion
            #region Group By
            #region Example 01
            /*Retrive All Products From ProductList That Out Of Stock
             * And Groups By The Product Category
             
             * */
            //var ProductByCategory = ProductList.Where(P => P.UnitsInStock == 0).GroupBy(P => P.Category);
            //ProductByCategory = from P in ProductList
            //                    where P.UnitsInStock == 0
            //                    group P by P.Category;
            //foreach (var Group in ProductByCategory)
            //{
            //    Console.WriteLine($"{Group.Key} ::{Group.Count()}Product");
            //    foreach (var Product in Group)
            //    {
            //        Console.WriteLine(Product.ProductName);
            //    }
            //}
            #endregion
            #region Example 02
            /*Retrive All Products From ProdutList That Out of stock
             * group the Products By Their Category
             * Filters Out Categories That Contain 2 or Fewer Products
             * return An Anonymous Object With Two Properites
             * CategoryName,CountOfProducts =>The Number Of Products In That Category
             * 
             * */
            //-------------------------
            //var Result = ProductList.Where(P => P.UnitsInStock == 0)
            //    .GroupBy(P => P.Category)
            //    .Where(G => G.Count() <= 2)
            //    .Select(G => new
            //    {
            //        CategoryName = G.Key,
            //        CountOfProducts = G.Count()

            //    });
            //Result = from P in ProductList
            //         where P.UnitsInStock == 0
            //         group P by P.Category
            //          into Categories
            //         where Categories.Count() <= 2
            //         select new
            //         {
            //             CategoryName = Categories.Key,
            //             CountOfProducts = Categories.Count()

            //         };


            #endregion
            #region Example 03
            // Group Words By First Letter (Case Insensitive)
            //string[] Words = { "Apple", "banana", "Berry", "Cherry", "Avocado" };
            //var GroupByLetter = Words.GroupBy(S => S[0].ToString(), StringComparer.OrdinalIgnoreCase);
            //foreach (var item in GroupByLetter)
            //{
            //    Console.WriteLine($"{item.Key}:{string.Join(",", item)}");
            //}

            #endregion
            #endregion
            #region Aggregation Opertors Only in Method Syntax
            #region Count - LongCount
            //var ProductCount = ProductList.Count();
            //ProductCount = ProductList.Count;
            //var OutOfStockCount = ProductList.Count(P => P.UnitsInStock == 0);
            //var OutOfStockLongCount = ProductList.LongCount(P => P.UnitsInStock == 0);


            #endregion
            #region Sum
            //var Total = ProductList.Sum(P => P.UnitsInStock);
            // Total Stock Per Category
            //var Total = ProductList.GroupBy(P => P.Category)
            //    .Select(G => new { G.Key, TotalStock = G.Sum(P => P.UnitsInStock) })
            //    .OrderByDescending(X => X.TotalStock);

            //Console.WriteLine(Total);

            #endregion
            #region Min - Max- Avergae
            // The Cheapest And The Most Expensive Product Prices
            //var CheapestPrice = ProductList.Min(P => P.UnitPrice);
            //var HighestPrice = ProductList.Max(P => P.UnitPrice);
            //var ProductWithHighestPrice = ProductList?.MaxBy(P => P.UnitPrice);
            //var ProductWithCheapestPrice = ProductList?.MinBy(P => P.UnitPrice);
            //var ProductsAvgPrice = ProductList?.Average(P => P.UnitPrice);
            #endregion
            #region Aggreagte
            ////int[] Numbers = [1, 2, 3, 4, 5];
            ////int Result = Numbers.Aggregate((Acc, N) => Acc * N);
            ////Console.WriteLine("1*2*3*4*5 = "+Result);
            ////------------------
            ////decimal TotalRevenue = CustomerList.SelectMany(C => C.Orders)
            ////   .Aggregate(0M, (ACC, O) => ACC + O.Total);
            ////Console.WriteLine(TotalRevenue);
            ////---------------
            //// Get ProductNames Via Coma Sperated
            //string Result = ProductList.Take(5).Select(P => P.ProductName)
            //   .Aggregate("", (acc, n) => acc == "" ? n : acc + "," + n, Result => Result.ToUpper());

            //Console.WriteLine(Result);

            #endregion
            #endregion
            #region Set Operations Opertors Only In Method Syntax
            #region Distinct
            //var Categories = ProductList.Select(P => P.Category).Distinct();
            //foreach (var item in Categories)
            //{
            //    Console.WriteLine(item); 
            //}
            //string[] WithDuplications = { "apple", "Apple", "APPLE", "cherry", "Cherry" };
            //var WithoutDuplications = WithDuplications.Distinct(StringComparer.OrdinalIgnoreCase);
            //foreach (var item in WithoutDuplications)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            //int[] A = { 0, 1, 2, 3, 4, 5, 8, 9 };
            //int[] B = { 1, 2, 3, 5, 7, 8 };
            //string[] List01 = { "apple", "Banana", "cherry" };
            //string[] List02 = { "Apple", "GRAPE", "CHERRY" };
            #region Union
            ////var Result = A.Union(B);
            ////foreach (var item in Result)
            ////{
            ////    Console.WriteLine(item);
            ////}
            //var ProductLetters = ProductList.Select(P => P.ProductName[0].ToString());
            //var CustomerLetters = CustomerList.Select(P => P.CompanyName[0].ToString());
            //var Result = ProductLetters.Union(CustomerLetters,StringComparer.OrdinalIgnoreCase);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Intersect
            //var Result = A.Intersect(B);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
            // var Result = List01.Intersect(List02, StringComparer.OrdinalIgnoreCase);

            #endregion
            #region Except
            // var Result = A.Except(B);
            //var Result = List01.Except(List02, StringComparer.OrdinalIgnoreCase);

            #endregion
            #endregion
            #region Convertion Operators
            //var Array = ProductList.Select(P => P.ProductName).ToArray();
            // var list = ProductList.Where(P => P.Category == "Seafood").ToList();
            //var Dict01 = ProductList.ToDictionary(P => P.ProductID);
            //var Dict02 = ProductList.ToDictionary(P => P.ProductID, P => P.ProductName);
            //ArrayList arrylist = new() { 1, 2, 3, 4, 5 };
            //var Result = arrylist.Cast<int>();
            //-----------------------
            //var lookup = ProductList.ToLookup(P => P.Category);
            //var SeafoodCategory = lookup["Seafood"];
            //foreach (var item in SeafoodCategory)
            //{
            //    Console.WriteLine(item);
            //}
            //------------------------
            //var NameLookup = ProductList.ToLookup(P => P.Category, p => p.ProductName);
            //var ProductNames = NameLookup["Seafood"];
            //foreach (var item in ProductNames)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #endregion

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
        }
    }
}
