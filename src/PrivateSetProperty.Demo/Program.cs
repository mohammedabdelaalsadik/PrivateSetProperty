using PrivateSetProperty.Domain;

Console.WriteLine("DDD private set examples");
Console.WriteLine();

ShowOrderLifecycle();
ShowBankAccountInvariant();
ShowCustomerEmailChange();

static void ShowOrderLifecycle()
{
    var order = new Order(Guid.NewGuid());
    order.AddLine("Domain-Driven Design book", quantity: 1, unitPrice: 45);
    order.AddLine("Refactoring book", quantity: 2, unitPrice: 39);

    Console.WriteLine($"Order {order.Id}");
    Console.WriteLine($"Status before submit: {order.Status}");
    Console.WriteLine($"Total amount: {order.TotalAmount:C}");

    order.Submit();
    order.MarkAsPaid();

    Console.WriteLine($"Status after payment: {order.Status}");
    Console.WriteLine();

    Try("add a line after payment", () => order.AddLine("Late item", 1, 10));
}

static void ShowBankAccountInvariant()
{
    var account = new BankAccount("Amina");

    account.Deposit(200);
    account.Withdraw(75);

    Console.WriteLine($"Account owner: {account.OwnerName}");
    Console.WriteLine($"Balance after valid operations: {account.Balance:C}");
    Console.WriteLine();

    Try("withdraw more than the balance", () => account.Withdraw(500));
}

static void ShowCustomerEmailChange()
{
    var customer = new Customer("Omar", "omar@example.com");

    customer.ConfirmEmail();
    Console.WriteLine($"Email confirmed: {customer.IsEmailConfirmed}");

    customer.ChangeEmail("new.omar@example.com");
    Console.WriteLine($"Email changed to: {customer.Email}");
    Console.WriteLine($"Email confirmed after change: {customer.IsEmailConfirmed}");
    Console.WriteLine();
}

static void Try(string actionName, Action action)
{
    try
    {
        action();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Cannot {actionName}: {ex.Message}");
        Console.WriteLine();
    }
}
