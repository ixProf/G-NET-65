// ================= Part 01 : Theoretical Questions =================


/*

Q1 : What is abstraction in OOP? How is it different from encapsulation?
Give a real-world example that shows the difference.


Abstraction:
- Showing only WHAT an object does and hiding HOW it does it.
- It is a design-level idea: focus on the essential features, hide the complexity.
- Implemented with abstract classes and interfaces.

Encapsulation:
- Wrapping data and the code that works on it together, and protecting the data
  from direct outside access.
- It is an implementation-level idea: control access to the internal state.
- Implemented with access modifiers (private, protected) and properties.


Real-world example: Coffee Machine

- Abstraction: the user just presses the "Espresso" button. He does not know
  (and does not need to know) how the machine heats the water or grinds the beans.

- Encapsulation: the water temperature and pressure are internal values.
  The user cannot set them directly, they can only be changed through the
  controls the machine allows. This protects the machine from a wrong state.


Difference in one line:
Abstraction hides complexity (what you see), encapsulation hides/protects data (what you can touch).

*/


/*

Q2 : Difference between an abstract class and an interface (at least four).
When to choose one over the other?


1) Inheritance:
   - A class can inherit from only ONE abstract class.
   - A class can implement MANY interfaces.

2) State and constructors:
   - Abstract class can have fields and constructors.
   - Interface cannot have instance fields or constructors.

3) Implementation:
   - Abstract class can mix abstract members and concrete (implemented) members.
   - Interface is mainly a contract with no implementation
     (default implementations exist since C# 8 but are rarely used).

4) Access modifiers:
   - Abstract class members can be public, protected, private, ...
   - Interface members are public by default.

5) Relationship:
   - Abstract class = "is-a" (Standard IS A Ticket), for closely related types.
   - Interface = "can-do" (Ticket CAN BE printed), for a capability.


When to choose:
- Abstract class: related classes that share code/state and a common base
  (Ticket -> Standard, VIP, IMAX).
- Interface: a capability that unrelated classes can share (IPrintable for tickets,
  receipts, ...), or when a class needs more than one contract.

*/


/*

Q3 : Appliance code.


a) Can we write: Appliance a = new Appliance("LG"); ?

   No. Appliance is abstract, and an abstract class cannot be instantiated
   (compile error CS0144). It can only be used as a base class or as a reference type:

   Appliance a = new WashingMachine("LG");   // OK


b) Difference between the three methods:

   - PowerConsumption() is abstract:
     Every appliance consumes a different amount, and there is no meaningful default.
     So every child is forced to provide its own implementation.

   - Status() is virtual:
     There is a sensible default ("Standby"), but some children need something
     different. The child MAY override it (WashingMachine does, Toaster does not).

   - Label() is concrete:
     The format is the same for all appliances and must not change. It just uses
     PowerConsumption(), which is resolved at runtime for each child.
     Writing it once in the base class avoids repeating it.


c) Calling Status() on a Toaster:

   Returns "Standby".
   Toaster does not override Status(), so the virtual method from Appliance is used.

*/


/*

Q4 : Calculator code.


a) What is a partial class? Why split Calculator into two files?

   A partial class is one class whose definition is split across multiple files using
   the partial keyword. The compiler merges all parts into a single class.

   Reasons to split:
   - Organize a big class by responsibility (core logic in one file, logging in another).
   - Several developers can work on different files without conflicts.
   - Separate generated code from hand-written code (Designer files, EF, ...).


b) What is a partial method? What if OnCalculated() implementation is deleted?

   A partial method has a declaration in one part and an optional implementation
   in another part. (The classic form is implicitly private, returns void,
   and has no access modifier.)

   If the implementation in Calculator.Logging.cs is deleted, the code STILL compiles.
   When no implementation exists, the compiler removes the declaration and every call
   to it, so nothing runs and there is no error.
   (Exception: partial methods with an access modifier or a return type, C# 9+,
   must have an implementation.)


c) What is an extension method? What are the three rules?

   An extension method adds a new method to an existing type without modifying
   its source code or inheriting from it. It is called like an instance method.

   Rules:
   1) It must be defined inside a static class (non-generic and not nested).
   2) The method itself must be static.
   3) The first parameter must have the this keyword, and its type is the type being extended.
   (The namespace of the static class must also be imported with using.)


d) What will this code print?

   Calculator calc = new Calculator();
   double result = calc.Add(19.5, 0.5);
   Console.WriteLine(result.ToCurrency());

   Output:

   Log: result = 20
   $20.00

   Why:
   Add() calculates 19.5 + 0.5 = 20, then calls OnCalculated(20), which prints
   "Log: result = 20" (double 20 is printed as 20). Then ToCurrency() formats
   the value with F2 (two decimal places), so it prints $20.00.

*/


// ================= End Of Theoretical Part =================
