using Car_Rental_System;

namespace CarRental.Tests;

public class RentalTests
{
    private static readonly DateTime RentDate = new(2026, 9, 1);

    private static Customer NewCustomer() => new("CUST-001", "Sara", "01000000000", "sara@example.com");

    [Fact]
    public void New_car_is_available()
    {
        var car = new Car("C1", "Toyota Corolla", 2022, "Good");

        Assert.True(car.IsAvailable());
    }

    [Fact]
    public void Renting_marks_car_rented_and_sets_14_day_due_date()
    {
        var car = new Car("C1", "Toyota Corolla", 2022, "Good");
        var customer = NewCustomer();

        var trans = car.Rent(customer, RentDate);

        Assert.False(car.IsAvailable());
        Assert.Equal(RentDate.AddDays(14), trans.DueDate);
        Assert.Equal("Active", trans.Status);
        Assert.Single(customer.history);
        Assert.Equal(1, customer.activeRentalCount());
    }

    [Fact]
    public void Renting_an_unavailable_car_throws()
    {
        var car = new Car("C1", "Toyota Corolla", 2022, "Good");
        car.Rent(NewCustomer(), RentDate);

        Assert.Throws<InvalidOperationException>(() => car.Rent(NewCustomer(), RentDate));
    }

    [Fact]
    public void Car_in_maintenance_cannot_be_rented()
    {
        var car = new Car("C2", "Hyundai Elantra", 2021, "Needs service", CarStatus.Maintenance);

        Assert.Throws<InvalidOperationException>(() => car.Rent(NewCustomer(), RentDate));
    }

    [Fact]
    public void Returning_on_time_charges_nothing_and_frees_the_car()
    {
        var car = new Car("C1", "Toyota Corolla", 2022, "Good");
        var customer = NewCustomer();
        car.Rent(customer, RentDate);

        double fee = car.ReturnCar(RentDate.AddDays(14));

        Assert.Equal(0.0, fee);
        Assert.True(car.IsAvailable());
        Assert.Equal(0, customer.activeRentalCount());
    }

    [Fact]
    public void Returning_late_charges_150_per_overdue_day()
    {
        var car = new Car("C1", "Toyota Corolla", 2022, "Good");
        car.Rent(NewCustomer(), RentDate);

        double fee = car.ReturnCar(RentDate.AddDays(17));

        Assert.Equal(450.0, fee);
    }

    [Fact]
    public void Returning_a_car_that_is_not_rented_throws()
    {
        var car = new Car("C1", "Toyota Corolla", 2022, "Good");

        Assert.Throws<InvalidOperationException>(() => car.ReturnCar(RentDate));
    }
}
