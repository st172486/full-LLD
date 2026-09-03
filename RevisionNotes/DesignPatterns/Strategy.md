# Strategy Design Pattern — C# Industry Notes

## 1. What is Strategy Design Pattern?

The **Strategy Design Pattern** is used when:

> **We have multiple ways (algorithms/behaviors) of performing the same operation, and we want to keep those algorithms interchangeable.**

The main idea is:

```text
Same job
   |
   +---- Algorithm A
   +---- Algorithm B
   +---- Algorithm C
```

Instead of putting all algorithms inside one class using large `if/else` or `switch` blocks, we extract each algorithm into its own class.

---

# 2. The Most Important Mental Model

Don't memorize:

> Strategy = Interface + Multiple Classes + Context

Instead remember:

> ## Strategy = Interchangeable Algorithm

Ask yourself:

> **"Are there multiple ways of doing the same thing?"**

If yes, Strategy might be appropriate.

Examples:

```text
Process Payment
    ├── Credit Card
    ├── UPI
    └── PayPal
```

```text
Send Notification
    ├── Email
    ├── SMS
    └── Push
```

```text
Rank Candidates
    ├── Skill-based
    ├── Experience-based
    └── AI-based
```

```text
Store File
    ├── Local Storage
    ├── AWS S3
    └── Azure Blob
```

---

# 3. The Core Problem Strategy Solves

Without Strategy, code often becomes:

```csharp
public void Process(string type)
{
    if (type == "A")
    {
        // Algorithm A
    }
    else if (type == "B")
    {
        // Algorithm B
    }
    else if (type == "C")
    {
        // Algorithm C
    }
}
```

As the application grows:

```text
A → 100 lines
B → 150 lines
C → 200 lines
D → 100 lines
E → 300 lines
```

The class becomes difficult to:

* understand
* test
* modify
* maintain
* extend

Strategy separates these algorithms.

---

# 4. Strategy Structure

Typical structure:

```text
                  Strategy
                     |
          ┌──────────┼──────────┐
          ↓          ↓          ↓
      Strategy A  Strategy B  Strategy C
```

Example:

```csharp
public interface IPaymentStrategy
{
    PaymentResult Process(decimal amount);
}
```

Implementations:

```csharp
public class UpiPaymentStrategy : IPaymentStrategy
{
    public PaymentResult Process(decimal amount)
    {
        // UPI logic
    }
}
```

```csharp
public class CreditCardPaymentStrategy : IPaymentStrategy
{
    public PaymentResult Process(decimal amount)
    {
        // Credit card logic
    }
}
```

```csharp
public class PayPalPaymentStrategy : IPaymentStrategy
{
    public PaymentResult Process(decimal amount)
    {
        // PayPal logic
    }
}
```

---

# 5. Industry Example — Payment Processing

Payment processing is a very common Strategy use case.

Suppose an application supports:

```text
Credit Card
UPI
PayPal
Bank Transfer
```

A bad implementation might be:

```csharp
public void Pay(string paymentType, decimal amount)
{
    if (paymentType == "upi")
    {
        // UPI logic
    }
    else if (paymentType == "card")
    {
        // Card logic
    }
    else if (paymentType == "paypal")
    {
        // PayPal logic
    }
}
```

Instead:

```csharp
public interface IPaymentStrategy
{
    PaymentResult Process(decimal amount);
}
```

### UPI

```csharp
public class UpiPaymentStrategy : IPaymentStrategy
{
    public PaymentResult Process(decimal amount)
    {
        // UPI-specific implementation

        return PaymentResult.Success();
    }
}
```

### Credit Card

```csharp
public class CreditCardPaymentStrategy : IPaymentStrategy
{
    public PaymentResult Process(decimal amount)
    {
        // Credit-card-specific implementation

        return PaymentResult.Success();
    }
}
```

### PayPal

```csharp
public class PayPalPaymentStrategy : IPaymentStrategy
{
    public PaymentResult Process(decimal amount)
    {
        // PayPal-specific implementation

        return PaymentResult.Success();
    }
}
```

The service depends on the abstraction:

```csharp
public class PaymentService
{
    private readonly IPaymentStrategy _strategy;

    public PaymentService(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }

    public PaymentResult Pay(decimal amount)
    {
        return _strategy.Process(amount);
    }
}
```

