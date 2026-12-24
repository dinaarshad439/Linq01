
using System.Collections;
namespace Linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1)  Getting all products from the "Seafood" category

            //var l1 = Source.ProductList.Where(P => P.Category == "Seafood");

            //foreach (var item in l1) 
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice}");
            //}
            #endregion

            #region Q2)  Getting a list of only the product names from ProductList

            var l2 = Source.ProductList;
            foreach (var item in l2) { Console.WriteLine($"{item.ProductName}"); }

            #endregion
        }
    }
}
