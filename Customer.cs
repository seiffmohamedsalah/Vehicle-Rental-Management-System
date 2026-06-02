using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_project
{
    internal class Person
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }
    internal class Customer : Person
    {
        public Customer(int id, string name)
        {
            ID = id;
            Name = name;
        }

        public void DisplayCustomer()
        {
            Console.WriteLine($"Customer ID: {ID} | Name: {Name}");
        }
    }
}