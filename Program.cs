using System;
using System.Diagnostics;
using System.Linq;
using BankManagementSystem.Data;
using BankManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // connect Database
            using var db = new BankDbContext();

            #region Part 03 : Loop

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== Bank System =====");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Open Account");
                Console.WriteLine("3. Update Account Status");
                Console.WriteLine("4. Remove Account from Customer");
                Console.WriteLine("5. List Customers with Accounts");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddCustomer(db);
                            break;

                        case "2":
                            OpenAccount(db);
                            break;

                        case "3":
                            UpdateAccountStatus(db);
                            break;

                        case "4":
                            RemoveAccountFromCustomer(db);
                            break;

                        case "5":
                            db.Database.Migrate();
                            ListCustomers(db);
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine("\nPress any key...");
                Console.ReadKey();
            }

            #endregion
        }

        #region Add Customer (1)
        static void AddCustomer(BankDbContext db)
        {
            Console.Write("Full Name: ");
            var name = Console.ReadLine();

            Console.Write("National ID: ");
            var nationalId = Console.ReadLine();

            Console.Write("DOB (yyyy-mm-dd): ");
            DateTime dob = DateTime.Parse(Console.ReadLine());

            Console.Write("Email: ");
            var email = Console.ReadLine();

            Console.Write("Phone: ");
            var phone = Console.ReadLine();

            Console.Write("Address: ");
            var address = Console.ReadLine();

            Console.Write("Type : \n     1)Individual \n     2)Business\n   Choice : ");
            var type = Console.ReadLine();
            switch (type)
            {
                case "1":
                    type = "Individual";
                    break;
                case "2":
                    type = "Business";
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }


            var customer = new Customer
            {
                FullName = name,
                NationalId = nationalId,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = type
            };

            db.Customers.Add(customer);
            db.SaveChanges();

            Console.WriteLine("Customer added successfully!");
        }
        #endregion

        #region Create Account (2) 
        static void OpenAccount(BankDbContext db)
        {
            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            Console.Write("Account Type: \n     1)Savings\n     2)Current\n     3)Business\n   Choice : ");
            var accType = Console.ReadLine();

            switch (accType)
            {
                case "1":
                    accType = "Savings";
                    break;
                case "2":
                    accType = "Current";
                    break;
                case "3":
                    accType = "Business";
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }

            Console.Write("Branch Code: ");
            var branchCode = Console.ReadLine();

            var branch = db.Branches.FirstOrDefault(b => b.Code == branchCode);
            if (branch == null)
            {
                Console.WriteLine("Branch not found!");
                return;
            }

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var customer = db.Customers.Find(customerId);
            if (customer == null)
            {
                Console.WriteLine("Customer not found!");
                return;
            }

            Console.Write("Ownership Type : \n     1)Primary \n     2)CoHolder\n   Choice : ");
            var ownership = Console.ReadLine();
            switch (ownership)
            {
                case "1":
                    ownership = "Primary";
                    break;
                case "2":
                    ownership = "CoHolder";
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }



            var account = new Account
            {
                AccountNumber = accNum,
                AccountType = accType,
                OpeningDate = DateTime.Now,
                CurrentBalance = 0,
                BranchId = branch.Id
            };

            db.Accounts.Add(account);
            db.SaveChanges();

            var link = new CustomerAccount
            {
                CustomerId = customerId,
                AccountId = account.Id,
                OwnershipStartDate = DateTime.Now,
                OwnershipType = ownership,
                AccountStatus = "Active"
            };

            db.CustomerAccounts.Add(link);
            db.SaveChanges();

            Console.WriteLine("Account created successfully!");
        }

        #endregion

        #region Update Account Status (3)

        static void UpdateAccountStatus(BankDbContext context)
        {
            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var link = context.CustomerAccounts
                .FirstOrDefault(ca => ca.CustomerId == customerId &&
                                      ca.Account.AccountNumber == accNum);

            if (link == null)
            {
                Console.WriteLine("Record not found!");
                return;
            }

            Console.Write("New Stats : \n     1)Active \n     2)Closed\n   Choice : ");
            var stat = Console.ReadLine();
            switch (stat)
            {
                case "1":
                    stat = "Active";
                    break;
                case "2":
                    stat = "Closed";
                    break;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }


            //link.AccountStatus = link.AccountStatus == "Active" ? "Closed" : "Active";

            link.AccountStatus = stat;
            context.SaveChanges();

            Console.WriteLine($"Status updated to {link.AccountStatus}");
        }

        #endregion

        #region Remove Account (4)
        static void RemoveAccountFromCustomer(BankDbContext db)
        {
            Console.Write("Account Number: ");
            var accNum = Console.ReadLine();

            Console.Write("Customer Id: ");
            int customerId = int.Parse(Console.ReadLine());

            var link = db.CustomerAccounts
                .FirstOrDefault(ca => ca.CustomerId == customerId &&
                                      ca.Account.AccountNumber == accNum);

            if (link == null)
            {
                Console.WriteLine("Not found!");
                return;
            }

            db.CustomerAccounts.Remove(link);
            db.SaveChanges();

            Console.WriteLine("Removed successfully!");
        }

        #endregion

        #region List All Customers with their Accounts (5)
        static void ListCustomers(BankDbContext db)
        {
            var customers = db.Customers
                .Include(c => c.CustomerAccounts)
                .ThenInclude(ca => ca.Account)
                .ThenInclude(a => a.Branch)
                .AsSplitQuery()
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"\n     #{c.Id}  {c.FullName}   ( {c.CustomerType} )\n");

                if (c.CustomerAccounts.Count == 0)
                {
                    Console.WriteLine("      ( No accounts )");
                }
                else
                {
                    foreach (var ca in c.CustomerAccounts)
                    {
                        var acc = ca.Account;
                        Console.WriteLine($"       {ca.Account.AccountNumber}   {ca.Account.AccountType}   Balance : {ca.Account.CurrentBalance}   {ca.OwnershipType}    {ca.AccountStatus}   @ {ca.Account.Branch.Name}");

                    }
                }
            }
        }
    #endregion


    }
}
