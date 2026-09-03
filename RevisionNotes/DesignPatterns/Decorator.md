# Decorator Design Pattern — Industry-Focused Notes

## 1. What Problem Does Decorator Solve?

Decorator is useful when:

> **You already have a working component, and you want to add optional behavior around it without modifying the original component.**

Typical additional behaviors:

* Logging
* Metrics
* Caching
* Retry
* Authorization
* Auditing
* Tracing
* Rate limiting
* Validation
* Performance measurement

Instead of putting everything into one class:

```text
Service
 ├── Logging
 ├── Retry
 ├── Metrics
 ├── Caching
 ├── Authorization
 └── Auditing
```

we can compose them:

```text
LoggingDecorator
       ↓
RetryDecorator
       ↓
MetricsDecorator
       ↓
CachingDecorator
       ↓
ActualService
```

---

# 2. Core Idea

The most important thing to remember:

> **Decorator wraps an existing implementation and adds behavior before/after delegating to it.**

The decorator implements the **same interface** as the object it wraps.

```csharp
public interface IService
{
    Task ExecuteAsync();
}
```

Actual implementation:

```csharp
public class Service : IService
{
    public async Task ExecuteAsync()
    {
        // Actual business operation
    }
}
```

Decorator:

```csharp
public class LoggingDecorator : IService
{
    private readonly IService _inner;

    public LoggingDecorator(IService inner)
    {
        _inner = inner;
    }

    public async Task ExecuteAsync()
    {
        Console.WriteLine("Before operation");

        await _inner.ExecuteAsync();

        Console.WriteLine("After operation");
    }
}
```

Composition:

```csharp
IService service =
    new LoggingDecorator(
        new Service()
    );
```

The caller still sees only:

```csharp
IService
```

---

# 3. The Mental Model

Think:

```text
Caller
   ↓
Decorator A
   ↓
Decorator B
   ↓
Decorator C
   ↓
Actual Service
```

For example:

```text
Metrics
   ↓
Retry
   ↓
Logging
   ↓
UserRepository
```

The caller simply does:

```csharp
await repository.GetByIdAsync(10);
```

It doesn't need to know that logging, retry, or metrics exist.

---

# 4. Industry Example: HTTP Client

Suppose we have:

```csharp
public interface IUserClient
{
    Task<User> GetUserAsync(int userId);
}
```

Actual HTTP client:

```csharp
public class UserClient : IUserClient
{
    public async Task<User> GetUserAsync(int userId)
    {
        // HTTP call to User Service

        return new User();
    }
}
```

Now we want logging.

```csharp
public class LoggingUserClient : IUserClient
{
    private readonly IUserClient _inner;

    public LoggingUserClient(IUserClient inner)
    {
        _inner = inner;
    }

    public async Task<User> GetUserAsync(int userId)
    {
        Console.WriteLine($"Calling GetUserAsync({userId})");

        var result = await _inner.GetUserAsync(userId);

        Console.WriteLine($"GetUserAsync({userId}) completed");

        return result;
    }
}
```

Now add retry:

```csharp
public class RetryUserClient : IUserClient
{
    private readonly IUserClient _inner;

    public RetryUserClient(IUserClient inner)
    {
        _inner = inner;
    }

    public async Task<User> GetUserAsync(int userId)
    {
        for (int attempt = 1; attempt <= 3; attempt++)
        {
            try
            {
                return await _inner.GetUserAsync(userId);
            }
            catch (Exception) when (attempt < 3)
            {
                Console.WriteLine($"Retrying... Attempt {attempt}");
            }
        }

        throw new Exception("Request failed");
    }
}
```

Compose:

```csharp
IUserClient client =
    new RetryUserClient(
        new LoggingUserClient(
            new UserClient()
        )
    );
```

Flow:

```text
Caller
   ↓
RetryUserClient
   ↓
LoggingUserClient
   ↓
UserClient
   ↓
HTTP Service
```

---

# 5. Industry Example: Repository + Caching

This is a very common backend use case.

```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
}
```

Actual repository:

```csharp
public class UserRepository : IUserRepository
{
    public async Task<User?> GetByIdAsync(int id)
    {
        // Database query

        return new User();
    }
}
```

Caching decorator:

```csharp
public class CachedUserRepository : IUserRepository
{
    private readonly IUserRepository _inner;

    public CachedUserRepository(IUserRepository inner)
    {
        _inner = inner;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        // 1. Check Redis

        var cachedUser = await GetFromCacheAsync(id);

        if (cachedUser != null)
            return cachedUser;

        // 2. Call actual repository

        var user = await _inner.GetByIdAsync(id);

        // 3. Store in Redis

        return user;
    }

    private Task<User?> GetFromCacheAsync(int id)
    {
        // Redis logic
        throw new NotImplementedException();
    }
}
```

Architecture:

```text
CachedUserRepository
        ↓
LoggingRepository
        ↓
MetricsRepository
        ↓
UserRepository
        ↓
Database
```

