using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ado.net
{
    internal class Disconnecteddemo
    {
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        SqlDataAdapter db;
        public void showdata()
        {
            SqlConnection con = new SqlConnection("Integrated Security=true;server=WKSBAN36KELTR19\\SQLEXPRESS;database=SQLDAY1");
            db = new SqlDataAdapter("select * from Customers", con);
            db.MissingSchemaAction = MissingSchemaAction.AddWithKey;//copy primary key data also
            SqlCommandBuilder cm = new SqlCommandBuilder(db);
            db.Fill(ds, "c");//c requires define name the table so there is no confusion it run query and storeoutput in datasets

            //Console.WriteLine(ds.Tables["c"].Rows[0][0]);
            //Console.WriteLine(ds.Tables["c"].Rows[0][1]);
            //Console.WriteLine(ds.Tables["c"].Rows[0][2]);
            //Console.WriteLine(ds.Tables["c"].Rows[0][3]);//rows[row][column]

            dt = ds.Tables["c"];
            for (int i = 0; i < dt.Rows.Count; i++)
            {

                Console.WriteLine(dt.Rows[i][0]);
                Console.WriteLine(dt.Rows[i][1]);
                Console.WriteLine(dt.Rows[i][2]);
                Console.WriteLine(dt.Rows[i][3]);

                Console.WriteLine("=============");
            }


        }
        public void search()
        {
            Console.WriteLine("enter the id");
            int id = int.Parse(Console.ReadLine());
            DataRow dr = dt.Rows.Find(id);
            Console.WriteLine(dr[0]);
            Console.WriteLine(dr[1]);
            Console.WriteLine(dr[2]);
            Console.WriteLine(dr[3]);


        }
        public void delete()
        {
            Console.WriteLine("enter the id");
            int id = int.Parse(Console.ReadLine());
            DataRow dr = dt.Rows.Find(id);
            dr.Delete();
            db.Update(dt);
            Console.WriteLine("rows deleted succesfully");

        }

        public void Addrecord()
        {
            dt.Rows.Add(9, "Jay", 20);
            dt.Rows.Add(6, "Vijay", 21);
            dt.Rows.Add(7, "Sujay", 22);
            db.Update(dt);
            Console.WriteLine("record added successfully");

        }

        public void searchbyname()
        {
            Console.WriteLine("===============================");
            DataView dv = new DataView(dt);
            //dv.RowFilter = "custname ='jay'";
            //dv.RowFilter = "cid>2";
            //dv.RowFilter = "custname like 's%'";
            dv.RowFilter = "custname 's%' or cid >2";
            foreach (DataRowView dr in dv)
            {
                Console.WriteLine(dr[0]);
                Console.WriteLine(dr[1]);
                Console.WriteLine(dr[2]);
                Console.WriteLine(dr[3]);
                //Console.WriteLine(dr[4]);
            }
        }
    }
}
