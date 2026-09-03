# Facade Design Pattern — Industry-Focused Notes

## 1. What is the Facade Design Pattern?

The **Facade Design Pattern** provides a **simple, high-level interface over a complex subsystem**.

The caller does not need to know:

- Which services are involved
- What order they should be called in
- How the workflow is coordinated
- Which implementation details are hidden behind those services

Instead of this:

```csharp
validator.Validate(candidate);
candidateService.Create(candidate);
documentService.Upload(candidate);
verificationService.Verify(candidate);
notificationService.Notify(candidate);
eventBus.Publish(candidate);
```

the caller can do:

```csharp
candidateOnboardingFacade.Onboard(candidate);
```

### Core idea

> **Facade hides complexity and exposes a simpler operation.**

---

# 2. The Mental Model

Think of a Facade as the **front door to a complicated subsystem**.

```text
                         Caller
                            |
                            v
                  +-------------------+
                  |      Facade       |
                  |-------------------|
                  |   Onboard()       |
                  |   Process()       |
                  |   Fulfill()       |
                  +---------+---------+
                            |
             +--------------+--------------+
             |              |              |
             v              v              v
        Service A      Service B      Service C
             |              |              |
             +--------------+--------------+
                            |
                            v
                       Service D
```

The caller only needs to understand the Facade.

The Facade understands the subsystem.

---

# 3. What Problem Does Facade Solve?

Without a Facade, a caller may need to coordinate many components:

```csharp
await fraudService.CheckAsync(order);

await paymentGateway.ChargeAsync(order);

await orderService.MarkAsPaidAsync(order.Id);

await invoiceService.GenerateAsync(order.Id);

await notificationService.SendPaymentSuccessAsync(
    order.CustomerId);

await eventBus.PublishAsync(
    new PaymentCompletedEvent(order.Id));
```

This creates several problems.

## Problem 1 — Too much knowledge in the caller

The controller now knows about:

- Fraud detection
- Payment gateway
- Order service
- Invoice service
- Notification service
- Event bus

The controller should generally care about the business operation, not every internal step.

---

## Problem 2 — Workflow gets duplicated

Imagine five different places need to perform the same operation.

You might see:

```csharp
Validate();
Create();
Upload();
Index();
Notify();
```

repeated in multiple places.

Now a workflow change requires changing multiple callers.

A Facade gives the workflow one central entry point.

---

## Problem 3 — Call order becomes the caller's responsibility

Suppose this order matters:

```text
Validate
   ↓
Create
   ↓
Upload
   ↓
Verify
   ↓
Notify
```

A caller should not have to know this sequence.

The Facade owns that orchestration.

---

# 4. Industry Scenario #1 — Payment Processing

Payment processing is a very good real-world example.

A payment may involve:

```text
Payment Request
      |
      v
Fraud Detection
      |
      v
Payment Gateway
      |
      v
Mark Order Paid
      |
      v
Generate Invoice
      |
      v
Send Notification
      |
      v
Publish Event
```

Without a Facade:

```csharp
await fraudService.CheckAsync(order);

await paymentGateway.ChargeAsync(
    order.CustomerId,
    order.Amount);

await orderService.MarkAsPaidAsync(order.Id);

await invoiceService.GenerateAsync(order.Id);

await notificationService.SendPaymentSuccessAsync(
    order.CustomerId);

await eventBus.PublishAsync(
    new PaymentCompletedEvent(order.Id));
```

The controller is now responsible for coordinating the entire workflow.

---

## With a Facade

