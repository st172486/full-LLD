# Observer Design Pattern — Industry-Focused Notes

## 1. What is the Observer Pattern?

The **Observer Design Pattern** is used when:

> **One object changes or an event occurs, and multiple independent objects need to react to that change without the source object knowing the details of those objects.**

The basic structure is:

```text
                 ┌──→ Observer A
                 │
Publisher ───────┼──→ Observer B
                 │
                 └──→ Observer C
```

The Publisher says:

> "Something happened."

The Publisher does **not** need to know exactly what each Observer does.

---

# 2. The Core Problem Observer Solves

Imagine an order becomes `Shipped`.

Multiple things may need to happen:

```text
Order Shipped
     │
     ├── Send customer notification
     ├── Update analytics
     ├── Write audit log
     ├── Update customer timeline
     └── Update search/indexing
```

A tightly coupled implementation might look like:

```csharp
public class OrderService
{
    private readonly EmailService _emailService;
    private readonly AnalyticsService _analyticsService;
    private readonly AuditService _auditService;

    public async Task ShipOrder(Order order)
    {
        // Ship order...

        await _emailService.SendOrderShippedEmail(order);
        await _analyticsService.TrackOrderShipped(order);
        await _auditService.LogOrderShipped(order);
    }
}
```

The problem is that `OrderService` now knows about:

```text
OrderService
   │
   ├── EmailService
   ├── AnalyticsService
   ├── AuditService
   ├── SearchService
   ├── LoyaltyService
   └── ...
```

Every time a new reaction is introduced, `OrderService` needs to change.

That creates unnecessary coupling.

---

# 3. Observer Solution

Instead:

```text
                    ┌── Notification
                    │
                    ├── Analytics
OrderService ───────┼── Audit
                    │
                    ├── Loyalty
                    │
                    └── Search
```

The `OrderService` simply publishes:

```text
OrderShipped
```

The interested components subscribe to that event.

The publisher doesn't care who is listening.

---

# 4. The Two Main Roles

## Publisher / Subject

The object where something happens.

Examples:

```text
Order
Payment
User
Candidate
Shipment
Document
Job
File
```

It publishes an event.

---

## Observer / Subscriber

Something that is interested in the event.

Examples:

```text
Notification Service
Analytics Service
Audit Service
Search Indexer
Fraud Detection
Loyalty Service
```

It reacts when the event occurs.

---

# 5. The Mental Model

Think:

```text
ONE EVENT
    ↓
MANY INTERESTED COMPONENTS
```

For example:

```text
PaymentCompleted
       │
       ├── Update Order
       ├── Send Receipt
       ├── Update Analytics
       ├── Award Loyalty Points
       └── Fraud Processing
```

This is a strong Observer candidate.

---

# 6. Industry Example — Order Status

Suppose an order moves through:

```text
Pending
   ↓
Confirmed
   ↓
Packed
   ↓
Shipped
   ↓
Delivered
```

When the order becomes `Shipped`:

```text
OrderShipped
      │
      ├── Notification
      ├── Analytics
      ├── Audit
      └── Customer Timeline
```

---

# 7. C# Implementation

## Event Model

```csharp
public class OrderStatusChangedEvent
{
    public int OrderId { get; }
    public string OldStatus { get; }
    public string NewStatus { get; }

    public OrderStatusChangedEvent(
        int orderId,
        string oldStatus,
        string newStatus)
    {
        OrderId = orderId;
        OldStatus = oldStatus;
        NewStatus = newStatus;
    }
}
```

---

## Observer Interface

```csharp
public interface IOrderObserver
{
    Task OnOrderStatusChanged(
        OrderStatusChangedEvent orderEvent);
}
```

---

## Notification Observer

```csharp
public class NotificationService : IOrderObserver
{
    public async Task OnOrderStatusChanged(
        OrderStatusChangedEvent orderEvent)
    {
        Console.WriteLine(
            $"Sending notification for order {orderEvent.OrderId}");

        await Task.CompletedTask;
    }
}
```

---

## Analytics Observer

```csharp
public class AnalyticsService : IOrderObserver
{
    public async Task OnOrderStatusChanged(
        OrderStatusChangedEvent orderEvent)
    {
        Console.WriteLine(
            $"Tracking analytics: " +
            $"{orderEvent.OldStatus} -> {orderEvent.NewStatus}");

        await Task.CompletedTask;
    }
}
```

---

## Audit Observer

```csharp
public class AuditService : IOrderObserver
{
    public async Task OnOrderStatusChanged(
        OrderStatusChangedEvent orderEvent)
    {
        Console.WriteLine(
            $"Writing audit log for order {orderEvent.OrderId}");

        await Task.CompletedTask;
    }
}
```

---