The important thing:

```text
PaymentService
      |
      v
IPaymentStrategy
      |
      ├── UPI
      ├── Credit Card
      └── PayPal
```

`PaymentService` doesn't need to know how each payment mechanism works.

---

# 6. Industry Example — Candidate Ranking

An ATS/recruitment platform may have multiple ranking algorithms.

For example:

```text
Candidate Ranking
       |
       ├── Skill-based ranking
       ├── Experience-based ranking
       └── AI-based ranking
```

Strategy:

```csharp
public interface ICandidateRankingStrategy
{
    List<Candidate> Rank(List<Candidate> candidates);
}
```

Skill-based:

```csharp
public class SkillBasedRankingStrategy
    : ICandidateRankingStrategy
{
    public List<Candidate> Rank(List<Candidate> candidates)
    {
        return candidates
            .OrderByDescending(c => c.SkillScore)
            .ToList();
    }
}
```

Experience-based:

```csharp
public class ExperienceBasedRankingStrategy
    : ICandidateRankingStrategy
{
    public List<Candidate> Rank(List<Candidate> candidates)
    {
        return candidates
            .OrderByDescending(c => c.YearsOfExperience)
            .ToList();
    }
}
```

AI-based:

```csharp
public class AiRankingStrategy
    : ICandidateRankingStrategy
{
    public List<Candidate> Rank(List<Candidate> candidates)
    {
        // AI-based ranking logic

        return candidates;
    }
}
```

Now:

```csharp
public class CandidateRankingService
{
    private readonly ICandidateRankingStrategy _strategy;

    public CandidateRankingService(
        ICandidateRankingStrategy strategy)
    {
        _strategy = strategy;
    }

    public List<Candidate> Rank(List<Candidate> candidates)
    {
        return _strategy.Rank(candidates);
    }
}
```

This is a very realistic Strategy use case because ranking algorithms can evolve independently.

---

# 7. Industry Example — Notification Delivery

Suppose the system supports:

```text
Email
SMS
Push Notification
WhatsApp
```

Instead of:

```csharp
if (type == "email")
{
}
else if (type == "sms")
{
}
else if (type == "push")
{
}
```

Use:

```csharp
public interface INotificationStrategy
{
    Task SendAsync(
        string recipient,
        string message);
}
```

Email:

```csharp
public class EmailNotificationStrategy
    : INotificationStrategy
{
    public async Task SendAsync(
        string recipient,
        string message)
    {
        // Email provider logic
    }
}
```

SMS:

```csharp
public class SmsNotificationStrategy
    : INotificationStrategy
{
    public async Task SendAsync(
        string recipient,
        string message)
    {
        // SMS provider logic
    }
}
```

Push:

```csharp
public class PushNotificationStrategy
    : INotificationStrategy
{
    public async Task SendAsync(
        string recipient,
        string message)
    {
        // Push notification logic
    }
}
```

---

# 8. Industry Example — Shipping Calculation

Shipping methods:

```text
Standard
Express
Same Day
International
```

All of them answer the same question:

> "What is the shipping cost?"

Strategy:

```csharp
public interface IShippingStrategy
{
    decimal Calculate(Order order);
}
```

Standard:

```csharp
public class StandardShippingStrategy
    : IShippingStrategy
{
    public decimal Calculate(Order order)
    {
        return 50;
    }
}
```

Express:

```csharp
public class ExpressShippingStrategy
    : IShippingStrategy
{
    public decimal Calculate(Order order)
    {
        return 150;
    }
}
```

International:

```csharp
public class InternationalShippingStrategy
    : IShippingStrategy
{
    public decimal Calculate(Order order)
    {
        // Weight
        // Distance
        // Country
        // Customs
        // etc.

        return 1000;
    }
}
```

---

# 9. Industry Example — Pricing

Different customers can have different pricing rules:

```text
Regular Customer
      ↓
Standard Pricing

Enterprise Customer
      ↓
Volume Discount

Premium Customer
      ↓
Special Pricing

Promotional Customer
      ↓
Discount Pricing
```

Strategy:

```csharp
public interface IPricingStrategy
{
    decimal CalculatePrice(
        Product product,
        Customer customer);
}
```

