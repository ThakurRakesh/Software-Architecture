# Object-Oriented Programming: Software-Architecture

This file uses code from branch `Feature/Visitor` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 4. Languages: .cs (4).

## Summary

| Item | Found | Main file |
|------|-------|-----------|
| Abstraction (interfaces) | 2 | `Visitor/clsVisitor.cs` |
| Inheritance (base classes) | 1 | `WindowsVisitor/Form1.cs` |

## Found in this repository

### Abstraction (interfaces)

Found **2** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `Visitor/clsVisitor.cs` | 7 | `IVisitor` | `Run` |

**Example from this repo**

```csharp
namespace Visitor
{
    public interface IVisitor
    {
         void visit(clsCustomer obj);
         void visit(clsAddress obj);
         void visit(clsPhone obj);
```

**When:** Use an interface for each service that has more than one implementation, or that you must fake in tests.

**Why:** Callers depend on what a service does, not how.

**How:**

1. Define the interface with the minimum members.
2. Implement it in a class.
3. Register it in dependency injection.

**Use case in this repo:** `IVisitor.Run` in `Visitor/clsVisitor.cs` uses this. Other classes use this interface, not the concrete class.

**Test example**

```csharp
[Fact]
public void Run_FakeDependency_IsUsed()
{
    // Arrange: create IVisitor with test data. Adapt the arguments.
    var sut = new IVisitor(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the fake implementation is called.
    Assert.NotNull(result);
}
```

**Impact:** Easy tests and swaps.

| Pros | Cons |
|------|------|
| Testable | One more file |
| Loose coupling | Can be over-used |

### Inheritance (base classes)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `WindowsVisitor/Form1.cs` | 11 | `Form1` | `Run` |

**Example from this repo**

```csharp
using Visitor;
namespace WindowsVisitor
{
    public partial class Form1 : Form
    {
        public clsCustomer objCustomer;
        public Form1()
        {
```

**When:** Use it only for a true 'is a' relation.

**Why:** Shared code lives in the base class.

**How:**

1. Keep the hierarchy to two levels or less.
2. Mark the class `sealed` if no class inherits from it.
3. Prefer composition when you are not sure.

**Use case in this repo:** `Form1.Run` in `WindowsVisitor/Form1.cs` uses this. The class reuses its base class behavior.

**Test example**

```csharp
[Fact]
public void Run_BaseBehavior_Works()
{
    // Arrange: create Form1 with test data. Adapt the arguments.
    var sut = new Form1(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the inherited behavior gives the expected result.
    Assert.NotNull(result);
}
```

**Impact:** Less repeated code. Tighter coupling.

| Pros | Cons |
|------|------|
| Code reuse | Fragile base class |
|  | Hard to change |

## Not used yet in this repository

| Item | Consider it when |
|------|------------------|
| Encapsulation (private fields) | Use it for each field that holds state. |
| Polymorphism (override) | Use it when each type must do a step its own way. |
| Abstract classes | Use it when derived classes share code and must fill in some steps. |
| Sealed classes | Use it for each class that is not designed for inheritance. |
| Records (immutable data) | Use a record for data that does not change. |
| Composition (constructor dependencies) | Use it to build a class from smaller services. |
| Classes (JavaScript/TypeScript) | Use classes for objects with state and behavior. |

---

## Reference (general rules)

The rules below apply to all repositories.


This file gives the four OOP principles and how to use them in this code.

### 1. Encapsulation

Encapsulation keeps data and the methods that change it in one class.
Other code changes the data only through these methods.

1. Make fields `private`.
2. Give public access only through methods or properties.
3. Validate the value in the method that changes it.

```csharp
public sealed class Wallet
{
    private decimal _balance;

    public decimal Balance => _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _balance += amount;
    }
}
```

### 2. Abstraction

Abstraction shows what an object does. It hides how the object does it.

1. Define an interface for each external service.
2. Let the caller use the interface, not the concrete class.

```csharp
public interface IFileStore
{
    Task SaveAsync(string path, Stream data, CancellationToken ct);
}
```

### 3. Inheritance

Inheritance lets a class use the members of a base class.

1. Use inheritance only for a true "is a" relation.
2. Keep the hierarchy short. Use a maximum of two levels.
3. Use composition when you are not sure.
4. Mark a class `sealed` if no class must inherit from it.

### 4. Polymorphism

Polymorphism lets one call do different things for different types.

```csharp
public abstract class Shape { public abstract double Area(); }
public sealed class Circle(double r) : Shape { public override double Area() => Math.PI * r * r; }
public sealed class Square(double s) : Shape { public override double Area() => s * s; }
```

### Composition over inheritance

Composition puts one object inside another object.
It is easier to change and to test than inheritance.

```csharp
public sealed class ReportService(IFileStore store, IPdfWriter writer) { }
```

### Checklist

1. Each class has one clear responsibility.
2. Fields are private.
3. Callers use interfaces.
4. The inheritance hierarchy has a maximum of two levels.

