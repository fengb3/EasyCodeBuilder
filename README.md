# Easy Code Builder

[![NuGet Version](https://img.shields.io/nuget/v/Fengb3.EasyCodeBuilder)](https://www.nuget.org/packages/Fengb3.EasyCodeBuilder/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
![CI](https://github.com/fengb3/EasyCodeBuilder/workflows/🔄%20Continuous%20Integration/badge.svg)
![NuGet](https://github.com/fengb3/EasyCodeBuilder/workflows/🚀%20NuGet%20Package%20CI/CD/badge.svg)

A powerful and flexible library for dynamic C# code generation using a configuration-based API.

## ✨ Features

- **⚙️ Configuration-Based API**: Use option objects to configure code structures
- **🏗️ Type-Safe Builder**: Strongly typed options for C# code generation
- **🔧 Flexible Configuration**: Declarative approach with extension methods
- **📚 Rich Code Constructs**: Namespaces, classes, methods, properties, control structures, and more
- **⚡ High Performance**: Optimized string building with efficient rendering
- **🛡️ Type Safety**: Compile-time safety with strongly typed options
- **📖 XML Documentation**: Complete IntelliSense support

## 🚀 Quick Start

### Installation

```bash
dotnet add package Fengb3.EasyCodeBuilder
```

### Basic Usage

<div style="display: flex; gap: 20px;">
<div style="flex: 1;">

**API Calling**:
```csharp
using Fengb3.EasyCodeBuilder.Csharp;
using static Fengb3.EasyCodeBuilder.Csharp.Code;

var code = Create()
    .Using("System")
    .Namespace(ns => {
        ns.Name = "MyProject";
        ns.Public.Class(cls => {
            cls.WithName("Person");
            cls.Public.AutoProperty(p => p
                .WithType("string")
                .WithName("Name")
            );
            cls.Public.AutoProperty(p => p
                .WithType("int")
                .WithName("Age")
            );
        });
    })
    .Build();
```

</div>
<div style="flex: 1;">

**Generated Code**:
```csharp
using System;

namespace MyProject
{
  public class Person
  {
    public string Name { get; set; }
    public int Age { get; set; }
  }
}
```

</div>
</div>

## 📚 Documentation

For detailed documentation and examples, see this README and the test project examples in the repository.

## 🏗️ Architecture

EasyCodeBuilder uses a configuration-based approach with option objects:

| Component | Description |
|-----------|-------------|
| **`CodeOption`** | Base class for all code options |
| **`Code.Create()`** | Entry point for creating code |
| **`NamespaceOption`** | Configure namespaces |
| **`TypeOption`** | Configure classes, structs, interfaces |
| **`MethodOption`** | Configure methods |
| **`AutoPropertyOption`** | Configure auto-properties |
| **`IfOption/ElseIfOption/ElseOption`** | Configure conditional statements |
| **`ForOption/WhileOption/ForeachOption`** | Configure loops |
| **`SwitchOption`** | Configure switch statements |

## 📊 Examples

### Generate a Class with Methods

<div style="display: flex; gap: 20px;">
<div style="flex: 1;">

**API Calling**:
```csharp
using static Fengb3.EasyCodeBuilder.Csharp.Code;

var code = Create()
    .Using("System")
    .Namespace(ns => {
        ns.Name = "MyApp";
        ns.Public.Class(cls => {
            cls.WithName("Calculator");
            cls.Public.Method(method => {
                method.WithName("Add")
                      .WithReturnType("int")
                      .WithParameters("int a", "int b")
                      .AppendLine("return a + b;");
            });
        });
    })
    .Build();
```

</div>
<div style="flex: 1;">

**Generated Code**:
```csharp
using System;

namespace MyApp
{
  public class Calculator
  {
    public int Add(int a, int b)
    {
      return a + b;
    }
  }
}
```

</div>
</div>

### Using Keyword Configurator

The new `KeywordOptionConfigurator` API provides a fluent way to specify access modifiers and other keywords. Note: You need to import `Fengb3.EasyCodeBuilder.Csharp.OptionConfigurations` to use these extension methods.

<div style="display: flex; gap: 20px;">
<div style="flex: 1;">

**API Calling**:
```csharp
using Fengb3.EasyCodeBuilder.Csharp;
using Fengb3.EasyCodeBuilder.Csharp.OptionConfigurations;

var @namespace = new NamespaceOption()
    .WithName("MyNamespace")
    .Public.Class(cls => {
        cls.WithName("MyClass");
    });

var code = @namespace.Build();
```

</div>
<div style="flex: 1;">

**Generated Code**:
```csharp
namespace MyNamespace
{
  public class MyClass
  {
  }
}
```

</div>
</div>

You can also use the keyword configurator with auto-properties:

<div style="display: flex; gap: 20px;">
<div style="flex: 1;">

**API Calling**:
```csharp
using Fengb3.EasyCodeBuilder.Csharp;
using static Fengb3.EasyCodeBuilder.Csharp.Code;

var @class = Create()
    .Class(cls => cls
        .WithName("MyClass")
        .Public.AutoProperty(prop => prop
            .WithName("MyProperty")
            .WithType(typeof(int).FullName ?? "int")
        )
    );

var classCode = @class.Build();
```

</div>
<div style="flex: 1;">

**Generated Code**:
```csharp
class MyClass
{
  public System.Int32 MyProperty { get; set; }
}
```

</div>
</div>

### Using Constructors

<div style="display: flex; gap: 20px;">
<div style="flex: 1;">

**API Calling**:
```csharp
using Fengb3.EasyCodeBuilder.Csharp;
using Fengb3.EasyCodeBuilder.Csharp.OptionConfigurations;

// Create a public class using KeywordConfigurator approach
var classOption = new TypeOption()
    .WithTypeKind(TypeOption.Type.Class)
    .WithName("Person")
    .WithKeyword("public");  // TypeOption's public keyword

// Add constructor (note: Constructor doesn't support KeywordConfigurator yet)
classOption.Constructor(ctor => {
    ctor.WithKeyword("public")
        .WithParameter("string name")
        .WithParameter("int age")
        .AppendLine("Name = name;")
        .AppendLine("Age = age;");
});

// Use KeywordConfigurator for properties
classOption.Public.AutoProperty(p => p
    .WithType("string")
    .WithName("Name"));

classOption.Public.AutoProperty(p => p
    .WithType("int")
    .WithName("Age"));

var code = classOption.Build();
```

</div>
<div style="flex: 1;">

**Generated Code**:
```csharp
public class Person
{
  public Person(string name, int age)
  {
    Name = name;
    Age = age;
  }
  public string Name { get; set; }
  public int Age { get; set; }
}
```

</div>
</div>

### Control Structures - For Loop

<div style="display: flex; gap: 20px;">
<div style="flex: 1;">

**API Calling**:
```csharp
using Fengb3.EasyCodeBuilder.Csharp;
using Fengb3.EasyCodeBuilder.Csharp.OptionConfigurations;

// Create a method using KeywordConfigurator for public access
var classOption = new TypeOption()
    .WithTypeKind(TypeOption.Type.Class)
    .WithName("NumberPrinter");

classOption.Public.Method(method => {
    method.WithName("PrintNumbers")
          .WithReturnType("void")
          .For(@for => {
              @for.WithInitializer("int i = 0")
                  .WithCondition("i < 10")
                  .WithIterator("i++")
                  .AppendLine("Console.WriteLine(i);");
          });
});

var code = classOption.Build();
```

</div>
<div style="flex: 1;">

**Generated Code**:
```csharp
class NumberPrinter
{
  public void PrintNumbers()
  {
    for (int i = 0; i < 10; i++)
    {
      Console.WriteLine(i);
    }
  }
}
```

</div>
</div>

### Control Structures - Switch Statement

<div style="display: flex; gap: 20px;">
<div style="flex: 1;">

**API Calling**:
```csharp
using Fengb3.EasyCodeBuilder.Csharp;
using Fengb3.EasyCodeBuilder.Csharp.OptionConfigurations;

// Create a class with a public method using KeywordConfigurator
var classOption = new TypeOption()
    .WithTypeKind(TypeOption.Type.Class)
    .WithName("DayHelper");

classOption.Public.Method(method => {
    method.WithName("GetDayName")
          .WithReturnType("string")
          .WithParameters("int day");  // WithParameters for methods
    
    method.Switch(@switch => {
        @switch.Expression = "day";
        @switch.Case(@case => {
            @case.Value = "1";
            @case.AppendLine("return \"Monday\";");
        });
        @switch.Case(@case => {
            @case.Value = "2";
            @case.AppendLine("return \"Tuesday\";");
        });
        @switch.Default(@default => 
            @default.AppendLine("return \"Unknown\";")
        );
    });
});

var code = classOption.Build();
```

</div>
<div style="flex: 1;">

**Generated Code**:
```csharp
class DayHelper
{
  public string GetDayName(int day)
  {
    switch (day)
    {
      case 1:
      {
        return "Monday";
      }
      case 2:
      {
        return "Tuesday";
      }
      default:
      {
        return "Unknown";
      }
    }
  }
}
```

</div>
</div>

### Expression-first control flow

Pass the expression before the callback to keep each condition next to its body.
The original configuration callbacks still work and can be mixed with these overloads.

```csharp
using Fengb3.EasyCodeBuilder.Csharp;

var code = Code.Create()
    .Switch("format", s => s
        .Case("\"json\"", c => c.AppendLine("WriteJson();", "return;"))
        .Case("string text when text.Length > 0", c => c.AppendLine("Write(text);", "return;"))
        .Default(d => d.AppendLine("throw new ArgumentException();")))
    .Build();
```

`Case` writes C# source verbatim. Include quotes and escapes for string literals
and supply any `break`, `return` or `throw` yourself. The same style works with
`If`, `ElseIf`, `While` and `Foreach`. For a loop, use either
`Foreach("var item in items", body => ...)` or `Foreach("var", "item", "items", body => ...)`.

### Custom blocks and render fragments

Use `Block` on any code option for a header such as `await foreach` or `lock`.
You can also pass a complete method signature, as in `type.Block("public void Run()", body => ...)`.
The configuration callback runs once when you add the block. Each `Build()`
then runs the registered `Render` fragments in order on the current builder,
using its indentation and delimiters.

```csharp
using Fengb3.EasyCodeBuilder;
using Fengb3.EasyCodeBuilder.Csharp;

static void EmitItem(CodeBuilder cb) => cb.AppendLine("await writer.WriteAsync(item);");

var body = Code.Create().Block("await foreach (var item in stream)", loop =>
{
    loop.If("item is null", skip => skip.AppendLine("continue;"));
    loop.Render(EmitItem);
    loop.AppendLine("await writer.FlushAsync();");
});

var code = body.Build();
```

### Writing directly to a CodeBuilder

Use `using (cb.Block(...))` to share a builder across helpers. Leaving the scope
restores indentation and writes the closing delimiter and optional suffix,
even on an early return or exception. Use `cb.CodeBlock(...)` when a callback
already provides the body. Use `cb.Indent` for indentation alone.

```csharp
using Fengb3.EasyCodeBuilder;

var cb = new CodeBuilder(' ', 2, "\n{", "}");
using (cb.Block("switch (format)"))
{
    cb.CodeBlock(body => body.AppendLine("return WriteJson();"), prefix: "case \"json\":");
    cb.AppendLine("default:");
    using (cb.Indent)
    {
        cb.AppendLine("return WriteText();");
    }
}
var code = cb.ToString();
```

## 🎯 Key Concepts

### Option-Based Configuration

To generate code from options, follow these steps.

1. **Create option objects** - Each code construct has a corresponding option class
2. **Configure properties** - Use `With*` methods or set properties directly
3. **Add children** - Nest options within options to build complex structures
4. **Build the code** - Call `.Build()` to generate the final code string

### Extension Methods

The library provides fluent extension methods for common operations:

- **`WithName()`**, **`WithKeyword()`**, **`WithType()`** - Configure basic properties
- **`Public`**, **`Private`**, **`Internal`**, **`Static`** - Keyword configurator properties for fluent keyword specification
- **`KeywordConfigurator`** - Access the keyword configurator for advanced chaining with `Parent` property
- **`Using()`** - Add using statements
- **`Namespace()`**, **`Class()`**, **`Method()`** - Add structural elements
- **`AutoProperty()`**, **`Constructor()`** - Add members
- **`For()`**, **`While()`**, **`If()`**, **`Switch()`** - Add control flow
- **`AppendLine()`** - Add raw code lines

### Building Code

There are two main ways to build code:

1. **Direct building from options**:
   ```csharp
   var option = new TypeOption().WithName("MyClass");
   var code = option.Build();
   ```

2. **Using the Code.Create() entry point**:
   ```csharp
   var code = Code.Create()
       .Using("System")
       .Namespace(ns => { ... })
       .Build();
   ```

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🔗 Links

- **NuGet Package**: [Fengb3.EasyCodeBuilder](https://www.nuget.org/packages/Fengb3.EasyCodeBuilder/)
- **GitHub Repository**: [https://github.com/fengb3/EasyCodeBuilder](https://github.com/fengb3/EasyCodeBuilder)
- **Issues**: [Report a bug or request a feature](https://github.com/fengb3/EasyCodeBuilder/issues)

---

**Made with ❤️ by Bohan Feng**
