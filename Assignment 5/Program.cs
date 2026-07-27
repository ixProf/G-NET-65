// See https://aka.ms/new-console-template for more information

// Question 1
// ---------------------------------------------
Student s1 = new Student();
s1.Name = "Ali";

Student s2 = s1;
s2.Name = "Ahmed";

Console.WriteLine(s1.Name); // Ahmed
Console.WriteLine(s2.Name); // Ahmed

Point p1;
p1.X = 10;
p1.Y = 20;

Point p2 = p1;
p2.X = 50;

Console.WriteLine(p1.X); // 10
Console.WriteLine(p2.X); // 50
// -------------------------------------------------------
// Question 2
Person p = new Person();

p.Name = "Mahmoud";   // Allowed

// p.Age = 20;        // Age is private

p.SetAge(20);
p.Display();

// --------------------------------------------------------

/*
 * Class (Reference Type):
   Stored by reference.
   When assigned to another variable, both variables refer to the same object.
   Changes made through one variable affect the other.

* Struct (Value Type):
   Stored by value.
   When assigned to another variable, a copy is created.
   Changes made to the copy do not affect the original.
*/

#region  Question 1
class Student
{
    public string Name;
}
struct Point
{
    public int X;
    public int Y;
}

#endregion
#region  Question 2
/*
 * Access modifiers determine where a class member can be accessed.
 * public
        Accessible from anywhere in the program.
        Used for members that should be available outside the class.
 * private
        Accessible only inside the same class.
        Used to hide internal data and protect it from direct access.
 */
class Person
{
    public string Name;
    private int Age;

    public void SetAge(int age)
    {
        Age = age;
    }

    public void Display()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}
#endregion

#region Question 3 and 4
/*
 * Open Ridar.
   Right Click on Solution
   Click on New Project
   Select Class Library (.NET).
   Enter the project name and click Create.
   Add your classes to the library.

   public class Calculator
   {
       public int Add(int x, int y)
       {
           return x + y;
       }
   }
   Create or open another project.
   Right-click the project and select Add → Project Reference.
   Choose the Class Library project and click OK.
   Import the library namespace using 'using'.
   Create an object and use its methods.


   using MyLibrary;

   class Program
   {
       static void Main()
       {
           Calculator calc = new Calculator();

           Console.WriteLine(calc.Add(5, 3));
       }
   }
 */

/*
 * A class library is a project that contains reusable classes, methods, and other code that can be shared by multiple applications.

   we use class libraries due to

   Code Reusability: Write the code once and use it in many projects.
   Easy Maintenance: Update the library in one place instead of changing the same code in multiple projects.
   Better Organization: Keep business logic separate from the user interface.
   Team Collaboration: Different developers can work on different libraries independently.
   Reduced Duplication: Avoid writing the same code repeatedly.
   
 */

#endregion