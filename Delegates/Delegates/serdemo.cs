using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
    using System.Text.Json;
namespace Delegates

{
    internal class serdemo
    {
        public void serialiazation()
        {
            ArrayList ar = new ArrayList();
            ar.Add("india");
            ar.Add("india");
            ar.Add("india");


            //takes  the name of the class
            XmlSerializer xr = new XmlSerializer(typeof(ArrayList));
            FileStream fs = new FileStream("C:\\Users\\kapil.x1\\Downloads\\countries.xml", FileMode.OpenOrCreate, FileAccess.ReadWrite);
            xr.Serialize(fs, ar);
            fs.Close();
            Console.WriteLine("file created successfully");

        }
        public void deserializfromxml()
        {

            // how do i deserialize

            ArrayList ar = new ArrayList();// empty


            XmlSerializer xr = new XmlSerializer(typeof(ArrayList));
            FileStream fs = new FileStream("C:\\Users\\kapil.x1\\Downloads\\countries.xml", FileMode.OpenOrCreate, FileAccess.ReadWrite);

            ar = (ArrayList)xr.Deserialize(fs);

            foreach (var item in ar)
            {
                Console.WriteLine(item);
            }


            fs.Close();
            Console.WriteLine("File Deserilized Successfully!!");



        }
        public void serializemptoxml()
        {
            emp e = new emp()
            {
                ID = 100,
              Name = "Janvi",
                Dept = "Testing",
                salary = 50000
            };


            // takes the name of the class 
            XmlSerializer xr = new XmlSerializer(typeof(emp));
            FileStream fs = new FileStream("C:\\Users\\kapil.x1\\Downloads\\emp.xml", FileMode.OpenOrCreate, FileAccess.ReadWrite);

            xr.Serialize(fs, e);

            fs.Close();
            Console.WriteLine("File Created Successfully!!");



        }
        public void deserializempfromxml()
        {
            emp e = new emp();


            // takes the name of the class 
            XmlSerializer xr = new XmlSerializer(typeof(emp));
            FileStream fs = new FileStream("C:\\Users\\kapil.x1\\Downloads\\emp.xml", FileMode.OpenOrCreate, FileAccess.ReadWrite);

            e = (emp)xr.Deserialize(fs);
            Console.WriteLine(e.ID);
            Console.WriteLine(e.Name);
            Console.WriteLine(e.Dept);

            fs.Close();
            Console.WriteLine("File Created Successfully!!");



        }
        public void serializetobinary()
        {
            ipl p = new ipl()
            {
                teamid = 100,
                teamname = "RCB",
                captain = "virat",
                state = "karnataka"
            };

            BinaryFormatter br = new BinaryFormatter();
            FileStream fs = new FileStream("C:\\Users\\kapil.x1\\Downloads\\ipl.xml", FileMode.OpenOrCreate, FileAccess.ReadWrite);

            br.Serialize(fs, p);

            fs.Close();
            Console.WriteLine("File Created Successfully!!");


        }
        public void serializetojson()
        {
            ipl p = new ipl()
            {
                teamid = 100,
                teamname = "RCB",
                captain = "virat",
                state = "karnataka"
            };
            string jsonString = JsonSerializer.Serialize(p);
            File.WriteAllText("C:\\Users\\kapil.x1\\Downloads\\ipl.xml", jsonString);
            Console.WriteLine("serialization completed");


        }
        public void deserializefromjson()
        {

            string jsonString = File.ReadAllText("C:\\Users\\kapil.x1\\Downloads\\ipl1.Json");
            ipl p = JsonSerializer.Deserialize<ipl>(jsonString);

            Console.WriteLine(p.teamid);
            Console.WriteLine(p.state);
            Console.WriteLine(p.captain);

        }



    }
}
    


