# State Machine Design Pattern — Industry-Focused Notes

## 1. What Is a State Machine?

A **State Machine** models an object that:

1. Has a well-defined set of **states**
2. Receives **events/actions**
3. Moves from one state to another through **transitions**
4. Behaves differently depending on its current state

The core idea:

```text
Current State + Event → Next State
```

Example:

```text
Created + Pay → Paid
Paid + Ship → Shipped
Shipped + Deliver → Delivered
```

The important part is:

> Not every event is valid in every state.

---

# 2. The Most Important Mental Model

Don't ask:

> "Where can I use the State Machine Pattern?"

Instead ask:

> **"Does this entity have a lifecycle?"**

Then ask:

> **"Does its behavior change depending on where it is in that lifecycle?"**

If both answers are yes, start thinking about a State Machine.

---

# 3. State Machine = States + Events + Transitions

## States

Example:

```text
Created
Paid
Shipped
Delivered
Cancelled
```

## Events

```text
Pay
Ship
Deliver
Cancel
```

## Transitions

```text
Created + Pay
        ↓
       Paid

Paid + Ship
        ↓
     Shipped

Shipped + Deliver
        ↓
    Delivered
```

A state machine is essentially a directed graph:

```text
             Pay
      Created ───────> Paid
         │               │
         │               │ Ship
       Cancel            ↓
         │            Shipped
         ↓               │
     Cancelled           │ Deliver
                         ↓
                     Delivered
```

### Mental model

* **Nodes** = States
* **Edges** = Transitions
* **Events** = What triggers transitions

---

# 4. Why Do We Need It?

Without a state machine, business logic often becomes:

```csharp
if (order.Status == OrderStatus.Created)
{
    // ...
}
else if (order.Status == OrderStatus.Paid)
{
    // ...
}
else if (order.Status == OrderStatus.Shipped)
{
    // ...
}
```

Then the same status checks start appearing in:

```text
OrderService
PaymentService
ShippingService
NotificationService
BackgroundWorkers
Controllers
```

Eventually the business rules become scattered.

A State Machine helps centralize:

```text
Allowed transitions
State-specific behavior
Invalid transitions
Lifecycle rules
```

---

# 5. The Strongest Smell

One of the strongest signals is seeing the same status logic repeatedly:

```csharp
switch (order.Status)
{
    case OrderStatus.Created:
        // ...
        break;

    case OrderStatus.Paid:
        // ...
        break;

    case OrderStatus.Shipped:
        // ...
        break;

    case OrderStatus.Delivered:
        // ...
        break;
}
```

And then finding similar switches in several other places.

This suggests:

> **Behavior is being distributed based on state.**

That's when you should investigate whether the lifecycle should be modeled explicitly as a State Machine.

---

# 6. Industry Scenario #1 — Order Lifecycle

A typical order lifecycle:

```text
Created
   ↓
PaymentPending
   ↓
Paid
   ↓
Packed
   ↓
Shipped
   ↓
Delivered
```

Possible branches:

```text
Created → Cancelled

Paid → Cancelled

Shipped → DeliveryFailed

Delivered → ReturnRequested
```

Events:

```text
Pay
PaymentSuccessful
Pack
Ship
Deliver
Cancel
RequestReturn
Refund
```

Some actions are valid only in specific states.

For example:

```text
Created
    Pay      → Allowed
    Cancel   → Allowed
    Ship     → Not Allowed
    Deliver  → Not Allowed
```

But:

```text
Shipped
    Pay      → Not Allowed
    Ship     → Not Allowed
    Deliver  → Allowed
    Cancel   → Usually Not Allowed
```

This is a strong State Machine candidate.

---

# 7. C# State Pattern Implementation

A state interface:

```csharp
public interface IOrderState
{
    void Pay(Order order);
    void Ship(Order order);
    void Deliver(Order order);
    void Cancel(Order order);
}
```

The `Order` maintains its current state:

```csharp
public class Order
{
    private IOrderState _state;

    public Order()
    {
        _state = new CreatedState();
    }

    public void Pay()
    {
        _state.Pay(this);
    }

    public void Ship()
    {
        _state.Ship(this);
    }

    public void Deliver()
    {
        _state.Deliver(this);
    }

    public void Cancel()
    {
        _state.Cancel(this);
    }

    public void ChangeState(IOrderState state)
    {
        _state = state;
    }
}
```

