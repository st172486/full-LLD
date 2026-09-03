https://chatgpt.com/c/6a8ac678-2e4c-83e9-b46e-1da3e8dcf57a
# Coarse-Grained Locking — Detailed Notes

## 1. What Problem Does Locking Solve?

Locking is required when **multiple threads access shared mutable state** and at least one thread modifies that state.

Consider ticket booking:

```text
Seat 7A = Available
```

Two users try to book it simultaneously:

```text
Alice Thread                     Bob Thread
     |                               |
     | Check 7A                      |
     | Available                     |
     |                               | Check 7A
     |                               | Available
     |                               |
     | Book 7A                       |
     |                               | Book 7A
```

Both threads saw the seat as available.

Result:

```text
Alice thinks she booked 7A
Bob thinks he booked 7A
```

This is a **race condition**.

The problem exists because:

```text
CHECK
  ↓
UPDATE
```

are separate operations.

Another thread can execute between them.

---

# 2. The Important Concept: Invariant

Before thinking about locks, identify the **invariant**.

An invariant is a condition that must always remain true.

For ticket booking:

```text
A seat can have at most one owner.
```

For inventory:

```text
AvailableStock >= 0
```

For a job processor:

```text
A job should be claimed by only one worker.
```

For banking:

```text
Money must not disappear or be created during a transfer.
```

This gives us the most important mental model:

> **A lock does not protect a method. A lock protects an invariant.**

---

# 3. Critical Section

A **critical section** is the portion of code that accesses shared state and must not be executed concurrently.

Example:

```csharp
if (!_seatOwners.ContainsKey(seatId))
{
    _seatOwners[seatId] = visitorId;
}
```

The entire:

```text
CHECK + UPDATE
```

must be treated as one atomic operation.

Conceptually:

```text
        LOCK
          |
          v
+--------------------+
| Check availability |
|         |          |
|         v          |
| Update booking     |
+--------------------+
          |
          v
        UNLOCK
```

Another thread cannot enter this critical section while the lock is held.

---

# 4. Coarse-Grained Locking

Coarse-grained locking means using **one lock to protect a relatively large shared resource or set of operations**.

Example:

```csharp
using System.Collections.Generic;

public class TicketBooking
{
    private readonly object _bookingLock = new();

    private readonly Dictionary<string, string> _seatOwners = new();

    public bool BookSeat(string seatId, string visitorId)
    {
        lock (_bookingLock)
        {
            if (_seatOwners.ContainsKey(seatId))
            {
                return false;
            }

            _seatOwners[seatId] = visitorId;

            return true;
        }
    }
}
```

The important part is:

```csharp
lock (_bookingLock)
{
    // check
    // update
}
```

Both operations happen while holding the **same lock**.

---

# 5. What Happens Internally?

Suppose:

```text
Alice → wants 7A
Bob   → wants 7A
```

Alice enters first:

```text
Alice
  |
  v
Acquire Lock
  |
  v
Check 7A
  |
Available
  |
  v
Book 7A
  |
  v
Release Lock
```

While Alice holds the lock:

```text
Bob
 |
 v
Try Acquire Lock
 |
 v
WAIT
```

After Alice releases it:

```text
Bob
 |
 v
Acquire Lock
 |
 v
Check 7A
 |
Already booked
 |
 v
return false
```

Therefore double booking cannot occur.

---

# 6. C# `lock`

In C#:

```csharp
lock (_bookingLock)
{
    // critical section
}
```

is essentially built around `Monitor.Enter` and `Monitor.Exit`.

Conceptually:

```csharp
Monitor.Enter(_bookingLock);

try
{
    // critical section
}
finally
{
    Monitor.Exit(_bookingLock);
}
```

The `finally` ensures the lock is released even if an exception occurs.

Prefer a private dedicated lock object:

```csharp
private readonly object _bookingLock = new();
```

Avoid exposing the lock publicly because external code could synchronize on the same object and create unexpected contention or deadlocks.

---