# 8. Publisher

```csharp
public class OrderService
{
    private readonly List<IOrderObserver> _observers = new();

    public void Subscribe(IOrderObserver observer)
    {
        _observers.Add(observer);
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        _observers.Remove(observer);
    }

    public async Task ChangeStatus(
        int orderId,
        string oldStatus,
        string newStatus)
    {
        Console.WriteLine(
            $"Order {orderId}: {oldStatus} -> {newStatus}");

        var orderEvent = new OrderStatusChangedEvent(
            orderId,
            oldStatus,
            newStatus);

        foreach (var observer in _observers)
        {
            await observer.OnOrderStatusChanged(orderEvent);
        }
    }
}
```

Usage:

```csharp
var orderService = new OrderService();

orderService.Subscribe(new NotificationService());
orderService.Subscribe(new AnalyticsService());
orderService.Subscribe(new AuditService());

await orderService.ChangeStatus(
    101,
    "Packed",
    "Shipped");
```

---

# 9. What Changed Architecturally?

Without Observer:

```text
OrderService
    │
    ├── EmailService
    ├── AnalyticsService
    ├── AuditService
    └── SearchService
```

With Observer:

```text
OrderService
    │
    └── IOrderObserver
            │
            ├── Notification
            ├── Analytics
            ├── Audit
            └── Search
```

The important improvement is:

> `OrderService` depends on an abstraction instead of knowing every consumer.

---

# 10. C# Has Built-in Observer Support

In real .NET applications, you often don't need to manually implement:

```csharp
List<IOrderObserver>
```

C# already provides:

```csharp
event
Action<T>
IObservable<T>
IObserver<T>
```

For example:

```csharp
public class OrderService
{
    public event EventHandler<OrderStatusChangedEvent>? StatusChanged;

    public void ChangeStatus(
        int orderId,
        string oldStatus,
        string newStatus)
    {
        var orderEvent = new OrderStatusChangedEvent(
            orderId,
            oldStatus,
            newStatus);

        StatusChanged?.Invoke(this, orderEvent);
    }
}
```

Subscribers can register:

```csharp
var orderService = new OrderService();

orderService.StatusChanged +=
    async (_, orderEvent) =>
    {
        Console.WriteLine("Send notification");
        await Task.CompletedTask;
    };

orderService.StatusChanged +=
    async (_, orderEvent) =>
    {
        Console.WriteLine("Update analytics");
        await Task.CompletedTask;
    };
```

So:

```text
C# event
   ↓
Observer pattern
```

---

# 11. Industry Scenario #1 — Payment Completed

When a payment succeeds:

```text
PaymentCompleted
       │
       ├── Mark Order Paid
       ├── Send Receipt
       ├── Update Analytics
       ├── Award Loyalty Points
       └── Fraud/Compliance Processing
```

Instead of putting everything inside `PaymentService`, publish:

```text
PaymentCompleted
```

and let independent components react.

---

# 12. Industry Scenario #2 — Candidate Hired

In an ATS/recruitment system:

```text
Candidate Hired
       │
       ├── Send Candidate Email
       ├── Create Onboarding Task
       ├── Notify HR
       ├── Update Analytics
       ├── Write Audit Log
       └── Update Search/Index
```

The candidate service shouldn't need to know every downstream consumer.

This is a strong Observer/event-driven scenario.

---

# 13. Industry Scenario #3 — User Profile Updated

Suppose:

```text
UserUpdated
      │
      ├── Invalidate Redis Cache
      ├── Update Elasticsearch
      ├── Write Audit Log
      └── Update Analytics
```

The user service publishes:

```text
UserUpdated
```

and independent components react.

---

# 14. Industry Scenario #4 — File Uploaded

When a document is uploaded:

```text
FileUploaded
      │
      ├── Virus Scan
      ├── Extract Metadata
      ├── Generate Thumbnail
      ├── Generate Preview
      ├── Update Search Index
      └── Notify User
```

This is a particularly good example because the list of consumers can grow over time.

---

# 15. Industry Scenario #5 — Job Completed

Suppose a background job completes:

```text
JobCompleted
      │
      ├── Update Dashboard
      ├── Write Audit Log
      ├── Send Notification
      ├── Update Metrics
      └── Trigger Next Workflow
```

Again:

```text
ONE EVENT
    ↓
MANY INDEPENDENT REACTIONS
```

Think Observer.

---

# 16. The Most Important Recognition Rule

When reading a requirement, look for:

> **"Whenever X happens, do A, B, C..."**

Examples:

```text
Whenever a payment succeeds...
Whenever an order is shipped...
Whenever a candidate is hired...
Whenever a file is uploaded...
Whenever a user is updated...
Whenever a job completes...
```

If multiple independent components need to react:

