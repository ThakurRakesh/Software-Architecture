# Coding Standards: Software-Architecture

This file uses code from branch `Feature/Observer` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 3. Languages: .cs (3).

## Project settings

Projects with nullable reference types on: 0 of 2.

## Findings in this repository

| Check | Count | Example file |
|-------|-------|--------------|
| async void methods | 0 | - |
| Blocking on tasks (.Result / .Wait()) | 0 | - |
| Empty catch blocks | 0 | - |
| Catch all exceptions | 0 | - |
| TODO / FIXME / HACK comments | 0 | - |
| Console.WriteLine in app code | 4 | `ConsoleObServer/Program.cs` |
| Private fields without _ prefix | 1 | `Observers/clsObservable.cs` |
| var (JavaScript) | 0 | - |

**Largest files**

| File | Lines |
|------|-------|
| `ConsoleObServer/Program.cs` | 41 |
| `Observers/ClsObServer.cs` | 33 |
| `Observers/clsObservable.cs` | 28 |

### Console.WriteLine in app code

Found 4 time(s).

| File | Line | Method |
|------|------|--------|
| `ConsoleObServer/Program.cs` | 28 | `Main` |
| `Observers/ClsObServer.cs` | 15 | `Notify` |

**Example from this repo**

```csharp
objNotifier.addNotification(objEventNotification);

// create a error by entering length more than 10 characters
Console.WriteLine("Enter Customer Code");
strCustomerCode = Console.ReadLine();

// if the length is more than 10 characters notify all subjects/subscribers
if (strCustomerCode.Length > 10)
```

**Rule:** Use `ILogger`.

**Why:** Console output is lost in apps and services.

**How to fix:** Inject `ILogger<T>` and log with levels.

**Test example**

```csharp
[Fact]
public void Main_DoesNotThrow()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = Program.Main(/* input */);

    // Assert: the method completes without an unhandled exception.
    Assert.NotNull(result);
}
```

**Impact:** Fewer crashes and clearer code.

| Pros of the fix | Cons of the fix |
|------|------|
| Safer, consistent code | Small refactor effort |

### Private fields without _ prefix

Found 1 time(s).

| File | Line | Method |
|------|------|--------|
| `Observers/clsObservable.cs` | 9 | `Run` |

**Example from this repo**

```csharp
{
    public class clsNotifier
    {
        private ArrayList objNotifications = new ArrayList();
        
        public void addNotification(INotification obj)
        {
            objNotifications.Add(obj);
```

**Rule:** Name private fields `_camelCase`.

**Why:** One naming style makes code easy to read.

**How to fix:** Rename with your IDE refactor tool.

**Test example**

```csharp
[Fact]
public void Run_DoesNotThrow()
{
    // Arrange: create clsNotifier with test data. Adapt the arguments.
    var sut = new clsNotifier(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the method completes without an unhandled exception.
    Assert.NotNull(result);
}
```

**Impact:** Fewer crashes and clearer code.

| Pros of the fix | Cons of the fix |
|------|------|
| Safer, consistent code | Small refactor effort |

---

## Reference (general rules)

The rules below apply to all repositories.


These rules apply to all code in this repository.
C# rules come first. JavaScript and TypeScript rules follow.

### General rules

1. Keep the code simple. Do not write 1000 lines when 100 lines do the task.
2. Write one responsibility in one class.
3. Keep a method short. Try to keep it below 30 lines.
4. Give each name a clear meaning. Do not use abbreviations.
5. Do not repeat code. Move shared code into one method.
6. Use the standard library before you write new code.
7. Use in-house or free code before paid or restricted packages.

### C# naming

| Item | Style | Example |
|------|-------|---------|
| Class, record, struct | PascalCase | `InvoiceService` |
| Interface | `I` + PascalCase | `IInvoiceRepository` |
| Method | PascalCase verb | `CalculateTotal()` |
| Async method | ends with `Async` | `SaveAsync()` |
| Property | PascalCase | `CreatedOn` |
| Local variable, parameter | camelCase | `invoiceId` |
| Private field | `_` + camelCase | `_logger` |
| Constant | PascalCase | `MaxRetryCount` |

### C# rules

1. Turn on nullable reference types (`<Nullable>enable</Nullable>`).
2. Use `async` and `await` for all I/O. Do not use `.Result` or `.Wait()`.
3. Pass a `CancellationToken` to each async method that can take a long time.
4. Use dependency injection. Do not use `new` for services.
5. Use `record` for data that does not change.
6. Use `using` or `await using` for each `IDisposable` object.
7. Catch only the exceptions that you can handle.
8. Log each exception with structured logging. Do not log secrets.
9. Validate all input at the boundary (API, UI, file).
10. Write XML doc comments on public types and methods.

### Error handling

1. Do not let the app crash. Add a global exception handler.
2. Show a clear message to the user when an error occurs.
3. Return `ProblemDetails` from APIs for errors.
4. Use the Result pattern for expected failures. Use exceptions for unexpected failures.

### JavaScript and TypeScript

1. Use TypeScript with `strict` mode when possible.
2. Use `const` by default. Use `let` only when the value changes.
3. Do not use `var`.
4. Use `async` and `await`. Do not chain long `.then()` calls.
5. Use camelCase for variables and functions. Use PascalCase for components and classes.

### UI rules

1. Make each screen fit phones, tablets, desktops, and screens up to 8K.
2. Give each screen a Back button and a Home button.
3. Make the phone Back button go to the previous screen. It must not close the app.
4. Do not close a screen automatically.
5. Show the hand cursor on each clickable item.
6. Show a loader while a process runs. Remove the loader when the process stops.

### Tests

1. Write unit tests for business logic.
2. Write tests that start the app and check that it does not crash.
3. Name a test `Method_Condition_Result`. Example: `Save_EmptyName_ReturnsError`.
4. Use the Arrange, Act, Assert layout.

