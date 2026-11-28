using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental_System
{
    internal class Manager : User
    {
        public decimal Salary { get; set; }
        public string hireDate { get; set; }
        public Manager(string id, string name, string phone, decimal salary, string hireDate) : base(id, name, phone)
        {
            Salary = salary;
            this.hireDate = hireDate;
        }

        public override string ProfileInfo()
        {
            return $"Manager ID: {Id}, Name: {Name}, Phone: {Phone}, Salary: {Salary}, Hire Date: {hireDate}";
        }
    }
}
