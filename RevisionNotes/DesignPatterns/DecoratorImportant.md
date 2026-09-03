# Decorator Design Pattern in C#

## 1. What is the Decorator Pattern?

The **Decorator Pattern** allows us to add new behavior to an existing class **without modifying the original class**.

Instead of changing `UserRepository` to add caching and logging, we create separate classes:

* `UserRepository` → Database logic
* `CachedUserRepository` → Caching logic
* `LoggingUserRepository` → Logging logic

All of them implement the same interface:

```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
}
```

---

# 2. Basic Structure

```text
                    IUserRepository
                           ▲
                           │
             ┌─────────────┴─────────────┐
             │                           │
     UserRepository              CachedUserRepository
             │                           │
          Database                    _inner
                                         │
                                         ▼
                                IUserRepository
```

The decorator implements the same interface as the class it wraps.

---

# 3. Real Repository

The real repository is responsible for communicating with the database.

```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id);
}
```

```csharp
public class UserRepository : IUserRepository
{
    public async Task<User?> GetByIdAsync(int id)
    {
        // Database query

        return new User
        {
            Id = id,
            Name = "John"
        };
    }
}
```

`UserRepository` has only one responsibility:

```text
UserRepository
      ↓
  Database
```

It does not know about caching or logging.

---

# 4. Cache Decorator

We want to add caching without modifying `UserRepository`.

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
        // 1. Check cache

        var cachedUser = await GetFromCacheAsync(id);

        if (cachedUser != null)
            return cachedUser;

        // 2. Call the wrapped repository

        var user = await _inner.GetByIdAsync(id);

        // 3. Store in cache

        if (user != null)
        {
            await SetInCacheAsync(id, user);
        }

        return user;
    }

    private Task<User?> GetFromCacheAsync(int id)
    {
        // Redis logic
        return Task.FromResult<User?>(null);
    }

    private Task SetInCacheAsync(int id, User user)
    {
        // Redis logic
        return Task.CompletedTask;
    }
}
```

The important part is:

```csharp
private readonly IUserRepository _inner;
```

The decorator contains another `IUserRepository`.

This is called **wrapping**.

```text
CachedUserRepository
        |
        | wraps
        ↓
UserRepository
```

---

# 5. Logging Decorator

We can create another decorator for logging.

```csharp
public class LoggingUserRepository : IUserRepository
{
    private readonly IUserRepository _inner;
    private readonly ILogger<LoggingUserRepository> _logger;

    public LoggingUserRepository(
        IUserRepository inner,
        ILogger<LoggingUserRepository> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Getting user with ID {UserId}",
            id);

        var user = await _inner.GetByIdAsync(id);

        _logger.LogInformation(
            "Finished getting user with ID {UserId}",
            id);

        return user;
    }
}
```

Again:

```csharp
private readonly IUserRepository _inner;
```

The logging decorator wraps another `IUserRepository`.

---

# 6. UserService

The service only depends on the interface.

```csharp
public class UserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<User?> GetUserAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}
```

Notice that `UserService` does **not** know about:

* Redis
* Caching
* Logging
* Database implementation

It only knows:

```csharp
IUserRepository
```

This is one of the major benefits of the pattern.

---

# 7. Dependency Injection

Now we use Dependency Injection to connect everything.

Using **Scrutor**:

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.Decorate<IUserRepository, CachedUserRepository>();

builder.Services.Decorate<IUserRepository, LoggingUserRepository>();

builder.Services.AddScoped<UserService>();
```

The registrations should only appear once.

---

# 8. Understanding `AddScoped`

This:

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();
```

means:

> When something asks for `IUserRepository`, use `UserRepository`.

Initially:

```text
IUserRepository
       ↓
UserRepository
```

---

# 9. Understanding `Decorate`

This:

```csharp
builder.Services.Decorate<IUserRepository, CachedUserRepository>();
```

means:

> Take the current `IUserRepository` implementation and wrap it with `CachedUserRepository`.

Before:

```text
IUserRepository
       ↓
UserRepository
```

After:

```text
IUserRepository
       ↓
CachedUserRepository
       ↓
UserRepository
```

---

# 10. Adding Another Decorator

Then:

```csharp
builder.Services.Decorate<IUserRepository, LoggingUserRepository>();
```

wraps the existing chain again.

Now:

```text
IUserRepository
       ↓
LoggingUserRepository
       ↓
CachedUserRepository
       ↓
UserRepository
```

This is called **decorator chaining**.

---

# 11. How DI Builds the Object Graph

When ASP.NET Core needs:

```csharp
UserService
```

it sees:

```csharp
public UserService(IUserRepository repository)
```

So DI asks:

```text
"I need an IUserRepository."
```

The final decorated implementation is:

```text
LoggingUserRepository
```

So DI creates:

```text
UserService
     ↓
LoggingUserRepository
```

But `LoggingUserRepository` needs:

```csharp
IUserRepository inner
```

DI provides:

```text
CachedUserRepository
```

Then `CachedUserRepository` also needs:

```csharp
IUserRepository inner
```

DI provides:

```text
UserRepository
```

The final object graph is:

```text
                    UserService
                         │
                         ▼
              LoggingUserRepository
                         │
                         ▼
              CachedUserRepository
                         │
                         ▼
                  UserRepository
                         │
                         ▼
                     Database
```

---

# 12. Request Flow

Suppose we call:

```csharp
await userService.GetUserAsync(10);
```

The request travels through the decorators.

```text
UserService
     ↓
LoggingUserRepository
     ↓
CachedUserRepository
     ↓
UserRepository
     ↓
Database
```

---

# 13. Cache Miss

Suppose user `10` is not in the cache.

The flow is:

```text
UserService
     ↓
