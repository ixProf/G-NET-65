using System;

namespace OOP_Assignment
{
    // Q1 - a) Composition Relationship
    // A University has Departments.
    // If the University is deleted, Departments no longer exist.
    class University
    {
        private Department department;

        public University()
        {
            department = new Department();
        }
    }

    class Department
    {
    }


    // Q1 - b) Association Relationship
    // A Driver uses a Car.
    // The Driver does not own the Car.
    class Driver
    {
        public void Drive(Car car)
        {
            Console.WriteLine("Driver is using the car");
        }
    }

    class Car
    {
    }


    // Q1 - c) Inheritance Relationship
    // Dog is an Animal.
    class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating");
        }
    }

    class Dog : Animal
    {
    }


    // Q1 - d) Aggregation Relationship
    // A Team has Players.
    // If Team is deleted, Players still exist.
    class Team
    {
        public Player player;

        public Team(Player player)
        {
            this.player = player;
        }
    }

    class Player
    {
    }


    // Q1 - e) Dependency Relationship
    // A method receives Logger as a parameter
    // and uses it only inside the method.
    class Logger
    {
        public void Log()
        {
            Console.WriteLine("Logging...");
        }
    }

    class Service
    {
        public void Execute(Logger logger)
        {
            logger.Log();
        }
    }


    // Q2 - Access Modifiers and Sealed

    // Parent class with protected field
    class Parent
    {
        protected int number = 10;
    }


    // Child class in the same assembly can access protected member
    class Child : Parent
    {
        public void ShowNumber()
        {
            Console.WriteLine(number);
        }
    }


    // protected internal:
    // Accessible from the same assembly OR from derived classes in another assembly.

    // private protected:
    // Accessible only inside the same assembly AND derived classes.


    // sealed class example
    // Cannot be inherited
    sealed class FinalClass
    {
        public void Display()
        {
            Console.WriteLine("Sealed class object");
        }
    }


    class BaseClass
    {
        public virtual void Show()
        {
            Console.WriteLine("Base method");
        }
    }


    class DerivedClass : BaseClass
    {
        // sealed method prevents further overriding
        public sealed override void Show()
        {
            Console.WriteLine("Sealed method");
        }
    }

}