```csharp
public class PaymentFacade
{
    private readonly IFraudDetectionService _fraudDetection;
    private readonly IPaymentGateway _paymentGateway;
    private readonly IOrderService _orderService;
    private readonly IInvoiceService _invoiceService;
    private readonly INotificationService _notificationService;
    private readonly IEventBus _eventBus;

    public PaymentFacade(
        IFraudDetectionService fraudDetection,
        IPaymentGateway paymentGateway,
        IOrderService orderService,
        IInvoiceService invoiceService,
        INotificationService notificationService,
        IEventBus eventBus)
    {
        _fraudDetection = fraudDetection;
        _paymentGateway = paymentGateway;
        _orderService = orderService;
        _invoiceService = invoiceService;
        _notificationService = notificationService;
        _eventBus = eventBus;
    }

    public async Task ProcessPaymentAsync(Order order)
    {
        await _fraudDetection.CheckAsync(order);

        await _paymentGateway.ChargeAsync(
            order.CustomerId,
            order.Amount);

        await _orderService.MarkAsPaidAsync(order.Id);

        await _invoiceService.GenerateAsync(order.Id);

        await _notificationService.SendPaymentSuccessAsync(
            order.CustomerId);

        await _eventBus.PublishAsync(
            new PaymentCompletedEvent(order.Id));
    }
}
```

The controller becomes:

```csharp
[HttpPost("pay")]
public async Task<IActionResult> Pay(Order order)
{
    await _paymentFacade.ProcessPaymentAsync(order);

    return Ok();
}
```

### Key point

The Facade is **not necessarily doing the actual work**.

It is primarily **coordinating existing components**.

---

# 5. Industry Scenario #2 — File Upload Processing

Consider a document upload system.

Uploading a resume/document might involve:

```text
Upload Request
      |
      v
Validate File
      |
      v
Virus Scan
      |
      v
Store in S3
      |
      v
Extract Metadata
      |
      v
Index in Elasticsearch
      |
      v
Publish Event
```

Without Facade:

```csharp
fileValidator.Validate(file);

await virusScanner.ScanAsync(file);

var url = await storage.UploadAsync(file);

var metadata =
    await metadataExtractor.ExtractAsync(file);

await searchIndexer.IndexAsync(metadata);

await eventBus.PublishAsync(
    new FileUploadedEvent(file.Id));
```

With Facade:

```csharp
public class FileUploadFacade
{
    private readonly IFileValidator _validator;
    private readonly IVirusScanner _virusScanner;
    private readonly IFileStorage _storage;
    private readonly IMetadataExtractor _metadataExtractor;
    private readonly ISearchIndexer _searchIndexer;
    private readonly IEventBus _eventBus;

    public FileUploadFacade(
        IFileValidator validator,
        IVirusScanner virusScanner,
        IFileStorage storage,
        IMetadataExtractor metadataExtractor,
        ISearchIndexer searchIndexer,
        IEventBus eventBus)
    {
        _validator = validator;
        _virusScanner = virusScanner;
        _storage = storage;
        _metadataExtractor = metadataExtractor;
        _searchIndexer = searchIndexer;
        _eventBus = eventBus;
    }

    public async Task UploadAsync(FileUpload file)
    {
        _validator.Validate(file);

        await _virusScanner.ScanAsync(file);

        var url = await _storage.UploadAsync(file);

        var metadata =
            await _metadataExtractor.ExtractAsync(file);

        await _searchIndexer.IndexAsync(metadata);

        await _eventBus.PublishAsync(
            new FileUploadedEvent(file.Id));
    }
}
```

Caller:

```csharp
await _fileUploadFacade.UploadAsync(file);
```

This is a very realistic backend use case.

---

# 6. Industry Scenario #3 — User Registration

Registration can involve many operations:

```text
Validate Request
      ↓
Create User
      ↓
Create Profile
      ↓
Assign Default Role
      ↓
Send Verification Email
      ↓
Publish UserCreated Event
```

Facade:

