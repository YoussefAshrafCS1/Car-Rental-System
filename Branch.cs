using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental_System
{
    internal class Branch
    {
        public string BranchId;
        public string Name;
        public string Address;
        public string Phone;
        public string Hours;
        public Manager Manager;
        public List<Customer> Customers;
        public List<Car> Cars;

        private int customerCounter = 1;

        public Branch(string branchId, string name, string address, string phone, string hours, Manager manager)
        {
            BranchId = branchId;
            Name = name;
            Address = address;
            Phone = phone;
            Hours = hours;
            Manager = manager;
            Customers = new List<Customer>();
            Cars = new List<Car>();
        }

        public Customer FindCustomer(string customerId)
        {
            var customer = Customers.FirstOrDefault(c => c.Id.Equals(customerId, StringComparison.OrdinalIgnoreCase));
            if (customer == null)
            {
                throw new InvalidOperationException("Customer not found."); 
            }
            return customer;
        }

        public Car FindCar(string carId)
        {
            var car = Cars.FirstOrDefault(c => c.CarId.Equals(carId, StringComparison.OrdinalIgnoreCase));
            if (car == null)
            {
                throw new InvalidOperationException("Car not found.");
            }
            return car;
        }

        public Customer RegisterCustomer(string name, string phone, string email)
        {
            // Phone validation
            if (!phone.Any(char.IsDigit))
            {
                throw new InvalidOperationException("Phone number must contain at least one digit.");
            }

            // Email validation
            if (!email.Contains("@") || !email.Contains("."))
            {
                throw new InvalidOperationException("Invalid email format. Must contain '@' and '.'.");
            }

            string newId = $"CUST-{customerCounter:D3}"; 
            customerCounter++;

            Customer newCustomer = new Customer(newId, name, phone, email);
            Customers.Add(newCustomer);
            return newCustomer;
        }

        public void AddCar(Car car)
        {
            Cars.Add(car);
        }

        public void AddSeedCustomer(Customer customer)
        {
            Customers.Add(customer);
            customerCounter++;
        }
    }
}

