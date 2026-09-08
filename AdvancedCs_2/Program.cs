using System;
using System.Collections.Generic;

namespace ShopMaster
{
    #region Product Model

    class Product
    {
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    #endregion


    class Program
    {
        static void Main(string[] args)
        {
            #region Product Catalog

            List<Product> products = new List<Product>
            {
                new Product
                {
                    Name = "Laptop",
                    Category = "Electronics",
                    Price = 1200,
                    Stock = 15
                },

                new Product
                {
                    Name = "Phone",
                    Category = "Electronics",
                    Price = 800,
                    Stock = 25
                },

                new Product
                {
                    Name = "Headphones",
                    Category = "Electronics",
                    Price = 40,
                    Stock = 10
                },

                new Product
                {
                    Name = "T-Shirt",
                    Category = "Clothing",
                    Price = 30,
                    Stock = 50
                },

                new Product
                {
                    Name = "Jacket",
                    Category = "Clothing",
                    Price = 90,
                    Stock = 5
                },

                new Product
                {
                    Name = "Shoes",
                    Category = "Clothing",
                    Price = 120,
                    Stock = 18
                },

                new Product
                {
                    Name = "Book",
                    Category = "Books",
                    Price = 20,
                    Stock = 30
                }
            };

            #endregion


            #region Task 01 : Smart Product Search

            // Func<Product, bool> is used because it receives a Product and returns true or false.

            List<Product> electronics = SearchProducts(
                products,
                product => product.Category == "Electronics"
            );

            List<Product> cheapProducts = SearchProducts(
                products,
                product => product.Price < 50
            );

            List<Product> inStockProducts = SearchProducts(
                products,
                product => product.Stock > 0
            );

            List<Product> clothingUnder100 = SearchProducts(
                products,
                product => product.Category == "Clothing"
                              && product.Price < 100
            );


            Console.WriteLine("Electronics:");

            foreach (Product product in electronics)
            {
                Console.WriteLine(product.Name);
            }


            Console.WriteLine("\nProducts cheaper than $50:");

            foreach (Product product in cheapProducts)
            {
                Console.WriteLine(product.Name);
            }


            Console.WriteLine("\nProducts in stock:");

            foreach (Product product in inStockProducts)
            {
                Console.WriteLine(product.Name);
            }


            Console.WriteLine("\nClothing products under $100:");

            foreach (Product product in clothingUnder100)
            {
                Console.WriteLine(product.Name);
            }

            #endregion


            #region Task 03.1 : Print Reports

            // Action<Product> is used because
            // it receives a Product and performs an action
            // without returning a value.

            Console.WriteLine("\nShort Report:");

            PrintReport(
                products,
                product => Console.WriteLine(
                    $"{product.Name} - ${product.Price}"
                )
            );


            Console.WriteLine("\nDetailed Report:");

            PrintReport(
                products,
                product => Console.WriteLine(
                    $"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock: {product.Stock}"
                )
            );

            #endregion


            #region Task 03.2 : Transform Products

            // Func<Product, string> is used because
            // it receives a Product and returns a string.

            List<string> summary = TransformProducts(
                products,
                product => $"{product.Name} (${product.Price})"
            );


            Console.WriteLine("\nSummary List:");

            foreach (string item in summary)
            {
                Console.WriteLine(item);
            }


            List<string> priceLabels = TransformProducts(
                products,
                product =>
                    $"{product.Name}: {(product.Price > 100 ? "Expensive!" : "Affordable")}"
            );


            Console.WriteLine("\nPrice Labels:");

            foreach (string item in priceLabels)
            {
                Console.WriteLine(item);
            }

            #endregion


            #region Task 03.3 : Filter Products

            // Predicate<Product> is used because
            // it receives a Product and returns true or false.

            List<Product> lowStockProducts = FilterProducts(
                products,
                product => product.Stock < 20
            );


            Console.WriteLine("\nLow Stock Alert:");

            foreach (Product product in lowStockProducts)
            {
                Console.WriteLine(
                    $"[LOW STOCK] {product.Name}: only {product.Stock} left!"
                );
            }

            #endregion
        }


        #region Task 01 Method

        static List<Product> SearchProducts(
            List<Product> products,
            Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }

        #endregion


        #region Task 03.1 Method

        static void PrintReport(
            List<Product> products,
            Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }

        #endregion


        #region Task 03.2 Method

        static List<string> TransformProducts(
            List<Product> products,
            Func<Product, string> transform)
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
            {
                result.Add(transform(product));
            }

            return result;
        }

        #endregion


        #region Task 03.3 Method

        static List<Product> FilterProducts(
            List<Product> products,
            Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }

        #endregion
    }
}