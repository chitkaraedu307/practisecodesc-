using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace codefirstframework
{


    internal class Crud
    {
        Model1 dc = new Model1();

        public void AddMenu()
        {//logic to add menu
            Menu ob = new Menu();
            ob.Name = "Dosa";
            ob.price = 120;
            ob.Type = "Veg";
            ob.Description = "masala dosa";
            dc.Menus.Add(ob);
            dc.SaveChanges();
            Console.WriteLine("Menu Added ....");

        }
        public void Addplayer()
        {
            try
            {
                IPL ob = new IPL();
                ob.Teamid = "T002";
                ob.Tname = "CSK";
                ob.Captain = "Thala07";
                ob.Budget = 170000000;
                ob.state = "chennai";

                dc.IPLS.Add(ob);
                dc.SaveChanges();
                Console.WriteLine("Player added ....");
            }
            
            catch (Exception ex)
            {
                var res = dc.GetValidationErrors();
                foreach (var item in res)
                {
                    if (item.ValidationErrors.Count > 0)
                    {
                        foreach (var error in item.ValidationErrors)
                        {
                            Console.WriteLine(error.ErrorMessage);
                        }
                    }
                }
            }

        }
    }
}
