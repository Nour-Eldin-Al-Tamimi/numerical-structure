# Number System Converter

A C# console application that converts numbers between different number systems. The user enters the number to convert, then specifies the source and target bases.

## Supported Number Systems

- **Binary (Base 2):** Uses two digits: `0` and `1` (Example: `1010010`).
- **Octal (Base 8):** Uses eight digits: `0`–`7` (Example: `172`).
- **Decimal (Base 10):** Uses ten digits: `0`–`9`.
- **Hexadecimal (Base 16):** Uses sixteen symbols: `0`–`9` and `A`–`F`.

## Project Goals

- Validate source and target number systems before processing input.
- Verify that every character in the input matches the selected base.
- Keep the console flow clear, predictable, and easy to extend.

## Conversion Flow

```mermaid
flowchart TD
    A((User)) -->|enters values| B[Console workflow<br/>Program.cs]
    B -->|checks bases| C[Base validation<br/>Program.cs]
    C -->|valid bases| D[Digit validation<br/>Program.cs]
    D -->|valid digits| E[Decimal conversion<br/>Program.cs]
    E -->|prints decimal| F[Decimal output<br/>Program.cs]
