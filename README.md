# Car Rental System (C# / .NET)

A console application for running a single car-rental branch: registering customers, renting and returning cars, charging overdue fees and keeping each customer's rental history. Built as part of the Digital Egypt Pioneers Initiative (DEPI) Full-Stack .NET track.

![C#](https://img.shields.io/badge/C%23-512BD4?logo=dotnet&logoColor=white) ![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white) [![tests](https://github.com/YoussefAshrafCS1/Car-Rental-System/actions/workflows/tests.yml/badge.svg)](https://github.com/YoussefAshrafCS1/Car-Rental-System/actions/workflows/tests.yml)

## Features

- **Fleet view**: list every car, or only the ones available to rent
- **Rent and return**: a car can only be rented while it is `Available`; each rental opens a transaction with a 14-day due date
- **Overdue fees**: returning late charges 150 EGP per overdue day, calculated from the due date
- **Customer registration** with phone and email validation and auto-generated IDs (`CUST-001`, `CUST-002`, ...)
- **Rental history** per customer: car, dates, status and fee for every transaction
- **Branch information**: address, opening hours, manager and totals

## Design

| Class | Responsibility |
|---|---|
| `User` (abstract) | Shared identity fields and an abstract `ProfileInfo()` |
| `Customer`, `Manager` | Inherit from `User` and override `ProfileInfo()` (polymorphism) |
| `Car` | Owns its `CarStatus` (`Available`, `Rented`, `Maintenance`, `Reserved`) and the rent/return rules |
| `rentalTrans` | One rental: due date, return date, status and fee calculation |
| `Branch` | Holds the fleet and customers; lookups with LINQ; registration and validation |
| `SystemUI` | All console output, kept separate from the business logic |
| `Program` | Seeds sample data and runs the menu loop |

Invalid operations (renting an unavailable car, returning a car that isn't rented, unknown IDs) throw `InvalidOperationException`, which the menu loop catches and reports without crashing.

## Run it

Requires the [.NET 9 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project "Car Rental System.csproj"
```

Or open `Car Rental System.sln` in Visual Studio and press F5.

## Tests

The rental rules are covered by xUnit tests in `tests/CarRental.Tests`: availability and status changes, the 14-day due date, overdue fees, customer registration and validation, and lookups. GitHub Actions runs them on every push.

```bash
dotnet test tests/CarRental.Tests/CarRental.Tests.csproj
```

## Menu

```
1. Branch Information
2. Show All Users
3. Show Available Cars
4. Show All Fleet
5. Rent a Car
6. Return a Car
7. Customer Rental History
8. Register New Customer
0. Exit
```