The `CreatedState`:

```csharp
public class CreatedState : IOrderState
{
    public void Pay(Order order)
    {
        Console.WriteLine("Payment successful.");

        order.ChangeState(new PaidState());
    }

    public void Ship(Order order)
    {
        throw new InvalidOperationException(
            "Order cannot be shipped before payment.");
    }

    public void Deliver(Order order)
    {
        throw new InvalidOperationException(
            "Order cannot be delivered before shipping.");
    }

    public void Cancel(Order order)
    {
        Console.WriteLine("Order cancelled.");

        order.ChangeState(new CancelledState());
    }
}
```

`PaidState`:

```csharp
public class PaidState : IOrderState
{
    public void Pay(Order order)
    {
        throw new InvalidOperationException(
            "Order has already been paid.");
    }

    public void Ship(Order order)
    {
        Console.WriteLine("Order shipped.");

        order.ChangeState(new ShippedState());
    }

    public void Deliver(Order order)
    {
        throw new InvalidOperationException(
            "Order cannot be delivered before shipping.");
    }

    public void Cancel(Order order)
    {
        Console.WriteLine("Order cancelled.");

        order.ChangeState(new CancelledState());
    }
}
```

`ShippedState`:

```csharp
public class ShippedState : IOrderState
{
    public void Pay(Order order)
    {
        throw new InvalidOperationException(
            "Order has already been paid.");
    }

    public void Ship(Order order)
    {
        throw new InvalidOperationException(
            "Order has already been shipped.");
    }

    public void Deliver(Order order)
    {
        Console.WriteLine("Order delivered.");

        order.ChangeState(new DeliveredState());
    }

    public void Cancel(Order order)
    {
        throw new InvalidOperationException(
            "Shipped order cannot be cancelled.");
    }
}
```

Usage:

```csharp
var order = new Order();

order.Pay();
order.Ship();
order.Deliver();
```

The important design idea:

> The current state owns the rules for what can happen next.

---

# 8. Alternative: Explicit Transition Table

A State Machine doesn't always need a class for every state.

When the main problem is defining transitions, an explicit transition table can be cleaner.

```csharp
public enum OrderState
{
    Created,
    Paid,
    Shipped,
    Delivered,
    Cancelled
}

public enum OrderEvent
{
    Pay,
    Ship,
    Deliver,
    Cancel
}
```

Then define transitions:

```csharp
public class OrderStateMachine
{
    private static readonly Dictionary<
        (OrderState State, OrderEvent Event),
        OrderState> Transitions = new()
    {
        {
            (OrderState.Created, OrderEvent.Pay),
            OrderState.Paid
        },
        {
            (OrderState.Created, OrderEvent.Cancel),
            OrderState.Cancelled
        },
        {
            (OrderState.Paid, OrderEvent.Ship),
            OrderState.Shipped
        },
        {
            (OrderState.Paid, OrderEvent.Cancel),
            OrderState.Cancelled
        },
        {
            (OrderState.Shipped, OrderEvent.Deliver),
            OrderState.Delivered
        }
    };

    public static OrderState Transition(
        OrderState currentState,
        OrderEvent @event)
    {
        if (!Transitions.TryGetValue(
                (currentState, @event),
                out var nextState))
        {
            throw new InvalidOperationException(
                $"Invalid transition: {currentState} + {@event}");
        }

        return nextState;
    }
}
```

Usage:

```csharp
var state = OrderState.Created;

state = OrderStateMachine.Transition(
    state,
    OrderEvent.Pay);

state = OrderStateMachine.Transition(
    state,
    OrderEvent.Ship);
```

The result:

```text
Created
   ↓ Pay
Paid
   ↓ Ship
Shipped
```

Trying:

```csharp
OrderStateMachine.Transition(
    OrderState.Shipped,
    OrderEvent.Cancel);
```

results in an invalid transition.

---

# 9. State Pattern vs State Machine

These concepts are closely related but have different emphasis.

## State Machine

Primarily focuses on:

```text
States
Events
Transitions
```

Example:

```text
Paid + Ship → Shipped
```

## State Pattern

Primarily focuses on:

> Encapsulating behavior that changes according to state.

Example:

```csharp
currentState.Ship(order);
```

The actual implementation depends on the current state.

### Simple distinction

```text
State Machine
    ↓
What transitions are allowed?

State Pattern
    ↓
How does behavior change based on state?
```

