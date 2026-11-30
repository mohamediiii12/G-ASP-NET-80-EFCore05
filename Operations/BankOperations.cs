using System.Globalization;
using Microsoft.EntityFrameworkCore;
using G_ASP_NET_80_EFCore05.Data;
using G_ASP_NET_80_EFCore05.Helpers;
using G_ASP_NET_80_EFCore05.Models;

namespace G_ASP_NET_80_EFCore05.Operations;

public class BankOperations
{
    private readonly BankContext _context;

    public BankOperations(BankContext context)
    {
        _context = context;
    }

    // ------------------------------------------------------------------
    // 1) Add a new Customer
    // ------------------------------------------------------------------
    public void AddCustomer()
    {
        Console.WriteLine("--- Add New Customer ---");

        string fullName = ConsoleUi.ReadText("Full Name", 150);
        string nationalId = ConsoleUi.ReadNationalId("National ID");

        if (_context.Customers.Any(c => c.NationalId == nationalId))
        {
            ConsoleUi.Error($"\nA customer with National ID '{nationalId}' already exists. Nothing was created.");
            return;
        }

        DateTime dateOfBirth = ConsoleUi.ReadDate("Date of Birth");
        string email = ConsoleUi.ReadEmail("Email", 150);
        string phone = ConsoleUi.ReadPhone("Phone");
        string address = ConsoleUi.ReadText("Address", 250);

        int typeChoice = ConsoleUi.ReadChoice("Customer Type:", "Individual", "Business");
        var customerType = typeChoice == 1 ? CustomerType.Individual : CustomerType.Business;

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            DateOfBirth = dateOfBirth,
            Email = email,
            PhoneNumber = phone,
            Address = address,
            CustomerType = customerType
        };

        _context.Customers.Add(customer);
        _context.SaveChanges();

