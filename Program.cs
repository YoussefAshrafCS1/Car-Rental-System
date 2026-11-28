namespace Car_Rental_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager mgr = new Manager("MGR-01", "Sara Ahmed", "01012345678", 9000.00m, "15/03/2019"); 
            Branch branch = new Branch("BR-01", "Elite Auto Rental", "45 Abbas El Akkad St, Nasr City, Cairo", "01099887766", "Sat-Thu: 08:00 AM 10:00 PM", mgr); 

            // Seed Customers
            branch.AddSeedCustomer(new Customer("CUST-001", "Ahmed Kamal", "01098765432", "ahmed@example.com")); 
            branch.AddSeedCustomer(new Customer("CUST-002", "Nour Hassan", "01155556677", "")); 
            // Seed Fleet
            branch.AddCar(new Car("CAR-001", "Toyota Corolla", 2024, "Excellent", CarStatus.Available)); 
            branch.AddCar(new Car("CAR-002", "Toyota Corolla", 2024, "Fair", CarStatus.Available)); 
            branch.AddCar(new Car("CAR-003", "Hyundai Elantra", 2023, "Excellent", CarStatus.Available)); 
            branch.AddCar(new Car("CAR-004", "Kia Cerato", 2022, "Poor", CarStatus.Maintenance)); 

            while (true)
            {
                SystemUI.DisplayMenu(); 
                string input = Console.ReadLine();

                if (input == "0")
                {
                    break; 
                }

                try
                {
                    switch (input)
                    {
                        case "1":
                            SystemUI.PrintBranchInfo(branch);
                            break;

                        case "2":
                            SystemUI.PrintAllUsers(branch.Manager, branch.Customers);
                            break;

                        case "3":
                            SystemUI.PrintAvailableCars(branch.Cars);
                            break;

                        case "4":
                            SystemUI.PrintAllFleet(branch.Cars);
                            break;

                        case "5":
                            Console.Write("Enter Customer ID: ");
                            string custIdRent = Console.ReadLine();
                            Customer rentCust = branch.FindCustomer(custIdRent); 

                            SystemUI.PrintAvailableCars(branch.Cars); 

                            Console.Write("Enter Car ID to rent: ");
                            string carIdRent = Console.ReadLine();
                            Car rentCar = branch.FindCar(carIdRent); 
                            DateTime today = DateTime.Now;
                            var trans = rentCar.Rent(rentCust, today); 

                            SystemUI.PrintSuccess($"Car [{rentCar.CarId}] \"{rentCar.Model} {rentCar.Year}\" rented by {rentCust.Name}.\nDue date: {trans.DueDate:dd/MM/yyyy}"); 
                            break;

                        case "6":
                            Console.Write("Enter Car ID: ");
                            string carIdReturn = Console.ReadLine();
                            Car returnCar = branch.FindCar(carIdReturn); 

                            DateTime returnToday = DateTime.Now;
                            double fee = returnCar.ReturnCar(returnToday); 

                            Console.WriteLine($"Car [{returnCar.CarId}]: {returnCar.Model} {returnCar.Year} returned."); 
                            if (fee > 0)
                            {
                                SystemUI.PrintSuccess($"Late return fee: {fee:F2} EGP"); 
                            }
                            else
                            {
                                SystemUI.PrintSuccess("Returned on time. No late fee."); 
                            }
                            break;

                        case "7":
                            Console.Write("Enter Customer ID: ");
                            string custIdHist = Console.ReadLine();
                            Customer histCust = branch.FindCustomer(custIdHist); 
                            SystemUI.PrintCustomerHistory(histCust, branch.Cars); 
                            break;

                        case "8":
                            Console.Write("Enter Full Name: ");
                            string name = Console.ReadLine();
                            Console.Write("Enter Phone Number: ");
                            string phone = Console.ReadLine();
                            Console.Write("Enter Email Address: ");
                            string email = Console.ReadLine();

                            Customer newCust = branch.RegisterCustomer(name, phone, email); 
                            SystemUI.PrintSuccess($"Customer: {newCust.Name} [{newCust.Id}] registered."); 
                            break;

                        default:
                            SystemUI.PrintError("Invalid Option. Please try again.");
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    SystemUI.PrintError(ex.Message); 
                }
                catch (Exception ex)
                {
                    SystemUI.PrintError($"An error occurred: {ex.Message}");
                }
            }
        }



    }
}
