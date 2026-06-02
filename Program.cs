using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_project
{
    internal class Program
    {
        // what do i type between list
        static List<Vehicle> cars = new List<Vehicle>();      //Dynamic list storing vehicles.
        static List<Rental> rentals = new List<Rental>();    //Stores all rental history.

        static void Main(string[] args)
        {
            // Add 10 Cars
            cars.Add(new Car("Bmw"));
            cars.Add(new Car("Mercedes"));
            cars.Add(new Car("Toyota"));
            cars.Add(new Car("Honda"));
            cars.Add(new Car("Audi"));
            cars.Add(new Car("Kia"));
            cars.Add(new Car("Hyundai"));
            cars.Add(new Car("Chevrolet"));
            cars.Add(new Car("Nissan"));
            cars.Add(new Car("Ford"));

            int choice;

            do
            {
                Console.WriteLine("\n===== Vehicle Rental System =====");
                Console.WriteLine("1. Show Cars");
                Console.WriteLine("2. Rent Car");
                Console.WriteLine("3. Return Car");
                Console.WriteLine("4. Show Rentals");
                Console.WriteLine("5. Exit");

                Console.Write("Enter your choice: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        ShowCars();
                        break;

                    case 2:
                        RentCar();
                        break;

                    case 3:
                        ReturnCar();
                        break;

                    case 4:
                        ShowRentals();
                        break;

                    case 5:
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            } while (choice != 5);
        }

        static void ShowCars()
        {
            Console.WriteLine("\nCars List:");

            foreach (Vehicle car in cars)
            {
                car.DisplayCar();          // other way?
            }
        }

        static void RentCar()
        {
            Console.Write("Enter your ID: ");
            int customerID = int.Parse(Console.ReadLine());

            Console.Write("Enter your name: ");
            string customerName = Console.ReadLine();

            Customer customer = new Customer(customerID, customerName);

            Console.Write("Enter car name to rent: ");
            string wantedCar = Console.ReadLine();

            Vehicle foundCar = null;

            foreach (Vehicle car in cars)
            {
                if (car.CarName.ToLower() == wantedCar.ToLower())
                {
                    foundCar = car;
                    break;
                }
            }

            if (foundCar == null)
            {
                Console.WriteLine("Car not available.");
                return;
            }

            if (!foundCar.IsAvailable)
            {
                Console.WriteLine("Car already rented.");
                return;
            }

            foundCar.IsAvailable = false;

            Rental rental = new Rental(customer, foundCar);

            rentals.Add(rental);

            Console.WriteLine("Car rented successfully.");
        }

        static void ReturnCar()
        {
            Console.Write("Enter car name to return: ");
            string carName = Console.ReadLine();

            Console.Write("Enter your name: ");
            string customerName = Console.ReadLine();

            Rental rental = null;

            foreach (Rental r in rentals)
            {
                if (r.Vehicle.CarName.ToLower() == carName.ToLower()
                    && r.Customer.Name.ToLower() == customerName.ToLower()
                    && r.ReturnTime == null)
                {
                    rental = r;
                    break;
                }
            }

            if (rental == null)
            {
                Console.WriteLine("No active rental found for this user and car.");
                return;
            }

            rental.ReturnCar();          ///

            Console.WriteLine("Car returned successfully!");
        }

        static void ShowRentals()
        {
            Console.WriteLine("\nRental History:");

            if (rentals.Count == 0)
            {
                Console.WriteLine("No rentals yet.");
                return;
            }

            foreach (Rental rental in rentals)
            {
                rental.DisplayRental();
            }
        }
    }
}