# 7. Why Is It Called "Coarse-Grained"?

Suppose we have:

```text
7A
7B
7C
12A
12B
12C
```

With coarse-grained locking:

```text
             BookingLock
                  |
       +----------+----------+
       |          |          |
      7A         7B         12B
```

Every booking uses the **same lock**.

Therefore:

```text
Alice → books 7A
Bob   → books 12B
```

still cannot execute their critical sections simultaneously.

Even though:

```text
7A != 12B
```

and those operations do not logically conflict.

This is the main tradeoff.

> **Coarse-grained locking sacrifices concurrency for simplicity and correctness.**

---

# 8. Why Start With Coarse-Grained Locking?

Because it is:

- simple
- easy to reason about
- easy to implement
- less prone to deadlocks
- easy to explain in interviews
- often sufficient when contention is low/moderate

A good engineering principle is:

> Start with the simplest synchronization strategy that correctly protects the invariant.

Do not introduce complicated fine-grained locking before there is a real contention problem.

---

# 9. Common Mistake — Releasing the Lock Too Early

Incorrect:

```csharp
public bool BookSeat(string seatId, string visitorId)
{
    bool available;

    lock (_bookingLock)
    {
        available = !_seatOwners.ContainsKey(seatId);
    }

    // LOCK RELEASED!

    if (available)
    {
        _seatOwners[seatId] = visitorId;
        return true;
    }

    return false;
}
```

The timeline can become:

```text
Alice                         Bob

lock
check 7A → available
unlock

                              lock
                              check 7A → available
                              unlock

book 7A

                              book 7A
```

We are back to the original race condition.

The rule:

> **If check and update together maintain an invariant, the lock must cover both operations.**

---

# 10. Common Mistake — Different Locks

Incorrect:

```csharp
private readonly object _lock1 = new();
private readonly object _lock2 = new();
```

Then:

```csharp
public bool IsAvailable(string seatId)
{
    lock (_lock1)
    {
        return !_seatOwners.ContainsKey(seatId);
    }
}

public void MarkBooked(string seatId, string visitorId)
{
    lock (_lock2)
    {
        _seatOwners[seatId] = visitorId;
    }
}
```

These locks do not coordinate.

```text
Thread A                    Thread B

_lock1                      _lock2
  |                           |
  v                           v
Check                       Update
```

Both can execute simultaneously.

Remember:

> **Operations maintaining the same invariant must coordinate using the same synchronization strategy.**

---

# 11. Industrial Example — Inventory Reservation

Suppose an e-commerce platform has:

```text
iPhone Stock = 1
```

Two customers purchase simultaneously.

Without synchronization:

```text
Alice                        Bob

Read stock = 1
                             Read stock = 1

Stock sufficient             Stock sufficient

Stock = 0
                             Stock = 0
```

Both orders may succeed even though only one item existed.

Invariant:

```text
AvailableStock >= 0
```

Solution:

```csharp
private readonly object _inventoryLock = new();

public bool Reserve(string productId, int quantity)
{
    lock (_inventoryLock)
    {
        var product = _products[productId];

        if (product.AvailableStock < quantity)
        {
            return false;
        }

        product.AvailableStock -= quantity;

        return true;
    }
}
```

Again:

```text
CHECK
stock >= quantity

+

UPDATE
stock -= quantity
```

must happen atomically.

---

# 12. Industrial Example — Parking Lot

Imagine:

```text
Parking Lot

Floor 1
A1 A2 A3 A4

Floor 2
B1 B2 B3 B4
```

A simple implementation could use:

```csharp
private readonly object _parkingLock = new();
```

Then:

```csharp
lock (_parkingLock)
{
    // find available spot
    // mark occupied
    // assign vehicle
}
```

Invariant:

```text
One parking spot cannot be assigned to two vehicles.
```

This is perfectly reasonable for an LLD interview.

But:

```text
Car A → A1
Car B → B4
```

still compete for the same lock.

Under high contention, that could become inefficient.

---

