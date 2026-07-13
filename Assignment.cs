using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpAssignment
{
    #region Question 4: Class-level vs Method-level Scope

    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 4: CLASS-LEVEL VS METHOD-LEVEL SCOPE
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Explain the difference between class-level scope and method-level
    //    scope with examples.
    //
    // ══════════════════════════════════════════════════════════════════════
    class Student
    {
        public int StudentID = 304; // Class Level Variable
        public string StudentName = "Mahmoud"; // Class Level Variable

        public void DisplayDetails()
        {
            int age = 20;
            Console.WriteLine(StudentID);
            Console.WriteLine(StudentName);
            Console.WriteLine(age); // Accessible here
        }

        public void ShowAge()
        {
            // Console.WriteLine(age); // Error: age does not exist here
        }
    }

    #endregion

    class Program
    {
        // Class-level field for scope demonstrations
        static int classField = 100;

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           C# FUNDAMENTALS - ASSIGNMENT WITH ANSWERS                ║");
            Console.WriteLine("║                      20 Questions                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");


            #region Question 1: Regions

            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 2: REGIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the purpose of #region and #endregion directives in C#?
            //    How do they help in code organization?
            //
            // ══════════════════════════════════════════════════════════════════════

            //Nested Region Example

            #region User Class

            #region Fields

            string name = "Mahmoud";
            int age = 2;

            #endregion

            #region Methods

            void Display()
            {
                Console.WriteLine(name);
            }

            #endregion

            #endregion





            Console.WriteLine("\n" + new string('-', 70) + "\n");

            #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit

            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 3: VARIABLE DECLARATION - EXPLICIT VS IMPLICIT
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between explicit and implicit variable
            //    declaration in C#? Provide examples of both.
            //
            // ══════════════════════════════════════════════════════════════════════



            // EXPLICIT DECLARATION
            int NUM = 20;
            // IMPLICIT DECLARATION
            var Phone = 01030664607;

            #endregion

            #region Question 3: Constants

            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CONSTANTS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write the syntax for declaring a constant in C#. Why would you use
            //    a constant instead of a regular variable?
            //
            // ══════════════════════════════════════════════════════════════════════

            // Constant examples
            const float pi = 3.14159f;

            #endregion

            #region Question 5: Block-level Scope

            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 5: BLOCK-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is block-level scope? Give an example showing a variable that
            //    is only accessible within a specific block.
            //
            // ══════════════════════════════════════════════════════════════════════
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }

            // Console.WriteLine(i); -> ERROR!

            #endregion

            #region Question 6: Variable Lifetime - Local vs Static

            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 6: VARIABLE LIFETIME - LOCAL VS STATIC
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is variable lifetime? Explain the lifetime of local variables
            //    vs static variables.
            //
            // ══════════════════════════════════════════════════════════════════════
            static void Show()
            {
                int number = 10; // Local variable -> Created each time when call method

                Console.WriteLine(number);
            }

            Display();

            class Counter
            {
                static int count =
                0; // Static Variable -> Created Once

                public void Increase()
                {
                    count++;
                    Console.WriteLine(count);
                }
            }
            Counter c1 = new Counter();
            Counter c2 = new Counter();

            c1.Increase(); // 1
            c2.Increase(); // 2

        #endregion

        #region Question 7: Garbage Collector

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 7: GARBAGE COLLECTOR
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: What is the Garbage Collector in C#? How does it affect the
        //    lifetime of objects?
        //
        // ══════════════════════════════════════════════════════════════════════

        // Answer: The Garbage Collector (GC) is an automatic memory management system in C# that is responsible for allocating and releasing memory for objects created on the managed heap.


        #endregion

        #region Question 8: Variable Shadowing

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 8: VARIABLE SHADOWING
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: What is variable shadowing in C#? Does C# allow shadowing in
        //    nested blocks within the same method?
        //
        // ══════════════════════════════════════════════════════════════════════

        // we can Shadowing the variable by Local Variables and this Keyword

        private string name2 = "Ahmed"; // Class-level variable

        public void Display2()
        {
            string name3 = "Mahmoud"; // Local variable shadows class variable

            Console.WriteLine(name2);
        }

        // Using this Keyword
        private string name3 = "Ahmed";

        public void Display()
        {
            string name3 = "Mahmoud";

            Console.WriteLine(name3); // Mahmoud
            Console.WriteLine(this.name3); // Ahmed
        }


        #endregion

        #region Question 9: C# Naming Rules

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 9: C# NAMING RULES
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: List five rules that must be followed when naming variables in C#.
        //
        // ══════════════════════════════════════════════════════════════════════

        /*
         * The variable name must start with a letter or underscore
         * Variable names cannot contain spaces or special characters
         * Variable names cannot be C# reserved keywords unless using @ (not recommanded)
         * Variable names are case-sensitive
         * Variable names should be meaningful and descriptive
         */

        #endregion

        #region Question 10: Naming Conventions

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 10: NAMING CONVENTIONS
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: What naming conventions are recommended for: (a) local variables,
        //    (b) class names, (c) constants?
        //
        // ══════════════════════════════════════════════════════════════════════

        // Local Variable: Use camelCase. => int unitStock = 9;
        // Class Name: Use PascalCase. => CompanyEmpolyee
        // Constants: Use UPPER_CASE_WITH_UNDERSCORES => PI , MAX_VALUE

        #endregion

        #region Question 11: Error Types

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 11: ERROR TYPES
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Compare and contrast syntax errors, runtime errors, and logical
        //    errors. Provide an example of each.
        //
        // ══════════════════════════════════════════════════════════════════════

        // Syntax Error

        //int UserNum = 10 -> Missing ;
        //Console.WriteLine(UserNum);

        // Runtime Error
        int x = 10;
        int y = 0;
        int result = x / y; // DivideByZeroException (Run Time Error)


        #endregion

        #region Question 12: Exception Handling Importance

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 12: EXCEPTION HANDLING IMPORTANCE
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Why is exception handling important in C#? What would happen if
        //    you don't handle exceptions?
        //
        // ══════════════════════════════════════════════════════════════════════

        try{
            int s = 10/0
        }
        catch(DivideByZeroException)
    {
        Console.WriteLine("Cannot divide by zero.");
    }
    // Without the try-catch block, the program would throw a DivideByZeroException and stop executing.

        #endregion

        #region Question 13: try-catch-finally

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 13: TRY-CATCH-FINALLY
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Write a code example demonstrating try-catch-finally. Explain when
        //    the finally block executes.
        //
        // ══════════════════════════════════════════════════════════════════════
    try
    {
        int result = 10 / 0;
        Console.WriteLine(result);
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Error: Cannot divide by zero.");
    }
    finally
    {
        Console.WriteLine("Finally block executed.");
    }
    /*
     * The finally block always executes after the try and catch blocks, regardless of whether:

       An exception occurs.
       No exception occurs.
       The exception is caught.
     */
        #endregion

        #region Question 14: Common Built-in Exceptions

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 14: COMMON BUILT-IN EXCEPTIONS
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: List and explain five common built-in exceptions in C# with
        //    scenarios when each would occur.
        //
        // ══════════════════════════════════════════════════════════════════════
    /*
     * DivideByZeroException -> Occurs when attempting to divide a number by zero
     * NullReferenceException -> Occurs when trying to access a member of an object that is null
     * IndexOutOfRangeException -> Occurs when accessing an array or collection with an invalid index
     * FormatException -> Occurs when data is in an invalid format during conversion (Parsing string to int for example)
     * InvalidOperationException -> Occurs when a method call is invalid for the object's current state
     */
        #endregion

        #region Question 15: Multiple catch Blocks

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 15: MULTIPLE CATCH BLOCKS
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Why is the order of catch blocks important when handling multiple
        //    exceptions? Write code showing correct ordering.
        //
        // ══════════════════════════════════════════════════════════════════════

        // Specific Exception Come before general exception
    try
    {
        int result = 10 / 0;
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("Cannot divide by zero.");
    }
    catch (Exception)
    {
        Console.WriteLine("An unexpected error occurred.");
    }
        #endregion

        #region Question 16: throw Keyword

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 16: THROW KEYWORD
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: What is the difference between 'throw' and 'throw ex' when
        //    re-throwing an exception? Which one preserves the stack trace?
        //
        // ══════════════════════════════════════════════════════════════════════

        // Throw: Throw the same exception again and keeps the original stack trace
        // Throw ex: Throw the exception again but "resets" the stack trace, making it harder to find where the error originally happened.
        #endregion

        #region Question 17: Stack and Heap Memory

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 17: STACK AND HEAP MEMORY
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Explain the differences between Stack and Heap memory in C#.
        //    What types of data are stored in each?
        //
        // ══════════════════════════════════════════════════════════════════════

        // Stack:
    /*
     * Stores value types and local variables
     * Memory is allocated and removed automatically when a method ends
     * Faster access.
     */

        // Heap
    /*
     * Stores reference type objects
     * Memory is managed by the Garbage Collector
     * Slower than stack
     */

        #endregion

        #region Question 18: Value Types vs Reference Types

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 18: VALUE TYPES VS REFERENCE TYPES
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Write a code example showing how value types and reference types
        //    behave differently when assigned to another variable.
        //
        // ══════════════════════════════════════════════════════════════════════

            // Value Type
            int x = 10;
            int y = x;
            y = 20;
            Console.WriteLine("x = " + x); // 10
            Console.WriteLine("y = " + y); // 20

            // Reference Type
            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = arr1;

            arr2[0] = 100;
            Console.WriteLine("arr1[0] = " + arr1[0]); // 100
            Console.WriteLine("arr2[0] = " + arr2[0]); // 100
        #endregion

        #region Question 19: Object in C#

        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 19: OBJECT IN C#
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: Why is 'object' considered the base type of all types in C#?
        //    What methods does every type inherit from System.Object?
        //
        // ══════════════════════════════════════════════════════════════════════

        /*
         * object is the root (base) type of all C# types.
         * Every type inherits methods like ToString(), Equals(), GetHashCode(), and GetType()
         */
        #endregion

    }
}