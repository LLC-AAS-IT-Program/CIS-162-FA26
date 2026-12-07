# C# OOP 1 --- Reference Sheet

## 1. Basic C# structure

``` csharp
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, world!");
    }
}
```

-   `using System;` lets you use common .NET types such as `Console`.
-   `Main` is the program's entry point in a traditional console
    application.
-   C# statements usually end with a semicolon (`;`).
-   Code blocks are surrounded by `{ }`.
-   C# is case-sensitive: `Name` and `name` are different identifiers.

## 2. Variables and data types

``` csharp
int age = 20;             // whole number
double price = 19.99;     // decimal number
decimal balance = 100.50m; // precise decimal; use m suffix
float temperature = 21.5f; // use f suffix
char grade = 'A';         // one character, single quotes
string name = "Alex";     // text, double quotes
bool isReady = true;     // true or false
```

-   Declare: `int score;`
-   Initialize: `score = 10;`
-   Declare and initialize: `int score = 10;`
-   Constants cannot be reassigned: `const double Pi = 3.14159;`
-   Use `var` when the compiler can infer the type:
    `var message = "Hi";`. The type is still fixed at compile time.

## 3. Input and output

``` csharp
Console.WriteLine("Enter your name:"); // prints and moves to next line
Console.Write("Name: ");               // prints without moving to next line

string name = Console.ReadLine();      // reads text
int age = int.Parse(Console.ReadLine()); // converts text to int
```

String interpolation uses `$`:

``` csharp
Console.WriteLine($"Hello, {name}. You are {age}.");
```

## 4. Operators

  Type                  Operators           Example
  --------------------- ------------------- ------------------------
  Arithmetic            `+ - * / %`         `7 % 2` is `1`
  Assignment            `= += -= *= /=`     `score += 5;`
  Comparison            `== != < > <= >=`   `age >= 18`
  Logical               `&& || !`           `isMember && isActive`
  Increment/decrement   `++ --`             `count++`

-   Use `5.0 / 2` to get `2.5`.
-   `%` returns the remainder.
-   `==` compares values; `=` assigns a value.

## 5. Selection: if, else, switch

``` csharp
if (score >= 90)
{
    Console.WriteLine("A");
}
else if (score >= 80)
{
    Console.WriteLine("B");
}
else
{
    Console.WriteLine("Keep practicing");
}
```

``` csharp
switch (choice)
{
    case 1:
        Console.WriteLine("One");
        break;
    case 2:
        Console.WriteLine("Two");
        break;
    default:
        Console.WriteLine("Other");
        break;
}
```

-   `&&` means AND; both conditions must be true.
-   `||` means OR; at least one condition must be true.
-   `!` means NOT; it reverses a Boolean value.
-   `else if` conditions are checked in order.

## 6. Loops

**for** --- useful when you know how many times to repeat:

``` csharp
for (int i = 0; i < 5; i++)
{
    Console.WriteLine(i); // 0 through 4
}
```

**while** --- repeats while a condition is true:

``` csharp
int count = 0;
while (count < 5)
{
    Console.WriteLine(count);
    count++;
}
```

**do-while** --- always runs at least once:

``` csharp
do
{
    Console.WriteLine("Runs at least once");
} while (keepGoing);
```

-   `break` exits the loop.
-   `continue` skips to the next iteration.
-   Avoid infinite loops: make sure the condition can eventually become
    false.

## 7. Methods

A method is a reusable block of code.

``` csharp
static int Add(int a, int b)
{
    return a + b;
}

// Call it:
int total = Add(3, 4);
```

General pattern:

``` csharp
accessModifier returnType MethodName(parameters)
{
    // statements
    return value; // required for non-void methods
}
```

-   `void` means the method does not return a value.
-   Parameters are variables listed in the method definition.
-   Arguments are the actual values passed when calling it.
-   The return type must match the returned value.
-   A `static` method belongs to the class, not to an individual object.

``` csharp
static void SayHello(string name)
{
    Console.WriteLine($"Hello, {name}");
}
```

## 8. Classes and objects --- core OOP ideas