Standard:

```csharp
public class StandardPricingStrategy
    : IPricingStrategy
{
    public decimal CalculatePrice(
        Product product,
        Customer customer)
    {
        return product.BasePrice;
    }
}
```

Enterprise:

```csharp
public class EnterprisePricingStrategy
    : IPricingStrategy
{
    public decimal CalculatePrice(
        Product product,
        Customer customer)
    {
        return product.BasePrice * 0.80m;
    }
}
```

---

# 10. Industry Example — File Storage

A backend may support:

```text
Local Disk
AWS S3
Azure Blob Storage
Google Cloud Storage
```

All of them perform the same conceptual operation:

```text
Upload
Download
Delete
```

Strategy:

```csharp
public interface IFileStorageStrategy
{
    Task UploadAsync(FileData file);

    Task<FileData> DownloadAsync(string key);

    Task DeleteAsync(string key);
}
```

S3:

```csharp
public class S3StorageStrategy
    : IFileStorageStrategy
{
    public async Task UploadAsync(FileData file)
    {
        // Upload to S3
    }

    public async Task<FileData> DownloadAsync(string key)
    {
        // Download from S3

        throw new NotImplementedException();
    }

    public async Task DeleteAsync(string key)
    {
        // Delete from S3
    }
}
```

Local storage:

```csharp
public class LocalStorageStrategy
    : IFileStorageStrategy
{
    public async Task UploadAsync(FileData file)
    {
        // Save to local filesystem
    }

    public async Task<FileData> DownloadAsync(string key)
    {
        // Read from filesystem

        throw new NotImplementedException();
    }

    public async Task DeleteAsync(string key)
    {
        // Delete local file
    }
}
```

This is useful when infrastructure implementations may change.

---

# 11. How to Recognize Strategy in Production Code

This is the most important section.

When reading production code, ask:

## Question 1

> Do I have multiple ways of performing the same operation?

Example:

```text
Calculate Shipping
    ├── Standard
    ├── Express
    └── International
```

Potential Strategy.

---

## Question 2

> Are these algorithms likely to change independently?

Example:

```text
Candidate Ranking
    ├── Skill algorithm
    ├── Experience algorithm
    └── AI algorithm
```

If each algorithm evolves independently, Strategy becomes more attractive.

---

## Question 3

> Is my class accumulating `if/else` or `switch` statements?

Example:

```csharp
switch (paymentType)
{
    case "upi":
        ProcessUpi();
        break;

    case "card":
        ProcessCard();
        break;

    case "paypal":
        ProcessPaypal();
        break;
}
```

This is a strong Strategy signal.

But remember:

> A `switch` alone does NOT mean Strategy.

Ask whether the cases represent different algorithms for the same operation.

---

# 12. The Most Important Rule

Remember:

> ## Same job + different algorithm = Strategy candidate

Examples:

```text
Same job:
Process Payment

Different algorithms:
UPI
Card
PayPal
```

```text
Same job:
Calculate Shipping

Different algorithms:
Standard
Express
International
```

```text
Same job:
Rank Candidates

Different algorithms:
Skill
Experience
AI
```

```text
Same job:
Store File

Different algorithms:
S3
Azure
Local
```

```text
Same job:
Send Notification

Different algorithms:
Email
SMS
Push
```

---

# 13. Strategy Is NOT "Replace Every If"

This is a very important mistake to avoid.

Don't see:

```csharp
if (age >= 18)
{
}
else
{
}
```

and immediately create:

```text
IAgeStrategy
AdultStrategy
MinorStrategy
```

That's unnecessary.

Strategy is appropriate when there are **meaningful interchangeable algorithms/behaviors**.

Don't over-engineer simple logic.

---

# 14. Strategy and Polymorphism

Strategy is implemented using normal object-oriented principles.

Usually:

```text
Interface
    ↓
Multiple Implementations
```

For example:

```csharp
public interface IPaymentStrategy
{
    PaymentResult Process(decimal amount);
}
```

Then:

```text
IPaymentStrategy
       |
       ├── UpiPaymentStrategy
       ├── CardPaymentStrategy
       └── PayPalPaymentStrategy
```

This is simply polymorphism being used to encapsulate interchangeable algorithms.

