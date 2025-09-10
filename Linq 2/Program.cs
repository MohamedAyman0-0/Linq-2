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

        }
    }
}