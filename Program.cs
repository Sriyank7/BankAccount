using OOPs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPs
{
    public class BankAccount
    {
        public string AccountHolder { get; set; }
        public string AccountNumber { get; set; }
        public float balance = 0;
        public void Deposit(float amount)
        {
            balance += amount;
            Console.WriteLine($"Deposited{amount} new Balance{balance}");
        }
        public void WithDraw(float amount)
        {
            if (balance >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew{amount} new Balance{balance}");
            }
            else
            {
                Console.WriteLine("Insufficient funds");
            }
        }
    }
    public class SavingsAccount : BankAccount
    {

        public void ApplyInterest(float InterestRate)
        {
            float interest = balance * InterestRate;
            balance += interest;
            Console.WriteLine($"Interest{interest} new balance{balance}");
        }
    }
    public class CurrentAccount : BankAccount
    {
        public float Limit;
        public void WithDraw(float amount)
        {
            if (balance + Limit >= amount)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew{amount}, balance{balance}");
            }
            else
            {
                Console.WriteLine("Withdrawal exceeds");
            }
        }
    }
}
using OOPs;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Savings Account");
        SavingsAccount mySavings = new SavingsAccount();
        mySavings.AccountHolder = "Alice";
        mySavings.AccountNumber = "S123";
        mySavings.Deposit(1000f);
        mySavings.WithDraw(200f);
        mySavings.ApplyInterest(0.05f);
        mySavings.WithDraw(900f);
        Console.WriteLine("Current Account");
        CurrentAccount myCurrent = new CurrentAccount();
        myCurrent.AccountHolder = "Bob";
        myCurrent.AccountNumber = "C456";
        myCurrent.Limit = 500f;
        myCurrent.Deposit(1000f);
        myCurrent.WithDraw(1200f);
    }
}
