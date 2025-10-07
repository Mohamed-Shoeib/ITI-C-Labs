using System.ComponentModel;
using static LINQ_Lab_1.ListGenerator;
namespace LINQ_Lab_1
{
    internal class Program
    {
        static void Main1()
        {
            //var res = ProductList.Where(p => p.UnitsInStock == 0)
            //                     .OrderByDescending(p=> p .UnitPrice)
            //                     .ThenBy(p => p.ProductName);

            //var res2 = from p in ProductList
            //           where p.UnitsInStock == 0
            //           select new {name =  p.ProductName, price =  p.UnitPrice };

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
        }
        static void Main(string[] args)
        {
            // LINQ - Restriction Operators

            // 1 -
            var res = ProductList.Where(p => p.UnitsInStock == 0);

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            // 2 - 

            var res2 = ProductList.Where(p => p.UnitsInStock != 0 && p.UnitPrice > 3.00m);
            //foreach (var item in res2)
            //{
            //    Console.WriteLine(item);
            //}

            // 3 - 

            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var res3 = Enumerable.Range(0, Arr.Length)
                                 .Where(num => Arr[num].Length < num)
                                 .Select(num => new { Number = num, Name = Arr[num] });

            //foreach(var item in res3)
            //{
            //    Console.WriteLine(item);
            //}


            // LINQ - Element Operators

            // 1 - 

            var res4 = ProductList.First(s => s.UnitsInStock == 0);
            //Console.WriteLine(res4);

            // 2 - 

            var res5 = ProductList.FirstOrDefault(s => s.UnitPrice > 1000);
            //Console.WriteLine(res5);

            // 3 -

            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var secondNumber = Arr2.Where(num => num > 5).OrderBy(n => n).Skip(1).First();

            //Console.WriteLine(secondNumber);


            // LINQ - Set Operators

            // 1- 

            var unique = ProductList.Select(p => p.ProductName).Distinct();

            //foreach(var item in unique)
            //{
            //    Console.WriteLine(item);
            //}

            // 2 - 

            var uniquelettes = ProductList.Select(p => p.ProductName.First()).Union(CustomerList.Select(c => c.CompanyName.First())).Distinct();
            //foreach (var item in uniquelettes)
            //{
            //    Console.WriteLine(item);
            //}

            // 3- 

            var common = ProductList.Select(p => p.ProductName.First()).Intersect(CustomerList.Select(c => c.CompanyName.First()).Distinct());

            //foreach ( var item in common)
            //{
            //    Console.WriteLine(item);
            //}

            // 4 - 

            var except = ProductList.Select(p => p.ProductName.First()).Except(CustomerList.Select(c => c.CompanyName.First()).Distinct());

            //foreach(var item in except)
            //{
            //    Console.WriteLine(item);
            //}

            // 5 -

            var last3chars = ProductList.Select(p => p.ProductName.Substring(p.ProductName.Length - 3))
                                        .Concat(CustomerList.Select(c => c.CompanyName.Substring(c.CompanyName.Length - 3)));

            //foreach ( var item in last3chars )
            //{
            //    Console.WriteLine(item);
            //}

            // LINQ - Aggregate Operators

            // 1 -

            int[] Arrnums = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var res8 = Arrnums.Count();

            //Console.WriteLine(res8);

            // 2 - 

            var res9 = CustomerList.Select(c => new { c.CustomerID, orderCount = c.Orders.Count() });

            //foreach( var item in res9)
            //{
            //    Console.WriteLine(item);
            //}

            // 3 - 

            var res10 = ProductList.Select(p => new { p.Category, ProductCount = p.UnitsInStock });

            //foreach (var item in res10)
            //{
            //    Console.WriteLine(item);
            //}

            // 4 - 

            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var sum = Arr3.Sum();

            //Console.WriteLine(sum);

            // 5 -

            string[] words = File.ReadAllLines(@"E:\ITI\C# Labs\LINQ\dictionary_english.txt");
            int totalchars = words.Sum(w => w.Length);
            //Console.WriteLine(totalchars);

            // 6 - 

            var totalunits = ProductList.GroupBy(p => p.Category)
                .Select(p => new { Category = p.Key, TotalUnitsInStock = p.Sum(p => p.UnitsInStock) });

            //foreach ( var item in totalunits )
            //{
            //    Console.WriteLine(item);
            //}

            // 7 - 

            int shortestLength = words.Min(w => w.Length);
            //Console.WriteLine(shortestLength);

            // 8 - Get the cheapest price among each category's products

            var cheapset = ProductList.GroupBy(p => p.Category)
                                      .Select(p => new { Category = p.Key, price = p.Min(p => p.UnitPrice) });

            //foreach ( var item in cheapset)
            //{
            //    Console.WriteLine(item);
            //}

            // 9 - 

            var cheapestProducts =
                           from p in ProductList
                           group p by p.Category into g
                           let minPrice = g.Min(x => x.UnitPrice)
                           from prod in g
                           where prod.UnitPrice == minPrice
                           select new { Category = g.Key, ProductName = prod.ProductName,
                               UnitPrice = prod.UnitPrice
                           };

            //foreach (var item in cheapestProducts)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Product: {item.ProductName}, Price: {item.UnitPrice}");
            //}


            // 10 -
            var LongestLength = words.Max(w => w.Length);
            //Console.WriteLine(LongestLength);

            // 11 - 

            var expensive = ProductList.GroupBy(p => p.Category)
                                      .Select(p => new { Category = p.Key, price = p.Max(p => p.UnitPrice) });

            //foreach (var item in expensive)
            //{
            //    Console.WriteLine(item);
            //}

            // 12 -

            var ExpensiveProducts =
                            from p in ProductList
                            group p by p.Category into g
                            let maxPrice = g.Max(x => x.UnitPrice)
                            from prod in g
                            where prod.UnitPrice == maxPrice
                            select new { g.Key, prod.ProductName, prod.UnitPrice };

            //foreach (var item in ExpensiveProducts)
            //{
            //    Console.WriteLine(item);
            //}

            // 13 - 

            var averageLength = words.Max(w => w.Length);
            //Console.WriteLine(averageLength);

            //14 - 
            var average = ProductList.GroupBy(p => p.Category)
                                      .Select(p => new { Category = p.Key, price = p.Average(p => p.UnitPrice) });
            //foreach( var item in average)
            //{
            //    Console.WriteLine(item);
            //}



            // LINQ - Ordering Operators

            // 1 - 

            var sortproduct = ProductList.OrderBy(s => s.ProductName);
            //foreach( var item in sortproduct)
            //{
            //    Console.WriteLine(item);
            //}

            // 3 - 

            var sortfromheights = ProductList.OrderByDescending(s => s.UnitsInStock);
            //foreach ( var item in sortfromheights)
            //{
            //    Console.WriteLine(item);
            //}

            // 4 - 

            string[] Arrnumbers = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var sortbylength = Arrnumbers.OrderBy(name => name.Length).ThenBy(name => name);
            //foreach (var item in sortbylength)
            //{
            //    Console.WriteLine(item);
            //}

            // 5 - 
            string[] wordfruits = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortfruits = wordfruits.OrderBy(name => name.Length).ThenBy(name => name, StringComparer.OrdinalIgnoreCase);

            //foreach (var item in sortfruits)
            //{
            //    Console.WriteLine(item);
            //}

            // 6 - 

            var result2 = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var item in result2)
            //    { Console.WriteLine(item); }