The actual `UserRepository` doesn't need to know anything about caching or logging.

---

# 6. Industry Example: Authorization

Suppose:

```csharp
public interface IReportService
{
    Task<Report> GenerateReportAsync(int reportId);
}
```

Actual service:

```csharp
public class ReportService : IReportService
{
    public async Task<Report> GenerateReportAsync(int reportId)
    {
        // Generate report

        return new Report();
    }
}
```

Authorization decorator:

```csharp
public class AuthorizedReportService : IReportService
{
    private readonly IReportService _inner;
    private readonly IUserContext _userContext;

    public AuthorizedReportService(
        IReportService inner,
        IUserContext userContext)
    {
        _inner = inner;
        _userContext = userContext;
    }

    public async Task<Report> GenerateReportAsync(int reportId)
    {
        if (!_userContext.IsAuthorized("GenerateReport"))
        {
            throw new UnauthorizedAccessException();
        }

        return await _inner.GenerateReportAsync(reportId);
    }
}
```

Flow:

```text
Authorization
      ↓
Logging
      ↓
Metrics
      ↓
ReportService
```

---

# 7. Industry Example: Payment Processing

Suppose:

```csharp
public interface IPaymentProcessor
{
    Task ProcessAsync(Payment payment);
}
```

Core implementation:

```csharp
public class PaymentProcessor : IPaymentProcessor
{
    public async Task ProcessAsync(Payment payment)
    {
        // Call payment gateway
    }
}
```

Additional requirements:

```text
PaymentProcessor
      +
Logging
      +
Metrics
      +
Fraud Detection
      +
Retry
      +
Audit
```

Possible architecture:

```text
AuditDecorator
      ↓
FraudDetectionDecorator
      ↓
RetryDecorator
      ↓
LoggingDecorator
      ↓
PaymentProcessor
```

The payment processor itself only focuses on:

> **Processing the payment.**

---

# 8. Why Not Just Use Inheritance?

You might initially try:

```csharp
class LoggingUserClient : UserClient
{
}
```

Then:

```text
LoggingUserClient
RetryLoggingUserClient
MetricsRetryLoggingUserClient
CachingMetricsRetryLoggingUserClient
...
```

This leads to a **combinatorial explosion**.

If you have:

```text
Logging
Retry
Caching
Metrics
Tracing
Authorization
```

you may need many combinations.

Decorator solves this through composition:

```text
Logging
   +
Retry
   +
Caching
   +
Metrics
```

Each behavior can be independently added.

---

# 9. Decorator vs Inheritance

### Inheritance

Represents:

> **IS-A**

```text
LoggingUserClient
       IS-A
UserClient
```

### Decorator

Represents:

> **HAS-A**

```text
LoggingUserClient
       HAS-A
IUserClient
```

Example:

```csharp
public class LoggingUserClient : IUserClient
{
    private readonly IUserClient _inner;
}
```

The decorator contains another implementation and delegates to it.

---

# 10. Decorator vs Strategy

This distinction is extremely important.

## Strategy

Use Strategy when you want to **change/choose the algorithm**.

Example:

```text
PaymentService
      ↓
CreditCardStrategy

OR

PaymentService
      ↓
UPIStrategy

OR

PaymentService
      ↓
PayPalStrategy
```

You choose one strategy.

### Strategy = Replace behavior

---

## Decorator

Use Decorator when you want to **add behavior around an existing operation**.

```text
PaymentProcessor
      +
Logging
      +
Metrics
      +
Retry
```

### Decorator = Add behavior

Remember:

```text
Strategy  → "How should I do this?"
Decorator → "What additional behavior should I add?"
```

---

# 11. Decorator vs Middleware

ASP.NET Core middleware is conceptually very similar.

Typical request flow:

```text
HTTP Request
     ↓
Authentication
     ↓
Authorization
     ↓
Logging
     ↓
Exception Handling
     ↓
Rate Limiting
     ↓
Controller
```

Each layer wraps/continues the next operation.

Middleware isn't simply "the Decorator pattern", but the mental model is very similar:

> **Wrap an operation with additional behavior without changing the core operation.**

---

# 12. How to Recognize Decorator in Real Projects

Ask these questions.

## Question 1

Do I already have a working component?

Examples:

```text
IUserRepository
IHttpClient
IPaymentProcessor
IEmailSender
INotificationService
IFileStorage
IReportService
```

If yes, continue.

---

## Question 2

Do I want to add behavior around it?

Examples:

```text
Logging
Metrics
Caching
Retry
Authorization
Auditing
Tracing
Rate Limiting
Validation
```

If yes:

> Think about Decorator.

---

## Question 3

Should these behaviors be independently composable?

For example:

```text
Service A:
Logging + Retry

Service B:
Logging + Retry + Metrics + Cache

Service C:
Logging + Authorization
```

If yes:

> Decorator becomes a strong candidate.

---

# 13. The Strongest Signal

Suppose your service starts looking like:

