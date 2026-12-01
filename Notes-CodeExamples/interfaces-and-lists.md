# Interfaces & Lists (C#)

Quick-reference for three related topics. Each section links to a runnable code example in this folder.

| Topic | Code example |
| --- | --- |
| Interfaces | `InterfaceExample.cs` |
| Lists | `ListExample.cs` |
| Lists + Interfaces | `ListWithInterfaceExample.cs` |

---

## Interfaces

**When would I use this?** When several unrelated classes share an ability and you want to treat them the same way. An interface is a **contract**: it says *what* a class must do, not *how*.

- Members have **no body** — the implementing class writes the real code.
- By convention, interface names start with a capital `I` (`IShape`, `IAnimal`).
- A class can implement **many** interfaces: `class X : IA, IB`.
- You **cannot** write `new IShape()` — you create a concrete class instead.

```csharp
public interface IShape
{
    double GetArea();     // no body — just the promise
    string Name { get; }
}

public class Circle : IShape        // ": IShape" means "I implement this contract"
{
    private double _radius;
    public Circle(double radius) => _radius = radius;

    public string Name => "Circle";                        // must provide this
    public double GetArea() => Math.PI * _radius * _radius; // ...and this
}

IShape shape = new Circle(5);        // store a Circle in an IShape variable
Console.WriteLine(shape.GetArea());  // 78.53...

```

---

## Lists

**When would I use this?** When you need a collection that can **grow and shrink** (an array is fixed size).

- `List<T>` — pick the item type inside the `< >`: `List<int>`, `List<string>`.
- Use `.Count` for the number of items (arrays use `.Length`).
- Index access starts at **0**, same as arrays.

```csharp
List<string> fruits = new List<string> { "apple", "banana" };

fruits.Add("cherry");       // add to the end
fruits.Insert(0, "mango");  // insert at an index
fruits.RemoveAt(1);         // remove by index
fruits.Remove("cherry");    // remove by value

Console.WriteLine(fruits.Count);        // how many items
Console.WriteLine(fruits.Contains("mango")); // true

```

| Array | List |
| --- | --- |
| Fixed size | Grows / shrinks |
| `.Length` | `.Count` |
| `new int[5]` | `new List<int>()` |

---

## Lists + Interfaces (the powerful combo)

**When would I use this?** When you want **one list holding different classes** that share a contract, then loop over them calling the same methods — this is **polymorphism**.

A `List<IAnimal>` can hold a `Dog`, a `Cat`, and a `Cow` at the same time, because all three implement `IAnimal`.

```csharp
public interface IAnimal
{
    string Name { get; }
    string Speak();
}

public class Dog : IAnimal
{
    public string Name { get; }
    public Dog(string name) => Name = name;
    public string Speak() => "Woof";
}
// (Cat and Cow implemented the same way, each returning its own sound)

List<IAnimal> farm = new List<IAnimal>
{
    new Dog("Rex"),
    new Cat("Whiskers"),
    new Cow("Bessie")
};

// One loop handles every type — we only know each item is an IAnimal.
foreach (IAnimal animal in farm)
{
    Console.WriteLine($"{animal.Name} says {animal.Speak()}");
}
// Rex says Woof / Whiskers says Meow / Bessie says Moo

```

**Need a specific class back out?** Use the `is` pattern:

```csharp
if (animal is Dog dog)   // true only for Dog items
{
    Console.WriteLine($"{dog.Name} is a dog");
}

```

---

## Remember

- An interface is a **promise**; the class provides the **proof** (the code).
- Lists are **dynamic**; use `.Count`, not `.Length`.
- `List<ISomething>` lets **different classes share one list** — loop once, works for all.
- You can never do `new ISomething()`; add concrete objects (`new Dog(...)`).
- Use `if (item is Dog d)` when you need to single out a specific class.

