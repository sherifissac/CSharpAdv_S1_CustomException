using System.Net.WebSockets;

namespace CSharpAdv_S1_CustomException
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bank Account App.");
            Console.WriteLine("Please Enter Account Owner Name: ");
            string ownerName = Console.ReadLine();
            Console.WriteLine("Please Enter Initial Balance: ");
            decimal initialBalance = Convert.ToDecimal(Console.ReadLine());
            BankAccount bankAccount = new BankAccount(ownerName, initialBalance);
            try
            {
                Console.WriteLine("Please Enter withdraw Amount : ");
                decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());
                bankAccount.Withdraw(withdrawAmount);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("Error : " + ex.Message);
            }
            catch (Exception)
            {

                Console.WriteLine("An Error Occured, Please contact System Admin.");
            }
        }
        //define BankAccount class
        public class BankAccount
        {
            private decimal balance;
            private string ownerName;
            public BankAccount(string ownerName, decimal initialBalance)
            {
                this.ownerName = ownerName;
                balance = initialBalance;
            }
            public void Withdraw(decimal amount)
            {
                if (amount > balance)
                {
                    throw new InsufficientBalanceException("Insufficient balance.");
                }
                balance -= amount;
            }
            public decimal GetBalance()
            {
                return balance;
            }
        }
        //Define a custom exception class InsufficientBalanceException
        public class InsufficientBalanceException : Exception
        {
            public InsufficientBalanceException()
            {
            }
            public InsufficientBalanceException(string message) : base(message)
            {
            }
            public InsufficientBalanceException(string message, Exception inner) : base(message, inner)
            {
            }
        }
    }
}
