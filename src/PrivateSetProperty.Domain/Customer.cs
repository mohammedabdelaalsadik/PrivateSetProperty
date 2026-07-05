namespace PrivateSetProperty.Domain;

public sealed class Customer
{
    private Customer()
    {
        Name = string.Empty;
        Email = string.Empty;
    }

    public Customer(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Customer name is required.", nameof(name));
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = NormalizeEmail(email);
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public string Email { get; private set; }

    public bool IsEmailConfirmed { get; private set; }

    public void ConfirmEmail()
    {
        IsEmailConfirmed = true;
    }

    public void ChangeEmail(string newEmail)
    {
        var normalizedEmail = NormalizeEmail(newEmail);

        if (Email == normalizedEmail)
        {
            return;
        }

        Email = normalizedEmail;
        IsEmailConfirmed = false;
    }

    private static string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.", nameof(email));
        }

        if (!email.Contains('@', StringComparison.Ordinal))
        {
            throw new ArgumentException("Email must contain '@'.", nameof(email));
        }

        return email.Trim().ToLowerInvariant();
    }
}