            // 7 - 

            string[] Arrfruits = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortarrayfruits = Arrfruits.OrderBy(name => name.Length).ThenByDescending(name => name, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in sortarrayfruits)
            //{
            //    Console.WriteLine(item);
            //}

            // 8 - 

            string[] ArrofI = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var listI = ArrofI.Where(word => word[1] == 'i').Reverse();

            //foreach (string item in listI)
            //{
            //    Console.WriteLine(item);
            //}


            //  LINQ - Partitioning Operators

            // 1 - 

            var orderfromwash = CustomerList.Where(name => name.City == "Washington").Take(3);

            //foreach(var item in orderfromwash)
            //{
            //    Console.WriteLine(item);
            //}

            // 2 - 

            var orderfromwash2 = CustomerList.Where(name => name.City == "Washington").Skip(3);

            //foreach (var item in orderfromwash2)
            //{
            //    Console.WriteLine(item);
            //}

            // 3 - 

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var nums = numbers.TakeWhile((num, index) => num >= index);

            //foreach (var number in nums)
            //{
            //    Console.WriteLine(number);
            //}

            // 4 - 

            var eleemntdivideby3 = numbers.SkipWhile((num) => num % 3 != 0);

            //foreach(var item in eleemntdivideby3)
            //{
            //    Console.WriteLine(item);
            //}