They can be used together.

---

# 10. Industry Scenario #2 — Payment Processing

Payment lifecycle:

```text
Initiated
   ↓
Processing
   ↓
Succeeded
```

Failure branch:

```text
Processing
   ↓
Failed
```

Refund branch:

```text
Succeeded
   ↓
RefundRequested
   ↓
RefundProcessing
   ↓
Refunded
```

Example events:

```text
StartPayment
PaymentSucceeded
PaymentFailed
Retry
RequestRefund
RefundCompleted
```

Consider:

```text
Payment = Processing

Refund()
```

This may be invalid.

But:

```text
Payment = Succeeded

Refund()
```

is valid.

And:

```text
Payment = Refunded

Refund()
```

is invalid because the payment has already been refunded.

This is a classic State Machine.

---

# 11. Industry Scenario #3 — Recruitment / ATS Workflow

A candidate lifecycle might be:

```text
Sourced
   ↓
Contacted
   ↓
Responded
   ↓
Screening
   ↓
Interview
   ↓
Offer
   ↓
Hired
```

Branches:

```text
Screening → Rejected
Interview → Rejected
Offer → OfferRejected
```

Actions:

```text
ContactCandidate
ScheduleScreening
ScheduleInterview
Reject
MakeOffer
Hire
```

For example:

```text
Sourced
    ScheduleInterview → Invalid

Screening
    ScheduleInterview → Valid

Hired
    ScheduleInterview → Invalid
```

The same action has different validity depending on the current state.

---

# 12. Industry Scenario #4 — File Upload

A large file upload system could have:

```text
Created
   ↓
Uploading
   ↓
Uploaded
   ↓
Processing
   ↓
Completed
```

Additional states:

```text
Uploading → Paused
Paused → Uploading

Uploading → Failed
Failed → Uploading
```

Events:

```text
StartUpload
ChunkReceived
Pause
Resume
UploadCompleted
ProcessingCompleted
Fail
Retry
```

Examples:

```text
Paused + Resume
    → Uploading

Completed + Resume
    → Invalid

Uploading + Pause
    → Paused
```

This is especially useful when implementing resumable workflows.

---

# 13. Industry Scenario #5 — Video Processing

A video processing system:

```text
Uploaded
   ↓
Queued
   ↓
Processing
   ↓
Processed
   ↓
Published
```

Failure:

```text
Processing
   ↓
Failed
```

Retry:

```text
Failed
   ↓
Queued
```

Events:

```text
Queue
StartProcessing
ProcessingCompleted
Fail
Retry
Publish
```

The lifecycle is explicit and transitions are controlled.

---

# 14. Industry Scenario #6 — Authentication / Account Lifecycle

Account lifecycle:

```text
Created
   ↓
EmailVerificationPending
   ↓
Active
```

Possible states:

```text
Suspended
Locked
Deleted
```

Example:

```text
Active + Login
    → Allowed

Locked + Login
    → Rejected

Deleted + Login
    → Rejected
```

Other transitions:

```text
Active → Suspended
Suspended → Active
Active → Locked
Locked → Active
Active → Deleted
```

Again, the current state determines what can happen.

---

# 15. Industry Scenario #7 — Shipment Tracking

A shipment:

```text
Created
   ↓
AssignedToCourier
   ↓
PickedUp
   ↓
InTransit
   ↓
OutForDelivery
   ↓
Delivered
```

Failure:

```text
OutForDelivery
   ↓
DeliveryFailed
   ↓
OutForDelivery
```

Possible actions:

```text
AssignCourier
Pickup
StartTransit
OutForDelivery
Deliver
RetryDelivery
Cancel
```

Some actions become invalid as the shipment progresses.

---

# 16. Industry Scenario #8 — Support Ticket

Ticket lifecycle:

```text
Open
   ↓
Assigned
   ↓
InProgress
   ↓
Resolved
   ↓
Closed
```

Reopen path:

```text
Closed
   ↓
Reopened
   ↓
InProgress
```

Events:

```text
Assign
StartWork
Resolve
Close
Reopen
```

Example:

```text
Closed + Resolve
    → Invalid

Resolved + Reopen
    → Valid

Open + Reopen
    → Invalid
```

---

# 17. Industry Scenario #9 — Subscription

A subscription system is another excellent State Machine example.

Possible states:

