# Numerical Structures

An educational C# console application exploring the mathematical foundations of numeral systems, base conversion algorithms, and multi-base arithmetic.

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Project Vision & Objectives](#project-vision--objectives)
3. [Mathematical Foundations](#mathematical-foundations)
4. [Supported Number Systems](#supported-number-systems)
5. [Conversion Algorithms](#conversion-algorithms)
6. [System Architecture](#system-architecture)
7. [Implementation & Technical Concepts](#implementation--technical-concepts)
8. [Project Structure](#project-structure)
9. [Getting Started](#getting-started)
10. [Usage Examples](#usage-examples)
11. [Example Inputs & Outputs](#example-inputs--outputs)
12. [Learning Outcomes](#learning-outcomes)
13. [Future Development Roadmap](#future-development-roadmap)
14. [Contributing](#contributing)
15. [Author](#author)
16. [License](#license)

---

## Project Overview

**Numerical Structures** is a learning-oriented C# console project that connects abstract mathematical concepts from Mathematics for Computer Science with practical software implementation.

Rather than treating number conversion as a black-box utility, this project focuses on how computers represent, validate, and transform numerical values across different positional systems. The application is structured around a menu-driven console interface containing modules for:

- **Number System Converter** — Validates and converts values across Binary (Base 2), Octal (Base 8), Decimal (Base 10), and Hexadecimal (Base 16).
- **Numerical Calculator** — Validates two operands in a shared base and performs basic arithmetic (`+`, `-`, `*`, `/`).
- **Sequences** — Reserved module for upcoming mathematical sequence operations.

> **Development Status:** This repository is actively under development. Input validation, menu navigation, decimal-to-target-base conversion (`decimalToTarget`), and arithmetic control flow are implemented. Source-to-decimal accumulation and the Sequences module are currently in progress.

---

## Project Vision & Objectives

The primary objective of Numerical Structures is to build a rigorous understanding of how numerical systems work at both the mathematical and programmatic levels.

- **Bridge Theory and Code:** Translate formal mathematical definitions—such as positional notation and Euclidean division—into readable, manually implemented C# logic.
- **Avoid Black-Box Shortcuts:** Implement digit parsing, base validation, and base conversion from first principles using ASCII arithmetic and integer division rather than relying on built-in base-conversion libraries.
- **Modular Growth:** Maintain a clean, predictable console architecture that can expand from numeral systems into arithmetic, sequences, and deeper discrete mathematics topics.

---

## Mathematical Foundations

### Positional Numeral Systems

A **numeral system** is a structured writing system for expressing numbers using a finite set of symbols (digits). In a **positional numeral system**, the value of each digit depends on two factors:

1. The **symbol** itself (its face value).
2. Its **position** within the number (its place value).

The number of unique digits available in a system is called its **base** (or **radix**), denoted by $b$. A valid digit $a_i$ in base $b$ always satisfies:

$$0 \le a_i < b$$

### General Positional Formula

Any non-negative integer $N$ represented in base $b$ with $n + 1$ digits $(a_n a_{n-1} \dots a_1 a_0)_b$ has the exact value:

$$N = a_n b^n + a_{n-1} b^{n-1} + \dots + a_1 b^1 + a_0 b^0 = \sum_{i=0}^{n} a_i b^i$$

| Component | Meaning |
| :--- | :--- |
| $N$ | The total numerical value (independent of base). |
| $b$ | The base (radix) of the numeral system ($b \in \{2, 8, 10, 16\}$). |
| $a_i$ | The digit at position $i$, where $0 \le a_i \le b - 1$. |
| $i$ | The zero-based positional index, counted from right to left starting at $0$. |
| $b^i$ | The **place value** (weight) of position $i$. |

**Example:** Consider the value forty-five represented in Base 2 as $101101_2$:

$$101101_2 = (1 \times 2^5) + (0 \times 2^4) + (1 \times 2^3) + (1 \times 2^2) + (0 \times 2^1) + (1 \times 2^0)$$
$$101101_2 = 32 + 0 + 8 + 4 + 0 + 1 = 45_{10}$$

The underlying quantity ($45$) never changes; only its symbolic representation changes when the base changes:

$$101101_2 = 55_8 = 45_{10} = \text{2D}_{16}$$

---

## Supported Number Systems

| System | Base ($b$) | Valid Digits | Place Values (Right to Left) | Example ($45_{10}$) |
| :--- | :---: | :--- | :--- | :---: |
| **Binary** | $2$ | `0`, `1` | $2^0, 2^1, 2^2, 2^3, \dots$ | `101101` |
| **Octal** | $8$ | `0`–`7` | $8^0, 8^1, 8^2, 8^3, \dots$ | `55` |
| **Decimal** | $10$ | `0`–`9` | $10^0, 10^1, 10^2, 10^3, \dots$ | `45` |
| **Hexadecimal** | $16$ | `0`–`9`, `A`–`F` | $16^0, 16^1, 16^2, 16^3, \dots$ | `2D` |

### Binary (Base 2)
Binary uses two symbols (`0` and `1`), with place values increasing by powers of two ($1, 2, 4, 8, 16, \dots$). Digital computers use binary because physical hardware circuits reliably distinguish between two discrete electrical states (low voltage / high voltage, off / on), minimizing signal noise and simplifying logic gate design.

### Octal (Base 8)
Octal uses eight symbols (`0` through `7`), with place values increasing by powers of eight ($1, 8, 64, 512, \dots$). Because $8 = 2^3$, every single octal digit maps directly to a group of exactly **3 binary bits** (e.g., $5_8 = 101_2$).

### Decimal (Base 10)
Decimal uses ten symbols (`0` through `9`), with place values increasing by powers of ten ($1, 10, 100, 1000, \dots$). It is the standard numeral system for human arithmetic, historically rooted in counting with ten fingers.

### Hexadecimal (Base 16)
Hexadecimal uses sixteen symbols: `0`–`9` for values $0$–$9$, and `A`–`F` for values $10$–$15$. Place values increase by powers of sixteen ($1, 16, 256, 4096, \dots$). Because $16 = 2^4$, every hexadecimal digit maps directly to a group of exactly **4 binary bits** (one nibble), making it a compact, human-readable shorthand for binary memory addresses and byte values.

---

## Conversion Algorithms

### 1. Any Base to Decimal (Positional Expansion)

To convert a number from base $b$ to Base 10, evaluate the polynomial $\sum_{i=0}^{n} a_i b^i$.

**Why it works:** The positional formula defines the exact value of a number as a weighted sum of its digits. Evaluating that sum using standard Base-10 arithmetic directly yields the decimal representation.

#### Binary to Decimal — Example: $101101_2 \to ?_{10}$
$$1 \cdot 2^5 + 0 \cdot 2^4 + 1 \cdot 2^3 + 1 \cdot 2^2 + 0 \cdot 2^1 + 1 \cdot 2^0 = 32 + 0 + 8 + 4 + 0 + 1 = 45_{10}$$

#### Octal to Decimal — Example: $55_8 \to ?_{10}$
$$5 \cdot 8^1 + 5 \cdot 8^0 = 40 + 5 = 45_{10}$$

#### Hexadecimal to Decimal — Example: $\text{2D}_{16} \to ?_{10}$
Since $\text{D}_{16} = 13_{10}$:
$$2 \cdot 16^1 + 13 \cdot 16^0 = 32 + 13 = 45_{10}$$

---

### 2. Decimal to Any Base (Repeated Euclidean Division)

To convert a decimal integer $N$ to target base $b$, repeatedly divide $N$ by $b$ and record the remainder at each step until the quotient reaches $0$. Reading the remainders from **last to first** produces the digits in base $b$.

**Why it works:** By the positional formula, $N$ can be factored as:

$$N = b(a_n b^{n-1} + a_{n-1} b^{n-2} + \dots + a_1) + a_0$$

When $N$ is divided by $b$, the remainder is strictly $a_0$ (the least significant digit), and the integer quotient is $q_1 = a_n b^{n-1} + \dots + a_1$. Dividing $q_1$ by $b$ isolates $a_1$ as the next remainder. Repeating this process extracts each digit from $a_0$ up to $a_n$ in reverse order.

#### Decimal to Binary — Example: $45_{10} \to ?_2$

| Division | Quotient | Remainder |
| :--- | :---: | :---: |
| $45 \div 2$ | $22$ | `1` ($a_0$) |
| $22 \div 2$ | $11$ | `0` ($a_1$) |
| $11 \div 2$ | $5$ | `1` ($a_2$) |
| $5 \div 2$ | $2$ | `1` ($a_3$) |
| $2 \div 2$ | $1$ | `0` ($a_4$) |
| $1 \div 2$ | $0$ | `1` ($a_5$) |

Reading bottom to top: **$101101_2$**.

#### Decimal to Octal — Example: $45_{10} \to ?_8$

| Division | Quotient | Remainder |
| :--- | :---: | :---: |
| $45 \div 8$ | $5$ | `5` ($a_0$) |
| $5 \div 8$ | $0$ | `5` ($a_1$) |

Reading bottom to top: **$55_8$**.

#### Decimal to Hexadecimal — Example: $45_{10} \to ?_{16}$

| Division | Quotient | Remainder | Hex Symbol |
| :--- | :---: | :---: | :---: |
| $45 \div 16$ | $2$ | `13` ($a_0$) | `D` |
| $2 \div 16$ | $0$ | `2` ($a_1$) | `2` |

Reading bottom to top: **$\text{2D}_{16}$**.

---

### 3. General Base-to-Base Conversion

To convert between any two supported bases $b_{\text{source}} \to b_{\text{target}}$, the program uses **Decimal (Base 10)** as an intermediate pivot:

$$\text{Source Base } (b_1) \xrightarrow{\text{Positional Expansion}} \text{Decimal } (10) \xrightarrow{\text{Repeated Division}} \text{Target Base } (b_2)$$

This design reduces the number of required conversion routines from $n(n-1)$ pairwise converters to just two general algorithms.

---

## System Architecture

### 1. Overall Application Workflow

```mermaid
flowchart TD
    Start([Start Program]) --> Menu[Display Main Menu<br/>Program.cs]
    Menu --> Choice{Menu Choice}
    Choice -->|1| Conv[Converter.Run<br/>converter.cs]
    Choice -->|2| Calc[calculator.Run<br/>calculator.cs]
    Choice -->|3| Seq[Sequences Module<br/>Placeholder]
    Choice -->|0| ExitMenu[Exit Menu]
    Choice -->|Other| Invalid[Invalid Choice Message]
    Invalid --> Menu
    Conv --> Menu
    Calc --> Menu
    Seq --> Menu
    ExitMenu --> Continue{Continue? Y/N}
    Continue -->|Y| Menu
    Continue -->|N| End([Exit Application])
```

### 2. Relationships Between Supported Numeral Systems

```mermaid
flowchart LR
    Bin[Binary<br/>Base 2] <-->|3 bits = 1 digit<br/>2³ = 8| Oct[Octal<br/>Base 8]
    Bin <-->|4 bits = 1 digit<br/>2⁴ = 16| Hex[Hexadecimal<br/>Base 16]
    Bin <-->|Positional / Division| Dec((Decimal<br/>Base 10<br/>Pivot))
    Oct <-->|Positional / Division| Dec
    Hex <-->|Positional / Division| Dec
```

### 3. Base Conversion Pipeline

```mermaid
flowchart TD
    In[User Input:<br/>Number & Source Base] --> BaseCheck{Source Base in<br/>2, 8, 10, 16?}
    BaseCheck -->|No| BaseErr[Print Invalid Base]
    BaseCheck -->|Yes| DigitLoop[Iterate Characters<br/>ASCII Mapping]
    DigitLoop --> DigitCheck{0 <= digit < source_base?}
    DigitCheck -->|No| NumErr[Print Invalid Number]
    DigitCheck -->|Yes| ToDec[Convert to Decimal<br/>In Progress]
    ToDec --> FromDec[decimalToTarget<br/>Repeated Division]
    FromDec --> Out[Display Target Bases]
```

### 4. Conceptual Program Architecture

```mermaid
classDiagram
    class Program {
        +Main() void
    }
    class Converter {
        +decimalToTarget(int decimal_number, int target_base) string
        +Run() void
    }
    class calculator {
        +Run() void
    }

    Program --> Converter : invokes Option 1
    Program --> calculator : invokes Option 2
```

---

## Implementation & Technical Concepts

The following C# concepts are directly used in the current codebase:

- **Modular Static Classes:** The application separates entry-point navigation (`Program.cs`), base conversion (`converter.cs`), and arithmetic (`calculator.cs`) into distinct classes invoked via static `Run()` methods.
- **Control Flow & Iteration:**
  - `do-while` loops manage the main menu lifecycle and per-module repetition prompts.
  - `for` loops iterate through input strings character-by-character for validation.
  - `while` loops drive repeated Euclidean division in `Converter.decimalToTarget`.
  - `if / else if / else` chains handle menu routing, base checks, digit range checks, and operator selection.
- **ASCII Character Arithmetic:** Rather than using lookup tables or built-in parsers for individual digits, characters are normalized with `char.ToUpper()` and mapped manually:
  - `'0'`–`'9'` $\rightarrow$ `c - '0'`
  - `'A'`–`'F'` $\rightarrow$ `c - 'A' + 10`
  - Remainders $10$–$15$ $\rightarrow$ `Convert.ToChar(remainder - 10 + 'A')`
- **Input Validation:**
  - Verifies that `source_base` is strictly `2`, `8`, `10`, or `16`.
  - Verifies every character in user-entered numbers falls within `[0, source_base - 1]`.
  - Guards against division by zero in `calculator.cs`.

---

## Project Structure

```text
numerical-structure/
├── .gitignore                   # Visual Studio / .NET ignore rules
├── Numerical_Structure.csproj   # .NET 11.0 console project configuration
├── Program.cs                   # Application entry point and main menu loop
├── converter.cs                 # Number System Converter (Converter class)
├── calculator.cs                # Numerical Calculator (calculator class)
└── README.md                    # Project documentation
```

---

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (project targets `net11.0` in the `.csproj` file; update `<TargetFramework>` if building on an earlier installed SDK such as `net8.0` or `net9.0`).

### Clone and Run

```bash
git clone [https://github.com/Nour-Eldin-Al-Tamimi/numerical-structure.git](https://github.com/Nour-Eldin-Al-Tamimi/numerical-structure.git)
cd numerical-structure
dotnet run
```

---

## Usage Examples

1. Launch the application with `dotnet run`.
2. From the main menu, enter `1` for **Number System Converter**, `2` for **Numerical Calculator**, or `0` to exit the menu.
3. In the **Number System Converter**:
   - Enter a number string (e.g., `101101` or `2D`).
   - Enter its source base (`2`, `8`, `10`, or `16`).
   - Choose `Y` to run another conversion or `N` to return to the main menu.
4. In the **Numerical Calculator**:
   - Enter two numbers, their shared source base (`2`, `8`, `10`, or `16`), and an operator (`+`, `-`, `*`, `/`).

---

## Example Inputs & Outputs

### Main Menu & Converter Session

```text
========================================
     Welcome to Numerical Structure     
========================================

1. Number System Converter
2. Numerical Calculator
3. Sequences
0. Exit

enter your choice & hit enter
1

========================================
   Welcome to Number System Converter   
========================================

Enter the number:
45

Enter the source base ( 2,8,10,16 ):
10

===============
    RESULTS    
===============

Binary         : 101101
Octal          : 55
Hexadecimal    : 2D

continue ? press Y , or press N to stop
N
```

> **Note:** The output above illustrates the target conversion format implemented in `Converter.Run()` and `decimalToTarget()`. Because the source-to-decimal accumulation loop in `converter.cs` is currently a placeholder (`int decimal_number = 0;`), running the current commit will validate the input and output `0` for the target bases until that step is completed.

### Invalid Input Handling

```text
Enter the number:
102

Enter the source base ( 2,8,10,16 ):
2

invalid number
```

---

## Learning Outcomes

Building this project reinforces core skills across mathematics and programming:

- Understanding positional numeral systems and why base conversion works via polynomial expansion and Euclidean division.
- Translating mathematical constraints (such as $0 \le a_i < b$) into programmatic validation loops.
- Working directly with character encodings (ASCII arithmetic) to parse and format alphanumeric digits.
- Structuring a multi-file C# console application with clear separation of responsibilities.

---

## Future Development Roadmap

### Currently Implemented
- Menu-driven console navigation (`Program.cs`)
- Source base validation (`2`, `8`, `10`, `16`)
- Per-digit ASCII validation for single and dual inputs
- Decimal-to-target-base conversion algorithm (`Converter.decimalToTarget`)
- Arithmetic operator routing and division-by-zero guard (`calculator.cs`)

### In Progress
- Source-to-decimal conversion logic in `converter.cs` and `calculator.cs`
- Displaying formatted calculation results in `calculator.cs`
- Implementing the **Sequences** module (Menu Option `3`)

### Planned Functionality
- Safe input parsing (`int.TryParse` / `char.TryParse`) to prevent runtime exceptions on non-numeric input
- Support for arbitrary bases (e.g., Base 2 through Base 36)
- Code cleanup and consistent naming conventions across classes

### Possible Future Mathematical Extensions
- Fractional number representations (binary/hexadecimal fractions)
- Signed integer representations (Sign-Magnitude, One's Complement, Two's Complement)
- Bitwise operations (`AND`, `OR`, `XOR`, `NOT`, bit shifts)
- Arithmetic and geometric sequences and series

---

## Contributing

This repository is primarily an independent educational project, but constructive feedback, bug reports, and suggestions for mathematical clarity or C# best practices are welcome.

1. Fork the repository.
2. Create a feature branch (`git checkout -b feature/your-idea`).
3. Commit your changes clearly.
4. Open a Pull Request describing what you changed and why.

---

## Author

**Nour Eldin Mohamed Al-Tamimi Khalil Rizk**  
First-Year Computer Science Student — New Mansoura University (NMU)  
GitHub: [https://github.com/Nour-Eldin-Al-Tamimi](https://github.com/Nour-Eldin-Al-Tamimi)

*Numerical Structures is an independent learning and development project focused on strengthening mathematical foundations for Computer Science and core C# programming fundamentals.*

---

## License

No license file is currently included in this repository. All rights remain with the author until an open-source license (such as MIT) is added.