```csharp
public async Task<User> GetUserAsync(int id)
{
    Log();

    CheckAuthorization();

    CheckCache();

    StartMetrics();

    try
    {
        return await Retry(
            async () =>
            {
                return await GetFromDatabase(id);
            });
    }
    finally
    {
        StopMetrics();
    }
}
```

This is a warning sign.

The actual business operation is:

```csharp
GetFromDatabase(id);
```

But it is surrounded by many infrastructure concerns.

You could instead have:

```text
CachingDecorator
       ↓
AuthorizationDecorator
       ↓
MetricsDecorator
       ↓
RetryDecorator
       ↓
LoggingDecorator
       ↓
UserRepository
```

Now:

```text
UserRepository
```

has one responsibility:

> Get the user from the database.

---

# 14. When Should You Think "Decorator"?

Memorize this sentence:

> **"I have an object that already does X, but I want some instances of it to additionally do Y, without modifying X."**

Immediately think:

**Decorator.**

Examples:

```text
IUserRepository
      +
Caching

IHttpClient
      +
Retry

IPaymentProcessor
      +
Fraud Check

INotificationService
      +
Logging

IFileStorage
      +
Encryption

IReportService
      +
Authorization

IOrderService
      +
Audit

IExternalApiClient
      +
Metrics
```

---

# 15. When NOT to Use Decorator

Don't automatically create decorators for every cross-cutting concern.

Consider framework-level mechanisms first.

For example, in ASP.NET Core:

```text
Logging
Tracing
Authentication
Authorization
Exception Handling
Rate Limiting
```

may be better handled by:

* Middleware
* Filters
* Built-in logging
* OpenTelemetry
* Framework infrastructure
* Dependency Injection configuration

Decorator is particularly useful when:

* You have an interface/abstraction.
* You already have a working implementation.
* You want to add behavior around it.
* The behavior is optional.
* Behaviors need to be composable.
* Different consumers need different combinations.

---

# 16. The Decorator Template

This is the template worth remembering.

```csharp
public interface IService
{
    Task ExecuteAsync();
}
```

Core implementation:

```csharp
public class Service : IService
{
    public async Task ExecuteAsync()
    {
        // Actual business operation
    }
}
```

Decorator:

```csharp
public class SomeDecorator : IService
{
    private readonly IService _inner;

    public SomeDecorator(IService inner)
    {
        _inner = inner;
    }

    public async Task ExecuteAsync()
    {
        // BEFORE

        await _inner.ExecuteAsync();

        // AFTER
    }
}
```

Composition:

```csharp
IService service =
    new SomeDecorator(
        new Service()
    );
```

Multiple decorators:

```csharp
IService service =
    new DecoratorA(
        new DecoratorB(
            new DecoratorC(
                new Service()
            )
        )
    );
```

---

# 17. Decorator Flow

Suppose:

```csharp
IService service =
    new LoggingDecorator(
        new RetryDecorator(
            new MetricsDecorator(
                new Service()
            )
        )
    );
```

Calling:

```csharp
await service.ExecuteAsync();
```

Flow:

```text
Caller
  ↓
LoggingDecorator
  ↓
RetryDecorator
  ↓
MetricsDecorator
  ↓
Service
```

Execution can look like:

```text
Logging BEFORE
    ↓
Retry BEFORE
    ↓
Metrics BEFORE
    ↓
Actual Service
    ↓
Metrics AFTER
    ↓
Retry AFTER
    ↓
Logging AFTER
```

---

# 18. Quick Interview Definition

If asked:

> What is the Decorator Design Pattern?

A good practical answer:

> **Decorator allows us to dynamically add responsibilities or behaviors to an existing object without modifying its implementation. The decorator implements the same interface as the wrapped object and delegates the core operation to it. Multiple decorators can be composed to combine behaviors such as logging, caching, retry, metrics, authorization, and auditing.**

---

# 19. Final Mental Model

Don't memorize UML diagrams.

Remember this:

```text
Stable Core Operation
        ↓
Need Additional Behavior
        ↓
Don't Want to Modify Core
        ↓
Behavior Should Be Optional/Composable
        ↓
       DECORATOR
```

Or even shorter:

```text
"I have X.
I want X + Y.
But I don't want to modify X."

             ↓

         Decorator
```

---

# 20. Most Important Industry Use Cases

| Scenario             | Possible Decorator     |
| -------------------- | ---------------------- |
| Repository           | Caching                |
| HTTP Client          | Retry                  |
| External API         | Logging                |
| Payment Processor    | Fraud Detection        |
| Payment Processor    | Audit                  |
| Notification Service | Logging                |
| Report Service       | Authorization          |
| File Storage         | Encryption             |
| Service              | Metrics                |
| Service              | Tracing                |
| API Client           | Rate Limiting          |
| Database Access      | Performance Monitoring |

### One-line rule

> **Decorator is a strong candidate whenever you want to wrap an existing operation with optional, independently composable behavior.**