```text
Trial
   ↓
Active
   ↓
PastDue
   ↓
Cancelled
```

Other possibilities:

```text
Active → Paused
Paused → Active

PastDue → Active
PastDue → Cancelled
```

Events:

```text
TrialExpired
PaymentSuccessful
PaymentFailed
Pause
Resume
Cancel
```

The state controls which transitions are legal.

---

# 18. How to Recognize a State Machine in Real Projects

Use this checklist.

## Question 1 — Does the entity have a lifecycle?

For example:

```text
Created → Processing → Completed
```

If yes:

```text
Potential State Machine
```

---

## Question 2 — Does behavior depend on the current state?

For example:

```text
Processing → Cancel allowed
Completed → Cancel not allowed
```

If yes:

```text
Strong State Machine signal
```

---

## Question 3 — Are some transitions invalid?

For example:

```text
Delivered → Pay
```

doesn't make sense.

If many such rules exist:

```text
Strong State Machine signal
```

---

## Question 4 — Are status checks spreading everywhere?

Look for:

```csharp
if (status == ...)
```

```csharp
switch (status)
```

```csharp
if (entity.Status == ...)
```

across multiple services.

This is one of the strongest smells.

---

## Question 5 — Does adding a new state require changing many classes?

For example, adding:

```text
PaymentVerificationPending
```

requires changes in:

```text
PaymentService
OrderService
RefundService
NotificationService
BackgroundWorker
Controller
```

This suggests the workflow isn't modeled cleanly.

---

# 19. The Most Important Rule

Remember:

> **If an entity has a meaningful lifecycle, multiple states, well-defined events, and different behavior or allowed operations depending on its current state, think State Machine.**

Short version:

```text
Lifecycle
    +
State-dependent behavior
    +
Valid/Invalid transitions
    =
Think State Machine
```

---

# 20. State Machine vs Strategy

This distinction is extremely important.

## Strategy

Strategy is mainly about choosing an algorithm.

Example:

```text
Payment
 ├── StripePayment
 ├── RazorpayPayment
 └── PayPalPayment
```

You choose one strategy:

```csharp
paymentStrategy.Pay();
```

The focus is:

```text
Which algorithm should I use?
```

---

## State Machine

State Machine is about lifecycle.

```text
Created
   ↓
Paid
   ↓
Shipped
   ↓
Delivered
```

The focus is:

```text
What state am I in?
What can I do from this state?
What state comes next?
```

### Easy interview rule

Ask:

> **Am I choosing an algorithm?**

→ Strategy

Ask:

> **Is my object moving through a lifecycle?**

→ State Machine

---

# 21. State Machine vs Chain of Responsibility

## Chain of Responsibility

A request moves through handlers:

```text
Handler A
    ↓
Handler B
    ↓
Handler C
```

Question:

> Who should handle this request?

---

## State Machine

An entity moves through states:

```text
State A
   ↓
State B
   ↓
State C
```

Question:

> What state am I currently in, and what transitions are valid?

---

# 22. Don't Overuse State Machine

Having an enum does NOT mean you need a State Machine.

This is perfectly fine:

```csharp
public enum UserStatus
{
    Active,
    Inactive
}
```

And:

```csharp
if (user.Status == UserStatus.Active)
{
    // ...
}
```

If you only have:

```text
2-3 states
1-2 transitions
very little state-specific behavior
```

a simple enum and validation may be better.

Don't create:

```text
ActiveState.cs
InactiveState.cs
ActiveStateFactory.cs
StateContext.cs
StateTransitionService.cs
```

for a trivial problem.

The abstraction should solve a real complexity problem.

---

# 23. A Practical Complexity Threshold

State Machine becomes more attractive when you have several of these:

```text
✓ Many states
✓ Many events
✓ Many valid transitions
✓ Many invalid transitions
✓ State-specific behavior
✓ State-specific validation
✓ State-specific permissions
✓ State-specific side effects
✓ Multiple services checking status
✓ Frequent additions to the workflow
```

You don't need all of them.

The more of these you have, the stronger the case.

---

# 24. Think in Terms of a Graph

When you get an LLD question involving a workflow, draw the graph first.

Example:

```text
             Pay
      ┌───────────────┐
      ↓               │
   Created ─────────> Paid
      │                 │
      │ Cancel          │ Ship
      ↓                 ↓
  Cancelled          Shipped
                         │
                         │ Deliver
                         ↓
                     Delivered
```

