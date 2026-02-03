# C# Clean Architecture Example

A console application demonstrating Clean Architecture principles with Dependency Injection in C#.

## Table of Contents
- [Overview](#overview)
- [Project Structure](#project-structure)
- [Clean Architecture Layers](#clean-architecture-layers)
- [Dependency Injection](#dependency-injection)
- [Running the Project](#running-the-project)
- [Key Concepts](#key-concepts)
- [SOLID Principles Applied](#solid-principles-applied)

---

## Overview

This project demonstrates a clean architecture implementation with:
- Proper layer separation (Domain, Application, Infrastructure)
- Dependency Injection using Microsoft.Extensions.Hosting
- Constructor injection for dependencies
- Interface-based programming
- SOLID principles

---

## Project Structure

```
csharp/
├── Domain/
│   └── Entities/
│       └── Person.cs                    # Pure business entity
│
├── Application/
│   ├── Interfaces/                      # To be created
│   │   ├── IPersonTask.cs              # Currently in model/
│   │   └── IWeekendTask.cs             # Currently in model/
│   └── Services/
│       └── PersonService.cs             # Application service with business logic
│
├── Infrastructure/
│   └── Services/
│       └── PersonTask.cs                # Console I/O implementation
│
├── model/person/                        # Legacy location (to be refactored)
│   ├── Person.cs
│   ├── IPersonTask.cs
│   └── IWeekendTask.cs
│
├── Program.cs                           # Entry point with DI setup
├── csharp.csproj                        # Project file
└── README.md                            # This file
```

---

## Clean Architecture Layers

### 1. Domain Layer
**Location:** `model/person/Person.cs`

Pure business entities with no dependencies on external frameworks.

```csharp
public class Person
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}
```

**Characteristics:**
- No external dependencies
- Contains core business entities
- Independent of frameworks and UI

---

### 2. Application Layer
**Location:** `Application/Services/`

Contains business logic, use cases, and interfaces.

**PersonService.cs** - Application service that orchestrates business operations:

```csharp
public class PersonService
{
    private readonly IPersonTask _personTask;
    private readonly IWeekendTask _weekendTask;

    // Constructor injection
    public PersonService(IPersonTask personTask, IWeekendTask weekendTask)
    {
        _personTask = personTask;
        _weekendTask = weekendTask;
    }

    public void SayMyName(Person person) => _personTask.SayMyName(person);
    public void Sleep() => _weekendTask.Sleep();
}
```

**Characteristics:**
- Depends only on Domain layer
- Defines interfaces for infrastructure
- Contains business logic orchestration
- Framework-independent

---

### 3. Infrastructure Layer
**Location:** `Infrastructure/Services/`

Implements external concerns (Console I/O, Database, APIs, etc.).

**PersonTask.cs** - Console output implementation:

```csharp
public class PersonTask : IPersonTask, IWeekendTask
{
    public void Sleep()
    {
        Console.WriteLine("Zzzzzzzzzzzzzzz");  // Console I/O
    }

    public void Speak() { /* Implementation */ }
    public void Walk() { /* Implementation */ }
}
```

**Characteristics:**
- Implements interfaces from Application layer
- Handles external concerns (I/O, Database, APIs)
- Can be swapped without changing business logic

---

## Dependency Injection

### Setup in Program.cs

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// Register services with AddScoped
builder.Services.AddScoped<IPersonTask, PersonTask>();
builder.Services.AddScoped<IWeekendTask, PersonTask>();
builder.Services.AddScoped<PersonService>();

var host = builder.Build();

// Create scope and resolve services
using (var scope = host.Services.CreateScope())
{
    var personService = scope.ServiceProvider.GetRequiredService<PersonService>();
    var person = new Person("Huy", "Thai");

    personService.SayMyName(person);
    personService.Sleep();
}
```

### Service Lifetimes

| Lifetime | Usage | When Created |
|----------|-------|--------------|
| **Scoped** | `AddScoped<T>()` | Once per scope |
| **Transient** | `AddTransient<T>()` | Every request |
| **Singleton** | `AddSingleton<T>()` | Once per application |

---

## Running the Project

### Prerequisites
- .NET 9.0 SDK
- Microsoft.Extensions.Hosting package (already installed)

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

### Expected Output
```
My name is Huy Thai
Zzzzzzzzzzzzzzz
```

---

## Key Concepts

### 1. Dependency Inversion Principle
Application layer defines interfaces, Infrastructure implements them.

```
Application (IPersonTask) ← Infrastructure (PersonTask)
```

### 2. Constructor Injection
Dependencies are injected via constructor (not properties).

**Benefits:**
- Immutable dependencies (readonly fields)
- Fail-fast (null checks at construction)
- Clear what service needs to function
- Easy to test (mock interfaces)

### 3. Interface Segregation
Separate interfaces for different concerns:
- `IPersonTask` - Daily tasks
- `IWeekendTask` - Weekend-specific tasks

### 4. Dependency Flow
```
Program.cs (Entry Point)
    ↓
DI Container
    ↓
PersonService (Application)
    ↓
IPersonTask, IWeekendTask (Abstractions)
    ↓
PersonTask (Infrastructure)
```

---

## SOLID Principles Applied

### S - Single Responsibility Principle
- `Person` - Represents person entity only
- `PersonService` - Orchestrates person-related operations
- `PersonTask` - Handles console output

### O - Open/Closed Principle
- Can add new implementations without changing existing code
- Example: Create `FilePersonTask` without modifying `PersonService`

### L - Liskov Substitution Principle
- Any `IPersonTask` implementation can replace another
- `IWeekendTask` extends `IPersonTask` properly

### I - Interface Segregation Principle
- Separate interfaces for different concerns
- Clients depend only on what they need

### D - Dependency Inversion Principle
- High-level modules (Application) don't depend on low-level modules (Infrastructure)
- Both depend on abstractions (interfaces)

---

## Testing Strategy

### Unit Testing PersonService

```csharp
public class PersonServiceTests
{
    [Fact]
    public void SayMyName_CallsPersonTask()
    {
        // Arrange
        var mockPersonTask = new Mock<IPersonTask>();
        var mockWeekendTask = new Mock<IWeekendTask>();
        var service = new PersonService(mockPersonTask.Object, mockWeekendTask.Object);
        var person = new Person("Test", "User");

        // Act
        service.SayMyName(person);

        // Assert
        mockPersonTask.Verify(x => x.SayMyName(person), Times.Once);
    }
}
```

---

## Future Improvements

### 1. Reorganize Folder Structure
Move interfaces to proper locations:
```
model/person/IPersonTask.cs → Application/Interfaces/IPersonTask.cs
model/person/IWeekendTask.cs → Application/Interfaces/IWeekendTask.cs
```

### 2. Split into Multiple Projects
```
Solution: CleanArchitectureSample.sln
├── Domain.csproj
├── Application.csproj
├── Infrastructure.csproj
└── Console.csproj (entry point)
```

### 3. Add Repository Pattern
```csharp
public interface IPersonRepository
{
    Person GetById(int id);
    void Save(Person person);
}
```

### 4. Implement Use Cases
```csharp
public class CreatePersonUseCase
{
    public Person Execute(string firstName, string lastName) { }
}
```

### 5. Add Unit Tests
- Test `PersonService` with mocked dependencies
- Test `PersonTask` console output

---

## Resources

- [Clean Architecture by Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Microsoft Dependency Injection](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)

---

## License

This is a sample project for learning purposes.