```text
            X happens
                ↓
        ┌───────┼───────┐
        ↓       ↓       ↓
        A       B       C
```

Think:

> **Observer**

---

# 17. Another Strong Signal — Growing If/Else/List of Actions

Suppose you initially have:

```csharp
public async Task ShipOrder(Order order)
{
    await _emailService.Send(order);
}
```

Then:

```csharp
await _emailService.Send(order);
await _analyticsService.Track(order);
```

Then:

```csharp
await _emailService.Send(order);
await _analyticsService.Track(order);
await _auditService.Log(order);
```

Then:

```csharp
await _emailService.Send(order);
await _analyticsService.Track(order);
await _auditService.Log(order);
await _searchService.Update(order);
```

Then more services keep appearing.

This is a strong smell:

> **The publisher is accumulating reactions that belong elsewhere.**

Observer/event-driven design may be appropriate.

---

# 18. How to Decide If You Actually Need Observer

Ask these questions.

### Question 1

> Does one event/state change have multiple consumers?

If yes → Observer candidate.

### Question 2

> Are those consumers independent?

If yes → stronger candidate.

### Question 3

> Will new consumers probably be added later?

If yes → stronger candidate.

### Question 4

> Should the publisher know who the consumers are?

If no → Observer is a strong fit.

### Question 5

> Does adding a new reaction require modifying the publisher?

If yes → consider Observer.

---

# 19. When NOT to Use Observer

Don't use Observer simply because there are two method calls.

For example:

```text
CreateUser
   ↓
SaveUser
   ↓
ReturnResponse
```

There is no need for Observer.

Also:

```text
ShipOrder
   ↓
GenerateShippingLabel
```

If this is a mandatory, tightly coupled part of the workflow, a direct method call may be clearer.

Observer is most useful when the reactions are:

* independent
* optional
* extensible
* loosely coupled

---

# 20. Observer vs Strategy

This distinction is extremely important.

## Strategy

> **Multiple ways to perform one behavior.**

```text
Payment
   ↓
PaymentStrategy
   ├── Card
   ├── UPI
   └── Bank Transfer
```

Usually you choose one.

```text
Strategy → choose ONE behavior
```

---

## Observer

> **Multiple components react to one event.**

```text
PaymentCompleted
       ↓
 ┌─────┼─────┬─────┐
 ↓     ↓     ↓     ↓
Email Audit Analytics Loyalty
```

You notify many.

```text
Observer → notify MANY interested parties
```

---

# 21. Observer vs Decorator

## Decorator

Adds behavior around an existing operation.

```text
Request
   ↓
Logging
   ↓
Authorization
   ↓
Caching
   ↓
Actual Service
```

Decorator wraps something.

---

## Observer

Reacts to something that happened.

```text
OrderCreated
    │
    ├── Email
    ├── Analytics
    └── Audit
```

Observer reacts.

---

# 22. Observer vs Chain of Responsibility

## Chain of Responsibility

A request passes through a chain.

```text
Request
   ↓
Handler A
   ↓
Handler B
   ↓
Handler C
```

---

## Observer

Multiple observers independently receive the event.

```text
Event
  ↓
 ┌───────────────┐
 ↓       ↓       ↓
 A       B       C
```

---

# 23. Observer in Distributed Systems

This is where the concept becomes even more important.

Inside one process:

```text
Publisher
    ↓
Observers
```

In a distributed system:

```text
Service A
    │
    │ publishes event
    ↓
Message Broker
    │
    ├──→ Service B
    ├──→ Service C
    ├──→ Service D
    └──→ Service E
```

For example:

```text
Payment Service
      │
      │ PaymentCompleted
      ↓
  RabbitMQ / Kafka
      │
      ├── Order Service
      ├── Notification Service
      ├── Analytics Service
      ├── Loyalty Service
      └── Fraud Service
```

Conceptually:

```text
Observer Pattern
       ↓
Event-driven architecture
       ↓
Distributed event consumers
```

The implementation is different, but the underlying idea is very similar:

> **Publish an event without tightly coupling the publisher to all consumers.**

---

# 24. Important: Observer ≠ Complete Event-Driven Architecture

Don't confuse these.

A simple in-process implementation:

```csharp
foreach (var observer in observers)
{
    await observer.OnEvent(event);
}
```

is Observer.

A distributed implementation:

```text
Publisher
   ↓
Kafka / RabbitMQ
   ↓
Consumers
```

is event-driven architecture.

The second provides additional capabilities such as:

```text
Retries
Durability
Consumer isolation
Dead-letter queues
Scaling
Asynchronous processing
```

Observer is the fundamental decoupling idea.

---

# 25. Important Production Concerns

Simple Observer implementations have several problems.