```csharp
public class UserRegistrationFacade
{
    private readonly IUserValidator _validator;
    private readonly IUserService _userService;
    private readonly IProfileService _profileService;
    private readonly IRoleService _roleService;
    private readonly IEmailService _emailService;
    private readonly IEventBus _eventBus;

    public async Task RegisterAsync(RegisterRequest request)
    {
        _validator.Validate(request);

        var user =
            await _userService.CreateAsync(request);

        await _profileService.CreateDefaultProfileAsync(
            user.Id);

        await _roleService.AssignDefaultRoleAsync(
            user.Id);

        await _emailService.SendVerificationEmailAsync(
            user.Email);

        await _eventBus.PublishAsync(
            new UserCreatedEvent(user.Id));
    }
}
```

Caller:

```csharp
await _userRegistrationFacade.RegisterAsync(request);
```

The caller only thinks:

> "Register this user."

It does not need to think about the internal registration workflow.

---

# 7. Industry Scenario #4 — Order Fulfillment

An order fulfillment workflow may involve:

```text
Get Order
   ↓
Validate Inventory
   ↓
Reserve Inventory
   ↓
Calculate Shipping
   ↓
Process Payment
   ↓
Create Shipment
   ↓
Generate Invoice
   ↓
Send Notification
```

Facade:

```csharp
public class OrderFulfillmentFacade
{
    private readonly IOrderService _orderService;
    private readonly IInventoryService _inventoryService;
    private readonly IShippingService _shippingService;
    private readonly IPaymentService _paymentService;
    private readonly IShipmentService _shipmentService;
    private readonly IInvoiceService _invoiceService;
    private readonly INotificationService _notificationService;

    public async Task FulfillAsync(int orderId)
    {
        var order =
            await _orderService.GetAsync(orderId);

        await _inventoryService.ReserveAsync(order);

        var shipping =
            await _shippingService.CalculateAsync(order);

        await _paymentService.ProcessAsync(order);

        await _shipmentService.CreateAsync(
            order,
            shipping);

        await _invoiceService.GenerateAsync(order);

        await _notificationService.SendAsync(order);
    }
}
```

Caller:

```csharp
await _orderFulfillmentFacade.FulfillAsync(orderId);
```

---

# 8. Industry Scenario #5 — Notification Aggregation

Suppose your application sends notifications through multiple channels:

```text
Email
SMS
Push Notification
In-App Notification
```

A business operation might require all of them.

Without Facade:

```csharp
await emailService.SendAsync(...);

await smsService.SendAsync(...);

await pushService.SendAsync(...);

await inAppNotificationService.CreateAsync(...);
```

With Facade:

```csharp
await notificationFacade.SendInterviewNotificationAsync(
    candidate);
```

Facade:

```csharp
public class NotificationFacade
{
    private readonly IEmailService _emailService;
    private readonly ISmsService _smsService;
    private readonly IPushService _pushService;
    private readonly IInAppNotificationService _inAppService;

    public async Task SendInterviewNotificationAsync(
        Candidate candidate)
    {
        await _emailService.SendAsync(candidate.Email);

        await _smsService.SendAsync(candidate.Phone);

        await _pushService.SendAsync(candidate.Id);

        await _inAppService.CreateAsync(candidate.Id);
    }
}
```

The caller does not care whether the system uses:

- Twilio
- SendGrid
- Firebase
- Internal notification services

The Facade hides that complexity.

---

# 9. Facade vs Service

This distinction is extremely important.

A normal service usually owns a **specific responsibility**.

Examples:

```text
PaymentService
    → Process payment

InventoryService
    → Manage inventory

NotificationService
    → Send notifications

InvoiceService
    → Generate invoices
```

A Facade coordinates several services:

```text
CheckoutFacade
       |
       +---- PaymentService
       |
       +---- InventoryService
       |
       +---- ShippingService
       |
       +---- NotificationService
```

### Easy rule

> **Service = performs a specific responsibility.**

> **Facade = coordinates multiple responsibilities behind a simpler operation.**

---

# 10. How Do I Know When to Use Facade?

This is the most important section.

Do not memorize the definition.

Train yourself to recognize these situations.

---

## Signal #1 — Caller knows too many classes

You see:

