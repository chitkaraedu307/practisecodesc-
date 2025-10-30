using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace moviesassignment
{
    internal class qus
    {
        List<Movies> li = new List<Movies>()
{
new Movies(){ MovieId=100, MovieName="Bahubali", Actor="Prabhas", Actress="Tamanna",
YOR=2015 },
new Movies(){ MovieId=200, MovieName="Bahubali2", Actor="Prabhas", Actress="Anushka",
YOR=2017 },
new Movies(){ MovieId=300, MovieName="Robot", Actor="Rajini", Actress="Aish", YOR=2010 },
new Movies(){ MovieId=400, MovieName="3 idiots", Actor="Amir", Actress="kareena", YOR=2009 },
new Movies(){ MovieId=500, MovieName="Saaho", Actor="Prabhas", Actress="shraddha",
YOR=2019 },
};

        public void q1()
        {
            var res = li.Where(t => t.Actor.Contains("Prabhas"));
            foreach (var item in res)
            {
                Console.WriteLine($"{item.MovieId} {item.MovieName} {item.Actor} {item.Actress}");
            }
        }
        public void q2()
        {
            var res = li.Where(t => t.YOR.Equals(2019));
            foreach (var item in res)
            {
                Console.WriteLine($"{item.MovieId} {item.MovieName} {item.Actor} {item.Actress}");
            }
        }
        public void q3()
        {
            var res = li.Where(t => t.Actor.Contains("Prabhas") && t.Actress.Contains("Anushka"));
            foreach (var item in res)
            {
                Console.WriteLine($"{item.MovieId} {item.MovieName} {item.Actor} {item.Actress}");
            }
        }

        public void q4()
        {
            var res = li.Where(t => t.Actor.Contains("Prabhas"));
            foreach (var item in res)
            {
                Console.WriteLine($" {item.Actress}");
            }
        }

        public void q5()
        {
            var res = li.Where(t => t.YOR >= (2010) && t.YOR <= (2018));
            foreach (var item in res)
            {
                Console.WriteLine($" {item.MovieName}");
            }
        }
        public void q6()
        {
            var res = li.OrderByDescending(t => t.YOR);
            foreach (var item in res)
            {
                Console.WriteLine($"{item.MovieId} {item.MovieName} {item.Actor} {item.Actress}");
            }

        }
        public void q7()
        {
            var res = li.GroupBy(t => t.Actor).Select(g => new { Actor = g.Key, Movies = g.Count() });

            foreach (var item in res)
            {
                Console.WriteLine($"{item.Movies} {item.Actor}");
            }

        }
        public void q8()
        {
            var res = li.Where(t => t.MovieName.Length > 5);

            foreach (var item in res)
            {
                Console.WriteLine($"{item.MovieName} ");
            }
        }
        public void q9()
        {
            var res = li.Where(t => t.YOR == 2017 || t.YOR == 2009 || t.YOR == 2019);
            foreach (var item in res)
            {
                Console.WriteLine($"{item.Actress}  {item.Actor}");
            }
        }

        public void q10()
        {
            var res = li.Where(t => t.MovieName.StartsWith("B") && t.MovieName.EndsWith("i"));
            foreach (var item in res)
            {
                Console.WriteLine($"{item.MovieName} ");
            }
        }

        public void q11()
        {
            var res = li.Where(t => t.Actor != "Rajini");
            foreach (var item in res)
            {
                Console.WriteLine($"{item.Actress}  ");
            }
        }

        public void q12()
        {var res =from t in li
                  select new {MovieName =t.MovieName , Cast=t.Actor,t.Actress};
           foreach (var item in res)
            {
                Console.WriteLine($"{item.MovieName} {item.Actress}-{item.Cast}");
            }
        }

        public void q13()
        {
            int[] numbers = { 1, 4, 9, 16, 25, 36 };
            var res = from t in numbers
                      where t % 2 == 0
                      select t;
            foreach
                (var item in res)
            {
                Console.WriteLine(item);
            }
        }

        public void q14()
        {
            string[] st = { "India", "Srilanka", "canada", "Singapore" };
            var res = from t in st
                      orderby t.Length
                      select t;
            foreach (
                var item in res)
                Console.WriteLine(item);
        }

        List<Products> fi = new List<Products>()
{
new Products() { pid = 100, pname = "book", price = 1000, qty = 5 },
new Products() { pid = 200, pname = "cd", price = 2000, qty = 6 },
new Products() { pid = 300, pname = "toys", price = 3000, qty = 5 },
new Products() { pid = 400, pname = "mobile", price = 8000, qty = 6 },
new Products() { pid = 600, pname = "pen", price = 200, qty = 7 },
new Products() { pid = 700, pname = "tv", price = 30000, qty = 7 },
};
        public void q15()
        {
            var res = fi.OrderBy(t => t.price).Take(2).Skip(1);
            foreach (var item in res)
            {
                Console.WriteLine($"{item.price}");
            }
        }
        public void q16()
        {
            var res = fi.OrderBy(t => t.price).Take(3);
            foreach (var item in res)
            {
                Console.WriteLine($"{item.price}");
            }
        }
        public void q17()
        {
            var res = fi.GroupBy(t => t.pname.Contains("o")).Select(g => new { pname = g.Key, price = g.Sum(c => c.price) });
            foreach(var item in res)
            { Console.WriteLine($" {item.price}"); }
        }
        public void q18()
        {
            var res = fi.Where(t => t.pname.EndsWith("e"));
            foreach (var item in res)
            { Console.WriteLine($"{item.pname} {item.pid}"); }
        }

        public void q19()
        {
            var res = fi.GroupBy(t => t.qty).Select(g => new { qty = g.Key, price = g.Max(c => c.price) });
            foreach (var item in res)
            { Console.WriteLine($" {item.price} {item.qty}"); }
        }
    }
}
