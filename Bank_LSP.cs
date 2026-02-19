namespace SOLID_Fundamentals
{
    public abstract class Account
    {
        public decimal Balance { get; protected set; }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive");
            Balance += amount;
        }

        public abstract bool CanWithdraw(decimal amount);

        public virtual void Withdraw(decimal amount)
        {
            if (!CanWithdraw(amount))
                throw new InvalidOperationException("Withdrawal not allowed");
            Balance -= amount;
        }

        public virtual decimal CalculateInterest() => Balance * 0.01m;
    }

    public class SavingsAccount : Account
    {
        public decimal MinimumBalance { get; } = 100m;

        public override bool CanWithdraw(decimal amount) => Balance - amount >= MinimumBalance;
    }

    public class CheckingAccount : Account
    {
        public decimal OverdraftLimit { get; } = 500m;

        public override bool CanWithdraw(decimal amount) => Balance - amount >= -OverdraftLimit;
    }

    public class FixedDepositAccount : Account
    {
        public DateTime MaturityDate { get; }

        public FixedDepositAccount(DateTime maturityDate)
        {
            MaturityDate = maturityDate;
        }

        public override bool CanWithdraw(decimal amount) =>
            DateTime.Now >= MaturityDate && amount <= Balance;

        public override decimal CalculateInterest() => Balance * 0.05m;
    }

    public class Bank
    {
        public void ProcessWithdrawal(Account account, decimal amount)
        {
            if (!account.CanWithdraw(amount))
            {
                Console.WriteLine($"Withdrawal of {amount:C} not allowed for this account type");
                return;
            }

            try
            {
                account.Withdraw(amount);
                Console.WriteLine($"Successfully withdrew {amount:C}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Withdrawal failed: {ex.Message}");
            }
        }

        public void Transfer(Account from, Account to, decimal amount)
        {
            if (!from.CanWithdraw(amount))
                throw new InvalidOperationException("Insufficient funds or withdrawal not allowed");

            from.Withdraw(amount);
            to.Deposit(amount);
            Console.WriteLine($"Transferred {amount:C} successfully");
        }
    }
}