```csharp
serviceA.DoSomething();
serviceB.DoSomething();
serviceC.DoSomething();
serviceD.DoSomething();
serviceE.DoSomething();
```

Ask:

> Why does this caller need to know all of these?

If these services collectively represent one business operation, consider a Facade.

---

## Signal #2 — The same sequence is repeated

Suppose multiple places contain:

```csharp
Validate();
Create();
Upload();
Index();
Notify();
```

That is a strong signal.

You may want:

```csharp
_processFacade.Process();
```

Now the workflow has one home.

---

## Signal #3 — The caller knows implementation details

If a controller knows about:

```text
S3
Elasticsearch
Redis
RabbitMQ
Database
External APIs
Notification service
```

that is often a design smell.

You may want:

```csharp
_documentFacade.ProcessDocument();
```

instead.

---

## Signal #4 — One operation requires many steps

If someone tells you:

> "To perform X, first call A, then B, then C, and after C call D..."

Think:

**Facade.**

Example:

```text
Create Candidate
      ↓
Validate
      ↓
Save
      ↓
Upload Resume
      ↓
Verify
      ↓
Index
      ↓
Publish Event
```

A natural Facade could be:

```csharp
candidateOnboardingFacade.Onboard(candidate);
```

---

# 11. The Most Important Question

When you see multiple method calls, don't automatically create a Facade.

Ask:

> **Are these multiple operations collectively one meaningful operation from the caller's perspective?**

For example:

```csharp
Validate(candidate);
Create(candidate);
UploadResume(candidate);
Verify(candidate);
Notify(candidate);
```

If these collectively mean:

> "Onboard candidate"

then a Facade makes sense.

```csharp
candidateOnboardingFacade.Onboard(candidate);
```

---

# 12. Facade Is About the Caller

This is an important design principle.

The Facade exists primarily to improve the **client/caller's experience**.

Before:

```text
Controller
   |
   +--> Service A
   +--> Service B
   +--> Service C
   +--> Service D
   +--> Service E
```

After:

```text
Controller
   |
   v
Facade
   |
   +--> Service A
   +--> Service B
   +--> Service C
   +--> Service D
   +--> Service E
```

The subsystem may not have become simpler internally.

But the **caller has become simpler**.

That is exactly what the pattern is trying to achieve.

---

# 13. Facade Does NOT Mean Hiding Everything

A common misunderstanding is:

> "If I create a Facade, nobody should access the underlying services."

Not necessarily.

You can still have:

```text
Facade
  |
  +---- Service A
  +---- Service B
  +---- Service C
```

Other internal components may still use Service A directly when that is appropriate.

The Facade provides a convenient, high-level entry point for common workflows.

---

# 14. When NOT to Use Facade

Don't introduce a Facade just because multiple classes exist.

### Bad example

```csharp
public class UserFacade
{
    public User GetUser(int id)
    {
        return _userService.GetUser(id);
    }
}
```

If all the Facade does is forward one call:

```text
Facade → Service
```

you probably don't need it.

You're only adding another abstraction layer.

---

## Another bad example

Suppose you have:

```text
ProductService
OrderService
UserService
```

and create:

```text
EverythingFacade
```

which exposes:

```csharp
GetUser();
GetProduct();
CreateOrder();
DeleteProduct();
UpdateUser();
```

This is usually not a meaningful Facade.

The operations are unrelated.

---

# 15. Facade vs Adapter

These are often confused.

## Adapter

Adapter solves an **interface compatibility** problem.

```text
Your Application
       |
       v
    Adapter
       |
       v
Third-party API
```

Example:

Your application expects:

```csharp
IPaymentProcessor.Process();
```

But a third-party library exposes:

```csharp
stripe.ChargePayment();
```

An Adapter converts one interface into another.

### Remember:

> **Adapter = make incompatible interfaces compatible.**

---

## Facade

Facade solves a **complexity** problem.

