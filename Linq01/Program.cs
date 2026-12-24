
using System.Collections;
namespace Linq01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1)  Getting all products from the "Seafood" category

            var l1 = Source.ProductList.Where(P => P.Category == "Seafood");

            foreach (var l in l1) 
            {
                Console.WriteLine($"{l.ProductName} - {l.UnitPrice}");
            }


            #endregion
        }
    }
}
