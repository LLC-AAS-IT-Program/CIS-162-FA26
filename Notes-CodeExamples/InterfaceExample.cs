// INTERFACES
// A contract that says WHAT a class must do, but not HOW it does it.
// An interface lists members (methods/properties) with no body.
// Any class that "implements" the interface MUST provide the actual code.

// WHY USE THEM?
// - Lets unrelated classes be treated the same way if they share a capability.
// - Lets you swap implementations without changing the code that uses them.
// - By convention, interface names start with a capital "I" (e.g. IAnimal, IShape).


// DEFINING AN INTERFACE
// Notice: no method bodies, no fields, no access modifiers on the members.
public interface IShape
{
    double GetArea();        // every shape must know how to calculate its area
    double GetPerimeter();   // ...and its perimeter
    string Name { get; }     // a read-only property every shape must expose
}


// IMPLEMENTING AN INTERFACE
// Use a colon after the class name: "class Circle : IShape".
// The class MUST define every member the interface declared, or it won't compile.
public class Circle : IShape
{
    private double _radius;

    public Circle(double radius)
    {
        _radius = radius;
    }

    public string Name => "Circle";                       // satisfies the Name property
    public double GetArea() => Math.PI * _radius * _radius; // satisfies GetArea()
    public double GetPerimeter() => 2 * Math.PI * _radius;  // satisfies GetPerimeter()
}

// A completely different shape can implement the SAME contract its own way.
public class Rectangle : IShape
{
    private double _width;
    private double _height;

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public string Name => "Rectangle";
    public double GetArea() => _width * _height;
    public double GetPerimeter() => 2 * (_width + _height);
}


// USING THE INTERFACE
// The big payoff: you can treat Circle and Rectangle as the same TYPE (IShape),
// because both promise to have GetArea(), GetPerimeter(), and Name.

// A variable typed as the interface can hold ANY class that implements it.
IShape shape = new Circle(5);
Console.WriteLine($"{shape.Name} area: {shape.GetArea():F2}"); // Circle area: 78.54

// Because they share a contract, you can store different shapes together
// and loop over them without caring which concrete class each one is.
IShape[] shapes = { new Circle(2), new Rectangle(3, 4) };

foreach (IShape s in shapes)
{
    // We don't know (or care) if s is a Circle or Rectangle here --
    // we only know it's an IShape, so GetArea() is guaranteed to exist.
    Console.WriteLine($"{s.Name}: area = {s.GetArea():F2}, perimeter = {s.GetPerimeter():F2}");
}
// Output:
// Circle: area = 12.57, perimeter = 12.57
// Rectangle: area = 12.00, perimeter = 14.00


// REMEMBER
// - An interface is a PROMISE; the class provides the PROOF (the real code).
// - A class can implement MANY interfaces (comma-separated): "class X : IA, IB".
// - You cannot create an interface directly: "new IShape()" is illegal.
//   You create a concrete class and store it in an interface-typed variable.
// - Interface vs. abstract class: an interface says WHAT (no code); think of it
//   as a checklist of abilities a class must be able to perform.
