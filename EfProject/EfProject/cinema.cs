using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace EfProject
{
    internal class cinema
    {

        moviesdbEntities dc = new moviesdbEntities();
        public void showallmovies()
        {
            //logic to show all 

            var res = from t in dc.Movies
                      select t;
            foreach (var item in res)
            {
                Console.WriteLine($"{item.movieid}{item.moviename} {item.actor}{item.actress}{item.YOR} ");
            }
        }
        public void showabyid(int id)
        {
            //logic to show by id
            //var res = dc.Movies.Where(t => t.movieid == id);
            //    foreach (var item in res)
            //{
            //    Console.WriteLine($"{item.movieid}{item.moviename} {item.actor}{item.actress}{item.YOR}");

            //}
            var res = dc.Movies.Where(t => t.movieid == id).FirstOrDefault();
            Console.WriteLine($"{res.movieid}{res.moviename} {res.actor}{res.actress}{res.YOR} ");

        }
        public void Addmovie()
        {
            //logic to add movies
            Movie m = new Movie()
            {
                movieid = 600,
                moviename = "robort",
                actor = "rajini",
                actress = "aamy",
                YOR = 2017

            };
            dc.Movies.Add(m);
            int i = dc.SaveChanges();
            Console.WriteLine("total records added is" + i);
        }
        public void Deletemovie(int id)
        {
            //logic to delete movies
            var res = dc.Movies.Where(t => t.movieid == id).FirstOrDefault();
            dc.Movies.Remove(res);
            int i = dc.SaveChanges();
            Console.WriteLine("total movie deletedd is" + i);



        }
        public void Updatemovie(int id)
        {
            //logic to update movies
            var res = dc.Movies.Where(t => t.movieid == id).FirstOrDefault();
            res.YOR = 2017;
            int i = dc.SaveChanges();//this will add to database
            Console.WriteLine("total records updated" + i);
        }
        public void showmoviebyid(int id)
        {

            var res = dc.mymoviebyid(id);
            foreach (var item in res)
            {
                Console.WriteLine($"{item.movieid}{item.moviename} {item.actor}{item.actress}{item.YOR} ");
            }

        }
        public void runsql()
        {
            //how to use sql queries
            var res = dc.Database.SqlQuery<Movie>("select * from movie where actor like '%h'");
            foreach (var item in res)
            {
                Console.WriteLine($"{item.movieid}{item.moviename} {item.actor}{item.actress}{item.YOR} ");
            }

        }

        public void dmlquery()
        {
            var i = dc.Database.ExecuteSqlCommand("insert into movie values (900,'DEMON','hasu','ravu',2019)");
            Console.WriteLine("total row inserted " + i);
        }

        public void displaylog()
        {
            //how to display log
            dc.Database.Log = Console.WriteLine;

        }
    }
}
