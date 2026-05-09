using System; 
using System.Diagnostics; 
using System.Linq; 
using Bank_App.Data; 
using Bank_App.Models; 
using Microsoft.EntityFrameworkCore;

namespace Bank_App
{
        internal class Program
        {
        // using   EF Core Power Tools to Scaffold the Database and Generate Models and DbContext
        // ->  Scaffold-DbContext "Server=.;Database=BankDb;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Context BankDbContext -f
        static void Main(string[] args)
            {
                using var db = new BankDbContext();

                // Apply Migrations
                db.Database.Migrate();

            while (true)
                {
                    Console.Clear();

                    Console.WriteLine("========== BANK MANAGEMENT SYSTEM ==========");
                    Console.WriteLine("1. Add Customer");
                    Console.WriteLine("2. Open Account");
                    Console.WriteLine("3. Update Account Status");
                    Console.WriteLine("4. Remove Account From Customer");
                    Console.WriteLine("5. List Customers With Accounts");
                    Console.WriteLine("6. List Transactions");
                    Console.WriteLine("0. Exit");
                    Console.Write("\nChoose: ");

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
                                ListCustomersQuery(db);
                                break;

                            case "0":
                                return;

                            default:
                                Console.WriteLine("Invalid Choice!");
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error : {ex.Message}");
                    }

                    Console.WriteLine("\nPress Any Key...");
                    Console.ReadKey();
                }
            }

            #region Helper Methods

            #region Add Customer

            static void AddCustomer(BankDbContext db)
            {
                Console.Write("Full Name: ");
                string name = Console.ReadLine()!;

                Console.Write("National ID: ");
                string nationalId = Console.ReadLine()!;

                Console.Write("Date Of Birth (yyyy-mm-dd): ");
                DateTime dob = DateTime.Parse(Console.ReadLine()!);

                Console.Write("Email: ");
                string email = Console.ReadLine()!;

                Console.Write("Phone Number: ");
                string phone = Console.ReadLine()!;

                Console.Write("Address: ");
                string address = Console.ReadLine()!;

                Console.WriteLine("\nCustomer Type:");
                Console.WriteLine("1. Individual");
                Console.WriteLine("2. Business");
                Console.Write("Choice: ");

                string choice = Console.ReadLine()!;


                choice = choice switch
                {
                    "1" => "Individual",
                    "2" => "Business",
                    _ => ""
                };
                if (choice == "")
                {
                    Console.WriteLine("Invalid Choice!");
                    return;
                }
                    Customer customer = new Customer();
                
                customer.FullName = name;
                    customer.NationalId = nationalId;
                    customer.DateOfBirth = dob;
                    customer.Email = email;
                    customer.PhoneNumber = phone;
                    customer.Address = address;
                    customer.CustomerType = choice;
                
                db.Customers.Add(customer);
                db.SaveChanges();

                Console.WriteLine("Customer Added Successfully!");
            }

            #endregion

            #region Open Account

            static void OpenAccount(BankDbContext db)
            {
                Console.Write("Account Number: ");
                string accNum = Console.ReadLine()!;

                Console.WriteLine("\nAccount Type:");
                Console.WriteLine("1. Savings");
                Console.WriteLine("2. Current");
                Console.WriteLine("3. Business");
                Console.Write("Choice: ");

                string accChoice = Console.ReadLine()!;

                accChoice = accChoice switch
                {
                    "1" => "Savings",
                    "2" => "Current",
                    "3" => "Business",
                    _ => ""
                };
                if (accChoice == "")
                {
                    Console.WriteLine("Invalid Choice!");
                    return;
                }

                Console.Write("Branch Code: ");
                string branchCode = Console.ReadLine()!;

                var branch = db.Branches
                    .FirstOrDefault(b => b.Code == branchCode);

                if (branch == null)
                {
                    Console.WriteLine("Branch Not Found!");
                    return;
                }

                Console.Write("Customer Id: ");
                int customerId = int.Parse(Console.ReadLine()!);

                var customer = db.Customers.Find(customerId);

                if (customer == null)
                {
                    Console.WriteLine("Customer Not Found!");
                    return;
                }

                Console.WriteLine("\nOwnership Type:");
                Console.WriteLine("1. Primary");
                Console.WriteLine("2. CoHolder");
                Console.Write("Choice: ");

                string ownership = Console.ReadLine()!;

                ownership = ownership switch
                {
                    "1" => "Primary",
                    "2" => "CoHolder",
                    _ => ""
                };

                if (ownership == "")
                {
                    Console.WriteLine("Invalid Choice!");
                    return;
                }

                Account account = new();

                account.AccountNumber = accNum;
                account.CurrentBalance = 0;
                account.OpeningDate = DateTime.Now;
                account.BranchId = branch.Id;
                account.AccountType = accChoice;

            db.Accounts.Add(account);
                db.SaveChanges();

                CustomerAccount customerAccount = new()
                {
                    CustomerId = customerId,
                    AccountId = account.Id,
                    OwnershipStartDate = DateTime.Now,
                    OwnershipType = ownership,
                    AccountStatus = "Active"
                };

                db.CustomerAccounts.Add(customerAccount);
                db.SaveChanges();

                Console.WriteLine("Account Opened Successfully!");
            }