# 13. Industrial Example — Rate Limiter

Suppose:

```text
Customer A → 7 requests
Customer B → 4 requests
Customer C → 9 requests
```

Rule:

```text
Maximum = 10 requests/minute
```

The operation is:

```text
Read request count
        ↓
Check limit
        ↓
Increment request count
```

Those operations must coordinate.

A coarse implementation:

```csharp
lock (_rateLimiterLock)
{
    if (_counts[userId] >= 10)
        return false;

    _counts[userId]++;

    return true;
}
```

works within one process.

But every user competes for:

```text
_rateLimiterLock
```

even though:

```text
Customer A
```

doesn't conflict with:

```text
Customer B
```

This is where fine-grained locking may eventually help.

---

# 14. The Main Problem: Lock Contention

Suppose:

```text
100 threads
```

try to acquire:

```csharp
lock (_bookingLock)
```

Only one executes.

Conceptually:

```text
                  BookingLock
                      |
Thread 1 ------------+---- RUNNING
Thread 2 ------------+---- WAITING
Thread 3 ------------+---- WAITING
Thread 4 ------------+---- WAITING
Thread 5 ------------+---- WAITING
...
Thread 100 ----------+---- WAITING
```

This is **lock contention**.

High contention reduces throughput.

---

# 15. Critical Section Duration Matters

Suppose the critical section takes:

```text
1 ms
```

Often perfectly acceptable.

Suppose it takes:

```text
500 ms
```

Contention becomes much more significant.

Suppose it takes:

```text
5 seconds
```

Now you've effectively serialized a large part of the system.

Important:

> Critical-section size is measured in **time**, not number of lines.

This:

```csharp
lock (_lock)
{
    ProcessOrder();
}
```

looks tiny.

But `ProcessOrder()` could perform:

```text
Database query
API call
File operation
Heavy CPU work
```

and hold the lock for seconds.

---

# 16. Avoid Slow I/O While Holding Locks

A dangerous design conceptually looks like:

```text
LOCK

    call payment service
        ↓
      wait 2s

    call inventory service
        ↓
      wait 1s

    call shipping service
        ↓
      wait 3s

UNLOCK
```

The lock may now be held for:

```text
~6 seconds
```

Every competing thread waits.

Normal thread locks should generally protect **small in-memory critical sections**, not long-running distributed workflows.

Also, C# does not allow `await` directly inside a normal `lock` statement.

For asynchronous coordination, other primitives/designs may be needed, such as `SemaphoreSlim`, but distributed business workflows usually require thinking beyond an in-process synchronization primitive.

---

# 17. Fine-Grained Locking

Suppose coarse locking becomes a bottleneck.

Instead of:

```text
ALL seats → BookingLock
```

we could conceptually have:

```text
7A  → Lock7A
7B  → Lock7B
7C  → Lock7C
12A → Lock12A
```

Now:

```text
Alice → 7A → Lock7A
Bob   → 12B → Lock12B
```

can execute simultaneously.

But:

```text
Alice → 7A
Bob   → 7A
```

still compete for:

```text
Lock7A
```

This increases concurrency.

---

# 18. Coarse vs Fine-Grained Locking

| Coarse-Grained | Fine-Grained |
|---|---|
| Few locks | Many locks |
| Simple | More complex |
| Easy to reason about | Harder to reason about |
| Lower concurrency | Higher concurrency |
| Lower deadlock risk | Higher deadlock risk |
| More contention | Less unrelated contention |
| Good starting point | Optimization when needed |

The important lesson:

> **Fine-grained locking is not automatically better.**

It trades simplicity for concurrency.

---

# 19. Deadlocks

Fine-grained locking can introduce deadlocks.

Consider bank transfer:

```text
Account A
Account B
```

Thread 1:

```text
Transfer A → B
```

Thread 2:

```text
Transfer B → A
```

Possible execution:

```text
Thread 1                       Thread 2

Lock A                         Lock B
  |                              |
  v                              v
Need Lock B                    Need Lock A
  |                              |
  +----------- WAIT -------------+
```

