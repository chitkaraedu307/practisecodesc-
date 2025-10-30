using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ado.net
{
    internal class connecteddemo
    {
        public void display()
        {
            SqlConnection con = new SqlConnection("Integrated Security=true;server=WKSBAN36KELTR19\\SQLEXPRESS;database=SQLDAY1");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * from CUSTOMERS", con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                Console.WriteLine($"{dr[0]} |{dr[1]} |{dr[2]}"); //column index
            }
            con.Close();
        }
        public void insert()
        {
            SqlConnection con = new SqlConnection("Integrated Security=true;server=WKSBAN36KELTR19\\SQLEXPRESS;database=SQLDAY1");
            con.Open();
            SqlCommand cmd = new SqlCommand("insert into CUSTOMERS VAlues(500,'vijay',28,'Delhi')", con);
            int row = cmd.ExecuteNonQuery();
            Console.WriteLine($"total no of row inserted {row}");
            con.Close();
        }
        public void delete()
        {
            SqlConnection con = new SqlConnection("Integrated Security=true;server=WKSBAN36KELTR19\\SQLEXPRESS;database=SQLDAY1");
            con.Open();
            SqlCommand cmd = new SqlCommand("Delete from CUSTOMERS WHERE cid =500", con);
            int row = cmd.ExecuteNonQuery();
            Console.WriteLine($"total no of row DELETED {row}");
            con.Close();

        }
        public void showdata()
        {
            SqlConnection con = new SqlConnection("Integrated Security=true;server=WKSBAN36KELTR19\\SQLEXPRESS;database=SQLDAY1");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * from CUSTOMERS;select * from orders", con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                Console.WriteLine($"{dr[0]} |{dr[1]} |{dr[2]} |{dr[3]}"); //column index
            }
            //con.Close();

            //SqlCommand cmd1 = new SqlCommand("Select * from orders", con);
            //con.Open();
            //SqlDataReader dr1 = cmd.ExecuteReader();
            dr.NextResult();//we can print from one query to another
            Console.WriteLine("=========================================================");
            while (dr.Read())
            {

                Console.WriteLine($"{dr[0]} |{dr[1]} |{dr[2]} |{dr[3]}|{dr[4] }|{dr[5]}"); //column index
            }
            con.Close();

        }
        public void procedure()
        {
            SqlConnection con = new SqlConnection("Integrated Security=true;server=WKSBAN36KELTR19\\SQLEXPRESS;database=SQLDAY1");
            con.Open();
            SqlCommand cmd = new SqlCommand("MyorderProc", con);
            SqlParameter p1 = new SqlParameter("@id", 2);
            cmd.Parameters.Add(p1);
            cmd.CommandType =System.Data.CommandType.StoredProcedure;

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {

                Console.WriteLine($"{dr[0]} |{dr[1]} |{dr[2]} |{dr[3]}|{dr[4]}|{dr[5]}"); //column index
            }
            con.Close();

        }
    }
}
