namespace PrivateSetProperty.Domain;

public sealed class BankAccount
{
    private BankAccount()
    {
        OwnerName = string.Empty;
    }

    public BankAccount(string ownerName)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
        {
            throw new ArgumentException("Owner name is required.", nameof(ownerName));
        }

        Id = Guid.NewGuid();
        OwnerName = ownerName.Trim();
    }

    public Guid Id { get; private set; }

    public string OwnerName { get; private set; }

    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be greater than zero.");
        }

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be greater than zero.");
        }

        if (Balance < amount)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }

        Balance -= amount;
    }
}
