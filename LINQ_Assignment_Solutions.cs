using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace LINQ_Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // هنا تقدر تستدعي أي method عايز تجربها
            Console.WriteLine("LINQ Assignment Solutions");
            Console.WriteLine("=========================\n");

            // مثال: استدعاء أول method
            // RestrictionOperators_Q1();
        }

        #region LINQ - Restriction Operators

        // 1. Find all products that are out of stock
        static void RestrictionOperators_Q1()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.Where(p => p.UnitsInStock == 0);
            
            Console.WriteLine("Products Out of Stock:");
            foreach (var product in result)
            {
                Console.WriteLine($"{product.ProductName}");
            }
        }

        // 2. Find all products that are in stock and cost more than 3.00 per unit
        static void RestrictionOperators_Q2()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            
            Console.WriteLine("Products in stock and price > 3.00:");
            foreach (var product in result)
            {
                Console.WriteLine($"{product.ProductName} - Price: {product.UnitPrice}");
            }
        }

        // 3. Returns digits whose name is shorter than their value
        static void RestrictionOperators_Q3()
        {
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            
            // نستخدم Select مع index عشان نجيب الـ value (الرقم)
            // ونفلتر الأرقام اللي اسمها أقصر من قيمتها
            var result = Arr.Select((name, index) => new { Name = name, Value = index })
                            .Where(x => x.Name.Length < x.Value);
            
            Console.WriteLine("Digits whose name is shorter than their value:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Value}: {item.Name}");
            }
        }

        #endregion

        #region LINQ - Element Operators

        // 1. Get first Product out of Stock
        static void ElementOperators_Q1()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.FirstOrDefault(p => p.UnitsInStock == 0);
            
            if (result != null)
            {
                Console.WriteLine($"First product out of stock: {result.ProductName}");
            }
        }

        // 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned
        static void ElementOperators_Q2()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.FirstOrDefault(p => p.UnitPrice > 1000);
            
            if (result != null)
            {
                Console.WriteLine($"First product with price > 1000: {result.ProductName} - ${result.UnitPrice}");
            }
            else
            {
                Console.WriteLine("No product with price > 1000");
            }
        }

        // 3. Retrieve the second number greater than 5
        static void ElementOperators_Q3()
        {
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            
            // نفلتر الأرقام الأكبر من 5، وناخد التاني
            var result = Arr.Where(n => n > 5).ElementAtOrDefault(1);
            
            Console.WriteLine($"Second number greater than 5: {result}");
        }

        #endregion

        #region LINQ - Aggregate Operators (First Set)

        // 1. Uses Count to get the number of odd numbers in the array
        static void AggregateOperators_Q1()
        {
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            
            var count = Arr.Count(n => n % 2 != 0);
            
            Console.WriteLine($"Number of odd numbers: {count}");
        }

        // 2. Return a list of customers and how many orders each has
        static void AggregateOperators_Q2()
        {
            var customers = ListGenerators.CustomersList;
            
            var result = customers.Select(c => new
            {
                CustomerName = c.CustomerName,
                OrderCount = c.Orders.Length
            });
            
            Console.WriteLine("Customers and their order counts:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.CustomerName}: {item.OrderCount} orders");
            }
        }

        // 3. Return a list of categories and how many products each has
        static void AggregateOperators_Q3()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.GroupBy(p => p.Category)
                                .Select(g => new
                                {
                                    Category = g.Key,
                                    ProductCount = g.Count()
                                });
            
            Console.WriteLine("Categories and their product counts:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category}: {item.ProductCount} products");
            }
        }

        // 4. Get the total of the numbers in an array
        static void AggregateOperators_Q4()
        {
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            
            var total = Arr.Sum();
            
            Console.WriteLine($"Total of numbers: {total}");
        }

        // 5. Get the total number of characters of all words in dictionary_english.txt
        static void AggregateOperators_Q5()
        {
            // نفترض إن الملف موجود في نفس المجلد
            string[] words = File.ReadAllLines("dictionary_english.txt");
            
            var totalChars = words.Sum(w => w.Length);
            
            Console.WriteLine($"Total number of characters: {totalChars}");
        }

        // 6. Get the total units in stock for each product category
        static void AggregateOperators_Q6()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.GroupBy(p => p.Category)
                                .Select(g => new
                                {
                                    Category = g.Key,
                                    TotalUnits = g.Sum(p => p.UnitsInStock)
                                });
            
            Console.WriteLine("Total units in stock per category:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category}: {item.TotalUnits} units");
            }
        }

        // 7. Get the length of the shortest word in dictionary_english.txt
        static void AggregateOperators_Q7()
        {
            string[] words = File.ReadAllLines("dictionary_english.txt");
            
            var minLength = words.Min(w => w.Length);
            
            Console.WriteLine($"Length of shortest word: {minLength}");
        }

        // 8. Get the cheapest price among each category's products
        static void AggregateOperators_Q8()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.GroupBy(p => p.Category)
                                .Select(g => new
                                {
                                    Category = g.Key,
                                    CheapestPrice = g.Min(p => p.UnitPrice)
                                });
            
            Console.WriteLine("Cheapest price per category:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category}: ${item.CheapestPrice}");
            }
        }

        // 9. Get the products with the cheapest price in each category (Use Let)
        static void AggregateOperators_Q9()
        {
            var products = ListGenerators.ProductsList;
            
            var result = from p in products
                        group p by p.Category into g
                        let minPrice = g.Min(p => p.UnitPrice)
                        select new
                        {
                            Category = g.Key,
                            CheapestProducts = g.Where(p => p.UnitPrice == minPrice)
                        };
            
            Console.WriteLine("Products with cheapest price in each category:");
            foreach (var category in result)
            {
                Console.WriteLine($"\n{category.Category}:");
                foreach (var product in category.CheapestProducts)
                {
                    Console.WriteLine($"  {product.ProductName} - ${product.UnitPrice}");
                }
            }
        }

        // 10. Get the length of the longest word in dictionary_english.txt
        static void AggregateOperators_Q10()
        {
            string[] words = File.ReadAllLines("dictionary_english.txt");
            
            var maxLength = words.Max(w => w.Length);
            
            Console.WriteLine($"Length of longest word: {maxLength}");
        }

        // 11. Get the most expensive price among each category's products
        static void AggregateOperators_Q11()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.GroupBy(p => p.Category)
                                .Select(g => new
                                {
                                    Category = g.Key,
                                    MostExpensivePrice = g.Max(p => p.UnitPrice)
                                });
            
            Console.WriteLine("Most expensive price per category:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category}: ${item.MostExpensivePrice}");
            }
        }

        // 12. Get the products with the most expensive price in each category
        static void AggregateOperators_Q12()
        {
            var products = ListGenerators.ProductsList;
            
            var result = from p in products
                        group p by p.Category into g
                        let maxPrice = g.Max(p => p.UnitPrice)
                        select new
                        {
                            Category = g.Key,
                            MostExpensiveProducts = g.Where(p => p.UnitPrice == maxPrice)
                        };
            
            Console.WriteLine("Products with most expensive price in each category:");
            foreach (var category in result)
            {
                Console.WriteLine($"\n{category.Category}:");
                foreach (var product in category.MostExpensiveProducts)
                {
                    Console.WriteLine($"  {product.ProductName} - ${product.UnitPrice}");
                }
            }
        }

        // 13. Get the average length of the words in dictionary_english.txt
        static void AggregateOperators_Q13()
        {
            string[] words = File.ReadAllLines("dictionary_english.txt");
            
            var avgLength = words.Average(w => w.Length);
            
            Console.WriteLine($"Average length of words: {avgLength:F2}");
        }

        // 14. Get the average price of each category's products
        static void AggregateOperators_Q14()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.GroupBy(p => p.Category)
                                .Select(g => new
                                {
                                    Category = g.Key,
                                    AveragePrice = g.Average(p => p.UnitPrice)
                                });
            
            Console.WriteLine("Average price per category:");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Category}: ${item.AveragePrice:F2}");
            }
        }

        #endregion

        #region LINQ - Ordering Operators

        // 1. Sort a list of products by name
        static void OrderingOperators_Q1()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.OrderBy(p => p.ProductName);
            
            Console.WriteLine("Products sorted by name:");
            foreach (var product in result)
            {
                Console.WriteLine(product.ProductName);
            }
        }

        // 2. Uses a custom comparer to do a case-insensitive sort of the words in an array
        static void OrderingOperators_Q2()
        {
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            
            var result = Arr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            
            Console.WriteLine("Words sorted case-insensitive:");
            foreach (var word in result)
            {
                Console.WriteLine(word);
            }
        }

        // 3. Sort a list of products by units in stock from highest to lowest
        static void OrderingOperators_Q3()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.OrderByDescending(p => p.UnitsInStock);
            
            Console.WriteLine("Products sorted by units in stock (high to low):");
            foreach (var product in result)
            {
                Console.WriteLine($"{product.ProductName}: {product.UnitsInStock} units");
            }
        }

        // 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself
        static void OrderingOperators_Q4()
        {
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            
            var result = Arr.OrderBy(w => w.Length).ThenBy(w => w);
            
            Console.WriteLine("Digits sorted by length then alphabetically:");
            foreach (var word in result)
            {
                Console.WriteLine(word);
            }
        }

        // 5. Sort first by word length and then by a case-insensitive sort of the words in an array
        static void OrderingOperators_Q5()
        {
            string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            
            var result = words.OrderBy(w => w.Length)
                             .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            
            Console.WriteLine("Words sorted by length then case-insensitive:");
            foreach (var word in result)
            {
                Console.WriteLine(word);
            }
        }

        // 6. Sort a list of products, first by category, and then by unit price, from highest to lowest
        static void OrderingOperators_Q6()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.OrderBy(p => p.Category)
                                .ThenByDescending(p => p.UnitPrice);
            
            Console.WriteLine("Products sorted by category, then by price (high to low):");
            foreach (var product in result)
            {
                Console.WriteLine($"{product.Category} - {product.ProductName}: ${product.UnitPrice}");
            }
        }

        // 7. Sort first by word length and then by a case-insensitive descending sort of the words in an array
        static void OrderingOperators_Q7()
        {
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            
            var result = Arr.OrderBy(w => w.Length)
                           .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            
            Console.WriteLine("Words sorted by length then case-insensitive descending:");
            foreach (var word in result)
            {
                Console.WriteLine(word);
            }
        }

        // 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array
        static void OrderingOperators_Q8()
        {
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            
            var result = Arr.Where(w => w.Length >= 2 && w[1] == 'i')
                           .Reverse();
            
            Console.WriteLine("Digits with second letter 'i' (reversed):");
            foreach (var word in result)
            {
                Console.WriteLine(word);
            }
        }

        #endregion

        #region LINQ - Transformation Operators

        // 1. Return a sequence of just the names of a list of products
        static void TransformationOperators_Q1()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.Select(p => p.ProductName);
            
            Console.WriteLine("Product names:");
            foreach (var name in result)
            {
                Console.WriteLine(name);
            }
        }

        // 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array
        static void TransformationOperators_Q2()
        {
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            
            var result = words.Select(w => new
            {
                Upper = w.ToUpper(),
                Lower = w.ToLower()
            });
            
            Console.WriteLine("Uppercase and lowercase versions:");
            foreach (var item in result)
            {
                Console.WriteLine($"Upper: {item.Upper}, Lower: {item.Lower}");
            }
        }

        // 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price
        static void TransformationOperators_Q3()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.Select(p => new
            {
                p.ProductName,
                p.Category,
                Price = p.UnitPrice,
                p.UnitsInStock
            });
            
            Console.WriteLine("Product properties (UnitPrice renamed to Price):");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.ProductName} - Category: {item.Category}, Price: ${item.Price}, Stock: {item.UnitsInStock}");
            }
        }

        // 4. Determine if the value of ints in an array match their position in the array
        static void TransformationOperators_Q4()
        {
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            
            var result = Arr.Select((num, index) => new
            {
                Number = num,
                InPlace = num == index
            });
            
            Console.WriteLine("Number: In-place?");
            foreach (var item in result)
            {
                Console.WriteLine($"{item.Number}: {item.InPlace}");
            }
        }

        // 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB
        static void TransformationOperators_Q5()
        {
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            
            var result = from a in numbersA
                        from b in numbersB
                        where a < b
                        select new { a, b };
            
            Console.WriteLine("Pairs where a < b:");
            foreach (var pair in result)
            {
                Console.WriteLine($"{pair.a} is less than {pair.b}");
            }
        }

        // 6. Select all orders where the order total is less than 500.00
        static void TransformationOperators_Q6()
        {
            var customers = ListGenerators.CustomersList;
            
            var result = customers.SelectMany(c => c.Orders)
                                 .Where(o => o.Total < 500);
            
            Console.WriteLine("Orders with total < 500:");
            foreach (var order in result)
            {
                Console.WriteLine($"Order ID: {order.OrderID}, Total: ${order.Total}");
            }
        }

        // 7. Select all orders where the order was made in 1998 or later
        static void TransformationOperators_Q7()
        {
            var customers = ListGenerators.CustomersList;
            
            var result = customers.SelectMany(c => c.Orders)
                                 .Where(o => o.OrderDate.Year >= 1998);
            
            Console.WriteLine("Orders made in 1998 or later:");
            foreach (var order in result)
            {
                Console.WriteLine($"Order ID: {order.OrderID}, Date: {order.OrderDate:yyyy-MM-dd}");
            }
        }

        #endregion

        #region LINQ - Partitioning Operators

        // 1. Get the first 3 orders from customers in Washington
        static void PartitioningOperators_Q1()
        {
            var customers = ListGenerators.CustomersList;
            
            var result = customers.Where(c => c.Region == "WA")
                                 .SelectMany(c => c.Orders)
                                 .Take(3);
            
            Console.WriteLine("First 3 orders from Washington:");
            foreach (var order in result)
            {
                Console.WriteLine($"Order ID: {order.OrderID}");
            }
        }

        // 2. Get all but the first 2 orders from customers in Washington
        static void PartitioningOperators_Q2()
        {
            var customers = ListGenerators.CustomersList;
            
            var result = customers.Where(c => c.Region == "WA")
                                 .SelectMany(c => c.Orders)
                                 .Skip(2);
            
            Console.WriteLine("All but first 2 orders from Washington:");
            foreach (var order in result)
            {
                Console.WriteLine($"Order ID: {order.OrderID}");
            }
        }

        // 3. Return elements starting from the beginning of the array until a number is hit that is less than its position
        static void PartitioningOperators_Q3()
        {
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            
            var result = numbers.TakeWhile((num, index) => num >= index);
            
            Console.WriteLine("Elements until number < position:");
            foreach (var num in result)
            {
                Console.WriteLine(num);
            }
        }

        // 4. Get the elements of the array starting from the first element divisible by 3
        static void PartitioningOperators_Q4()
        {
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            
            var result = numbers.SkipWhile(n => n % 3 != 0);
            
            Console.WriteLine("Elements starting from first divisible by 3:");
            foreach (var num in result)
            {
                Console.WriteLine(num);
            }
        }

        // 5. Get the elements of the array starting from the first element less than its position
        static void PartitioningOperators_Q5()
        {
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            
            var result = numbers.SkipWhile((num, index) => num >= index);
            
            Console.WriteLine("Elements starting from first element < position:");
            foreach (var num in result)
            {
                Console.WriteLine(num);
            }
        }

        #endregion

        #region LINQ - Quantifiers

        // 1. Determine if any of the words in dictionary_english.txt contain the substring 'ei'
        static void Quantifiers_Q1()
        {
            string[] words = File.ReadAllLines("dictionary_english.txt");
            
            bool hasEi = words.Any(w => w.Contains("ei"));
            
            Console.WriteLine($"Any word contains 'ei': {hasEi}");
        }

        // 2. Return a grouped list of products only for categories that have at least one product that is out of stock
        static void Quantifiers_Q2()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.GroupBy(p => p.Category)
                                .Where(g => g.Any(p => p.UnitsInStock == 0));
            
            Console.WriteLine("Categories with at least one product out of stock:");
            foreach (var group in result)
            {
                Console.WriteLine($"\n{group.Key}:");
                foreach (var product in group)
                {
                    Console.WriteLine($"  {product.ProductName} - Stock: {product.UnitsInStock}");
                }
            }
        }

        // 3. Return a grouped list of products only for categories that have all of their products in stock
        static void Quantifiers_Q3()
        {
            var products = ListGenerators.ProductsList;
            
            var result = products.GroupBy(p => p.Category)
                                .Where(g => g.All(p => p.UnitsInStock > 0));
            
            Console.WriteLine("Categories with all products in stock:");
            foreach (var group in result)
            {
                Console.WriteLine($"\n{group.Key}:");
                foreach (var product in group)
                {
                    Console.WriteLine($"  {product.ProductName} - Stock: {product.UnitsInStock}");
                }
            }
        }

        #endregion
    }

    #region Helper Classes (نماذج البيانات - هتحتاج تعدلها حسب الـ ListGenerators.cs بتاعك)

    // ده مجرد مثال للـ structure - عدّل حسب الـ classes الموجودة عندك
    public static class ListGenerators
    {
        public static List<Product> ProductsList { get; set; }
        public static List<Customer> CustomersList { get; set; }
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Customer
    {
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Region { get; set; }
        public Order[] Orders { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
    }

    #endregion
}