Then ask:

```text
What are the states?

What events cause transitions?

Which transitions are valid?

Which transitions are invalid?

Does behavior change by state?
```

Only after answering those questions should you decide how to implement it.

---

# 25. State Machine Implementation Choices

There isn't one mandatory implementation.

## Option 1 — Enum + switch

Good for simple workflows.

```csharp
switch (state)
{
    case OrderState.Created:
        break;

    case OrderState.Paid:
        break;
}
```

Use when the workflow is small.

---

## Option 2 — State Pattern

Use state classes:

```text
CreatedState
PaidState
ShippedState
DeliveredState
```

Good when behavior is complex and state-specific.

---

## Option 3 — Transition Table

Represent:

```text
(State, Event) → NextState
```

Good when the main complexity is the transition rules.

---

## Option 4 — Dedicated State Machine Library

For large workflows, production systems may use a state-machine/workflow framework instead of implementing all infrastructure manually.

The important part is still understanding the underlying model:

```text
State
+
Event
+
Transition
+
Action
```

---

# 26. Common Mistakes

## Mistake 1 — Creating states just because statuses exist

Don't do this:

```text
ActiveState
InactiveState
```

for a trivial two-state entity.

---

## Mistake 2 — Allowing transitions everywhere

Avoid:

```csharp
order.Status = OrderStatus.Delivered;
```

from arbitrary code.

This bypasses the lifecycle rules.

Prefer:

```csharp
order.Deliver();
```

where the state machine validates the transition.

---

## Mistake 3 — Scattering transitions

Avoid having:

```csharp
order.Status = ...
```

in dozens of places.

Centralize lifecycle transitions.

---

## Mistake 4 — Mixing unrelated responsibilities

A state should manage state-dependent behavior, but don't put everything into the state class.

For example, don't turn:

```text
PaidState
```

into:

```text
Payment Gateway
Database Repository
Email Service
Shipping Service
Notification Service
```

Use dependencies/services appropriately.

---

## Mistake 5 — Ignoring persistence

In a real application, the current state usually needs to be persisted.

For example:

```text
Order
----------------
Id
CustomerId
Status
CreatedAt
UpdatedAt
```

When the state changes:

```text
Paid → Shipped
```

the new state must be persisted reliably.

---

# 27. State Machine in Distributed Systems

This becomes especially important in backend systems.

Suppose:

```text
Order = Paid
```

and two requests arrive simultaneously:

```text
Request A → Ship
Request B → Cancel
```

Both might try to transition the same entity.

You need to think about:

```text
Concurrency
Atomic transitions
Optimistic locking
Database transactions
Idempotency
Event ordering
Retries
```

The State Machine defines the **business rules**, but the database/distributed system must ensure those rules aren't violated by concurrent operations.

For example:

```text
CurrentState = Paid
Version = 10
```

Update:

```text
UPDATE Orders
SET Status = 'Shipped',
    Version = 11
WHERE Id = @id
AND Status = 'Paid'
AND Version = 10
```

This helps ensure that the transition happens from the expected state.

---

# 28. State Machine + Events

A state transition can also produce domain events.

Example:

```text
Paid
  ↓
Ship
  ↓
Shipped
```

Transition:

```text
Paid → Shipped
```

could produce:

```text
OrderShipped
```

Other systems can react:

```text
Order Service
      ↓
OrderShipped
      ↓
 ┌──────────────┬──────────────┐
 ↓              ↓              ↓
Notification   Analytics    Logistics
```

This is where State Machines often work very well with event-driven architectures.

---

# 29. State Machine + Database

A typical database model might simply store:

```text
Order
--------------------
Id
CustomerId
Status
Version
CreatedAt
UpdatedAt
```

The database stores:

```text
Current State
```

The State Machine defines:

```text
What transitions are allowed
```

So:

```text
Database
    ↓
Current State

State Machine
    ↓
Transition Rules
```

These are different responsibilities.

---

# 30. State Machine + Idempotency

Real distributed systems often retry operations.

For example:

```text
ShipOrder
```

gets called twice.

First request:

```text
Paid → Shipped
```

Second request:

```text
Shipped → Ship
```

The system must decide whether that should:

```text
Reject
```

or:

```text
Return success because the desired state is already reached
```

This is a business decision that should be explicitly modeled.

---

# 31. Best Interview Approach

