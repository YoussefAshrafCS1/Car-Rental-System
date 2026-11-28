using Car_Rental_System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Rental_System
{
    enum CarStatus
    {
        Available,
        Rented,
        Maintenance,
        Reserved
    }


    internal class Car
    {
        public string CarId;
        public string Model;
        public int Year;
        public string Condition;
        public CarStatus Status;
        public rentalTrans ActiveTrans;

        public Car(string carId, string model, int year, string condition, CarStatus status = CarStatus.Available)
        {
            CarId = carId;
            Model = model;
            Year = year;
            Condition = condition;
            Status = status;
        }
        public bool IsAvailable()
        {
            return Status == CarStatus.Available;
        }

        public rentalTrans Rent(Customer customer, DateTime rentDate)
        {
            if (!IsAvailable())
            {
                throw new InvalidOperationException($"Car {CarId} is not available (Status: {Status}).");
            }

            Status = CarStatus.Rented;
            ActiveTrans = new rentalTrans(CarId, customer.Id, rentDate);
            customer.AddTransaction(ActiveTrans);
            return ActiveTrans;
        }

        public double ReturnCar(DateTime returnDate)
        {
            if (ActiveTrans == null)
            {
                throw new InvalidOperationException("No active transaction for this car.");
            }
            if (Status != CarStatus.Rented)
            {
                throw new InvalidOperationException($"Car {CarId} is not currently rented.");
            }

            double fee = ActiveTrans.CalculateFee(returnDate);
            Status = CarStatus.Available;
            ActiveTrans = null;
            return fee;
        }
    }
}