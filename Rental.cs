using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_project
{
    internal class Rental
    {
        public Customer Customer { get; set; }  //Association
        public Vehicle Vehicle { get; set; }   //Association
        public DateTime RentTime { get; set; }
        public DateTime? ReturnTime { get; set; }

        public Rental(Customer customer, Vehicle vehicle)
        {
            Customer = customer;
            Vehicle = vehicle;
            RentTime = DateTime.Now;
            ReturnTime = null;
        }

        public void ReturnCar()
        {
            ReturnTime = DateTime.Now;
            Vehicle.IsAvailable = true;
        }

        public void DisplayRental()
        {
            Console.WriteLine("--------------------------");
            Console.WriteLine($"Customer ID: {Customer.ID}");
            Console.WriteLine($"Customer: {Customer.Name}");
            Console.WriteLine($"Car: {Vehicle.CarName}");
            Console.WriteLine($"Rent Time: {RentTime}");

            if (ReturnTime != null)
                Console.WriteLine($"Return Time: {ReturnTime}");
            else
                Console.WriteLine("Still rented");
        }
    }
}
