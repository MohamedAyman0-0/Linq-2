using Linq_2;
using System.Xml.Linq;


namespace Linq_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerators.ProductList;
            var customers = ListGenerators.CustomerList;
            var words = File.ReadAllLines("dictionary_english.txt");

            #region Restriction Q1: Find all products that are out of stock
            Console.WriteLine("\nQ1: Products out of stock");
            products.Where(p => p.UnitsInStock == 0)
                    .ToList().ForEach(Console.WriteLine);
            #endregion


            #region Restriction  Q2: Products in stock and cost more than 3.00 per unit
            Console.WriteLine("\nQ2: Products in stock & price > 3.00");
            products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M)
                    .ToList().ForEach(Console.WriteLine);
            #endregion

            #region Restriction Q3: Digits whose name is shorter than their value
            Console.WriteLine("\nQ3: Digits whose name length < value");
            string[] digitsArr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            digitsArr.Select((name, index) => new { index, name })
                     .Where(x => x.name.Length < x.index)
                     .ToList()
                     .ForEach(x => Console.WriteLine($"{x.index} - {x.name}"));
            #endregion
            #region Element Q1: Get first product out of stock
            Console.WriteLine("\nElement Q1: First product out of stock");
            Console.WriteLine(products.First(p => p.UnitsInStock == 0));
            #endregion
            #region Element Q2: First product whose Price > 1000, else null
            Console.WriteLine("\nElement Q2: First product price > 1000 or null");
            var firstExpensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(firstExpensive?.ToString() ?? "null");
            #endregion
            #region Element Q3: Retrieve the second number greater than 5
            Console.WriteLine("\nElement Q3: Second number > 5");
            int[] numsE = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            Console.WriteLine(numsE.Where(n => n > 5).Skip(1).First());
            #endregion
            int[] numsA = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            #region Aggregate Q1: Count odd numbers
            Console.WriteLine("\nAggregate Q1: Number of odd numbers");
            Console.WriteLine(numsA.Count(n => n % 2 == 1));
            #endregion

            #region Aggregate Q2: Customers and how many orders each has
            Console.WriteLine("\nAggregate Q2: Customers & order counts");
            customers.Select(c => new { c.CustomerName, c.Region, Orders = c.Orders.Length })
                     .ToList()
                     .ForEach(c => Console.WriteLine($"{c.CustomerName} | Region: {c.Region} | Orders: {c.Orders}"));
            #endregion
            #region Aggregate Q3: Categories and how many products each has
            Console.WriteLine("\nAggregate Q3: Categories & product counts");
            products.GroupBy(p => p.Category)
                    .Select(g => new { g.Key, Count = g.Count() })
                    .ToList()
                    .ForEach(g => Console.WriteLine($"{g.Key} - {g.Count}"));
            #endregion

            #region Aggregate Q4: Get the total of the numbers in an array
            Console.WriteLine("\nAggregate Q4: Total of numbers");
            Console.WriteLine(numsA.Sum());
            #endregion

            #region Aggregate Q5: Total characters in dictionary_english.txt
            Console.WriteLine("\nAggregate Q5: Total characters in dictionary");
            Console.WriteLine(words.Sum(w => w.Length));
            #endregion


            #region Aggregate Q6: Length of shortest word in dictionary
            Console.WriteLine("\nAggregate Q6: Shortest word length");
            Console.WriteLine(words.Min(w => w.Length));
            #endregion
            #region Aggregate Q7: Length of longest word in dictionary
            Console.WriteLine("\nAggregate Q7: Longest word length");
            Console.WriteLine(words.Max(w => w.Length));
            #endregion

            #region Aggregate Q8: Average length of words in dictionary
            Console.WriteLine("\nAggregate Q8: Average word length");
            Console.WriteLine(words.Average(w => w.Length));
            #endregion
            #region Aggregate Q9: Total units in stock for each categoryA
            Console.WriteLine("\nAggregate Q9: Units in stock per category");
            products.GroupBy(p => p.Category)
                    .Select(g => new { g.Key, Stock = g.Sum(p => p.UnitsInStock) })
                    .ToList()
                    .ForEach(g => Console.WriteLine($"{g.Key} - {g.Stock}"));
            #endregion
            #region Aggregate Q10: Cheapest price among each category's products
            Console.WriteLine("\nAggregate Q10: Cheapest price per category");
            products.GroupBy(p => p.Category)
                    .Select(g => new { g.Key, MinPrice = g.Min(p => p.UnitPrice) })
                    .ToList()
                    .ForEach(g => Console.WriteLine($"{g.Key} - {g.MinPrice}"));
            #endregion

            #region Aggregate Q11: Products with cheapest price in each category
            Console.WriteLine("\nAggregate Q11: Products with cheapest price per category");
            var minPriceGroups = from p in products
                                 group p by p.Category into g
                                 let minP = g.Min(p => p.UnitPrice)
                                 select new { g.Key, Prods = g.Where(p => p.UnitPrice == minP) };
            foreach (var g in minPriceGroups)
            {
                Console.WriteLine(g.Key);
                foreach (var p in g.Prods) Console.WriteLine($"   {p}");
            }
            #endregion
            #region Aggregate Q12: Most expensive price among each category's products
            Console.WriteLine("\nAggregate Q12: Most expensive price per category");
            products.GroupBy(p => p.Category)
                    .Select(g => new { g.Key, MaxPrice = g.Max(p => p.UnitPrice) })
                    .ToList()
                    .ForEach(g => Console.WriteLine($"{g.Key} - {g.MaxPrice}"));
            #endregion
            #region Aggregate Q13: Products with most expensive price in each category
            Console.WriteLine("\nAggregate Q13: Products with most expensive price per category");
            var maxPriceGroups = from p in products
                                 group p by p.Category into g
                                 let maxP = g.Max(p => p.UnitPrice)
                                 select new { g.Key, Prods = g.Where(p => p.UnitPrice == maxP) };
            foreach (var g in maxPriceGroups)
            {
                Console.WriteLine(g.Key);
                foreach (var p in g.Prods) Console.WriteLine($"   {p}");
            }
            #endregion
            #region Aggregate Q14: Average price of each category's products
            Console.WriteLine("\nAggregate Q14: Average price per category");
            products.GroupBy(p => p.Category)
                    .Select(g => new { g.Key, AvgPrice = g.Average(p => p.UnitPrice) })
                    .ToList()
                    .ForEach(g => Console.WriteLine($"{g.Key} - {g.AvgPrice}"));
            #endregion
            #region Set Q1: Unique category names from Product List
            Console.WriteLine("\nSet Q1: Unique categories");
            products.Select(p => p.Category).Distinct().ToList().ForEach(Console.WriteLine);
            #endregion
            #region Set Q2: Unique first letters from product and customer names
            Console.WriteLine("\nSet Q2: Unique first letters from products & customers");
            products.Select(p => p.ProductName[0])
                    .Union(customers.Select(c => c.CustomerName[0]))
                    .ToList()
                    .ForEach(Console.WriteLine);
            #endregion
            #region Set Q3: Common first letters from product and customer names
            Console.WriteLine("\nSet Q3: Common first letters");
            products.Select(p => p.ProductName[0])
                    .Intersect(customers.Select(c => c.CustomerName[0]))
                    .ToList()
                    .ForEach(Console.WriteLine);
            #endregion
            #region Set Q4: Product first letters not in customer names
            Console.WriteLine("\nSet Q4: Product first letters not in customers");
            products.Select(p => p.ProductName[0])
                    .Except(customers.Select(c => c.CustomerName[0]))
                    .ToList()
                    .ForEach(Console.WriteLine);
            #endregion
            #region Set Q5: Last three characters in each customer & product name
            Console.WriteLine("\nSet Q5: Last 3 characters of all customer & product names");
            products.Select(p => p.ProductName[^3..])
                    .Concat(customers.Select(c => c.CustomerName[^3..]))
                    .ToList()
                    .ForEach(Console.WriteLine);
            #endregion

            #region Partition Q1: First 3 orders from customers in Washington
            Console.WriteLine("\nPartition Q1: First 3 orders from WA customers");
            customers.Where(c => c.Region == "WA")
                     .SelectMany(c => c.Orders, (c, o) => new { c.CustomerName, c.Region, o.OrderID })
                     .Take(3)
                     .ToList()
                     .ForEach(x => Console.WriteLine($"{x.CustomerName} | Region: {x.Region} | OrderID: {x.OrderID}"));
            #endregion
            #region Partition Q2: All but first 2 orders from customers in Washington
            Console.WriteLine("\nPartition Q2: All but first 2 orders from WA customers");
            customers.Where(c => c.Region == "WA")
                     .SelectMany(c => c.Orders, (c, o) => new { c.CustomerName, c.Region, o.OrderID })
                     .Skip(2)
                     .ToList()
                     .ForEach(x => Console.WriteLine($"{x.CustomerName} | Region: {x.Region} | OrderID: {x.OrderID}"));
            #endregion
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            #region Partition Q3: Return elements until number < position
            Console.WriteLine("\nPartition Q3: Until number < position");
            numbers.TakeWhile((n, idx) => n >= idx).ToList().ForEach(Console.WriteLine);
            #endregion
            #region Partition Q4: Elements from first divisible by 3
            Console.WriteLine("\nPartition Q4: From first divisible by 3");
            numbers.SkipWhile(n => n % 3 != 0).ToList().ForEach(Console.WriteLine);
            #endregion
            #region Partition Q5: Elements from first less than position
            Console.WriteLine("\nPartition Q5: From first less than position");
            numbers.SkipWhile((n, idx) => n >= idx).ToList().ForEach(Console.WriteLine);
            #endregion
            #region Quantifier Q1: Any dictionary word contains 'ei'
            Console.WriteLine("\nQuantifier Q1: Any dictionary word contains 'ei'");
            Console.WriteLine(words.Any(w => w.Contains("ei")));
            #endregion
            #region Quantifier Q2: Categories with at least one product out of stock
            Console.WriteLine("\nQuantifier Q2: Categories with at least one product out of stock");
            products.GroupBy(p => p.Category)
                    .Where(g => g.Any(p => p.UnitsInStock == 0))
                    .Select(g => g.Key)
                    .ToList()
                    .ForEach(Console.WriteLine);
            #endregion

            #region Quantifier Q3: Categories with all products in stock
            Console.WriteLine("\nQuantifier Q3: Categories with all products in stock");
            products.GroupBy(p => p.Category)
                    .Where(g => g.All(p => p.UnitsInStock > 0))
                    .Select(g => g.Key)
                    .ToList()
                    .ForEach(Console.WriteLine);
            #endregion
        }
    }
}