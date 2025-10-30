using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignmmt2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //hashh h = new hashh();
            //h.countrynames();


            while (true)
            {
                Console.WriteLine("\n--- Contact Management System ---");
                Console.WriteLine("1. Add Contact");
                Console.WriteLine("2. Remove Contact");
                Console.WriteLine("3. Find Contact by Name/Email");
                Console.WriteLine("4. Display All Contacts");
                Console.WriteLine("5. Sort Contacts");
                Console.WriteLine("6. Count Contacts");
                Console.WriteLine("7. Clear All Contacts");
                Console.WriteLine("8. Show Contacts by DOB Range");
                Console.WriteLine("9. Exit");
                Console.Write("Enter your choice: ");

                switch (Console.ReadLine())
                {
                    case "1": AddContact(); break;
                    case "2": RemoveContact(); break;
                    case "3": FindContact(); break;
                    case "4": DisplayContacts(); break;
                    case "5": SortContacts(); break;
                    case "6": Console.WriteLine($"Total Contacts: {Contact.Count}"); break;
                    case "7": Contact.Clear(); Console.WriteLine("All contacts cleared."); break;
                    case "8": ShowContactsByDOB(); break;
                    case "9": return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }
        static void AddContact()
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());
            if (Contact.Any(c => c.Id == id))
            {
                Console.WriteLine("Contact with this ID already exists.");
                return;
            }

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter DOB (yyyy-mm-dd): ");
            DateTime dob = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter Email: ");
            string email = Console.ReadLine();
            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine();

            Contact.Add(new Contact { Id = id, Name = name, DOB = dob, Email = email, PhoneNumber = phone });
            Console.WriteLine("Contact added successfully.");
        }

        static void RemoveContact()
        {
            Console.Write("Enter ID to remove: ");
            int id = int.Parse(Console.ReadLine());
            if (!Contact.Exists(c => c.Id == id))
            {
                Console.WriteLine("Contact not found.");
                return;
            }

            Contact.RemoveAll(c => c.Id == id);
            Console.WriteLine("Contact removed.");
        }

        static void FindContact()
        {
            Console.Write("Search by Name or Email: ");
            string input = Console.ReadLine().ToLower();
            var results = Contact.FindAll(c => c.Name.ToLower().Contains(input) || c.Email.ToLower().Contains(input));
            if (results.Count == 0)
                Console.WriteLine("No contacts found.");
            else
                results.ForEach(c => Console.WriteLine(c));
        }

        static void DisplayContacts()
        {
            if (Contact.Count == 0)
                Console.WriteLine("No contacts to display.");
            else
                Contact.ForEach(c => Console.WriteLine(c));
        }

        static void SortContacts()
        {
            Console.Write("Sort by (1) Name or (2) ID: ");
            string choice = Console.ReadLine();
            if (choice == "1")
                Contact.Sort((c1, c2) => c1.Name.CompareTo(c2.Name));
            else if (choice == "2")
                Contact.Sort((c1, c2) => c1.Id.CompareTo(c2.Id));
            else
                Console.WriteLine("Invalid choice.");
        }

        static void ShowContactsByDOB()
        {
            Console.Write("Enter start date (yyyy-mm-dd): ");
            DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter end date (yyyy-mm-dd): ");
            DateTime end = DateTime.Parse(Console.ReadLine());

            var results = Contact.Where(c => c.DOB >= start && c.DOB <= end).ToList();
            if (results.Count == 0)
                Console.WriteLine("No contacts found in the given range.");
            else
                results.ForEach(c => Console.WriteLine(c));
        }

    }
}
