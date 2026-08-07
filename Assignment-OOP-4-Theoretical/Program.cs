// ================= Part 01 : Theoretical Questions =================


/*

Q1 : What is the difference between static binding and dynamic binding?
When does each one happen?


Static Binding (Early Binding):
- Happens at Compile Time.
- The compiler decides which method will be called before running the program.
- It is used with:
    * Method Overloading
    * Static methods
    * Private methods
    * Non-virtual methods


Example:
void SetPrice(decimal price)
void SetPrice(decimal price, decimal multiplier)

The compiler chooses the correct method depending on parameters.


Dynamic Binding (Late Binding):
- Happens at Runtime.
- The CLR decides which method will be executed depending on the actual object type.
- It is used with Method Overriding using virtual and override keywords.


Example:

Ticket ticket = new VIPTicket();
ticket.PrintTicket();

The runtime calls VIPTicket PrintTicket() method.

*/


/*

Q2 : What is the difference between method overloading and method overriding?


Method Overloading:
- Same method name with different parameters.
- Happens inside the same class.
- It is Compile Time Polymorphism.
- Does not require inheritance.


Example:

public void SetPrice(decimal price)
{

}

public void SetPrice(decimal price, decimal multiplier)
{

}



Method Overriding:
- Child class provides a new implementation for a method from parent class.
- Requires inheritance.
- It is Runtime Polymorphism.
- Uses virtual and override keywords.


Example:

Parent Class:

public virtual void PrintTicket()
{

}


Child Class:

public override void PrintTicket()
{

}

*/


/*

Q3 : What keywords are used for Method Overriding?
What does each one mean?


1) virtual:
- Used in the parent class.
- Allows the child class to override the method.


Example:

public virtual void PrintTicket()
{

}



2) override:
- Used in the child class.
- Provides a new implementation for a virtual method from the parent.


Example:

public override void PrintTicket()
{

}



3) abstract:
- Used in an abstract class.
- Forces child classes to implement the method.


Example:

public abstract void PrintTicket();


*/


// ================= End Of Theoretical Part =================