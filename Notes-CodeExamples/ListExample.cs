// LISTS
// A List<T> stores multiple values like an array -- but it can GROW and SHRINK.
// The <T> means "List of T": you pick the type that goes inside the < >.
//   List<int>    -> a list of ints
//   List<string> -> a list of strings
// Requires: using System.Collections.Generic;  (usually included automatically)

// ARRAY vs LIST
// - Array: fixed size. Once you say new int[5], it is always length 5.
// - List:  dynamic size. Add and remove items any time.


// CREATING LISTS
// Empty list, ready to have items added:
List<string> employees = new List<string>();

// List created with starting values (collection initializer):
List<int> grades = new List<int> { 93, 85, 62, 74, 88 };


// ADDING AND REMOVING
employees.Add("Mark");             // add one item to the end
employees.Add("Sara");
employees.Add("Doug");
employees.Insert(1, "Joseph");     // insert at index 1; everything after shifts right
                                   // list is now: Mark, Joseph, Sara, Doug

employees.Remove("Doug");          // remove by VALUE (first match)
employees.RemoveAt(0);             // remove by INDEX (removes "Mark")
                                   // list is now: Joseph, Sara


// ACCESSING ITEMS (just like arrays -- index starts at 0)
Console.WriteLine(employees[0]);   // Outputs "Joseph"
employees[0] = "Josephine";        // change a value by index
Console.WriteLine(employees[^1]);  // index from the end -> Outputs "Sara"


// COUNT (note: it's .Count for a List, NOT .Length like an array)
Console.WriteLine(employees.Count); // Outputs 2


// USEFUL BUILT-IN METHODS
Console.WriteLine(grades.Contains(88)); // true  -- is the value in the list?
Console.WriteLine(grades.IndexOf(62));  // 2     -- what index is it at? (-1 if missing)
grades.Sort();                          // sorts in place: 62, 74, 85, 88, 93
grades.Clear();                         // removes ALL items; Count is now 0


// LOOPING THROUGH A LIST
List<string> fruits = new List<string> { "apple", "banana", "cherry" };

// for loop -- use when you need the index
for (int i = 0; i < fruits.Count; i++)
{
    Console.WriteLine($"Fruit #{i + 1}: {fruits[i]}");
}

// foreach loop -- cleaner when you just need each value (but you lose the index)
foreach (string fruit in fruits)
{
    Console.WriteLine(fruit);
}


// REMEMBER
// - Pick the item type up front: List<int>, List<string>, List<MyClass>, etc.
// - Use .Count for lists, .Length for arrays -- easy mistake to make.
// - .Add / .Remove / .Insert / .RemoveAt change the list's size at runtime.
// - Accessing an index that doesn't exist throws ArgumentOutOfRangeException.
// - A List is a great default when you don't know how many items you'll have.
