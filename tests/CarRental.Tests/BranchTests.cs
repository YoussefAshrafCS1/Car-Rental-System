using Car_Rental_System;

namespace CarRental.Tests;

public class BranchTests
{
    private static Branch NewBranch()
    {
        var manager = new Manager("MGR-001", "Omar", "01100000000", 15000m, "2024-01-01");
        return new Branch("BR-01", "Nasr City", "Cairo", "0220000000", "9:00-21:00", manager);
    }

    [Fact]
    public void Registering_customers_assigns_sequential_ids()
    {
        var branch = NewBranch();

        var first = branch.RegisterCustomer("Sara", "01000000000", "sara@example.com");
        var second = branch.RegisterCustomer("Ali", "01200000000", "ali@example.com");

        Assert.Equal("CUST-001", first.Id);
        Assert.Equal("CUST-002", second.Id);
        Assert.Equal(2, branch.Customers.Count);
    }

    [Theory]
    [InlineData("sara.example.com")]
    [InlineData("sara@example")]
    public void Registering_with_an_invalid_email_throws(string email)
    {
        var branch = NewBranch();

        Assert.Throws<InvalidOperationException>(() => branch.RegisterCustomer("Sara", "01000000000", email));
        Assert.Empty(branch.Customers);
    }

    [Fact]
    public void Registering_with_a_phone_without_digits_throws()
    {
        var branch = NewBranch();

        Assert.Throws<InvalidOperationException>(() => branch.RegisterCustomer("Sara", "no-phone", "sara@example.com"));
    }

    [Fact]
    public void Car_lookup_ignores_case()
    {
        var branch = NewBranch();
        branch.AddCar(new Car("CAR-01", "Kia Cerato", 2023, "Excellent"));

        Assert.Equal("Kia Cerato", branch.FindCar("car-01").Model);
    }

    [Fact]
    public void Looking_up_unknown_ids_throws()
    {
        var branch = NewBranch();

        Assert.Throws<InvalidOperationException>(() => branch.FindCar("missing"));
        Assert.Throws<InvalidOperationException>(() => branch.FindCustomer("missing"));
    }
}
