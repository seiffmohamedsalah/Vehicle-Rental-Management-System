using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_project
{
    abstract class Vehicle
    {
        public string CarName { get; set; }
        public bool IsAvailable { get; set; }

        public Vehicle(string carName)
        {
            CarName = carName;
            IsAvailable = true;
        }
        public abstract void DisplayCar();
    }

    internal class Car : Vehicle
    {
        public Car(string carName) : base(carName)
        {
        }
        public override void DisplayCar()
        {
            Console.WriteLine($"{CarName} | Available: {IsAvailable}");
        }
    }
}