Neither can continue.

This is a **deadlock**.

---

# 20. Lock Ordering

A common technique for avoiding this kind of deadlock is deterministic lock ordering.

Suppose:

```text
Account ID 100
Account ID 200
```

Rule:

> Always acquire locks by increasing account ID.

Therefore both:

```text
Transfer 100 → 200
```

and:

```text
Transfer 200 → 100
```

acquire locks as:

```text
Lock 100
   ↓
Lock 200
```

Never:

```text
Thread 1: 100 → 200
Thread 2: 200 → 100
```

This removes the circular lock dependency for that locking scheme.

---

# 21. Extremely Important: `lock` Is Process-Local

Suppose your application becomes:

```text
                 Load Balancer
                /      |      \
               /       |       \
          Server 1  Server 2  Server 3
```

Each server has:

```csharp
private readonly object _bookingLock = new();
```

These are three completely different objects.

```text
Server 1
   |
   +-- Lock A

Server 2
   |
   +-- Lock B

Server 3
   |
   +-- Lock C
```

They do NOT coordinate.

Therefore:

```text
Alice → Server 1 → Seat 7A
Bob   → Server 2 → Seat 7A
```

can still race.

This is one of the most important distinctions:

> **C# `lock` provides synchronization between threads sharing the same lock object in the same process.**

It does not automatically coordinate multiple servers.

---

# 22. Local Locking vs Distributed Coordination

Always ask:

> **Where does the shared state live?**

### In-memory

```text
Single process
```

Possible solution:

```text
C# lock / Monitor
```

### Database

Possible solutions:

```text
Transactions
Row-level locking
Unique constraints
Atomic UPDATE
Optimistic concurrency
```

### Multiple application instances

You may require:

```text
Database coordination
Distributed locking
Atomic shared-store operations
```

Possible technologies for distributed coordination include Redis, databases, etcd, ZooKeeper-style systems, depending on the architecture and correctness requirements.

---

# 23. Don't Automatically Use Distributed Locks

Suppose seat booking is stored in a database.

Instead of:

```text
Acquire Redis lock
        ↓
Check database
        ↓
Update database
        ↓
Release Redis lock
```

sometimes the database can enforce the invariant directly.

For example:

```text
UNIQUE(event_id, seat_id)
```

Then:

```text
Server A → INSERT seat 7A
Server B → INSERT seat 7A
```

The database guarantees only one conflicting record can succeed.

General principle:

> **If the database owns the state, strongly consider enforcing the invariant at the database layer.**

---

# 24. Industrial Example — Background Job Processing

Suppose:

```text
Job 123
Status = Pending
```

Two workers receive the job:

```text
Worker A ----+
             |
             +---- Job 123
             |
Worker B ----+
```

Both execute:

```text
if status == Pending
    status = Processing
```

Race:

```text
Worker A                     Worker B

Read Pending                 Read Pending

Start processing             Start processing
```

Job executes twice.

If workers run on different machines, an in-process C# lock cannot solve this globally.

A powerful database pattern is:

```sql
UPDATE jobs
SET status = 'Processing'
WHERE id = 123
  AND status = 'Pending';
```

Then inspect affected rows.

```text
Rows affected = 1
    ↓
You successfully claimed the job.

Rows affected = 0
    ↓
Someone else already claimed it.
```

The database performs the conditional update atomically.

---

# 25. Pessimistic Concurrency

Traditional locking follows a pessimistic mindset:

> "A conflict might happen, so I'll prevent other operations from accessing this state while I modify it."

Conceptually:

```text
LOCK
  ↓
READ
  ↓
CHECK
  ↓
MODIFY
  ↓
UNLOCK
```

This is **pessimistic concurrency control**.

Useful when conflicts are frequent or when allowing concurrent modification would be dangerous.

---

# 26. Optimistic Concurrency

Optimistic concurrency says:

> "Conflicts are probably rare. Let operations proceed and detect conflicts when updating."

