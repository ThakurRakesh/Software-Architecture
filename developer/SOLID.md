# SOLID Principles: Software-Architecture

This file uses code from branch `Feature/FactoryPattern` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 5. Languages: .cs (5).

## S: Single Responsibility

A class must have one reason to change. Large classes often do too much.

**Largest classes in this repo (candidates to split)**

| Class | File | Lines |
|-------|------|-------|
| `clsFactoryInvoice` | `FactoryInvoice/FactoryInvoice.cs` | 29 |
| `Program` | `FactorySample/Program.cs` | 28 |
| `clsInvoiceWithOutHeaders` | `Invoice/clsInvoiceWithOut.cs` | 15 |
| `clsInvoiceWithHeader` | `Invoice/clsInvoiceWithHeader.cs` | 15 |

**Example from this repo:** `clsFactoryInvoice` has 29 lines.

```csharp
using Invoice;
namespace FactoryInvoice
{
    public class clsFactoryInvoice
    {
        static public IInvoice getInvoice(int intInvoiceType)
        {
            IInvoice objinv;
```

**When:** Split a class when it has more than one job (UI, data, rules) or more than about 400 lines.
**Why:** Small classes are easier to test and to change.
**How:**

1. List the jobs of the class.
2. Move each job to a new class with an interface.
3. Inject the new classes.
4. Run the tests after each move.

**Test example**

```csharp
[Fact]
public void Run_SingleJob_WorksAlone()
{
    // Arrange: create clsFactoryInvoice with test data. Adapt the arguments.
    var sut = new clsFactoryInvoice(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the new class does its one job without the others.
    Assert.NotNull(result);
}
```

**Impact:** Smaller, focused classes. More files.

| Pros | Cons |
|------|------|
| Easy to test | More files |
| Fewer merge conflicts | More DI setup |

## O: Open/Closed

Add new behavior with a new class. Do not edit tested code.

**Interfaces with more than one implementation in this repo**

| Interface | Implementations |
|-----------|-----------------|
| `IInvoice` | `clsInvoiceWithHeader`, `clsInvoiceWithOutHeaders` |

**Example from this repo**

```csharp
namespace InvoiceInterface
{
    public interface IInvoice
    {
        void print();
       
    }
```

**How:** To add a new behavior, add a new class that implements `IInvoice`. Register it. Do not change the existing classes.

**Test example**

```csharp
[Fact]
public void clsInvoiceWithHeader_NewImplementation_Works()
{
    // Arrange: create IInvoice with test data. Adapt the arguments.
    var sut = new IInvoice(/* test dependencies */);

    // Act
    var result = sut.clsInvoiceWithHeader(/* input */);

    // Assert: the new implementation works without changes to the old ones.
    Assert.NotNull(result);
}
```

**Impact:** New features do not break old ones.

| Pros | Cons |
|------|------|
| Safe extension | More classes |

## L: Liskov Substitution

A derived class must work in each place where its base class works.

No `NotImplementedException` or `NotSupportedException` found. Good.

## I: Interface Segregation

Clients must not depend on methods that they do not use.

**Interfaces in this repo by member count**

| Interface | Members | File |
|-----------|---------|------|
| `IInvoice` | 1 | `InvoiceInterface/IInvoice.cs` |

**Advice:** The interfaces are small. Keep them small.

## D: Dependency Inversion

High-level code depends on interfaces. DI supplies the concrete class.

DI registrations found: **0**. Direct `new ...Service/Repository(...)` calls found: **0**.

| Pros | Cons |
|------|------|
| Testable code | Needs a DI container |
| Easy to swap parts | More interfaces |

---

## Reference (general rules)

The rules below apply to all repositories.


SOLID is a set of five design principles.
Use them to make code easy to change, test, and extend.

### S: Single Responsibility Principle

A class has one reason to change.

Bad: `UserService` validates input, saves to the database, and sends email.

Good: Use `UserValidator`, `UserRepository`, and `EmailSender`.

### O: Open/Closed Principle

A class is open for extension and closed for change.
Add new behavior with a new class. Do not edit tested code.

```csharp
public interface IDiscountRule { decimal Apply(decimal total); }
public sealed class FestivalDiscount : IDiscountRule { public decimal Apply(decimal t) => t * 0.9m; }
```

### L: Liskov Substitution Principle

A derived class must work in all places where its base class works.
A derived class must not throw for a call that the base class accepts.

Bad: `ReadOnlyList : List` that throws on `Add()`.

### I: Interface Segregation Principle

A client must not depend on methods that it does not use.
Make small interfaces.

Bad: `IRepository` with 20 methods.

Good: `IReader<T>` and `IWriter<T>`.

### D: Dependency Inversion Principle

High-level code depends on abstractions, not on concrete classes.
Use dependency injection to supply the concrete class.

```csharp
builder.Services.AddScoped<IInvoiceRepository, SqlInvoiceRepository>();

public sealed class InvoiceService(IInvoiceRepository repo) { }
```

### Review checklist

1. Each class has one reason to change.
2. New behavior uses a new class, not an edit to a tested class.
3. Derived classes do not break the base contract.
4. Interfaces are small.
5. Constructors receive interfaces, not concrete classes.