Logging
     ↓
Cache
     ↓
Cache MISS
     ↓
UserRepository
     ↓
Database
```

The database returns the user.

Then:

```text
Database
    ↓
UserRepository
    ↓
Cache stores User
    ↓
Logging
    ↓
UserService
```

---

# 14. Cache Hit

Suppose user `10` is already cached.

The flow becomes:

```text
UserService
     ↓
Logging
     ↓
Cache
     ↓
CACHE HIT
     ↓
Return User
```

The database is **not called**.

```text
UserService
     ↓
Logging
     ↓
Cache
     ↓
Return
```

---

# 15. Why Use Decorators?

Without decorators, you might put everything into `UserService`:

```csharp
public async Task<User?> GetUserAsync(int id)
{
    _logger.LogInformation("Getting user");

    var cachedUser = await _cache.GetAsync(id);

    if (cachedUser != null)
        return cachedUser;

    var user = await _repository.GetByIdAsync(id);

    await _cache.SetAsync(id, user);

    return user;
}
```

Now `UserService` is responsible for:

```text
UserService
 ├── Business logic
 ├── Logging
 ├── Caching
 └── Repository interaction
```

This can make the service harder to maintain.

With decorators:

```text
UserService
 └── Business logic

LoggingUserRepository
 └── Logging

CachedUserRepository
 └── Caching

UserRepository
 └── Database
```

Each class has a more focused responsibility.

---

# 16. Multiple Decorators

You can have many decorators.

For example:

```text
UserService
     ↓
AuthorizationDecorator
     ↓
LoggingDecorator
     ↓
CachingDecorator
     ↓
RetryDecorator
     ↓
UserRepository
     ↓
Database
```

Each decorator adds one specific behavior.

---

# 17. Order Matters

These two registrations:

```csharp
builder.Services.Decorate<IUserRepository, CachedUserRepository>();

builder.Services.Decorate<IUserRepository, LoggingUserRepository>();
```

produce:

```text
Logging
   ↓
Cache
   ↓
Repository
```

If you reverse them:

```csharp
builder.Services.Decorate<IUserRepository, LoggingUserRepository>();

builder.Services.Decorate<IUserRepository, CachedUserRepository>();
```

you get:

```text
Cache
   ↓
Logging
   ↓
Repository
```

Therefore:

> **The order in which decorators are registered determines the order in which they execute.**

---

# 18. Decorator vs Dependency Injection

These are two different concepts.

## Dependency Injection

DI answers:

> "How do I provide the dependencies a class needs?"

Example:

```csharp
public CachedUserRepository(IUserRepository inner)
{
    _inner = inner;
}
```

DI creates and supplies `inner`.

---

## Decorator Pattern

Decorator answers:

> "How can I add behavior to an existing object without modifying it?"

Example:

```text
CachedUserRepository
       ↓
UserRepository
```

The decorator adds caching around the repository.

---

# 19. DI + Decorator Together

This is the important concept:

```text
Dependency Injection
        +
Decorator Pattern
        ↓
Automatically create a chain of objects
```

For our example:

```text
UserService
      ↓
LoggingUserRepository
      ↓
CachedUserRepository
      ↓
UserRepository
```

The application doesn't manually do:

```csharp
var repository = new UserRepository();

var cached = new CachedUserRepository(repository);

var logging = new LoggingUserRepository(cached);

var service = new UserService(logging);
```

Instead, DI creates the chain for us.

---

# 20. Important Mental Model

Remember these three lines:

```csharp
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.Decorate<IUserRepository, CachedUserRepository>();

builder.Services.Decorate<IUserRepository, LoggingUserRepository>();
```

Think of them as:

### Step 1

```text
IUserRepository
      ↓
UserRepository
```

### Step 2

```text
IUserRepository
      ↓
CachedUserRepository
      ↓
UserRepository
```

### Step 3

```text
IUserRepository
      ↓
LoggingUserRepository
      ↓
CachedUserRepository
      ↓
UserRepository
```

Then:

```csharp
builder.Services.AddScoped<UserService>();
```

means:

```text
UserService
      ↓
IUserRepository
      ↓
LoggingUserRepository
      ↓
CachedUserRepository
      ↓
UserRepository
```

---

# 21. The Golden Rule

When learning Decorator Pattern, remember:

> **A decorator implements the same interface as the object it wraps.**

For example:

```text
IUserRepository
      ↑
      │
 ┌────┴──────────────────────┐
 │                           │
UserRepository       CachedUserRepository
                     LoggingUserRepository
```

This allows the decorated object to be used anywhere the original object could be used.

That's why `UserService` doesn't need to change.

It still simply receives:

```csharp
IUserRepository
```

Whether DI gives it:

```text
UserRepository
```

or:

```text
CachedUserRepository
```

or:

```text
LoggingUserRepository
      ↓
CachedUserRepository
      ↓
UserRepository
```

`UserService` doesn't care.

---

# 22. Final Architecture

A real-world application might look like:

```text
                    ┌──────────────┐
                    │ UserService  │
                    └──────┬───────┘
                           │
                           ▼
                ┌─────────────────────┐
                │ LoggingDecorator    │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │ CachingDecorator    │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │ UserRepository      │
                └──────────┬──────────┘
                           │
                           ▼
                       Database
```

The responsibilities are separated:

| Class                   | Responsibility  |
| ----------------------- | --------------- |
| `UserService`           | Business logic  |
| `LoggingUserRepository` | Logging         |
| `CachedUserRepository`  | Caching         |
| `UserRepository`        | Database access |

This makes the code easier to **test, maintain, extend, and modify**.
