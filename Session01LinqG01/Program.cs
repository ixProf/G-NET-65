using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using Session01LinqG01.Helper;
using Session01LinqG01.Models;
using static Session01LinqG01.DataSources.Source;

namespace Session01LinqG01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Var Vs dynamic Vs Object
            //var Name = "Rana";
            ////Name = 99;//Compile Error - still a string

            //dynamic value = "Hello";
            //value = 42;
            //value = true;
            //value = new Customer();

            //object age = 30;
            ////Console.WriteLine(Name.GetType());
            //Console.WriteLine(value.GetType());
            ////Console.WriteLine(age.GetType());

            //Console.WriteLine(Name.Length);
            //Console.WriteLine(((string)age).Length);


            #endregion
            #region  Query Syntax  Vs Method Syntax
            //var students = new List<Student>
            //{
            //     new() {Name="Sara",Grade=90,Major="Cs"},
            //      new() {Name="Nada",Grade=75,Major="Math"},
            //       new() {Name="Hoda",Grade=80,Major="Cs"},
            //};
            /* Filter Students With Grade >=80 and Major in Cs
             *  Order By Grade Descending 
             *  Select Name And Grade
             * */
            // Query Syntax
            //var Result = from S in students
            //             where S.Grade >= 80 && S.Major == "Cs"
            //             orderby S.Grade descending
            //             select new { S.Name, S.Grade };
            //-------------
            //Fluent Syntax
            //var Result = students.Where(S => S.Grade >= 80 && S.Major == "Cs")
            //   .OrderByDescending(S => S.Grade)
            //   .Select(S => new { S.Name, S.Grade });

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"{item.Name}::{item.Grade}");
            //}



            #endregion
            #region Anonymous Type
            //Employee Emp01 = new() { Id = 1, Name = "Sara", Salary = 5000 };
            //object Emp02 = new Employee() { Id = 20, Name = "Rana", Salary = 10000 };
            //Console.WriteLine(Emp02.Name);//Invalid
            //var Emp03 = new { Id = 10, Name = "Rana", Salary = 2000, Age = 30 };
            //Console.WriteLine(Emp03.Salary);
            //Console.WriteLine(Emp03.GetType().Name);
            //Emp03.Salary = 4000;//Invalid
            //var Emp04 = new { Id = Emp03.Id, Name = Emp03.Name, Salary = 4000, Age = Emp03.Age };
            //Console.WriteLine(Emp04.GetType().Name);// Till C#9

            //var Emp04 = Emp03 with { Salary = 4000 }; // C#10
            //Console.WriteLine(Emp04.GetType().Name);

            //----------------------------
            //var Emp03 = new { Id = 10, Name = "Rana", Salary = 2000, Age = 30 };
            //Console.WriteLine(Emp03.GetType().Name);
            //var Emp04 = new { Name = "Ahmed", Id = 20 , Salary = 60000, Age = 30 };
            //Console.WriteLine(Emp04.GetType().Name);




            #endregion
            #region Deffered Vs Immediate  Execution
            //var Numbers = new List<int> { 1, 2, 3, 4, 8, 7, 1 };
            // Deffered=> Query Is Defined But Not Executed Yet
            //var Result = Numbers.Where(n => n % 2 == 0);
            //Numbers.Add(6);
            //Console.WriteLine("After Adding");

            // Immediate => Execute Right away , Capture snapshot
            //var Result = Numbers.Where(n => n % 2 == 0).ToList();// To List  Forces Execution
            //Numbers.Add(6);
            //Console.WriteLine("After Adding 6");



            #endregion
            #region  Filtering - Restriction
            #region  Where
            // Out Of Stock Products
            //var Result = ProductList.Where(P => P.UnitsInStock == 0);
            ////-------------------
            //Result = from P in ProductList
            //         where P.UnitsInStock == 0
            //         select P;
            //-----------------------
            // Products In Stock  And Price >$20
            //var Result = ProductList.Where(P => P.UnitsInStock > 0 && P.UnitPrice > 20m);

            //Result = from P in ProductList
            //         where P.UnitsInStock > 0 & P.UnitPrice > 20
            //         select P;





            #endregion
            #region Indexed Where
            //// Get Products Out Of Stock  in First 20 Product
            //var Result = ProductList.Where((P, I) => P.UnitsInStock == 0 && I < 20);
            #endregion
            #region OfType
            //ArrayList Mixed = new() { 1, "Hello", "World", true };
            //var Result = Mixed.OfType<string>();
            #endregion
            #endregion
            #region Projection
            #region Select
            // Product Names Only
            // var Result = ProductList.Select(P => P.ProductName);
            // {Name, Category, Price}
            //var Result = ProductList.Select(P => new { P.ProductName, P.Category, Price = P.UnitPrice });

            //--------------------
            // Indexed Selelct
            //int[] Numbers = { 5, 4, 1, 2, 5, 7, 7, 6 };
            //var Result = Numbers.Select((N, I) => new { Num = N, InPlace = N == I });

            #endregion
            #region Selelct Many
            // var Result = CustomerList.Select(C => C.Orders);//Invalid
            //var Result = CustomerList.SelectMany(C => C.Orders);


            // SelelctMany With Result Selector
            // var Result = CustomerList.SelectMany(C => C.Orders, (C, O) => new { C.CustomerID, O.OrderID, O.Total });
            //-----------
            //var Result = CustomerList.SelectMany((C, CI) => C.Orders
            //.Select(O => $"Customer #{CI + 1} [{C.CustomerID}]=>OrderId:{O.OrderID}"));
            //-----------------------
            // Query Syntax
            // Orders With Total <$500
            //var Result = from C in CustomerList
            //             from O in C.Orders
            //             where O.Total < 500m
            //             select new { C.CustomerID, O.OrderID, O.Total };


            #endregion
            #endregion
            #region Ordering
            // Orderby(Key Selector)
            //var Result = ProductList.OrderBy(P => P.ProductName);

            // orderby(KeySelelctor, Comparer)
            //string[] Words = { "aPPLE", "AbAcUs", "bRaNaH", "CLOvEr" };
            //var Result = Words.OrderBy(W => W, new StringCaseInsensitiveComparer());

            // Order By Descending
            // var Result = ProductList.OrderByDescending(P => P.UnitPrice);


            // Then By (Key Selelcter)
            // var Result = ProductList.OrderBy(P => P.Category).ThenByDescending(P => P.ProductName);
            //----------
            // Reverse()
            //string[] Names = { "Aya", "Omar", "Amr", "Rana" };
            //var Result = Names.Where(X => X[0] == 'A').Reverse();
            //-----------------
            // Query Syntax:
            //var Result = from P in ProductList
            //             orderby P.Category, P.UnitPrice descending
            //             select P;
            #endregion

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}
        }
    }
}