Example:

```text
Job

id      = 123
status  = Pending
version = 7
```

Worker A reads:

```text
version = 7
```

Worker B also reads:

```text
version = 7
```

Worker A:

```sql
UPDATE jobs
SET status = 'Processing',
    version = 8
WHERE id = 123
  AND version = 7;
```

Success:

```text
1 row updated
```

Worker B performs the same update:

```text
WHERE version = 7
```

But database now contains:

```text
version = 8
```

Therefore:

```text
0 rows updated
```

Worker B knows a concurrent modification occurred.

No application-level lock was necessary.

---

# 27. Pessimistic vs Optimistic

### Pessimistic

```text
LOCK FIRST
    ↓
perform operation
    ↓
UNLOCK
```

Idea:

> Prevent conflicts.

### Optimistic

```text
READ
 ↓
MODIFY
 ↓
TRY UPDATE
 ↓
detect conflict
```

Idea:

> Allow concurrency and detect conflicts.

A useful heuristic:

```text
High conflict probability
        ↓
Pessimistic approaches may make sense

Low conflict probability
        ↓
Optimistic approaches can scale well
```

The actual choice depends on workload and correctness requirements.

---

# 28. Coarse-Grained Locking Decision Process

When you encounter a concurrency problem, ask these questions.

## Question 1 — Is there shared mutable state?

Example:

```text
Dictionary
List
Counter
Inventory
Seat allocation
Parking spot
```

If no shared mutable state exists, synchronization may not be required.

---

## Question 2 — What is the invariant?

Examples:

```text
Seat → maximum one owner

Stock → never negative

Parking spot → maximum one vehicle

Job → maximum one processor

Account → balance consistency
```

---

## Question 3 — Which operations maintain that invariant?

Example:

```text
CHECK seat availability
+
MARK seat booked
```

These operations need to appear atomic.

---

## Question 4 — Can one lock protect them?

If yes:

```text
Start simple.

Use coarse-grained locking.
```

---

## Question 5 — How long is the critical section?

Good:

```text
lock
  check dictionary
  modify dictionary
unlock
```

Potentially problematic:

```text
lock
  DB call
  API call
  payment processing
  file processing
unlock
```

---

## Question 6 — Is contention actually a problem?

Don't optimize based purely on imagination.

If:

```text
contention = low
```

coarse-grained locking may be perfectly adequate.

If:

```text
contention = high
```

consider reducing lock scope or lock granularity.

---

## Question 7 — Where does the shared state live?

This question determines everything.

```text
                Shared State
                     |
       +-------------+-------------+
       |             |             |
     Memory       Database     Distributed
       |             |             |
       v             v             v
     lock        transaction    distributed
    Monitor      row locking     coordination
                 optimistic
                 concurrency
```

---

# 29. Evolution of a Ticket Booking Design

Understanding this evolution is extremely useful.

## Stage 1 — Simple Single-Process System

```text
Booking Service
      |
BookingLock
      |
Seats
```

Use:

```csharp
lock (_bookingLock)
```

Simple and correct.

---

## Stage 2 — Contention Increases

Problem:

```text
7A
7B
7C
8A
8B
8C
```

all compete for one lock.

Potential improvement:

```text
7A → Lock7A
7B → Lock7B
7C → Lock7C
```

Fine-grained locking.

---

## Stage 3 — Multiple Servers

Architecture becomes:

```text
                Load Balancer
              /      |       \
             /       |        \
        Server A  Server B  Server C
```

Application-level locks don't coordinate across instances.

Move correctness to shared infrastructure:

```text
             Database
                |
      +---------+---------+
      |                   |
 Transaction         Unique Constraint
 Row Lock            Atomic Update
 Optimistic
 Concurrency
```

---

# 30. Connection With State Machines

Concurrency and state machines frequently appear together.

Imagine:

```text
Booking

AVAILABLE
   |
   v
HELD
   |
   v
PAYMENT_PENDING
   |
   +------> CONFIRMED
   |
   +------> EXPIRED
```

