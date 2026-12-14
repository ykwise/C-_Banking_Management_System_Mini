using System;
using models;

public class Program
{
    static AccountService accService = new AccountService();



    public static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. View All Accounts");
            Console.WriteLine("3. Deposit Money");
            Console.WriteLine("4. Withdraw Money");
            Console.WriteLine("5. Transfer Money");
            Console.WriteLine("6.Check Balance");
            Console.WriteLine("7. Exit");
            System.Console.WriteLine();

            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine() ?? "";


            switch (choice)
            {
                case "1":
                    CreateAccount();
                    break;
                case "2":
                    ViewAccounts();
                    break;
                case "3":
                    DepositMoney();
                    break;
                case "4":
                    WithdrawMoney();
                    break;
                case "5":
                    TransferMoney();
                    break;
                case "6":
                    CheckBalance();
                    break;
                case "7":
                    running = false;
                    System.Console.WriteLine("Exiting...");
                    break;
                default:
                    System.Console.WriteLine("Invalid choice!!");
                    break;
            }

            static void CreateAccount()
            {
                Console.WriteLine("---Create Account ---");

                Console.Write("Enter Customer ID: ");
                int customerId = int.Parse(Console.ReadLine()!);

                Console.Write("Enter Full Name: ");
                string name = Console.ReadLine()!;

                Console.Write("Enter Email: ");
                string email = Console.ReadLine()!;

                Console.Write("Enter Phone Number: ");
                string phone = Console.ReadLine()!;

                Customer customer = new Customer(
                    customerId, name, email, phone);

                Console.Write("Enter Account Number: ");
                string accountNumber = Console.ReadLine()!.ToUpper();

                Console.Write("Enter Initial Balance: ");
                decimal balance = decimal.Parse(Console.ReadLine()!);

                Console.WriteLine("\n1. Savings Account");
                Console.WriteLine("2. Current Account");
                Console.Write("Choose Account Type: ");

                string type = Console.ReadLine()!;

                BankAccount? account = null;

                if (type == "1")
                {
                    Console.Write("Enter Interest Rate: ");
                    decimal rate = decimal.Parse(Console.ReadLine()!);

                    account = new SavingsAccount(
                        accountNumber, customer, balance, rate);
                }
                else if (type == "2")
                {
                    Console.Write("Enter Overdraft Limit: ");
                    decimal limit = decimal.Parse(Console.ReadLine()!);

                    account = new CurrentAccount(
                        accountNumber, customer, balance, limit);
                }
                else
                {
                    Console.WriteLine("Invalid account type.");
                    return;
                }

                if (accService.CreateAccount(account))
                    Console.WriteLine("Account created successfully!");
                else
                    Console.WriteLine("Account creation failed.");
            }

            static void ViewAccounts()
            {
                Console.WriteLine("---All Accounts ---");

                var accounts = accService.GetAllAccounts();

                if (accounts.Count == 0)
                {
                    Console.WriteLine("No accounts found.");
                    return;
                }

                foreach (var account in accounts)
                {
                    Console.WriteLine("------------------------");
                    Console.WriteLine($"Account Number: {account.AccountNumber}");
                    Console.WriteLine($"Holder: {account.AccountHolder.FullName}");
                    Console.WriteLine($"Balance: {account.Balance}");
                    Console.WriteLine($"Account Type: {account.GetType().Name}");
                }
            }

            static void DepositMoney()
            {
                Console.WriteLine("\n--- Deposit Money ---");

                Console.Write("Enter Account Number: ");
                string accountNumber = Console.ReadLine()!;

                Console.Write("Enter Amount: ");
                decimal amount = decimal.Parse(Console.ReadLine()!);

                if (accService.Deposit(accountNumber, amount))
                    Console.WriteLine("Deposit successful!");
                else
                    Console.WriteLine("Deposit failed.");
            }

            static void WithdrawMoney()
            {
                Console.WriteLine("--- Withdraw Money ---");

                Console.Write("Enter Account Number: ");
                string accountNumber = Console.ReadLine()!;

                Console.Write("Enter Amount: ");
                decimal amount = decimal.Parse(Console.ReadLine()!);

                if (accService.Withdraw(accountNumber, amount))
                    Console.WriteLine("Withdrawal successful!");
                else
                    Console.WriteLine("Withdrawal failed.");
            }

            static void TransferMoney()
            {
                Console.WriteLine("--- Transfer Money ---");

                Console.Write("Enter Sender Account Number: ");
                string fromNumber = Console.ReadLine()!;

                Console.Write("Enter Receiver Account Number: ");
                string toNumber = Console.ReadLine()!;

                Console.Write("Enter Transfer Amount: ");
                decimal amount = decimal.Parse(Console.ReadLine()!);

                BankAccount? fromAcc =
                    accService.GetAccountByNumber(fromNumber);

                BankAccount? toAcc =
                    accService.GetAccountByNumber(toNumber);

                if (fromAcc == null || toAcc == null)
                {
                    Console.WriteLine("One or both accounts do not exist.");
                    return;
                }

                if (accService.Transfer(fromAcc, toAcc, amount))
                    Console.WriteLine("Transfer successful!");
                else
                    Console.WriteLine("Transfer failed.");


            }


            static void CheckBalance()
            {
                Console.WriteLine("--- Check Balance ---");

                Console.Write("Enter Account Number: ");
                string accountNumber = Console.ReadLine() ?? "".ToUpper();

                decimal? balance = accService.GetBalance(accountNumber);

                if (balance == null)
                {
                    Console.WriteLine("Account not found.");
                    return;
                }

                Console.WriteLine($"Available Balance: ₹{balance.Value:N2}");
            }



        }

    }
}