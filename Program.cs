using G_ASP_NET_80_EFCore05.Data;
using G_ASP_NET_80_EFCore05.Helpers;
using G_ASP_NET_80_EFCore05.Operations;
using Microsoft.EntityFrameworkCore;

namespace G_ASP_NET_80_EFCore05
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using var context = new BankContext();
            var operations = new BankOperations(context);

            bool running = true;

            while (running)
            {
                ConsoleUi.ClearScreen();
                ShowMenu();

                string choice = (Console.ReadLine() ?? string.Empty).Trim();
                ConsoleUi.ClearScreen();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            operations.AddCustomer();
                            break;
                        case "2":
                            operations.OpenAccount();
                            break;
                        case "3":
                            operations.UpdateAccountStatus();
                            break;
                        case "4":
                            operations.RemoveAccountFromCustomer();
                            break;
                        case "5":
                            operations.ListCustomers();
                            break;
                        case "0":
                            Console.WriteLine("Closing the database connection...");
                            context.Database.CloseConnection();
                            Console.WriteLine("Goodbye!");
                            running = false;
                            continue;      
                        default:
                            ConsoleUi.Error($"'{choice}' is not a valid option. Please choose 0, 1, 2, 3, 4 or 5.");
                            break;
                    }
                }
                catch (DbUpdateException ex)
                {
                   
                    context.ChangeTracker.Clear();
                    ConsoleUi.Error($"\nThe database rejected the operation: {ex.InnerException?.Message ?? ex.Message}");
                }
                catch (Exception ex)
                {
                   
                    context.ChangeTracker.Clear();
                    ConsoleUi.Error($"\nSomething went wrong: {ex.Message}");
                }

                ConsoleUi.Pause();
            }
        }

        private static void ShowMenu()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   National Bank \u2014 Management");
            Console.WriteLine("========================================");
            Console.WriteLine("  1) Add a new Customer");
            Console.WriteLine("  2) Open a new Account for a Customer");
            Console.WriteLine("  3) Update Account Status (Active / Closed)");
            Console.WriteLine("  4) Remove an Account from a Customer");
            Console.WriteLine("  5) List all Customers (with accounts)");
            Console.WriteLine("  0) Exit");
            Console.WriteLine("----------------------------------------");
            Console.Write("  Enter choice: ");
        }
    }
}