-   **Class:** a blueprint/type describing data and behavior.
-   **Object:** an instance created from a class.
-   **Field:** a variable stored inside a class.
-   **Property:** controlled access to an object's data.
-   **Method:** behavior an object can perform.
-   **Constructor:** special method that initializes a new object.

``` csharp
class Student
{
    // Field
    private string name;

    // Property
    public int Age { get; set; }

    // Constructor
    public Student(string studentName, int age)
    {
        name = studentName;
        Age = age;
    }

    // Method
    public void Introduce()
    {
        Console.WriteLine($"I'm {name}, age {Age}.");
    }
}

class Program
{
    static void Main()
    {
        Student student1 = new Student("Maya", 19);
        student1.Introduce();
        student1.Age = 20;
    }
}
**Getters and Setters**
``` Property	                Meaning
    { get; set; }	        //Can read and change
    { get; }	            //Can only read
    { private set; }	    //Publicly readable, but only the class can change it
    { get; private set; }	//Same as above


-   `new` creates an object and calls its constructor.
-   `Student` is the type; `student1` is a reference variable to the
    object.
-   Use `.` to access public members: `student1.Age`.
-   A class can have many objects, each with its own instance data.
```

## 9. Fields, properties, and constructors

**Field:** stores data inside a class, often kept `private`.

``` csharp
private double balance;
```

**Auto-property:**

``` csharp
public string Name { get; set; }
public int Id { get; private set; }
public double TaxRate { get; } // set during construction or initialization
```

-   `get` reads a property.
-   `set` changes a property.
-   `private set` means outside code can read it but cannot set it
    directly.
-   Properties help protect data and control how it is accessed.

**Constructor:**

``` csharp
public Book(string title)
{
    Title = title;
}
```

-   Constructor name must match the class name.
-   A constructor has no return type---not even `void`.
-   Constructors run when an object is created.
-   Constructors can be overloaded by using different parameter lists.
-   If you define no constructor, C# may provide a parameterless default
    constructor. Defining your own constructor means the compiler does
    not automatically add that parameterless one.

## 10. Access modifiers

  Modifier      Meaning
  ------------- -----------------------------------------------------
  `public`      Accessible from other code that can access the type
  `private`     Accessible only inside the containing type
  `protected`   Accessible inside the type and its derived types
  `internal`    Accessible within the same assembly/project

-   Prefer making fields `private` and exposing appropriate public
    properties or methods.
-   `private` is the default access level for class members when no
    modifier is specified.
-   Top-level classes are `internal` by default.

## 11. The four OOP principles

1.  **Encapsulation:** protect internal data and control access.
2.  **Abstraction:** expose important features while hiding
    implementation details.
3.  **Inheritance:** create a class based on another class.
4.  **Polymorphism:** the same base-type operation can behave
    differently for different object types.


## 12. Static vs. instance members

``` csharp
class Counter
{
    public static int TotalCreated = 0; // shared by the class
    public int Value = 0;               // belongs to each object
}
```

-   Static member: accessed through the class,
    e.g. `Counter.TotalCreated`.
-   Instance member: accessed through an object, e.g. `counter1.Value`.
-   A static method cannot directly access instance members because it
    has no current object (`this`).
-   `this` refers to the current object instance.

## 13. Exceptions and try/catch

``` csharp
try
{
    int number = int.Parse("abc");
}
catch (FormatException)
{
    Console.WriteLine("Invalid number format.");
}
```

-   `try` contains code that may throw an exception.
-   `catch` handles a matching exception.
-   `finally` runs whether or not an exception occurs (commonly used for
    cleanup).
-   Prefer `TryParse` for ordinary user input validation.

## 14. Remember...

-   `=` assigns; `==` compares.
-   `&&` = AND; `||` = OR; `!` = NOT.
-   Array indexes begin at `0`.
-   `Length` is used for arrays; `Count` is used for lists.
-   A constructor has the class name and no return type.
-   `void` methods do not return a value.
-   Use `new` to create an object.
-   `private` hides a member from outside the class; `public` exposes
    it.
-   `static` belongs to the class; non-static members belong to
    instances.
-   Read compiler errors carefully: they often point near the problem.