---

# 15. Strategy + Dependency Injection

In modern C#/.NET applications, Strategy is commonly combined with Dependency Injection.

For example:

```csharp
public interface IPaymentStrategy
{
    string PaymentType { get; }

    Task ProcessAsync(decimal amount);
}
```

UPI:

```csharp
public class UpiPaymentStrategy : IPaymentStrategy
{
    public string PaymentType => "upi";

    public Task ProcessAsync(decimal amount)
    {
        // UPI logic

        return Task.CompletedTask;
    }
}
```

Card:

```csharp
public class CardPaymentStrategy : IPaymentStrategy
{
    public string PaymentType => "card";

    public Task ProcessAsync(decimal amount)
    {
        // Card logic

        return Task.CompletedTask;
    }
}
```

Resolver:

```csharp
public class PaymentStrategyResolver
{
    private readonly IEnumerable<IPaymentStrategy> _strategies;

    public PaymentStrategyResolver(
        IEnumerable<IPaymentStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IPaymentStrategy Resolve(string paymentType)
    {
        return _strategies.First(
            x => x.PaymentType == paymentType);
    }
}
```

Usage:

```csharp
var strategy =
    resolver.Resolve(request.PaymentType);

await strategy.ProcessAsync(request.Amount);
```

This gives us:

```text
                    Request
                       |
                       ↓
                Payment Service
                       |
                       ↓
              Strategy Resolver
                       |
          ┌────────────┼────────────┐
          ↓            ↓            ↓
         UPI          Card        PayPal
       Strategy      Strategy      Strategy
```

This is a very common enterprise architecture.

---

# 16. Strategy vs Factory

These patterns are often used together but solve different problems.

## Strategy

Answers:

> **How should I perform this operation?**

Example:

```text
How should I process payment?

UPI Strategy
Card Strategy
PayPal Strategy
```

## Factory

Answers:

> **Which object/strategy should I select or create?**

Example:

```text
Which payment strategy should I use?

PaymentStrategyFactory
        |
        ├── UPI
        ├── Card
        └── PayPal
```

They can work together:

```text
Request
   ↓
Factory / Resolver
   ↓
Strategy
   ↓
Execute Algorithm
```

---

# 17. Strategy vs State

These two patterns are commonly confused.

## Strategy

The client/application chooses the algorithm.

```text
Payment
   ├── UPI
   ├── Card
   └── PayPal
```

Think:

> **How should I do this?**

---

## State

Behavior changes because the object's internal state changes.

Example:

```text
Order

Created
   ↓
Paid
   ↓
Shipped
   ↓
Delivered
```

Think:

> **What state am I currently in?**

Shortcut:

```text
Strategy → Choose algorithm

State → Behavior changes because state changes
```

---

# 18. Strategy vs Template Method

## Strategy

The entire algorithm/behavior can be swapped.

```text
Algorithm A
Algorithm B
Algorithm C
```

## Template Method

The overall workflow remains fixed, but certain steps vary.

Example:

```text
Process Application

1. Validate
2. Save
3. Notify
4. Audit
```

The workflow remains the same, but individual steps may be customizable.

---

# 19. Strategy Benefits

### 1. Removes large conditional blocks

Instead of:

```csharp
if (...)
else if (...)
else if (...)
```

we get:

```text
Strategy A
Strategy B
Strategy C
```

### 2. Follows Open/Closed Principle

Adding a new algorithm can often be done by adding a new strategy instead of modifying existing business logic.

```text
Existing:
UPI
Card

New:
RazorpayStrategy
```

No need to rewrite the existing payment algorithm implementations.

### 3. Easier testing

Each algorithm can be unit tested independently.

```text
UpiPaymentStrategyTests
CardPaymentStrategyTests
PayPalPaymentStrategyTests
```

### 4. Better separation of responsibilities

Each strategy contains one algorithm.

### 5. Algorithms can evolve independently

AI ranking can change without touching skill-based ranking.

---

# 20. Strategy Drawbacks

Strategy is not free.

You may end up with more classes:

```text
IPaymentStrategy
UpiPaymentStrategy
CardPaymentStrategy
PayPalPaymentStrategy
PaymentStrategyResolver
PaymentService
```

