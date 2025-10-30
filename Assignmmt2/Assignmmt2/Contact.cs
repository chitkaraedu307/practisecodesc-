using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignmmt2
{
    internal class Contact
    {
        public int id { get; set; }
        public string Name { get; set; }
        public DateTime Dob { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        
    
    public override string ToString()
        {
            return $"Contact Info\n" +
                $"ID: {id}\n" +
                $"Name: {Name}\n" +
                $"DoB: {Dob:dd-mm-yyyy}\n" +
                $"Email: {Email}\n" +
                $"Phone_Number: {PhoneNumber}";


        }
    }
}
