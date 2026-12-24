
using System.Collections;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;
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

            //var l2 = Source.ProductList;
            //foreach (var item in l2) { Console.WriteLine($"{item.ProductName}"); }

            #endregion

            #region Q3) Sorting all products by UnitPrice (ascending)

            //var l3 = Source.ProductList.OrderBy(p => p.UnitPrice);
            //foreach (var item in l3) { Console.WriteLine($"{item.ProductName} - {item.UnitPrice}"); }
            #endregion

            #region Q4)  Getting all products where UnitPrice is between 10 and 30 

            //var l4 = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            //foreach (var item in l4) { Console.WriteLine($"{item.ProductName} - {item.UnitPrice}"); }
            #endregion

            #region Q5) Getting all products that are in stock (UnitsInStock > 0) and belong to the "Condiments" category.

            //var l5 = Source.ProductList.Where(
            //    p => p.UnitsInStock > 0 && 
            //    p.Category != null && 
            //    p.Category.IndexOf("Condiments", StringComparison.OrdinalIgnoreCase)>0 );

            //foreach (var item in l5) { Console.WriteLine($"{item.ProductName} - {item.UnitPrice} - {item.UnitsInStock} - {item.Category}"); }
            #endregion

            #region Q6) Anonymous type with Name, Price, and StockStatus

            //var l6 = Source.ProductList.Select(
            //    p => new
            //    {
            //        Name = p.ProductName,
            //        Price = p.UnitPrice,
            //        StockStatus = p.UnitsInStock > 0 ? "Avaliable" : "Out of Stock",
            //    }
            //    );

            //foreach (var item in l6) {Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");}

            #endregion

            #region Q7) Printing each product's name along with its position (1-based) in the list

            //var l7 = Source.ProductList.
            //    Select((p, index) => $"{index + 1}.{p.ProductName}");
            //foreach (var item in l7) { Console.WriteLine(item); }
            #endregion

            #region Q8) Sorting ProductList by Category ascending, then within each category, sort by UnitPrice descending. 
            //var l8 = Source.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in l8) { Console.WriteLine($"{item.ProductName} - {item.Category} - {item.UnitPrice} "); }
            #endregion

            #region Q9) Getting all products from the "Beverages" category, sorted by UnitsInStock descending.

            //var l9 = Source.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in l9) { Console.WriteLine($"{item.ProductName} - {item.UnitsInStock} "); }
            #endregion

            #region Q10) Query syntax with compound from clause: orders in 1997 or later

            //var l10 =
            //    from Customer in Source.CustomerList
            //    from Order in Customer.Orders
            //    where Order.OrderDate.Year >= 1997
            //    select new { Customer.CustomerID, Order.OrderDate };
            //foreach (var item in l10) { Console.WriteLine($"{item.CustomerID} | {item.OrderDate}"); }
            #endregion

            #region Q11) Showing position number alongside ProductName
            //var l11 = Source.ProductList.Select((p, index) => new { Position = index + 1, p.ProductName });
            //foreach (var item in l11) { Console.WriteLine($"{item.Position}.{item.ProductName}"); }
            #endregion

            #region Q12) Sorting first by-word length and then by a case -insensitive sort of the words in an array. 

            //string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var l12 = arr.OrderBy(p => p.Length).ThenBy(p => p, StringComparer.OrdinalIgnoreCase);

            //foreach (var item in l12){ Console.WriteLine(item); }
            #endregion

            #region Q13) Creating a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array
           
            string[] digits = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven" };

            var l13 = digits.Where(p => p.Length > 1 && p[1] == 'i');

            foreach (var digit in l13) { Console.WriteLine(digit); }
            #endregion
        }
    }
}
