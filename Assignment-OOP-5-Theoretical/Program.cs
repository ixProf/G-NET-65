// ================= Part 01 : Theoretical Questions =================


/*

Q1 : What is an interface in C#? Why do we use interfaces instead of depending
on concrete classes directly? Mention at least three benefits.


An interface is a contract. It declares members (methods, properties, events)
without any implementation. Any class that implements the interface must
provide all of its members.

Example:

public interface IPrintable
{
    void Print();
}


Benefits:
1) Loose Coupling:
   Code depends on the abstraction (IPrintable), not on a concrete class,
   so the implementation can change without touching the code that uses it.

2) Polymorphism:
   Different classes can be treated the same way through the interface.
   BookingHelper.PrintAll(IPrintable[] items) prints tickets, receipts, ...
   without knowing their real types.

3) Multiple Implementation:
   A class can inherit from only one class, but can implement many interfaces.
   Ticket implements IPrintable, IBookable and ICloneable.

4) Testability:
   An interface can be replaced with a fake/mock in unit tests (and it is the
   base of Dependency Injection).

5) Extensibility:
   New types can be added without modifying existing code (Open/Closed Principle).

*/


/*

Q2 : Translator implements IEnglishSpeaker and IArabicSpeaker, both have Greet().


a) What is the problem with this design?

   Both interfaces are satisfied by ONE public Greet() method in the class.
   The code compiles, but both interfaces share the same implementation,
   so the class cannot say "Hello" for English and "Ahlan" for Arabic.
   It always prints "Hello / Ahlan".


b) How to fix it? What is this technique called?

   Explicit Interface Implementation.

   class Translator : IEnglishSpeaker, IArabicSpeaker
   {
       void IEnglishSpeaker.Greet()
       {
           Console.WriteLine("Hello");
       }

       void IArabicSpeaker.Greet()
       {
           Console.WriteLine("Ahlan");
       }
   }


c) Can we call translator.Greet() directly?

   No. It will not compile.
   Explicit implementations have no access modifier and are only visible
   through a reference of the interface type.

   Translator translator = new Translator();

   ((IEnglishSpeaker)translator).Greet();   // Hello
   ((IArabicSpeaker)translator).Greet();    // Ahlan

   or

   IEnglishSpeaker english = translator;
   english.Greet();

   IArabicSpeaker arabic = translator;
   arabic.Greet();

*/


/*

Q3 : Difference between shallow copy and deep copy.


Shallow Copy:
- Copies the object itself only.
- Value types are copied by value.
- Reference types are copied as references, so the original and the copy
  point to the SAME inner object in the heap.
- Used when the object contains only value types / immutable types (like string),
  or when sharing the inner objects is intended.


Deep Copy:
- Copies the object and all the objects it references (recursively).
- The copy is completely independent from the original.
- Used when we need a truly independent copy.


Risk of shallow copy with reference-type fields:
- Changing the inner object through the copy also changes the original
  (and the opposite), without any warning. This causes hidden bugs.

*/


/*

Q4 : Output of the code and why.


Output:

Dev - Testing
QA - Testing


Why:
MemberwiseClone() makes a shallow copy.

- Title is a string: e2.Title = "QA" only changes e2's own field,
  so e1.Title is still "Dev".

- Dept is a reference type: e1.Dept and e2.Dept point to the same Department
  object. So e2.Dept.Name = "Testing" changes the same object that e1 uses,
  and e1.Dept.Name becomes "Testing" too.

*/


// ================= End Of Theoretical Part =================