For simple applications this can be unnecessary complexity.

Use it when the variation is meaningful.

---

# 21. Production Smell

When you see:

```csharp
public class OrderService
{
    public decimal CalculateSomething(
        string type,
        Order order)
    {
        if (type == "A")
        {
            // 100 lines
        }
        else if (type == "B")
        {
            // 150 lines
        }
        else if (type == "C")
        {
            // 200 lines
        }

        return 0;
    }
}
```

Ask:

> **Are A, B and C different ways of performing the same operation?**

If yes:

```text
🚨 Strategy candidate
```

Extract:

```text
ISomethingStrategy

SomethingStrategyA
SomethingStrategyB
SomethingStrategyC
```

---

# 22. Strategy Recognition Checklist

When designing or reviewing a system:

```text
┌─────────────────────────────────────────────┐
│ 1. Multiple ways to perform same task?     │
└──────────────────────┬──────────────────────┘
                       │ YES
                       ↓
┌─────────────────────────────────────────────┐
│ 2. Algorithms change independently?        │
└──────────────────────┬──────────────────────┘
                       │ YES
                       ↓
┌─────────────────────────────────────────────┐
│ 3. Large if/else or switch based on type?  │
└──────────────────────┬──────────────────────┘
                       │ YES
                       ↓
┌─────────────────────────────────────────────┐
│ 4. Would separate algorithms be easier     │
│    to test and maintain?                   │
└──────────────────────┬──────────────────────┘
                       │ YES
                       ↓
             Think about Strategy
```

---

# 23. Real-World Strategy Examples to Remember

These are the examples worth remembering for interviews and system design:

| Domain            | Strategies                          |
| ----------------- | ----------------------------------- |
| Payment           | UPI, Card, PayPal, Bank Transfer    |
| Notification      | Email, SMS, Push, WhatsApp          |
| Shipping          | Standard, Express, International    |
| Pricing           | Standard, Enterprise, Promotional   |
| Candidate Ranking | Skill, Experience, AI               |
| File Storage      | Local, S3, Azure Blob               |
| Authentication    | Password, OAuth, API Key            |
| Compression       | ZIP, GZIP, Brotli                   |
| Fraud Detection   | Rule-based, ML-based, Risk scoring  |
| Search Ranking    | Relevance, Popularity, Personalized |
| Tax Calculation   | Different country/state algorithms  |
| Routing           | Fastest, Cheapest, Shortest         |
| Serialization     | JSON, XML, Protobuf                 |

---

# 24. Interview Definition

If an interviewer asks:

> **What is Strategy Design Pattern?**

A good answer:

> Strategy Design Pattern is a behavioral design pattern that encapsulates different algorithms or behaviors behind a common interface, allowing the application to switch between them without changing the client code.

Then give an industry example:

> For example, in a payment system, UPI, credit card, and PayPal can each be implemented as separate payment strategies. The payment service depends on the common payment strategy interface instead of containing large conditional blocks for every payment method.

---

# 25. The One Sentence to Remember

## Strategy = Same job, different ways of doing it.

Or:

```text
Same operation
      +
Multiple interchangeable algorithms
      +
Encapsulate each algorithm
      ↓
Strategy Pattern
```

When you see:

```text
"How should I perform this operation?"
```

and there are multiple valid answers:

> **Think Strategy.**

---

# 26. Quick Revision

```text
Strategy Pattern
        ↓
Encapsulate algorithms
        ↓
Each algorithm implements same interface
        ↓
Algorithms become interchangeable
        ↓
Client doesn't depend on concrete algorithm
        ↓
New algorithms can be added independently
```

### Most important signals

```text
Multiple algorithms
        +
Same operation
        +
Large conditional logic
        +
Algorithms change independently
        =
Strategy Candidate
```

### Don't use it when

```text
Simple if/else
Simple business rule
Only one implementation
Variation is unlikely
Creating many classes adds more complexity than value
```

### Most important examples

```text
Payment
Shipping
Pricing
Notifications
Candidate Ranking
File Storage
Fraud Detection
Search Ranking
Routing
Authentication
```

### Final mental model

> **Strategy isn't about interfaces or classes. Strategy is about isolating a behavior that has multiple interchangeable implementations.**