Concurrency control ensures two actors cannot incorrectly perform conflicting transitions.

For example:

```text
AVAILABLE → HELD
```

should happen only once for a particular seat/booking resource.

Instead of thinking only:

```text
"Lock this method"
```

think:

```text
"How do I guarantee that this state transition
happens atomically and only when the current
state allows it?"
```

This can lead to designs using:

```text
Atomic database updates
Optimistic concurrency
Transactions
Unique constraints
Distributed coordination
```

---

# 31. Interview Answer

If asked:

> How would you prevent two users from booking the same seat?

A strong answer:

> The invariant is that a seat can have at most one owner. In a single application instance, I would initially use a coarse-grained lock around the availability check and booking update so they execute as one critical section. I would keep that critical section short and avoid slow I/O while holding the lock.
>
> If contention becomes significant, I could move toward finer-grained locking, such as per-seat or per-event locks. If the application runs on multiple instances, an in-process C# lock isn't sufficient, so I would enforce the invariant at the shared state layer using an atomic database operation, transaction, unique constraint, optimistic concurrency, or distributed coordination depending on the requirements.

---

# 32. Common Interview Mistakes

### Mistake 1

Locking only the read:

```text
LOCK
check
UNLOCK

update
```

❌ Race condition remains.

---

### Mistake 2

Using different locks:

```text
check → Lock A

update → Lock B
```

❌ Operations aren't coordinated.

---

### Mistake 3

Holding locks during slow work:

```text
LOCK
API call
DB call
Payment call
UNLOCK
```

❌ Creates severe contention.

---

### Mistake 4

Immediately using fine-grained locking.

❌ Adds complexity without evidence it is needed.

Start simple.

---

### Mistake 5

Assuming C# `lock` works across servers.

```text
Server A → Lock A
Server B → Lock B
```

❌ They are independent.

---

### Mistake 6

Using distributed locks when the database can enforce the invariant.

Sometimes:

```text
UNIQUE constraint
```

or:

```text
UPDATE ... WHERE status = ...
```

is simpler and more robust.

---

# 33. Final Mental Model

When you see concurrency, don't immediately ask:

> Where should I put a lock?

Instead ask:

```text
What shared mutable state exists?
            ↓
What invariant must never break?
            ↓
Which operations maintain that invariant?
            ↓
Must those operations appear atomic?
            ↓
Where does the shared state live?
            ↓
Memory / Database / Distributed System
            ↓
Choose synchronization mechanism
```

Possible mechanisms:

```text
Single process
    ↓
lock / Monitor

High local contention
    ↓
Fine-grained locking

Database state
    ↓
Transactions
Row locks
Unique constraints
Atomic updates

Low-conflict database updates
    ↓
Optimistic concurrency

Multiple distributed participants
    ↓
Distributed coordination when truly necessary
```

---

# 34. One-Line Definition

> **Coarse-grained locking uses a small number of locks—often one—to protect a relatively large shared state or set of related operations, prioritizing simplicity and correctness over maximum concurrency.**

---

# 35. Most Important Things to Remember

1. **Locks protect invariants, not methods.**

2. Identify the critical section:

```text
CHECK + UPDATE
```

3. Operations maintaining the same invariant must coordinate.

4. Keep critical sections short.

5. Avoid slow I/O while holding normal thread locks.

6. Coarse-grained locking is usually a good starting point.

7. Fine-grained locking increases concurrency but also complexity.

8. Multiple locks introduce deadlock risk.

9. Deterministic lock ordering can prevent common deadlock patterns.

10. C# `lock` works only for threads sharing the same lock object in the same process.

11. In distributed systems, think about where the shared state actually lives.

12. If the database owns the invariant, prefer enforcing correctness there when practical.

13. Distributed locking should not automatically be your first solution.

14. Optimistic concurrency is powerful when conflicts are relatively rare.

15. Always start concurrency design with:

> **What invariant am I trying to protect?**