using ConsoleApp1.DataSet;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region var implement in compileTime
            ////var not parmerter not return type and not nullable
            ////but local value
            ////var x;//not valid
            ////var x = null;//not vaild   
            //var y = 5;
            // var y = "yohana";
            #endregion
            #region Dynamic implement in run time
            //dynamic x;
            //x = 5;
            //x = "yohana";
            #endregion
            //extentin
            //int x = 12345;   
            //int y = x.ReverceNumber();
            //Console.WriteLine(y);
            #region
            //Anonymous type
            //var Emplye = new { Id = 5, Name = "yohana", salary = 71000 };
            //var Emplye2 = new { Id = 4, Name = "hana", salary = 72000 };
            //Console.WriteLine(Emplye.GetType());

            //Console.WriteLine(Emplye2.GetType());
            #endregion
            ////List<int> mom = new List<int>() { 1, 2, 6, 3, 4, 7, 9 };
            ////List<int> you = mom.Where(num => num % 2 == 1).ToList();
            #region linq (language integrated quary) type 
            ////LINQ  type(fluent,Quare)
            //// fluent
            //var odd = mom.Where(m => m % 2 == 1);
            //foreach(int x in odd)
            //{
            //    Console.WriteLine(x);
            //}
            ////quere
            //var odd3 = from n in mom
            //           where n % 2 == 1
            //           select n;
            //foreach(int j in odd3)
            //{
            //    Console.WriteLine(j);
            //}
            #endregion
            #region explicity and immplicity
            //explicity
            ////List<int> num = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            ////var odd = num.Where(b => b % 2 == 1);
            ////num.AddRange(new[] { 11, 12, 13, 50, 40 });
            ////foreach(int k in odd)
            ////{
            ////    Console.WriteLine(k);
            ////}
            ///implicity
            ////var odd2 = num.Where(l => l % 2 == 1).ToList();
            ////num.AddRange(new[] { 11, 15, 13, 80, 70 });

            ////foreach (int k2 in odd2)
            ////{
            ////    Console.WriteLine(k2);
            ////}
            #endregion
            //Console.WriteLine(ListGeneric.listprodict[0]);
            //Console.WriteLine(ListGeneric.listCustomers[0]);

            //int x = 12345;
            //int y = x.ReverceNumber();
            //Console.WriteLine(y);
            #region
            //Anonymous type
            //var Emplye = new { Id = 5, Name = "yohana", salary = 71000 };
            //var Emplye2 = new { Id = 4, Name = "hana", salary = 72000 };
            //Console.WriteLine(Emplye.GetType());

            //Console.WriteLine(Emplye2.GetType());
            #endregion
            ////List<int> mom = new List<int>() { 1, 2, 6, 3, 4, 7, 9 };
            ////List<int> you = mom.Where(num => num % 2 == 1).ToList();
            #region linq (language integrated quary) type 
            ////LINQ  type(fluent,Quare)
            //// fluent
            //var odd = mom.Where(m => m % 2 == 1);
            //foreach(int x in odd)
            //{
            //    Console.WriteLine(x);
            //}
            ////quere
            //var odd3 = from n in mom
            //           where n % 2 == 1
            //           select n;
            //foreach(int j in odd3)
            //{
            //    Console.WriteLine(j);
            //}
            #endregion
            #region explicity and immplicity
            //explicity
            ////List<int> num = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            ////var odd = num.Where(b => b % 2 == 1);
            ////num.AddRange(new[] { 11, 12, 13, 50, 40 });
            ////foreach(int k in odd)
            ////{
            ////    Console.WriteLine(k);
            ////}
            ///implicity
            ////var odd2 = num.Where(l => l % 2 == 1).ToList();
            ////num.AddRange(new[] { 11, 15, 13, 80, 70 });

            ////foreach (int k2 in odd2)
            ////{
            ////    Console.WriteLine(k2);
            ////}
            #endregion

            //Console.WriteLine(ListGeneric.listCustomers[0]);
            //Console.WriteLine(ListGeneric.listprodict[0]);
            //categories two type (fullient and quere)
            //fullient
            //  var result = ListGeneric.listprodict.Where(p => p.UnitsInStock == 0);
            //quere
            //var result = from v in ListGeneric.listprodict
            //             where v.UnitsInStock == 0
            //             select v;
            //var result = ListGeneric.listprodict.Where((p, i) => i < 10 && p.UnitsInStock == 0);

            //foreach (var item in result)
            //{ Console.WriteLine(item);
            //}



            ////2-TYPE OF CATEGORIOUS //ORDERBY
            //var result = ListGeneric.listprodict.OrderBy(p => p.UnitPrice).ThenBy(p => p.UnitsInStock);
            ////var result = from b in ListGeneric.listprodict
            ////             orderby b.UnitPrice , b.UnitsInStock
            ////             select b;

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            //selection
            //var re = ListGeneric.listprodict.Select(p => p.ProductID);
            //foreach (var item in re)
            //{
            //    Console.WriteLine(item);


            //}
            ////var re = ListGeneric.listprodict.Where(p => p.UnitsInStock > 0).
            ////      Select(p => new
            ////      {
            ////          Id=p.ProductID,
            ////          name=p.ProductName,
            ////          oldprices=p.UnitPrice,
            ////          newprice=(p.UnitPrice-(p.UnitPrice*.1M))

            ////      });
            ////foreach (var item in re)
            ////{
            ////    Console.WriteLine(item);


            ////}
            //var re = ListGeneric.listprodict.First();

            //var re = ListGeneric.listprodict.FirstOrDefault();
            var re = ListGeneric.listprodict.LastOrDefault();
            Console.WriteLine(re);
            var er = ListGeneric.listprodict.ElementAt(0);
            var er2 = ListGeneric.listprodict.ElementAtOrDefault(0);








        }
    }
}
