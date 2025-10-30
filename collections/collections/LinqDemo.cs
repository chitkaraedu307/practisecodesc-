using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace collections
{
    internal class LinqDemo
    {
        public void Demo1()
        {
            string[] data = { "java", "c#", "c++", "Python" };
            var res = from t in data
                      where t.StartsWith("c")
                      select t;
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }

        }
        public void Demo2()
        {
            int[] data = { 10, 11, 12, 13, 14, 15 };
            var res = from t in data
                      where t % 2 == 0
                      select t;
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }

        }
        public void Demo3()
        {
            string[] data = { "java", "c#", "c++", "Python" };
            var res = from t in data
                      where t.StartsWith("c") && t.Length <= 2
                      select t;
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }
        }
        public void Demo4()
        {
            List<MyStudents> st = new List<MyStudents>()
            {
                new MyStudents() { Sid = 1, Sname = "bawan", Class = 4, TotalMarks = 92 },
                new MyStudents() { Sid = 2, Sname = "Kapil", Class = 4, TotalMarks = 90 },
                new MyStudents() { Sid = 3, Sname = "madhu", Class = 6, TotalMarks = 82 },
                new MyStudents() { Sid = 4, Sname = "Harshit", Class = 5, TotalMarks = 62 },
                new MyStudents() { Sid = 5, Sname = "ralu", Class = 1, TotalMarks = 92 },
                };


            //var res = from t in st
            //          where  t.Sname.EndsWith("n")
            //          select t;
            //foreach (var item in res) {
            //    Console.WriteLine($"{item.Sid} {item.TotalMarks}  {item.Class} {item.Sname}");
            //var res = from t in st
            //          where t.TotalMarks > 82
            //          orderby t.TotalMarks descending
            //          select t;

            //filter columns
            //var res = from t in st

            //          select new {t.Sid ,t.Sname};


            //how to give alias



            //foreach (var item in res)
            //{
            //    //Console.WriteLine($"{item.Sid} {item.Sname} {item.TotalMarks}  {item.Class} ");
            //    Console.WriteLine($"{item.studentid} {item.studentname}  ");
            //}


            //deferrred execution
            //var res = from t in st
            //          select t;
            //          st.Add(new MyStudents() { Sid =6,Sname="Moyan",Class =9,TotalMarks=80 });
            //foreach (var item in res)
            //{Console.WriteLine($"{item.Sid} {item.Sname} {item.TotalMarks}  {item.Class} ");
            //}
            //immidiate execution
            //var res = (from t in st
            //          select t).ToList();
            //          st.Add(new MyStudents() { Sid =6,Sname="Moyan",Class =9,TotalMarks=80 });
            //foreach (var item in res)
            //{Console.WriteLine($"{item.Sid} {item.Sname} {item.TotalMarks}  {item.Class} ");
            //}

            //query execution method
            //var res = from t in st
            //          where t.TotalMarks > 82
            //          orderby t.TotalMarks descending
            //          select t;


            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Sid} {item.Sname} {item.TotalMarks}  {item.Class} ");
            //}

            //lambda expression
            //var res = st.Where(t => t.TotalMarks > 85);

            //foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.Sid} {item.Sname} {item.TotalMarks}  {item.Class} ");
            //}

            //take(is equal to top)
            //var res = st.Take(3);

            //skip
            //var res = st.Skip(3);

            //takewhile
            //var res = st.TakeWhile(t => t.TotalMarks != 62);

            //skipwhile


            //var res = st.SkipWhile(t => t.TotalMarks != 62);

            //chaining model
            //var res = st.OrderByDescending (t => t.TotalMarks > 80).Take(2).Skip(1) ;


            //thenby
            var res = st.OrderByDescending(t => t.TotalMarks > 80).ThenBy(t => t.Class);
            foreach (var item in res)
            {
                Console.WriteLine($"{item.Sid} {item.Sname} {item.TotalMarks}  {item.Class} ");
            }


        }
        public void demo5()
        {
            int[] a = { 1, 2, 3, 4 };
            int[] b = { 5, 6, 7 };
            //var res = a.Except(b);
            //var res = a.Intersect(b);
            //var res = a.Union(b);
            var res = a.Distinct();
            foreach (var item in res) { Console.WriteLine(item); }
        }
    }
}