        Console.WriteLine();
        ConsoleUi.Success($"Customer created successfully. CustomerId = {customer.Id}");
    }

    // ------------------------------------------------------------------
    // 2) Open a new Account for a Customer
    // ------------------------------------------------------------------
    public void OpenAccount()
    {
        Console.WriteLine("--- Open New Account ---");

        string accountNumber = ConsoleUi.ReadText("Account Number", 20, allowSpaces: false);

        int typeChoice = ConsoleUi.ReadChoice("Account Type:", "Savings", "Current", "Business");
        var accountType = typeChoice switch
        {
            1 => AccountType.Savings,
            2 => AccountType.Current,
            _ => AccountType.Business
        };

        string branchCode = ConsoleUi.ReadText("Branch Code", 10, allowSpaces: false).ToUpperInvariant();
        int customerId = ConsoleUi.ReadPositiveInt("Customer Id");

        int roleChoice = ConsoleUi.ReadChoice("Ownership Role:", "Primary", "CoHolder");
        var role = roleChoice == 1 ? OwnershipType.Primary : OwnershipType.CoHolder;

        ConsoleUi.Info($"Validating branch '{branchCode}' and customer #{customerId}...");

        // The branch and the customer must exist before anything is created
        if (!_context.Branches.Any(b => b.Code == branchCode))
        {
            ConsoleUi.Error($"Branch '{branchCode}' does not exist. Nothing was created.");
            return;
        }

        if (!_context.Customers.Any(c => c.Id == customerId))
        {
            ConsoleUi.Error($"Customer #{customerId} does not exist. Nothing was created.");
            return;
        }

        var account = _context.Accounts.FirstOrDefault(a => a.AccountNumber == accountNumber);

        if (account == null)
        {
            // Brand new account: its first owner must be the Primary owner
            if (role != OwnershipType.Primary)
            {
                ConsoleUi.Error("A new account must be opened by a Primary owner first. Nothing was created.");
                return;
            }

            account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = accountType,
                BranchCode = branchCode,
                CurrentBalance = 0m,
                OpeningDate = DateTime.Today
            };
            _context.Accounts.Add(account);

            _context.CustomerAccounts.Add(new CustomerAccount
            {
                CustomerId = customerId,
                AccountNumber = accountNumber,
                OwnershipType = role,
                OwnershipStartDate = DateTime.Today,
                AccountStatus = AccountStatus.Active
            });

            _context.SaveChanges();
            ConsoleUi.Success($"Account '{accountNumber}' created and linked to customer {customerId} as {role} owner.");
            return;
        }

        // The account already exists => this is a joint account, add the customer to it
        if (account.BranchCode != branchCode)
        {
            ConsoleUi.Error($"Account '{accountNumber}' already exists in branch '{account.BranchCode}', not '{branchCode}'.");
            return;
        }

        if (_context.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId == customerId))
        {
            ConsoleUi.Error($"Customer {customerId} is already linked to account '{accountNumber}'.");
            return;
        }

        if (role == OwnershipType.Primary &&
            _context.CustomerAccounts.Any(ca => ca.AccountNumber == accountNumber && ca.OwnershipType == OwnershipType.Primary))
        {
            ConsoleUi.Error($"Account '{accountNumber}' already has a Primary owner. Use CoHolder instead.");
            return;
        }

        _context.CustomerAccounts.Add(new CustomerAccount
        {
            CustomerId = customerId,
            AccountNumber = accountNumber,
            OwnershipType = role,
            OwnershipStartDate = DateTime.Today,
            AccountStatus = AccountStatus.Active
        });

        _context.SaveChanges();
        ConsoleUi.Success($"Account '{accountNumber}' already existed. Customer {customerId} was added as {role} owner.");
    }

    // ------------------------------------------------------------------
    // 3) Update Account Status (Active / Closed)
    // ------------------------------------------------------------------
    public void UpdateAccountStatus()
    {
        Console.WriteLine("--- Update Account Status ---");

        string accountNumber = ConsoleUi.ReadText("Account Number", 20, allowSpaces: false);
        int customerId = ConsoleUi.ReadPositiveInt("Customer Id");

        int statusChoice = ConsoleUi.ReadChoice("New Status:", "Active", "Closed");
        var newStatus = statusChoice == 1 ? AccountStatus.Active : AccountStatus.Closed;

        // Composite key order = (CustomerId, AccountNumber), same as HasKey
        var link = _context.CustomerAccounts.Find(customerId, accountNumber);
        if (link == null)
        {
            ConsoleUi.Error($"Customer {customerId} has no link to account '{accountNumber}'.");
            return;
        }

        if (link.AccountStatus == newStatus)
        {
            ConsoleUi.Info($"The account is already {newStatus}. Nothing changed.");
            return;
        }

        link.AccountStatus = newStatus;
        _context.SaveChanges();

        ConsoleUi.Success($"Status updated to {newStatus}.");
    }

    // ------------------------------------------------------------------
    // 4) Remove an Account from a Customer
    // ------------------------------------------------------------------
    public void RemoveAccountFromCustomer()
    {
        Console.WriteLine("--- Remove Account From Customer ---");

        string accountNumber = ConsoleUi.ReadText("Account Number", 20, allowSpaces: false);
        int customerId = ConsoleUi.ReadPositiveInt("Customer Id");

        var link = _context.CustomerAccounts.Find(customerId, accountNumber);
        if (link == null)
        {
            ConsoleUi.Error($"\nCustomer {customerId} has no link to account '{accountNumber}'.");
            return;
        }

        bool otherOwnersExist = _context.CustomerAccounts
            .Any(ca => ca.AccountNumber == accountNumber && ca.CustomerId != customerId);

        _context.CustomerAccounts.Remove(link);

        bool accountRemoved = false;
        bool accountKept = false;

        if (!otherOwnersExist)
        {
            // That was the last owner. The account is only deleted when it has no transaction history,
            // because transactions are protected by DeleteBehavior.Restrict.
            bool hasTransactions = _context.Transactions.Any(t => t.AccountNumber == accountNumber);
            if (hasTransactions)
            {
                accountKept = true;
            }
            else
            {
                var account = _context.Accounts.Find(accountNumber);
                if (account != null)
                {
                    _context.Accounts.Remove(account);
                    accountRemoved = true;
                }
            }
        }

        _context.SaveChanges();

        Console.WriteLine();
        ConsoleUi.Success("  Ownership link deleted.");
        if (accountRemoved)
            ConsoleUi.Info($"      That was the last owner - account '{accountNumber}' was also removed.");
        else if (accountKept)
            ConsoleUi.Info($"      That was the last owner, but account '{accountNumber}' has transactions, so the account was kept.");
    }

    // ------------------------------------------------------------------
    // 5) List all Customers (with accounts)  -> EAGER LOADING
    // ------------------------------------------------------------------
    public void ListCustomers()
    {
        Console.WriteLine("--- All Customers ---");
        Console.WriteLine();

       
        var customers = _context.Customers
            .AsNoTracking()
            .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                    .ThenInclude(a => a.Branch)
            .OrderBy(c => c.Id)
            .ToList();

        if (customers.Count == 0)
        {
            Console.WriteLine("  (no customers yet)");
            return;
        }

        foreach (var customer in customers)
        {
            Console.WriteLine($"  #{customer.Id} {customer.FullName} ({customer.CustomerType})");

            if (customer.CustomerAccounts.Count == 0)
            {
                Console.WriteLine("      (no accounts)");
                continue;
            }

            foreach (var ca in customer.CustomerAccounts.OrderBy(x => x.AccountNumber))
            {
                var acc = ca.Account;
                string balance = acc.CurrentBalance.ToString("N2", CultureInfo.InvariantCulture).PadLeft(12);

                Console.WriteLine(
                    $"      {acc.AccountNumber,-10} {acc.AccountType,-9} Balance: {balance}   " +
                    $"{ca.OwnershipType,-8} {ca.AccountStatus,-7} @ {acc.Branch.Name}");
            }
        }
    }
}
