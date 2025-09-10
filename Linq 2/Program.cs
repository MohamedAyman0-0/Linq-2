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


        }
    }
}