            #endregion

            #region Update Account Status
            /// ================= JOIN + UPDATE =================
            static void UpdateAccountStatus(BankDbContext db)
            {
                Console.Write("Account Number: ");
                var accNum = Console.ReadLine();

                Console.Write("Customer Id: ");
                int customerId = int.Parse(Console.ReadLine());

                var result =
                    (from ca in db.CustomerAccounts
                     join a in db.Accounts
                     on ca.AccountId equals a.Id
                     where ca.CustomerId == customerId
                           && a.AccountNumber == accNum
                     select ca).FirstOrDefault();

                if (result == null)
                {
                    Console.WriteLine("Record not found!");
                    return;
                }

                Console.Write("1) Active\n2) Closed\nChoice: ");
                var choice = Console.ReadLine();

                result.AccountStatus = choice == "1" ? "Active" : "Closed";

                db.SaveChanges();

                Console.WriteLine("Status Updated Successfully!");
            }

            #endregion

            #region Remove Account From Customer

            static void RemoveAccountFromCustomer(BankDbContext db)
            {
                Console.Write("Account Number: ");
                string accNum = Console.ReadLine()!;

                Console.Write("Customer Id: ");
                int customerId = int.Parse(Console.ReadLine()!);

                // ================= JOIN =================
                var record = (from ca in db.CustomerAccounts
                              join a in db.Accounts
                              on ca.AccountId equals a.Id
                              where ca.CustomerId == customerId
                              && a.AccountNumber == accNum
                              select ca)
                             .FirstOrDefault();

                if (record == null)
                {
                    Console.WriteLine("Record Not Found!");
                    return;
                }

                db.CustomerAccounts.Remove(record);

                db.SaveChanges();

                Console.WriteLine("Removed Successfully!");
            }

            #endregion

            #region List Customers
            // ================= JOIN + GROUPING =================
            static void ListCustomersQuery(BankDbContext db)
            {
                var result =
                    from c in db.Customers
                    join ca in db.CustomerAccounts
                        on c.Id equals ca.CustomerId
                    join a in db.Accounts
                        on ca.AccountId equals a.Id
                    join b in db.Branches
                        on a.BranchId equals b.Id
                    select new
                    {
                        Customer = c,
                        Account = a,
                        CustomerAccount = ca,
                        Branch = b
                    };

                var data = result.ToList();

                var groupedCustomers = data.GroupBy(x => x.Customer.Id);

                foreach (var group in groupedCustomers)
                {
                    var customer = group.First().Customer;

                    Console.WriteLine($"\n#{customer.Id} {customer.FullName} ({customer.CustomerType})\n");

                    foreach (var item in group)
                    {
                        Console.WriteLine(
                            $"   {item.Account.AccountNumber} | " +
                            $"{item.Account.AccountType} | " +
                            $"Balance: {item.Account.CurrentBalance} | " +
                            $"{item.CustomerAccount.OwnershipType} | " +
                            $"{item.CustomerAccount.AccountStatus} | " +
                            $"@ {item.Branch.Name}"
                        );
                    }
                }
            }
            #endregion

            #endregion
        }
    }
