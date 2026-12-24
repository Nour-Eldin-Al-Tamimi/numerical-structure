# Numerical Structures

A C# console application built to explore how computers represent, validate, and work with numbers across different numeral systems.

---

## Table of Contents

1. [Project Introduction](#1-project-introduction)
2. [Project Overview](#2-project-overview)
3. [Core Features](#3-core-features)
4. [Mathematical Foundations](#4-mathematical-foundations)
5. [Conversion Algorithms](#5-conversion-algorithms)
6. [System Architecture](#6-system-architecture)
7. [Project Structure](#7-project-structure)
8. [Technologies and Programming Concepts](#8-technologies-and-programming-concepts)
9. [Getting Started](#9-getting-started)
10. [Usage Examples](#10-usage-examples)
11. [Development Status and Roadmap](#11-development-status-and-roadmap)
12. [Learning Outcomes](#12-learning-outcomes)
13. [About the Author](#13-about-the-author)
14. [License](#14-license)

---

## 1. Project Introduction

**Numerical Structures** is an educational C# console application focused on number systems, base conversion, multi-base arithmetic, and mathematical sequences.

Most programming languages include built-in functions that convert numbers between bases in a single line of code. While convenient, those shortcuts hide the math happening underneath. This project takes the opposite approach: it builds base validation, digit parsing, and conversion logic from scratch to connect **Mathematics for Computer Science** directly with practical C# programming.

---

## 2. Project Overview

The application runs in the terminal and is controlled through a looping main menu in `Program.cs`. From the menu, users can switch between different mathematical modules without restarting the program:

1. **Number System Converter** (`converter.cs`) — Validates a number in a chosen base and converts it to the other supported bases.
2. **Numerical Calculator** (`calculator.cs`) — Accepts two numbers in a shared base and routes basic arithmetic operations (`+`, `-`, `*`, `/`).
3. **Sequences** — Reserved menu option for a planned mathematical sequences module.
4. **Exit** — Leaves the menu and asks whether to restart or close the application.

Each module is separated into its own C# file and called from `Program.cs`, keeping navigation separate from mathematical logic.

---

## 3. Core Features

### Number System Converter
- **Purpose:** Converts a number from one supported base into the remaining three bases.
- **Supported Bases:** Binary (Base 2), Octal (Base 8), Decimal (Base 10), and Hexadecimal (Base 16).
- **Interaction:** The user enters a number as text, then enters its source base (`2`, `8`, `10`, or `16`).
- **Validation:** The program checks that the source base is supported and verifies every character in the input to confirm it is a valid digit for that base.
- **Conversion Process:** The intended pipeline converts the input to Decimal first, then uses the implemented `Converter.decimalToTarget()` method to generate Binary, Octal, Decimal, and Hexadecimal outputs. *(Note: Source-to-decimal accumulation is currently in progress.)*

### Numerical Calculator
- **Purpose:** Performs basic arithmetic on two numbers written in the same number system.
- **Supported Operations:** Addition (`+`), subtraction (`-`), multiplication (`*`), and division (`/`).
- **Interaction:** The user enters the first number, the second number, their shared source base (`2`, `8`, `10`, or `16`), and an operator.
- **Validation and Error Handling:** Validates the source base, checks every digit of both operands, rejects unrecognized operators, and blocks division by zero. *(Note: Source-to-decimal conversion and printing the final result are currently in progress.)*

### Sequences
- **Intended Role:** Will allow users to generate and inspect mathematical sequences (such as arithmetic and geometric sequences).
- **Current Status:** Not yet implemented. Selecting option `3` in `Program.cs` currently hits an empty branch and returns to the main menu.

---

## 4. Mathematical Foundations

### Number Systems
A **number system** (or numeral system) is a consistent way of writing numbers using a fixed set of symbols called **digits**. The total number of unique digits available in a system is called its **base** (or **radix**), written as $b$.

In any base $b$, every valid digit $a_i$ must be at least $0$ and strictly less than $b$:

$$0 \le a_i < b$$

For example, in Base 8, the valid digits are `0` through `7`. The digit `8` cannot appear in an octal number.

### Positional Notation
In a **positional numeral system**, a digit's value depends on two things: the digit itself and where it sits in the number. Moving one position to the left multiplies a digit's weight by the base $b$.

Any non-negative integer $N$ in base $b$ with digits $(a_n a_{n-1} \dots a_1 a_0)_b$ can be written as:

$$N = a_n b^n + a_{n-1} b^{n-1} + \dots + a_1 b^1 + a_0 b^0$$

- **$N$** is the actual numerical value.
- **$b$** is the base (for example, $2$, $8$, $10$, or $16$).
- **$a_i$** is the digit at position $i$.
- **$i$** is the position index, starting at $0$ on the far right and increasing by $1$ moving left.
- **$b^i$** is the **place value** (weight) of that position.

### The Four Supported Number Systems

| System | Base ($b$) | Valid Digits | Place Values (Right to Left) | Representation of $45_{10}$ |
| :--- | :---: | :--- | :--- | :---: |
| **Binary** | 2 | `0`, `1` | $1, 2, 4, 8, 16, 32, \dots$ | `101101` |
| **Octal** | 8 | `0`–`7` | $1, 8, 64, 512, \dots$ | `55` |
| **Decimal** | 10 | `0`–`9` | $1, 10, 100, 1000, \dots$ | `45` |
| **Hexadecimal** | 16 | `0`–`9`, `A`–`F` | $1, 16, 256, 4096, \dots$ | `2D` |

#### Binary (Base 2)
- **Valid digits:** `0` and `1` (called bits).
- **Place values:** Powers of $2$ ($2^0, 2^1, 2^2, \dots$).
- **Why it matters:** Computer hardware uses two voltage states (off/on), making binary the native language of digital circuits.
- **Example:** $101101_2 = (1 \cdot 32) + (0 \cdot 16) + (1 \cdot 8) + (1 \cdot 4) + (0 \cdot 2) + (1 \cdot 1) = 45_{10}$.

#### Octal (Base 8)
- **Valid digits:** `0` through `7`.
- **Place values:** Powers of $8$ ($8^0, 8^1, 8^2, \dots$).
- **Example:** $55_8 = (5 \cdot 8) + (5 \cdot 1) = 45_{10}$.

#### Decimal (Base 10)
- **Valid digits:** `0` through `9`.
- **Place values:** Powers of $10$ ($10^0, 10^1, 10^2, \dots$).
- **Example:** $45_{10} = (4 \cdot 10) + (5 \cdot 1) = 45$.

#### Hexadecimal (Base 16)
- **Valid digits:** `0`–`9` for values $0$–$9$, and `A`–`F` for values $10$–$15$.
- **Place values:** Powers of $16$ ($16^0, 16^1, 16^2, \dots$).
- **Why it matters:** It compresses long binary strings into short, readable values (common in memory addresses and color codes).
- **Example:** $\text{2D}_{16} = (2 \cdot 16) + (13 \cdot 1) = 45_{10}$ (since $\text{D} = 13$).

### Relationships Between Number Systems
- **Binary and Octal:** Because $8 = 2^3$, every single octal digit maps directly to **3 binary bits**. For example, $101101_2$ splits into `101` ($5$) and `101` ($5$), giving $55_8$.
- **Binary and Hexadecimal:** Because $16 = 2^4$, every hexadecimal digit maps directly to **4 binary bits**. Padding $101101_2$ to `0010 1101` gives `0010` ($2$) and `1101` ($13 = \text{D}$), which is $\text{2D}_{16}$.
- **Decimal as a Bridge:** Decimal is not a power of $2$, so it does not group bits directly. However, converting any base to Decimal first gives a single standard integer format that can then be converted into any other base.

```mermaid
flowchart LR
    Bin[Binary<br/>Base 2] <-->|3 bits = 1 digit| Oct[Octal<br/>Base 8]
    Bin <-->|4 bits = 1 digit| Hex[Hexadecimal<br/>Base 16]
    Bin <-->|Convert via<br/>Integer Value| Dec((Decimal<br/>Base 10))
    Oct <-->|Convert via<br/>Integer Value| Dec
    Hex <-->|Convert via<br/>Integer Value| Dec
```

*Decimal serves as the central pivot for general conversions, while Binary connects directly to Octal ($2^3$) and Hexadecimal ($2^4$) through bit grouping.*

---

## 5. Conversion Algorithms

### Converting from Any Supported Base to Decimal
To convert a number from base $b$ to Decimal, multiply each digit by its place value $b^i$ and add the results together.

**Why it works:** The positional notation formula defines the exact value of a number as a sum of weighted digits. Adding those terms using standard arithmetic directly produces the Base 10 value.

- **Binary to Decimal:** $101101_2 = 1(2^5) + 0(2^4) + 1(2^3) + 1(2^2) + 0(2^1) + 1(2^0) = 32 + 8 + 4 + 1 = 45_{10}$
- **Octal to Decimal:** $55_8 = 5(8^1) + 5(8^0) = 40 + 5 = 45_{10}$
- **Hexadecimal to Decimal:** $\text{2D}_{16} = 2(16^1) + 13(16^0) = 32 + 13 = 45_{10}$

### Converting from Decimal to Another Base
To convert a Decimal integer $N$ to target base $b$, repeatedly divide $N$ by $b$ and keep track of each remainder until the quotient becomes $0$. Reading the remainders from **last to first** produces the converted number.

**Why it works:** Every number in base $b$ can be written as $N = b \cdot (\text{higher digits}) + a_0$. Dividing by $b$ leaves the rightmost digit $a_0$ as the remainder. Dividing the quotient by $b$ again peels off the next digit $a_1$, and so on, until no digits remain.

#### Example: Converting $45_{10}$ to Binary, Octal, and Hexadecimal

| Target Base | Step-by-Step Division | Remainders (Bottom to Top) | Result |
| :--- | :--- | :--- | :---: |
| **Binary (2)** | $45\div2=22\text{ R }1$, $22\div2=11\text{ R }0$, $11\div2=5\text{ R }1$, $5\div2=2\text{ R }1$, $2\div2=1\text{ R }0$, $1\div2=0\text{ R }1$ | `1`, `0`, `1`, `1`, `0`, `1` | `101101` |
| **Octal (8)** | $45\div8=5\text{ R }5$, $5\div8=0\text{ R }5$ | `5`, `5` | `55` |
| **Hexadecimal (16)** | $45\div16=2\text{ R }13$ (`D`), $2\div16=0\text{ R }2$ | `2`, `D` | `2D` |

This algorithm is implemented in `Converter.decimalToTarget(int decimal_number, int target_base)` inside `converter.cs`.

### Converting Between Two Different Bases
To convert between any two bases (for example, Octal to Hexadecimal), the project uses a two-step approach:

$$\text{Source Base } (b_1) \longrightarrow \text{Decimal } (10) \longrightarrow \text{Target Base } (b_2)$$

Using Decimal as an intermediate step means you only need two general algorithms instead of writing a separate converter for every possible pair of bases.

---

## 6. System Architecture

### 1. Overall Application Workflow

```mermaid
flowchart TD
    Start([Start Program]) --> Welcome[Display Welcome Banner]
    Welcome --> MenuLoop[Display Main Menu]
    MenuLoop --> Route[Execute Selected Module]
    Route --> ExitCheck{Menu Choice == 0?}
    ExitCheck -->|No| MenuLoop
    ExitCheck -->|Yes| Repeat{Continue? Y/N}
    Repeat -->|Y| MenuLoop
    Repeat -->|N| End([Display Goodbye & Exit])
```

*`Program.cs` wraps the main menu in two nested `do-while` loops: an inner loop for module navigation and an outer loop that asks the user whether to continue after exiting the menu.*

### 2. Main Menu and Module Navigation

```mermaid
flowchart TD
    Menu[Main Menu<br/>Program.cs] --> Choice{menu_choice}
    Choice -->|1| Conv[Converter.Run<br/>converter.cs]
    Choice -->|2| Calc[calculator.Run<br/>calculator.cs]
    Choice -->|3| Seq[Sequences<br/>Empty Branch]
    Choice -->|0| Exit[Print Exit Menu]
    Choice -->|Other| Invalid[Print Invalid Number]
    Conv --> Menu
    Calc --> Menu
    Seq --> Menu
    Invalid --> Menu
```

*Each menu option maps to a branch in `Program.Main()`. Options `1` and `2` call static `Run()` methods in separate files, while Option `3` is currently a placeholder.*

### 3. Number Conversion Process (`converter.cs`)

```mermaid
flowchart TD
    In[Read num & source_base] --> BaseOK{source_base in<br/>2, 8, 10, 16?}
    BaseOK -->|No| BaseErr[Print Invalid Source Base]
    BaseOK -->|Yes| CharLoop[Check Each Character<br/>via ASCII Arithmetic]
    CharLoop --> ValidOK{All Digits Valid?}
    ValidOK -->|No| NumErr[Print Invalid Number]
    ValidOK -->|Yes| ToDec[Source to Decimal<br/>In Progress: decimal_number = 0]
    ToDec --> FromDec[Call decimalToTarget<br/>for Bases 2, 8, 10, 16]
    FromDec --> Print[Print Target Bases<br/>Excluding source_base]
```

*`Converter.Run()` validates the base and every digit before converting. `decimalToTarget()` and result formatting are implemented; the source-to-decimal accumulation step is still in progress.*

### 4. Class Relationships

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

    Program --> Converter : calls Run()
    Program --> calculator : calls Run()
```

*The application uses three classes with static methods. `Program` acts as the entry point and delegates work to `Converter` and `calculator`.*

### 5. Numerical Calculator Workflow (`calculator.cs`)

```mermaid
flowchart TD
    In[Read num1, num2,<br/>source_base, operator_char] --> BaseOK{source_base in<br/>2, 8, 10, 16?}
    BaseOK -->|No| BaseErr[Print Invalid Source Base]
    BaseOK -->|Yes| Val1[Validate num1 Digits]
    Val1 --> Val2[Validate num2 Digits]
    Val2 --> BothOK{valid && valid2?}
    BothOK -->|No| NumErr[Print Invalid Number]
    BothOK -->|Yes| ToDec[Convert Operands to Decimal<br/>In Progress: Placeholder Values]
    ToDec --> Op{operator_char}
    Op -->|+| Add[num1_decimal + num2_decimal]
    Op -->|-| Sub[num1_decimal - num2_decimal]
    Op -->|*| Mul[num1_decimal * num2_decimal]
    Op -->|/| DivCheck{num2_decimal != 0?}
    DivCheck -->|Yes| Div[num1_decimal / num2_decimal]
    DivCheck -->|No| ZeroErr[Print Division by Zero Error]
    Op -->|Other| OpErr[Print Invalid Operator]
```

*`calculator.Run()` validates the base and both operands, then routes the chosen arithmetic operator with a division-by-zero check. Converting the operands to decimal and displaying `result` are currently in progress.*

---

## 7. Project Structure

```text
numerical-structure/
├── .gitignore                   # Ignores Visual Studio and .NET build artifacts
├── Numerical-Structure.csproj   # .NET 11.0 console project configuration
├── Program.cs                   # Application entry point and main menu loop
├── converter.cs                 # Number System Converter (Converter class)
├── calculator.cs                # Numerical Calculator (calculator class)
└── README.md                    # Project documentation
```

- **`Program.cs`** — Displays the welcome banner, runs the main menu loop, and dispatches user choices to the active modules.
- **`converter.cs`** — Contains the `Converter` class, including `decimalToTarget()` for repeated division and `Run()` for input validation and output formatting.
- **`calculator.cs`** — Contains the `calculator` class with `Run()` for dual-operand validation and arithmetic operator routing.
- **`Numerical-Structure.csproj`** — Defines the project as an executable console app (`Exe`) targeting `net11.0` with implicit usings and nullable reference types enabled.

---

## 8. Technologies and Programming Concepts

- **C# & .NET (`net11.0`):** Used to build a cross-platform console application without external dependencies.
- **Static Classes and Methods:** `Program`, `Converter`, and `calculator` group related functionality into static `Run()` and helper methods so modules can be called directly without instantiating objects.
- **Modular Programming:** Separating the menu, converter, and calculator into individual `.cs` files keeps each file focused on one responsibility.
- **Loops (`do-while`, `for`, `while`):**
  - `do-while` loops keep the main menu and module prompts running until the user chooses to stop.
  - `for` loops scan user input strings one character at a time during validation.
  - `while` loops drive repeated division in `Converter.decimalToTarget()`.
- **Conditional Statements (`if / else if / else`):** Used for menu routing, base checking, digit range checking, operator selection, and division-by-zero protection.
- **Character Processing & ASCII Arithmetic:** Instead of relying on built-in base parsers, input characters are uppercased with `char.ToUpper()` and converted manually:
  - `'0'`–`'9'` $\rightarrow$ `c - '0'`
  - `'A'`–`'F'` $\rightarrow$ `c - 'A' + 10`
  - Remainders $10$–$15$ $\rightarrow$ `Convert.ToChar(remainder - 10 + 'A')`
- **Input Validation:** Verifies that `source_base` is strictly `2`, `8`, `10`, or `16`, and that every digit satisfies `0 <= value < source_base`.

---

## 9. Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.
  - *Note:* `Numerical-Structure.csproj` targets `net11.0`. If you have an earlier SDK installed (such as .NET 8 or .NET 9), update `<TargetFramework>` in `Numerical-Structure.csproj` to match your installed version.

### Clone the Repository

```bash
git clone [https://github.com/Nour-Eldin-Al-Tamimi/numerical-structure.git](https://github.com/Nour-Eldin-Al-Tamimi/numerical-structure.git)
cd numerical-structure
```

### Run the Application

```bash
dotnet run
```

### Basic Usage
1. Choose `1` for the Number System Converter, `2` for the Numerical Calculator, or `0` to exit the menu.
2. Follow the console prompts to enter your number(s) and base (`2`, `8`, `10`, or `16`).
3. Enter `Y` to run another operation in the same module, or `N` to return to the main menu.

---

## 10. Usage Examples

### Main Menu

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
```

### Number System Converter (Illustrative Target Output)

```text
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

> **Implementation Note:** The example above shows the intended output format produced by `Converter.Run()` and `Converter.decimalToTarget()`. In the current commit, `decimal_number` is still initialized as a placeholder (`int decimal_number = 0;`), so running the program right now validates the input and prints `0` for the target bases until source-to-decimal accumulation is completed.

### Invalid Input Example

```text
Enter the number:
102

Enter the source base ( 2,8,10,16 ):
2

invalid number
```

---

## 11. Development Status and Roadmap

### Implemented
- Menu-driven console interface (`Program.cs`)
- Base validation for Bases `2`, `8`, `10`, and `16`
- Character-by-character ASCII digit validation in `converter.cs` and `calculator.cs`
- Decimal-to-target-base conversion (`Converter.decimalToTarget`)
- Output formatting for target bases in `converter.cs`
- Arithmetic operator routing (`+`, `-`, `*`, `/`) and division-by-zero check in `calculator.cs`

### Currently in Progress
- Source-to-decimal conversion logic in `converter.cs` and `calculator.cs`
- Displaying the calculated result in `calculator.cs`
- Implementing the **Sequences** module (Menu Option `3`)

### Planned
- Safe console parsing (`int.TryParse` and `char.TryParse`) to prevent crashes on non-numeric input
- Support for additional bases beyond 2, 8, 10, and 16
- Fractional number conversions and signed representations (such as Two's Complement)
- Bitwise operations and sequence/series calculations

---

## 12. Learning Outcomes

Working on Numerical Structures reinforces:
- **Mathematical Understanding:** How positional notation and repeated Euclidean division actually work under the hood.
- **Algorithmic Thinking:** Breaking a conversion problem into validation, intermediate representation, and output formatting.
- **C# Fundamentals:** Writing loops, conditionals, static helper methods, and manual ASCII character arithmetic without relying on library shortcuts.
- **Code Organization:** Structuring a multi-file console project cleanly as new modules are added.

---

## 13. About the Author

**Nour Eldin Mohamed Al-Tamimi Khalil Rizk**  
First-Year Computer Science Student  
New Mansoura University (NMU)  
GitHub: [https://github.com/Nour-Eldin-Al-Tamimi](https://github.com/Nour-Eldin-Al-Tamimi)

---

## 14. License

No license file is currently included in this repository. All rights remain with the author until an open-source license is added.