```text
Your Application
       |
       v
     Facade
       |
   +---+---+---+
   |   |   |   |
   A   B   C   D
```

### Remember:

> **Facade = make a complex subsystem simpler to use.**

---

# 16. Facade vs Mediator

Another useful distinction.

## Facade

The caller explicitly asks the Facade to perform an operation.

```text
Controller
    |
    v
Facade
    |
    +--> Service A
    +--> Service B
    +--> Service C
```

Goal:

> **Simplify access to a subsystem.**

---

## Mediator

Components communicate through a central mediator.

```text
Service A ---> Mediator <--- Service B
                   ^
                   |
                Service C
```

Goal:

> **Reduce direct communication/coupling between components.**

---

# 17. Facade in a Typical .NET Application

A realistic architecture might look like:

```text
                    Controller
                        |
                        v
              CandidateOnboardingFacade
                        |
          +-------------+-------------+
          |             |             |
          v             v             v
    CandidateService  FileService  VerificationService
          |             |             |
          v             v             v
       Database          S3       External API
                        |
                        v
                  Event Publisher
```

The Controller doesn't need to orchestrate the workflow.

It simply says:

```csharp
await _candidateOnboardingFacade.OnboardAsync(candidate);
```

This is especially useful when your application has:

- Multiple external APIs
- Databases
- Caches
- Message brokers
- Search systems
- Notification systems
- Multiple internal services

---

# 18. A More Realistic C# Example

Suppose we're building a candidate onboarding system.

### Individual services

```csharp
public interface ICandidateService
{
    Task<int> CreateAsync(Candidate candidate);
}

public interface IDocumentService
{
    Task UploadAsync(int candidateId, Stream document);
}

public interface IVerificationService
{
    Task VerifyAsync(int candidateId);
}

public interface INotificationService
{
    Task NotifyAsync(int candidateId);
}

public interface IEventPublisher
{
    Task PublishAsync(CandidateCreatedEvent @event);
}
```

### Facade

```csharp
public class CandidateOnboardingFacade
{
    private readonly ICandidateService _candidateService;
    private readonly IDocumentService _documentService;
    private readonly IVerificationService _verificationService;
    private readonly INotificationService _notificationService;
    private readonly IEventPublisher _eventPublisher;

    public CandidateOnboardingFacade(
        ICandidateService candidateService,
        IDocumentService documentService,
        IVerificationService verificationService,
        INotificationService notificationService,
        IEventPublisher eventPublisher)
    {
        _candidateService = candidateService;
        _documentService = documentService;
        _verificationService = verificationService;
        _notificationService = notificationService;
        _eventPublisher = eventPublisher;
    }

    public async Task OnboardAsync(
        Candidate candidate,
        Stream resume)
    {
        var candidateId =
            await _candidateService.CreateAsync(candidate);

        await _documentService.UploadAsync(
            candidateId,
            resume);

        await _verificationService.VerifyAsync(
            candidateId);

        await _notificationService.NotifyAsync(
            candidateId);

        await _eventPublisher.PublishAsync(
            new CandidateCreatedEvent(candidateId));
    }
}
```

### Controller

```csharp
[ApiController]
[Route("api/candidates")]
public class CandidateController : ControllerBase
{
    private readonly CandidateOnboardingFacade _facade;

    public CandidateController(
        CandidateOnboardingFacade facade)
    {
        _facade = facade;
    }

    [HttpPost("onboard")]
    public async Task<IActionResult> Onboard(
        Candidate candidate,
        IFormFile resume)
    {
        await using var stream = resume.OpenReadStream();

        await _facade.OnboardAsync(
            candidate,
            stream);

        return Ok();
    }
}
```

The Controller knows:

```text
CandidateOnboardingFacade
```

It doesn't need to know:

```text
CandidateService
DocumentService
VerificationService
NotificationService
EventPublisher
```

That is the value.

---

# 19. A Simple Before/After

## Before

