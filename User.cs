using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental_System
{
    public abstract class User
    {
        public string Id;
        public string Name;
        public string Phone;
        public User(string id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
        }
        public abstract string ProfileInfo();
    }
}
