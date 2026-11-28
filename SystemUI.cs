using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental_System
{
    internal class SystemUI
    {
        public static void DisplayMenu()
        {
            Console.WriteLine("\nCAR RENTAL SYSTEM MAIN MENU");
            Console.WriteLine("1. Branch Information");
            Console.WriteLine("2. Show All Users");
            Console.WriteLine("3. Show Available Cars");
            Console.WriteLine("4. Show All Fleet");
            Console.WriteLine("5. Rent a Car");
            Console.WriteLine("6. Return a Car");
            Console.WriteLine("7. Customer Rental History"); 
            Console.WriteLine("8. Register New Customer"); 
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");
        }

        public static void PrintBranchInfo(Branch branch)
        {
            Console.WriteLine("\nRENTAL BRANCH INFO");
            Console.WriteLine($"ID             : {branch.BranchId}");
            Console.WriteLine($"Name           : {branch.Name}");
            Console.WriteLine($"Address        : {branch.Address}");
            Console.WriteLine($"Phone          : {branch.Phone}");
            Console.WriteLine($"Hours          : {branch.Hours}");
            Console.WriteLine($"Manager        : {branch.Manager.Name}");
            Console.WriteLine($"Total Customers: {branch.Customers.Count}");
            Console.WriteLine($"Total Vehicles : {branch.Cars.Count}");
        }

        public static void PrintAllUsers(Manager mgr, List<Customer> customers)
        {
            Console.WriteLine("\nAll Registered Users");
            Console.WriteLine(mgr.ProfileInfo());
            Console.WriteLine();
            foreach (var cust in customers)
            {
                Console.WriteLine(cust.ProfileInfo());
            }
        }

        public static void PrintAvailableCars(List<Car> cars)
        {
            Console.WriteLine("\nAvailable Fleet:");
            var availableCars = cars.Where(c => c.IsAvailable()).ToList();
            if (availableCars.Count == 0)
            {
                Console.WriteLine("No available cars found.");
                return;
            }

            foreach (var car in availableCars)
            {
                Console.WriteLine($"Car [{car.CarId}]   {car.Model} {car.Year} | Condition: {car.Condition} | Available");
            }
        }

        public static void PrintAllFleet(List<Car> cars)
        {
            Console.WriteLine("\nAll Fleet");
            if (cars.Count == 0)
            {
                Console.WriteLine("No cars found in system.");
                return;
            }

            foreach (var car in cars)
            {
                Console.WriteLine($"Car [{car.CarId}]   {car.Model} {car.Year} | Condition: {car.Condition} {car.Status}");
            }
        }

        public static void PrintCustomerHistory(Customer customer, List<Car> allCars)
        {
            if (customer.history.Count == 0)
            {
                Console.WriteLine("No rental history found.");
                return;
            }

            foreach (var trans in customer.history)
            {
                var car = allCars.FirstOrDefault(c => c.CarId == trans.CarId);
                string modelName = car != null ? $"{car.Model} {car.Year}" : "Unknown Car";

                Console.WriteLine($"\nTransaction #{trans.TransId}");
                Console.WriteLine($"Car        : {modelName}");
                Console.WriteLine($"Car ID     : {trans.CarId}");
                Console.WriteLine($"Rented     : {trans.RentDate:dd/MM/yyyy}");
                Console.WriteLine($"Due        : {trans.DueDate:dd/MM/yyyy}");
                Console.WriteLine($"Returned   : {(trans.ReturnDate.HasValue ? trans.ReturnDate.Value.ToString("dd/MM/yyyy") : "Not returned yet")}");
                Console.WriteLine($"Status     : {trans.Status}"); 
                Console.WriteLine($"Fee        : {(trans.Fee > 0 ? $"{trans.Fee:F2} EGP" : "None")}");
            }
        }

        public static void PrintSuccess(string msg)
        {
            Console.WriteLine(msg);
        }

        public static void PrintError(string msg)
        {
            Console.WriteLine(msg);
        }
    }

}