```csharp
public async Task<IActionResult> CreateCandidate(
    Candidate candidate)
{
    Validate(candidate);

    var id =
        await candidateService.CreateAsync(candidate);

    await documentService.UploadAsync(id);

    await verificationService.VerifyAsync(id);

    await notificationService.NotifyAsync(id);

    await eventPublisher.PublishAsync(
        new CandidateCreatedEvent(id));

    return Ok();
}
```

Controller has workflow knowledge.

---

## After

```csharp
public async Task<IActionResult> CreateCandidate(
    Candidate candidate)
{
    await candidateOnboardingFacade
        .OnboardAsync(candidate);

    return Ok();
}
```

Controller now understands the business operation:

> **Onboard Candidate**

rather than its implementation.

---

# 20. The Biggest Benefit

The biggest benefit isn't simply:

> "Less code."

The bigger benefit is:

> **Reduced coupling between the caller and the subsystem.**

Before:

```text
Controller
   |
   +--> CandidateService
   +--> DocumentService
   +--> VerificationService
   +--> NotificationService
   +--> EventPublisher
```

The controller is tightly coupled to five components.

After:

```text
Controller
   |
   v
CandidateOnboardingFacade
```

The controller has one dependency representing the workflow.

The Facade absorbs the complexity.

---

# 21. Another Major Benefit — Workflow Changes

Suppose today onboarding is:

```text
Create
→ Upload
→ Verify
→ Notify
```

Tomorrow you add:

```text
Create
→ Upload
→ Virus Scan
→ Verify
→ AI Resume Analysis
→ Notify
→ Publish Event
```

Without Facade:

Multiple callers may need to be updated.

With Facade:

```csharp
await _candidateOnboardingFacade
    .OnboardAsync(candidate);
```

The callers don't necessarily change.

The Facade changes internally.

This is one of the strongest practical reasons to use it.

---

# 22. Facade and Dependency Injection

In a .NET application, a Facade can simply be registered through DI:

```csharp
builder.Services.AddScoped<
    CandidateOnboardingFacade>();
```

Then inject it into the controller:

```csharp
public CandidateController(
    CandidateOnboardingFacade facade)
{
    _facade = facade;
}
```

The Facade itself receives its dependencies through constructor injection.

```text
DI Container
     |
     v
Facade
     |
     +---- CandidateService
     +---- DocumentService
     +---- VerificationService
     +---- NotificationService
     +---- EventPublisher
```

This works naturally with typical ASP.NET Core architecture.

---

# 23. Facade Does Not Automatically Mean "One Class"

A Facade doesn't have to contain every operation in your entire system.

You might have:

```text
CandidateOnboardingFacade
CandidateSearchFacade
CandidateImportFacade
CandidateExportFacade
```

Each Facade can represent a meaningful high-level workflow.

This is much better than:

```text
ApplicationFacade
EverythingFacade
MegaFacade
```

---

# 24. A Useful Design Test

Before creating a Facade, ask these four questions:

### Question 1

**Does this operation involve multiple components?**

```text
A + B + C + D
```

If no → probably don't need Facade.

### Question 2

**Does the caller currently know about those components?**

If no → Facade may not add much value.

If yes → continue.

### Question 3

**Do those components collectively perform one meaningful business operation?**

For example:

```text
A + B + C + D
        =
"Onboard Candidate"
```

If yes → strong candidate.

### Question 4

**Would hiding this workflow make callers significantly simpler?**

If yes:

```text
Facade
```

is probably a good choice.

---

# 25. The "Facade Smell" Checklist

When reviewing code, look for:

```text
☑ Controller calling 5+ services
☑ Same sequence of service calls repeated
☑ Caller knows infrastructure details
☑ Caller knows ordering requirements
☑ Complex workflow exposed to many callers
☑ Many external systems involved
☑ One business operation spans multiple services
```

These are strong signals.

---

# 26. The One Pattern-Recognition Trick

When you see:

