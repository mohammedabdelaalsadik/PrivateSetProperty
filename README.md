# Private Set Property in DDD Entities

This repository is a small .NET sample and article about when to use `private set` on entity properties in Domain-Driven Design.

The main idea is simple: an entity should expose state for reading, but important changes should go through domain methods that protect business rules.

```csharp
public OrderStatus Status { get; private set; }

public void Submit()
{
    if (Lines.Count == 0)
    {
        throw new InvalidOperationException("Cannot submit an order without lines.");
    }

    Status = OrderStatus.Submitted;
}
```

External code can read `Status`, but it cannot assign any status it wants. It must call `Submit`, `MarkAsPaid`, or `Cancel`, where the entity can enforce valid transitions.

## Project Structure

```text
src/
  PrivateSetProperty.Domain/
    BankAccount.cs
    Customer.cs
    Order.cs
    OrderLine.cs
    OrderStatus.cs
  PrivateSetProperty.Demo/
    Program.cs
```

## Run the Sample

```bash
dotnet run --project src/PrivateSetProperty.Demo/PrivateSetProperty.Demo.csproj
```

The demo shows valid domain operations and invalid operations that are blocked by the entity.

## Why `private set` Matters

In an anemic model, properties are often changed directly:

```csharp
order.Status = OrderStatus.Paid;
account.Balance -= 100;
customer.IsEmailConfirmed = true;
```

That style moves business rules away from the domain model and spreads them across services, controllers, handlers, or UI code. Over time, it becomes easy to create invalid state.

With `private set`, the entity owns its state transitions:

```csharp
order.Submit();
order.MarkAsPaid();
account.Withdraw(100);
customer.ChangeEmail("new@example.com");
```

The public API describes the business operation, not just the data assignment.

## Case 1: Identity Should Not Change

An entity identity should normally be assigned once and never changed by application code.

```csharp
public Guid Id { get; private set; }
```

In this sample, `Order`, `Customer`, and `BankAccount` all expose `Id` with `private set`.

Why:

- Identity defines the entity.
- Changing identity can corrupt persistence and equality assumptions.
- Consumers should not be able to turn one entity into another by assigning a new ID.

## Case 2: Protect Lifecycle State

Some properties represent lifecycle state. For example, an order moves from `Draft` to `Submitted` to `Paid`.

```csharp
public OrderStatus Status { get; private set; }
```

The entity exposes meaningful methods:

```csharp
public void Submit()
public void MarkAsPaid()
public void Cancel(string reason)
```

Each method checks whether the transition is allowed:

- A draft order can be submitted.
- Only submitted orders can be paid.
- A paid order cannot be cancelled.
- A submitted or paid order cannot receive new lines.

This prevents code like this:

```csharp
order.Status = OrderStatus.Paid;
```

That assignment skips the rule that only submitted orders can be paid.

## Case 3: Protect Calculated or Derived State

The `Order.TotalAmount` property is calculated from order lines:

```csharp
public decimal TotalAmount => _lines.Sum(line => line.LineTotal);
```

It has no setter at all because assigning a total directly would create duplication and possible inconsistency.

If the total changes, it should change because the order lines changed through valid behavior.

## Case 4: Protect Numeric Invariants

The `BankAccount` entity protects `Balance`:

```csharp
public decimal Balance { get; private set; }
```

Balance can only change through:

```csharp
public void Deposit(decimal amount)
public void Withdraw(decimal amount)
```

Those methods enforce rules:

- Deposit amount must be positive.
- Withdrawal amount must be positive.
- Withdrawal cannot exceed the current balance.

This keeps the account from entering an invalid state.

## Case 5: Keep Related State Changes Together

When a customer changes their email, the email confirmation status must be reset.

```csharp
public string Email { get; private set; }
public bool IsEmailConfirmed { get; private set; }
```

The entity method keeps both changes together:

```csharp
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
```

Without this method, external code might update `Email` and forget to reset `IsEmailConfirmed`.

## Case 6: Support ORMs Without Giving Up Encapsulation

Many ORMs, including Entity Framework Core, can work with private setters and private constructors.

```csharp
private Order()
{
}
```

The private constructor exists for materialization. Application code still uses the public constructor and domain methods.

That means persistence needs do not have to force public setters into the domain model.

## When Not to Use `private set`

Do not apply this rule blindly.

Public setters can be fine for:

- DTOs.
- API request models.
- Read models.
- View models.
- Configuration objects.
- Simple data transfer structures with no domain rules.

Use `private set` when the property is part of entity consistency or business behavior.

## Practical Rule

Ask this question for each property:

> Can any caller assign this value at any time without breaking a business rule?

If the answer is no, avoid a public setter. Use `private set`, a calculated property, or a method that expresses the domain operation.

## Summary

Use `private set` in DDD entities when:

- The property is an identity.
- The property is part of an invariant.
- The value changes only through domain behavior.
- Direct assignment could create invalid state.
- Multiple properties must change together.
- You want the code to express business operations instead of raw data mutation.

The goal is not to make every setter private. The goal is to make invalid business operations hard to write and easy to notice.
