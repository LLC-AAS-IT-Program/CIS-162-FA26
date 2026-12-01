// LISTS + INTERFACES (a powerful C# combo)
// Separately you've seen:
//   - List<T>    -> stores many values and can grow/shrink
//   - interface  -> a contract saying WHAT a type can do, not HOW
// Put them together with List<ISomething> and you get a single list that can
// hold DIFFERENT classes at the same time -- as long as they share a contract.

// WHY THIS IS USEFUL
// You can loop over the whole list and call the SAME methods on every item,
// without caring which concrete class each item actually is. The interface
// guarantees those methods exist.


// THE CONTRACT
// Every animal must be able to speak and expose its name.
public interface IAnimal
{
    string Name { get; }
    string Speak();
}


// DIFFERENT CLASSES, SAME CONTRACT
// Each class implements IAnimal its own way.
public class Dog : IAnimal
{
    public string Name { get; }
    public Dog(string name) { Name = name; }
    public string Speak() => "Woof";
}

public class Cat : IAnimal
{
    public string Name { get; }
    public Cat(string name) { Name = name; }
    public string Speak() => "Meow";
}

public class Cow : IAnimal
{
    public string Name { get; }
    public Cow(string name) { Name = name; }
    public string Speak() => "Moo";
}


// THE COMBO: a List whose item type is the INTERFACE
// Because Dog, Cat, and Cow all implement IAnimal, they can ALL live in the
// same List<IAnimal> -- even though they are three different classes.
List<IAnimal> farm = new List<IAnimal>
{
    new Dog("Rex"),
    new Cat("Whiskers"),
    new Cow("Bessie")
};

// You can still Add more later, just like any other list.
farm.Add(new Dog("Buddy"));


// LOOPING: treat every item the same
// We only know each item is an IAnimal, so Name and Speak() are guaranteed.
// We do NOT need to know (or check) whether it's a Dog, Cat, or Cow.
foreach (IAnimal animal in farm)
{
    Console.WriteLine($"{animal.Name} says {animal.Speak()}");
}
// Output:
// Rex says Woof
// Whiskers says Meow
// Bessie says Moo
// Buddy says Woof


// PASSING THE LIST AROUND
// A method can accept List<IAnimal> and work with any mix of animals.
// This is "polymorphism": one piece of code, many underlying types.
static void MakeNoise(List<IAnimal> animals)
{
    foreach (IAnimal a in animals)
    {
        Console.WriteLine(a.Speak());
    }
}

MakeNoise(farm); // Woof, Meow, Moo, Woof


// FILTERING BY ACTUAL TYPE (when you DO care which class it is)
// Sometimes you want only the Dogs. Use the "is" keyword to check the real type.
foreach (IAnimal animal in farm)
{
    if (animal is Dog dog) // true only for Dog items; "dog" is that item as a Dog
    {
        Console.WriteLine($"{dog.Name} is a dog");
    }
}
// Output:
// Rex is a dog
// Buddy is a dog


// REMEMBER
// - List<IAnimal> holds ANY class that implements IAnimal -- mix freely.
// - The interface guarantees which members you can call on every item.
// - This is polymorphism: write the loop once, it works for all types.
// - Use "if (item is Dog d)" when you need to single out a specific class.
// - You still cannot do "new IAnimal()" -- you add concrete objects (new Dog(...)).
