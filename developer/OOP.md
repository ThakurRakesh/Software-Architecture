# Object-Oriented Programming: Software-Architecture

This file uses code from branch `Feature/Interpeter` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 4. Languages: .cs (4).

## Summary

| Item | Found | Main file |
|------|-------|-----------|
| Inheritance (base classes) | 1 | `WindowsInterpreterClient/Form1.cs` |
| Polymorphism (override) | 4 | `WindowsInterpreterClient/clsExpression.cs` |
| Abstract classes | 1 | `WindowsInterpreterClient/clsExpression.cs` |

## Found in this repository

### Inheritance (base classes)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `WindowsInterpreterClient/Form1.cs` | 11 | `Form1` | `Run` |

**Example from this repo**

```csharp
using System.Collections;
namespace WindowsInterpreterClient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
```

**When:** Use it only for a true 'is a' relation.

**Why:** Shared code lives in the base class.

**How:**

1. Keep the hierarchy to two levels or less.
2. Mark the class `sealed` if no class inherits from it.
3. Prefer composition when you are not sure.

**Use case in this repo:** `Form1.Run` in `WindowsInterpreterClient/Form1.cs` uses this. The class reuses its base class behavior.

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

### Polymorphism (override)

Found **4** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `WindowsInterpreterClient/clsExpression.cs` | 13 | `clsYearExpression` | `Evaluate` |

**Example from this repo**

```csharp
}
public class clsYearExpression : clsAbstractExpression
{
    public override void Evaluate(clsContext objContext)
    {
        string strTemp = objContext.strExpression;
        objContext.strExpression = strTemp.Replace("YYYY", DateTime.Now.Year.ToString());
    }
```

**When:** Use it when each type must do a step its own way.

**Why:** One call works for all derived types.

**How:**

1. Declare `virtual` or `abstract` in the base.
2. Use `override` in the derived class.
3. Call the base only if you need its logic.

**Use case in this repo:** `clsYearExpression.Evaluate` in `WindowsInterpreterClient/clsExpression.cs` uses this. The class changes base behavior.

**Test example**

```csharp
[Fact]
public void Evaluate_Override_ReturnsDerivedResult()
{
    // Arrange: create clsYearExpression with test data. Adapt the arguments.
    var sut = new clsYearExpression(/* test dependencies */);

    // Act
    var result = sut.Evaluate(/* input */);

    // Assert: the derived class result is returned.
    Assert.NotNull(result);
}
```

**Impact:** Removes `if/switch` on type.

| Pros | Cons |
|------|------|
| Extensible | Harder to follow the flow |

### Abstract classes

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `WindowsInterpreterClient/clsExpression.cs` | 7 | `clsAbstractExpression` | `Run` |

**Example from this repo**

```csharp
using System.Collections;
namespace WindowsInterpreterClient
{
    public abstract class clsAbstractExpression
    {
        public abstract void Evaluate(clsContext objContext);
    }
    public class clsYearExpression : clsAbstractExpression
```

**When:** Use it when derived classes share code and must fill in some steps.

**Why:** It forces derived classes to implement key steps.

**How:**

1. Put shared code in the abstract class.
2. Mark required steps `abstract`.

**Use case in this repo:** `clsAbstractExpression.Run` in `WindowsInterpreterClient/clsExpression.cs` uses this. Derived classes complete this template.

**Test example**

```csharp
[Fact]
public void Run_DerivedClass_ImplementsSteps()
{
    // Arrange: create clsAbstractExpression with test data. Adapt the arguments.
    var sut = new clsAbstractExpression(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: each abstract step is implemented.
    Assert.NotNull(result);
}
```

**Impact:** Consistent behavior.

| Pros | Cons |
|------|------|
| Shared code + contract | Single inheritance only |

## Not used yet in this repository

| Item | Consider it when |
|------|------------------|
| Encapsulation (private fields) | Use it for each field that holds state. |
| Abstraction (interfaces) | Use an interface for each service that has more than one implementation, or that you must fake in tests. |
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

