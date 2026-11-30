using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace G_ASP_NET_80_EFCore05.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "45 Corniche Road, Alexandria", "Alexandria Branch", "0345678901" },
                    { "CAI-01", "12 Tahrir Street, Cairo", "Cairo Main Branch", "0223456789" },
                    { "GIZ-01", "7 Pyramids Avenue, Giza", "Giza Branch", "0233344556" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "Address", "CustomerType", "DateOfBirth", "Email", "FullName", "NationalId", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "12 Tahrir St, Cairo, Egypt", "Individual", new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.ali@mail.com", "Ahmed Ali", "29001011234567", "01012345678" },
                    { 2, "20 Industrial Zone, Alexandria, Egypt", "Business", new DateTime(2010, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@niletrading.com", "Nile Trading LLC", "30112345678", "0223334445" }
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "AccountNumber", "AccountType", "BranchCode", "CurrentBalance", "OpeningDate" },
                values: new object[,]
                {
                    { "2001-CUR", "Current", "CAI-01", 15400.00m, new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { "3000-BUS", "Business", "ALX-01", 120000.00m, new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "BranchCode", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "CAI-01", "karim.mansour@nationalbank.com", "Karim Mansour", new DateTime(2015, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01011112222" },
                    { 2, "ALX-01", "salma.youssef@nationalbank.com", "Salma Youssef", new DateTime(2018, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01033334444" },
                    { 3, "GIZ-01", "tarek.hossam@nationalbank.com", "Tarek Hossam", new DateTime(2020, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01255556666" }
                });

            migrationBuilder.InsertData(
                table: "CustomerAccounts",
                columns: new[] { "AccountNumber", "CustomerId", "AccountStatus", "OwnershipStartDate", "OwnershipType" },
                values: new object[,]
                {
                    { "2001-CUR", 1, "Active", new DateTime(2023, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Primary" },
                    { "3000-BUS", 2, "Active", new DateTime(2022, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Primary" }
                });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "TransactionNumber", "AccountNumber", "Amount", "Note", "TransactionDate", "TransactionType" },
                values: new object[,]
                {
                    { 1, "2001-CUR", 15000.00m, "Opening deposit", new DateTime(2023, 3, 15, 10, 0, 0, 0, DateTimeKind.Unspecified), "Deposit" },
                    { 2, "2001-CUR", 400.00m, "Cash deposit", new DateTime(2023, 4, 2, 14, 30, 0, 0, DateTimeKind.Unspecified), "Deposit" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CustomerAccounts",
                keyColumns: new[] { "AccountNumber", "CustomerId" },
                keyValues: new object[] { "2001-CUR", 1 });

            migrationBuilder.DeleteData(
                table: "CustomerAccounts",
                keyColumns: new[] { "AccountNumber", "CustomerId" },
                keyValues: new object[] { "3000-BUS", 2 });

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "TransactionNumber",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "TransactionNumber",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "AccountNumber",
                keyValue: "2001-CUR");

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "AccountNumber",
                keyValue: "3000-BUS");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "GIZ-01");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "CAI-01");
        }
    }
}
