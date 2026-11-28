using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental_System
{
    internal class Customer : User
    {
        public string email { get; set; }
        public List<rentalTrans> history;
        public Customer(string id, string name, string phone, string email) : base(id, name, phone)
        {
            this.email = email;
            history = new List<rentalTrans>();
        }

        public int activeRentalCount()
        {
            return history.Count(t => t.Status == "Active");
        }

        public override string ProfileInfo()
        {
            return $"Customer ID: {Id}, Name: {Name}, Phone: {Phone}, Email: {email}";
        }

        public void AddTransaction(rentalTrans t)
        {
            history.Add(t);
        }
    }
}