If asked:

> "Design an order management system."

Don't immediately create:

```text
Order
OrderService
OrderRepository
OrderController
```

First ask:

### Step 1

What is the lifecycle?

```text
Created
 → Paid
 → Packed
 → Shipped
 → Delivered
```

### Step 2

What events exist?

```text
Pay
Pack
Ship
Deliver
Cancel
Return
```

### Step 3

What transitions are valid?

```text
Created + Pay → Paid
Paid + Ship → Shipped
Shipped + Deliver → Delivered
```

### Step 4

What transitions are invalid?

```text
Created + Deliver → Invalid
Delivered + Pay → Invalid
Shipped + Cancel → Invalid
```

### Step 5

Does behavior differ substantially between states?

If yes:

```text
State Pattern
```

### Step 6

Is the main complexity the transition graph?

If yes:

```text
Explicit State Machine
```

---

# 32. The "State Machine Smell" Checklist

When you see these words in requirements:

```text
Status
State
Lifecycle
Workflow
Transition
Approve
Reject
Cancel
Retry
Resume
Pause
Complete
Fail
Reopen
Suspend
Activate
Deactivate
```

pause and investigate.

Ask:

```text
Does this entity have a lifecycle?
```

If yes:

```text
What are the states?
```

Then:

```text
What events cause transitions?
```

Then:

```text
Which transitions are valid?
```

Then:

```text
Does behavior change based on state?
```

If the answer is repeatedly yes:

> **You probably have a State Machine.**

---

# 33. The Most Important Examples to Remember

| Domain           | Lifecycle                                               |
| ---------------- | ------------------------------------------------------- |
| Order            | Created → Paid → Shipped → Delivered                    |
| Payment          | Initiated → Processing → Succeeded/Failed               |
| Recruitment      | Sourced → Screening → Interview → Offer → Hired         |
| File Upload      | Created → Uploading → Uploaded → Processing → Completed |
| Video Processing | Uploaded → Queued → Processing → Processed              |
| Shipment         | Created → PickedUp → InTransit → Delivered              |
| Support Ticket   | Open → Assigned → InProgress → Resolved → Closed        |
| Subscription     | Trial → Active → PastDue → Cancelled                    |
| Account          | Created → Verified → Active → Suspended                 |
| Workflow         | Draft → Submitted → Approved → Published                |

These are much better mental examples than toy examples such as pizza or burgers.

---

# 34. One-Sentence Definition

> **A State Machine models an entity's lifecycle by defining its states, the events that occur, the transitions between states, and the behavior or rules associated with each state.**

---

# 35. Final Mental Model

Whenever you encounter:

```text
Entity
  ↓
Lifecycle
  ↓
Multiple states
  ↓
Events
  ↓
Different valid/invalid actions
  ↓
State-dependent behavior
```

think:

```text
              ┌───────────────┐
              │    EVENT      │
              └───────┬───────┘
                      ↓
              ┌───────────────┐
              │ CURRENT STATE │
              └───────┬───────┘
                      ↓
              ┌───────────────┐
              │   TRANSITION  │
              └───────┬───────┘
                      ↓
              ┌───────────────┐
              │   NEXT STATE  │
              └───────────────┘
```

And remember the key question:

> **"Is this object moving through a lifecycle, and does its behavior depend on where it currently is?"**

If yes, **think State Machine.**

---

# Quick Revision Card

```text
STATE MACHINE
==============

Core idea:
Current State + Event → Next State

Use when:
✓ Entity has a lifecycle
✓ Multiple meaningful states
✓ Events cause transitions
✓ Some transitions are invalid
✓ Behavior depends on current state
✓ Status checks are spreading
✓ Workflow keeps growing

Industry examples:
✓ Orders
✓ Payments
✓ Recruitment workflows
✓ File uploads
✓ Video processing
✓ Shipments
✓ Support tickets
✓ Subscriptions
✓ User accounts
✓ Approval workflows

State Machine:
    States + Events + Transitions

State Pattern:
    Encapsulate behavior by state

Strategy:
    Choose an algorithm

Chain of Responsibility:
    Pass request through handlers

Strongest smell:
    Repeated if/switch logic based on status

Don't use when:
    Simple enum + small amount of logic is enough

Golden rule:
    Lifecycle
       +
    State-dependent behavior
       +
    Valid/invalid transitions
       =
    Think State Machine
```
