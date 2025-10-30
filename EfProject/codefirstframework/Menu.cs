using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace codefirstframework
{
  public class Menu
    {

        [Key]//act as primary key above any property
        public int MenuID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int price { get; set; }

        public   string Type { get; set; }

    }
}
