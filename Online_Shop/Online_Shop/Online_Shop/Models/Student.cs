using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Online_Shop.Models
{
    public class Student
    {
        public int Sid { get; set; }
        public string Sname { get; set; }
        public int Class {  get; set; }
        public int TotalMarks {  get; set; }
    }
}