```csharp
A();
B();
C();
D();
E();
```

ask:

> **"Can I give these operations a meaningful business name?"**

For example:

```text
A + B + C + D + E
          ↓
     "OnboardCandidate"
```

Then:

```csharp
facade.OnboardCandidate();
```

If that name naturally describes the whole workflow, you've probably found a good Facade candidate.

---

# 27. What Facade Is NOT

Facade is not:

- A replacement for every Service
- A place to dump random business logic
- A mandatory layer between every Controller and Service
- A class that simply forwards one method call
- A solution for incompatible interfaces
- A solution for component-to-component communication

Facade's main responsibility is:

> **Provide a simpler entry point to a complex subsystem.**

---

# 28. Interview Answer

If an interviewer asks:

> "What is the Facade Design Pattern?"

A strong concise answer is:

> **Facade provides a simplified, high-level interface over a complex subsystem. It hides the coordination and implementation details from the caller, reducing coupling and making common workflows easier to use.**

Then give an industry example:

> **For example, in a payment workflow, instead of a controller directly coordinating fraud detection, payment gateway, order updates, invoice generation, notifications, and event publishing, we can expose a `PaymentFacade.ProcessPayment()` method that orchestrates those services internally.**

That is usually much better than giving a generic "pizza" example.

---

# 29. Facade in One Picture

```text
                  BEFORE

             Controller
                  |
       +----------+----------+
       |          |          |
       v          v          v
   Service A  Service B  Service C
       |          |          |
       +----------+----------+
                  |
              Service D


                   AFTER

             Controller
                  |
                  v
              +-------+
              |Facade |
              +---+---+
                  |
       +----------+----------+
       |          |          |
       v          v          v
   Service A  Service B  Service C
                  |
              Service D
```

The internal subsystem hasn't necessarily become simpler.

**The caller's interaction with it has become simpler.**

---

# 30. Final Mental Model

Remember this:

```text
Multiple internal services
          +
Complex workflow
          +
Caller knows the details
          ↓
       FACADE
          ↓
Simple high-level operation
```

For example:

```text
PaymentService
FraudService
InvoiceService
NotificationService
EventBus
        ↓
   PaymentFacade
        ↓
ProcessPayment()
```

Or:

```text
CandidateService
DocumentService
VerificationService
NotificationService
EventBus
        ↓
CandidateOnboardingFacade
        ↓
OnboardCandidate()
```

Or:

```text
FileValidator
VirusScanner
S3
MetadataExtractor
Elasticsearch
EventBus
        ↓
FileUploadFacade
        ↓
UploadFile()
```

---

# 31. The Rule to Remember

> **Don't use Facade because there are many classes.**
>
> **Use Facade when many classes collectively form a complex subsystem/workflow that callers should not have to understand.**

And the strongest practical trigger:

> **"Why is this Controller/Service coordinating 6 different components just to perform one business operation?"**

When you find yourself asking that question, **think Facade.**

---

# 32. 30-Second Revision

```text
Facade
------
Purpose:
    Simplify access to a complex subsystem.

Problem:
    Caller knows too many internal services
    and has to coordinate their workflow.

Solution:
    Introduce a high-level interface.

Example:

Controller
    ↓
PaymentFacade.ProcessPayment()
    ↓
    ├── FraudService
    ├── PaymentGateway
    ├── OrderService
    ├── InvoiceService
    ├── NotificationService
    └── EventBus

Think Facade when:
    - Many services are involved
    - Caller knows their implementation details
    - Same workflow is repeated
    - Call ordering matters
    - Multiple components represent one business operation

Don't use when:
    - Only one service is involved
    - Facade merely forwards one method
    - Components aren't part of one meaningful workflow

Remember:
    Adapter  → compatibility
    Facade   → simplicity
    Mediator → communication decoupling
```

## Final one-liner

> **Facade is the "one simple door" through which the caller enters a complicated subsystem.**
