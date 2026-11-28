using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental_System
{
    internal class rentalTrans
    {
        private static int count = 1000;
        public int TransId;
        public string CarId;
        public string CustomerId;
        public DateTime RentDate;
        public DateTime DueDate;
        public DateTime? ReturnDate;
        public string Status;
        public double Fee;

        public rentalTrans(string carId, string customerId, DateTime rentDate)
        {
            count++;
            TransId = count;
            CarId = carId;
            CustomerId = customerId;
            RentDate = rentDate;
            DueDate = rentDate.AddDays(14);
            Status = "Active";
            Fee = 0.0;
        }

        public double CalculateFee(DateTime actualReturnDate)
        {
            ReturnDate = actualReturnDate;
            Status = "Returned";

            int overdueDays = (actualReturnDate.Date - DueDate.Date).Days;
            if (overdueDays > 0)
            {
                Fee = overdueDays * 150.0;
            }
            else
            {
                Fee = 0.0;
            }
            return Fee;
        }
    }
}
