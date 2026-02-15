public class Account
{
    public string Name { get; }
    public double Balance { get; private set; } 

    public Account(string name, double initialBalance)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Unnamed account" : name;

        Balance = initialBalance < 0 ? 0 : initialBalance;
    }

    public bool Deposit(double amount)
    {
        if (amount <= 0) return false;

        Balance += amount;
        return true;
    }

    public bool Withdrawal(double amount)
    {
        if (amount <= 0) return false;
        if (amount > Balance) return false;

        Balance -= amount;
        return true;
    }
}
