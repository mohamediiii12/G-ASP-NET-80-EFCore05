using Microsoft.EntityFrameworkCore;
using G_ASP_NET_80_EFCore05.Models;

namespace G_ASP_NET_80_EFCore05.Data;

public static class SeedDataExtensions
{
    public static void SeedData(this ModelBuilder modelBuilder)
    {
     
        modelBuilder.Entity<Branch>().HasData(
            new Branch { Code = "CAI-01", Name = "Cairo Main Branch", Address = "12 Tahrir Street, Cairo", PhoneNumber = "0223456789" },
            new Branch { Code = "ALX-01", Name = "Alexandria Branch", Address = "45 Corniche Road, Alexandria", PhoneNumber = "0345678901" },
            new Branch { Code = "GIZ-01", Name = "Giza Branch", Address = "7 Pyramids Avenue, Giza", PhoneNumber = "0233344556" });

        modelBuilder.Entity<Manager>().HasData(
            new Manager { Id = 1, FullName = "Karim Mansour", Email = "karim.mansour@nationalbank.com", PhoneNumber = "01011112222", HireDate = new DateTime(2015, 4, 1), BranchCode = "CAI-01" },
            new Manager { Id = 2, FullName = "Salma Youssef", Email = "salma.youssef@nationalbank.com", PhoneNumber = "01033334444", HireDate = new DateTime(2018, 9, 15), BranchCode = "ALX-01" },
            new Manager { Id = 3, FullName = "Tarek Hossam", Email = "tarek.hossam@nationalbank.com", PhoneNumber = "01255556666", HireDate = new DateTime(2020, 2, 10), BranchCode = "GIZ-01" });

      
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Ahmed Ali", Email = "ahmed.ali@mail.com", PhoneNumber = "01012345678", Address = "12 Tahrir St, Cairo, Egypt", DateOfBirth = new DateTime(1990, 1, 1), NationalId = "29001011234567", CustomerType = CustomerType.Individual },
            new Customer { Id = 2, FullName = "Nile Trading LLC", Email = "info@niletrading.com", PhoneNumber = "0223334445", Address = "20 Industrial Zone, Alexandria, Egypt", DateOfBirth = new DateTime(2010, 5, 20), NationalId = "30112345678", CustomerType = CustomerType.Business });

        modelBuilder.Entity<Account>().HasData(
            new Account { AccountNumber = "2001-CUR", CurrentBalance = 15400.00m, AccountType = AccountType.Current, OpeningDate = new DateTime(2023, 3, 15), BranchCode = "CAI-01" },
            new Account { AccountNumber = "3000-BUS", CurrentBalance = 120000.00m, AccountType = AccountType.Business, OpeningDate = new DateTime(2022, 11, 1), BranchCode = "ALX-01" });

        modelBuilder.Entity<CustomerAccount>().HasData(
            new CustomerAccount { CustomerId = 1, AccountNumber = "2001-CUR", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2023, 3, 15), AccountStatus = AccountStatus.Active },
            new CustomerAccount { CustomerId = 2, AccountNumber = "3000-BUS", OwnershipType = OwnershipType.Primary, OwnershipStartDate = new DateTime(2022, 11, 1), AccountStatus = AccountStatus.Active });

        modelBuilder.Entity<Transaction>().HasData(
            new Transaction { TransactionNumber = 1, AccountNumber = "2001-CUR", TransactionDate = new DateTime(2023, 3, 15, 10, 0, 0), Amount = 15000.00m, TransactionType = TransactionType.Deposit, Note = "Opening deposit" },
            new Transaction { TransactionNumber = 2, AccountNumber = "2001-CUR", TransactionDate = new DateTime(2023, 4, 2, 14, 30, 0), Amount = 400.00m, TransactionType = TransactionType.Deposit, Note = "Cash deposit" });
    }
}
