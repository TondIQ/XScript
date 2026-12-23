# XScript

**XScript** (`.xs`) is a modern, strongly-typed compiled programming language with C-style `{/}` syntax, built around a unified type system where functions and loops are first-class data types, and applications compile into universal `.xsa` executables.

---

## Core Philosophy & Syntax

XScript follows a strict, clean **C-style (`{/}`)** syntax (`{ }`, `//`, `/* */`, `++`, `--`) with C#-like type declarations (`Type name = value;`). There are no `let`, `var`, `fn`, or `while` keywords—everything in the language is declared as a data type.

### 1. Data Types & Read-Only (`RO`) Modifier
* **Primitive Types:** `Int`, `Float`, `String`, `Bool`
* **Executable Types:** `Function`, `Loop`
* **Immutability (`RO`):** Prefixing a primitive type with `RO` (Read-Only) locks its value at compile time. Note: `RO` cannot be applied to `Function` or `Loop`.

```csharp
// Standard variables
Int count = 10;
Float speed = 2.5;
String greeting = "Hello, XScript!";
Bool isRunning = true;

// Read-Only constants
RO Int MAX_PLAYERS = 100;
RO String VERSION = "0.1.0";
```

---

### 2. `Function` as a Data Type
Functions are declared using the `Function` data type. Parameters and return values are defined declaratively inside the function body via the built-in `xs` API using `this`.

```csharp
Function power_of_two = {
    xs.functions.parameter.create(this, Float A);
    xs.functions.returns.create(this, Float C);

    C = A * A;
};

Function main = {
    Float result = power_of_two(5.0);
    log(result);
};
```

---

### 3. `Loop` as a Data Type
Loops are declared using the `Loop` data type and stored by name. Unlike traditional loops that run automatically, an XScript `Loop` only executes when explicitly invoked by its identifier (just like a `Function`). Their termination condition is bound by reference to a `Bool` variable via `xs.loops.stop.set()`.

```csharp
Bool finished = false;
Int counter = 0;

Loop create_all = {
    xs.loops.stop.set(this, finished); // Stops when 'finished' becomes true

    counter++;
    log(counter);

    if (counter >= 10) {
        finished = true;
    }
};

create_all(); // Starts executing when called by name
```

### 4. `Class` as a Data Type
Classes are also declared as first-class data types using the `Class` keyword and assigned to an identifier. Properties, methods (`Function`), and loops (`Loop`) are defined inside its block scope.

```csharp
Class Player = {
    String name = "Hero";
    Int health = 100;

    Function take_damage = {
        xs.functions.parameter.create(this, Int amount);
        health = health - amount;
    };
};
```
### 5. `List` as a Data Type (with Index `-1` Type Metadata)
Lists are declared using the `List` data type. Unlike standard arrays, an XScript `List` reserves index `-1` as metadata storing the data type of its elements, while actual items are zero-indexed starting at `0`.

```csharp
List scores; // Declaration without initial assignment
scores[-1] = Int; // Sets element data type at index -1

scores[0] = 10;
scores[1] = 20;

log(scores[0]);  // Outputs: 10
log(scores[-1]); // Outputs: Int
```

## Universal Application Format (`.xsa`)

XScript compiles programs into the **`.xsa` (XScript Application)** format—a single polyglot executable file capable of running natively across **Windows, Linux, and macOS** without external dependencies.

### How `.xsa` Works
* **Cross-Platform Polyglot Header (`:;`):** Starts with a `:;` shell header executed by Linux and macOS, while Windows skips straight to the embedded PE (`.exe`) stub.
* **Lightweight Native Runtime:** Bundles compact Windows (`.exe`) and Unix (`.sh` / ELF / Mach-O) runtime stubs (a few megabytes) with FFI bindings to native Win32 and POSIX APIs.
* **Pure `.xs` Standard Library:** Standard libraries are written directly in XScript on top of the thin OS API layer.
* **64-Bit Scalability (Multi-TB Support):** Uses 64-bit offsets (`uint64_t`), memory-mapped file loading (`mmap`), and an end-of-file Table of Contents (`XSA_END`), allowing `.xsa` packages to scale from a few megabytes up to **tens of terabytes** of bundled code and assets without high RAM usage.

### Binary Layout
```text
[0x00]         :; # Unix (Linux/macOS) shell bootstrapper
[OFFSET_EXE]   Windows PE (.exe) XScript Runtime
[OFFSET_SH]    Linux / macOS XScript Runtime
[OFFSET_CODE]  Compiled XScript bytecode & bundled assets (up to multi-TB)
[FOOTER]       64-bit Table of Contents + "XSA_END" magic marker
```

---

## Roadmap
- [x] Language design & `{ / }` syntax specification (`RO`, `Function`, `Loop`, `Class`, `List`)
- [x] Lexer (Tokenizer) implementation in C#
- [x] Basic Parser & syntax error counter (`Danny Error`)
- [ ] Full multi-line file processing & statement parsing
- [ ] Semantic Analyzer & Type Checker (enforcing `RO`, `List[-1]` metadata, and type safety)
- [ ] Numeric Bytecode Generator (compiling `.xs` into opcode instructions)
- [ ] `xs.cs` Runtime / Virtual Machine (executing numeric opcodes)