            // 5 - 

            var elementhaslessposition = numbers.SkipWhile((num, index) => num >= index);

            //foreach( var item in elementhaslessposition)
            //{
            //    Console.WriteLine(item);
            //}


            // LINQ - Projection Operators

            // 1 - 

            var sequence = ProductList.Select(name => name.ProductName);
            //foreach(var name in sequence)
            //{
            //    Console.WriteLine(name);
            //}

            // 2 - 

            string[] words2 = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            var upperandsmallseq = words2.Select(word => new { upper = word.ToUpper() , lower = word.ToLower() });
            //foreach (var word in upperandsmallseq)
            //{
            //    Console.WriteLine(word);
            //}

            // 3 -

            var produceseq = ProductList.Select(seq => new { productname = seq.ProductName, price = seq.UnitPrice });
            //foreach(var item in produceseq)
            //{
            //    Console.WriteLine(item);
            //}

            // 4 -  

            int[] Arr10 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var rightposition = Arr10.Where((num,index) => num == index);
            //foreach(var item in rightposition)
            //{
            //    Console.WriteLine(item);
            //}

            // 5 -  

            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var pairs =
                         from a in numbersA
                         from b in numbersB
                         where a < b
                         select(new { A = a, B = b});


            //foreach (var item in pairs)
            //{
            //    Console.WriteLine($"{item.A} < {item.B}");
            //}

            // 6 - 

            var totalorder = ProductList.Where(p => p.UnitPrice < 500).Select(p => new { productname = p.ProductName, price = p.UnitPrice });
            //foreach (var item in totalorder)
            //{
            //    Console.WriteLine(item);   
            //}
            var orders1998 = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);

            //foreach (var order in orders1998)
            //{
            //    Console.WriteLine(order);
            //}

            // LINQ - Quantifiers

            // 1 - 

            //string[] Readwords = File.ReadAllLines(@"E:\dictionary_english.txt");

            //var read = Readwords.Any(word => word.Contains("ei"));

            //Console.WriteLine(read);

            // 2 - 

            var listofProduct = ProductList.GroupBy(e => e.Category).Where(e => e.Any(e=> e.UnitsInStock == 0));

            //foreach(var category in listofProduct)
            //{
            //    Console.WriteLine(category.Key);
            //    {
            //        foreach(var item in category)
            //        {
            //            Console.WriteLine(item);
            //        }
            //    }
            //}

            // 3 -

            var listofallproduct = ProductList.GroupBy(e => e.Category).Where(e => e.All(e => e.UnitsInStock != 0));
            //foreach (var category in listofallproduct)
            //{
            //    Console.WriteLine(category.Key);
            //    foreach (var item in category)
            //    {
            //        Console.WriteLine(item);
            //    }
            //}

            // LINQ - Grouping Operators

            // 

            var reminderof5 = numbers.GroupBy(n => n % 5 == 0);

            //foreach (var group in reminderof5)
            //{
            //    Console.WriteLine($"Numbers with remainder {group.Key}");
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine(item);
            //    }

            //}

            // 2 - 

            string[] Arrgroup = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };

            var grouped = Arrgroup.Select(w => w.Trim()).GroupBy(w => w, new AnagramComparer());

            //foreach (var group in grouped)
            //{
            //    Console.WriteLine($"Group: {group.Key}");
            //    foreach (var word in group)
            //    {
            //        Console.WriteLine($"  {word}");
            //    }
            //    Console.WriteLine();
            //}

        }
    }
}
