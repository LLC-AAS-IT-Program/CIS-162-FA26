# Syntax: Convert and Parse

Sometimes it is necessary to convert one data type to another. This can be especially useful when collecting user input that needs to be stored as an `int` or `float`, for example.

## Convert

To use the `Convert` command, use the following syntax:

```csharp
Convert.To{data type}({what you are converting})
```

Example:

```csharp
user_input = Console.ReadLine();
user_text = Convert.ToString(user_input);
```

This converts the user input to the `string` data type.

It can also be done like this:

```csharp
user_choice = Convert.ToInt32(Console.ReadLine());
```

This converts the user input directly to an integer. This is useful when the user has to enter a number to choose a menu option.

**NOTE:** Converting invalid values to certain data types can cause an exception.

Example while using:

```csharp
user_choice = Convert.ToInt32(Console.ReadLine());
```

If the user enters `"One"` instead of `1`, an exception will occur.

### Syntax for Data Types

| Data Type | Convert Method |
|---|---|
| Byte | `.ToByte()` |
| SByte | `.ToSByte()` |
| Short | `.ToInt16()` |
| UShort | `.ToUInt16()` |
| Integer (int) | `.ToInt32()` |
| UInt (uint) | `.ToUInt32()` |
| Long | `.ToInt64()` |
| ULong | `.ToUInt64()` |
| Char | `.ToChar()` |
| String | `.ToString()` |
| Float | `.ToSingle()` |
| Double | `.ToDouble()` |
| Decimal | `.ToDecimal()` |
| Boolean | `.ToBoolean()` |

## Parse

`Parse` is similar to `Convert`; however, it has simpler syntax.

Whereas converting data to an integer using `Convert` requires `Convert.ToInt32()`, `Parse` achieves the same result using `int.Parse()`.

Example:

```csharp
user_choice = int.Parse(Console.ReadLine());
```

This converts the user's input into an integer.

**NOTE:** Just like `Convert`, `Parse` will throw an exception if the input cannot be converted to the specified data type.

## Data type limitations
Be sure to remember the limits that each data type has.

### Whole Numbers
| Data Type | Can Be Negative | Min | Max | Number of Bytes |
|---|---|---|---|---|
| Byte | No | 0 | 255 | 1 |
| SByte | Yes | -128 | 127 | 1 |
| Short | Yes | -32,768 | 32,767 | 2 |
| UShort | No | 0 | 65,535 | 2 |
| Integer (int) | Yes | -2,147,483,648 | 2,147,483,647 | 4 |
| UInt (uint) | No | 0 | 4,294,967,295 | 4 |
| Long | Yes | -9,223,372,036,854,775,808 | 9,223,372,036,854,775,807 | 8 |
| ULong | No | 0 | 18,446,744,073,709,551,615 | 8

### Floating-point numbers
| Data Type | Approximate Units of Precision | Number of Bytes |
|---|---|---|
| Float | 7 | 4 |
| Double | 15-16 | 8 |
| Decimal | 28-29 | 16 |

### Booleans
A `bool` can only be either `true` or `false`

### Strings vs Chars

A `char` can only store a single character, whereas a `string` can store multiple characters.

A `char` can contain a letter, number, or symbol. A `string` can contain any combination of these.