## 1. Observer failure

What happens if:

```text
Observer A → success
Observer B → exception
Observer C → never executes
```

You need to decide whether one observer failure should affect others.

---

## 2. Synchronous execution

If the publisher waits for every observer:

```text
Publisher
   ↓
Observer A → wait
   ↓
Observer B → wait
   ↓
Observer C → wait
```

the publisher is still coupled to observer execution time.

---

## 3. Slow observers

Suppose analytics takes 5 seconds.

Should:

```text
OrderService
```

wait 5 seconds?

Usually not.

This may be a reason to move toward asynchronous messaging.

---

## 4. Retry

What happens if:

```text
NotificationService
```

is temporarily unavailable?

Distributed event systems commonly introduce:

```text
Retry
Dead Letter Queue
Backoff
```

---

## 5. Idempotency

If an event is delivered twice:

```text
PaymentCompleted
PaymentCompleted
```

the consumer should ideally not perform the operation twice incorrectly.

---

## 6. Memory leaks

With long-lived objects and C# events, forgetting to unsubscribe can keep objects alive longer than intended.

Be careful with:

```csharp
publisher.SomeEvent += observer.Handle;
```

and lifecycle management.

---

# 26. Observer and Domain Events

In backend applications, you'll often see:

```text
OrderCreated
PaymentCompleted
CandidateHired
UserRegistered
```

These are often modeled as **domain events**.

Conceptually:

```text
Domain Entity
      ↓
Domain Event
      ↓
Event Handlers
```

This is closely related to Observer.

The important architectural idea remains:

> The thing that causes the event doesn't need to know every component that reacts to it.

---

# 27. A Practical Interview Example

Suppose the interviewer says:

> "Design an order system. Whenever an order is delivered, notify the customer, update analytics, update the customer history and award loyalty points."

Your thought process should be:

```text
Order Delivered
       ↓
Multiple independent actions
       ↓
Observer candidate
```

Then you can say:

> "I would model `OrderDelivered` as an event and allow independent handlers/observers to subscribe to it. This keeps the order lifecycle logic decoupled from notification, analytics and loyalty concerns."

That is much better than immediately writing:

```csharp
_emailService.Send();
_analyticsService.Track();
_loyaltyService.AddPoints();
```

inside `OrderService`.

---

# 28. The Simplest Mental Picture

Remember this:

```text
                 Event
                   │
                   ▼
              ┌──────────┐
              │ Publisher│
              └─────┬────┘
                    │
            "Something happened"
                    │
       ┌────────────┼────────────┐
       ▼            ▼            ▼
   Observer A   Observer B   Observer C
       │            │            │
       ▼            ▼            ▼
     Email       Analytics      Audit
```

The publisher knows:

```text
"I have observers."
```

It does NOT need to know:

```text
"One observer is EmailService."

"Another is AnalyticsService."

"Another is AuditService."
```

---

# 29. One-Line Rule to Remember

> **When one event/state change can have multiple independent reactions, think Observer.**

Or even more practically:

> **"Whenever X happens, several independent things should happen." → Think Observer.**

---

# 30. Final Revision Cheat Sheet

```text
Observer Pattern
================

Problem:
    One object changes and multiple objects need to react.

Core idea:
    ONE event → MANY observers

Publisher:
    Produces the event.

Observer:
    Reacts to the event.

Main benefit:
    Loose coupling.

Strong signal:
    "Whenever X happens, do A, B, C..."

Industry examples:
    Order shipped
    Payment completed
    Candidate hired
    File uploaded
    User updated
    Job completed
    Shipment delivered

C#:
    event
    Action<T>
    IObservable<T>
    IObserver<T>

Distributed equivalent:
    Event → Kafka/RabbitMQ → Consumers

Strategy:
    Choose ONE behavior.

Observer:
    Notify MANY interested components.

Decorator:
    Add behavior around an operation.

Chain of Responsibility:
    Pass request through handlers.

Do NOT use Observer when:
    There is only one obvious consumer.
    The operation is tightly coupled and mandatory.
    A simple method call is clearer.

Think Observer when:
    Multiple independent consumers exist.
    Consumers may grow over time.
    Consumers should be decoupled.
    Adding a consumer shouldn't require changing the publisher.
```

# The one thing to internalize

```text
                    "Something happened"
                            │
                            ▼
                       PUBLISH EVENT
                            │
             ┌──────────────┼──────────────┐
             ▼              ▼              ▼
          Consumer       Consumer       Consumer
             A              B              C
```

**Don't think:**
*"How do I implement `IObserver`?"*

**Think:**
*"Who needs to know when this thing happens, and can I notify them without making the source depend on all of them?"*

That mindset is what lets you recognize the Observer pattern in real production systems.
