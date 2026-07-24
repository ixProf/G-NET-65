// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;

//Q1();
//Q2();
//Q2_P2();
//Q3();
Q4();
#region  Enum
static void Q1()
{
    Console.WriteLine("Enter a day number (0-6)");
    int dayNumber = int.Parse(Console.ReadLine());

    if (dayNumber < 0 || dayNumber > 6)
        Console.WriteLine("Invalid day number");

    DayOfWeek day = (DayOfWeek)dayNumber;

    switch (day)
    {
        case DayOfWeek.Saturday:
        case DayOfWeek.Friday:
            Console.WriteLine("Weekend");
            break;
        default:
            Console.WriteLine("WorkDay");
            break;

    }
}
#endregion

#region  Array

static void Q2()
{
    Console.Write("Enter array size: ");
    int size = int.Parse(Console.ReadLine());
    int[] array = new int[size];

    for (int i = 0; i < size; i++)
    {
        Console.WriteLine("Enter array element {0}: ", i);
        array[i] = int.Parse(Console.ReadLine());
    }

    int sum = 0;
    int min = array[0];
    int max = array[0];

    for (int i = 0; i < size; i++)
    {
        sum += array[i];
        if(array[i] > max)
            max = array[i];
        if(array[i] < min)
            min = array[i];
    }
    double average = (double)sum / size;
    Console.WriteLine("\nResults:");
    Console.WriteLine($"Sum = {sum}");
    Console.WriteLine($"Average = {average}");
    Console.WriteLine($"Maximum = {max}");
    Console.WriteLine($"Minimum = {min}");

    Console.Write("Reverse Order: ");
    for (int i = size - 1; i >= 0; i--)
    {
        Console.Write(array[i] + " ");
    }
}

#endregion

#region  2D Array

static void Q2_P2()
{
    int[,] grades = new int[3, 4];
    for (int i = 0; i < 3; i++)
    {
        Console.WriteLine($"Enter Grades For Student {i+1}: ");
        for (int j = 0; j < 4; j++)
        {
            Console.WriteLine($"Subject {j+1}: ");
            grades[i, j] = int.Parse(Console.ReadLine());
        }
    }

    int totalSum = 0;
    Console.WriteLine("\nStudent AVG: ");
    for (int i = 0; i < 3; i++)
    {
        int sumStudent = 0;
        for (int j = 0; j < 4; j++)
        {
            sumStudent += grades[i, j];
        }
        double average = (double)sumStudent / 4;
        Console.WriteLine($"Studeent {i + 1} Avarage = {average}");

        totalSum += sumStudent;
    }
    double ClassAvg = (double)totalSum /(3*4);
    Console.WriteLine($"\nOverall Class Average = {ClassAvg}");
}
#endregion

#region  Methods

static void Q3()
{
    Console.Write("Enter first number: ");
    double num1 = double.Parse(Console.ReadLine());
    Console.Write("Enter second number: ");
    double num2 = double.Parse(Console.ReadLine());
    Console.Write("Enter operation (+, -, *, /): ");
    char operation = char.Parse(Console.ReadLine());
    double result;
    switch (operation)
    {
        case '+':
            result = Add(num1, num2);
            Console.WriteLine($"Result = {result}");
            break;
        case '-':
            result = Subtract(num1, num2);
            Console.WriteLine($"Result = {result}");
            break;
        case '*':
            result = Multiply(num1, num2);
            Console.WriteLine($"Result = {result}");
            break;
        case '/':
            if (num2 == 0)
            {
                Console.WriteLine("Cannot divide by zero.");
            }
            else
            {
                result = Divide(num1, num2); Console.WriteLine($"Result = {result}");
            }
            break;
        default:
            Console.WriteLine("Invalid operation.");
            break;
    }
}

static double Add(double a, double b)
{
    return a + b;
}

static double Subtract(double a, double b)
{
    return a - b;
}

static double Multiply(double a, double b)
{
    return a * b;
}

static double Divide(double a, double b)
{
    return a / b;
}

#endregion

#region Methods 2

static void Q3_P2()
{
    Console.Write("Enter radius: ");
    double radius = double.Parse(Console.ReadLine());
    double area;
    double circumference;
    CalculateCircle(radius, out area, out circumference);
    Console.WriteLine($"Area = {area}");
    Console.WriteLine($"Circumference = {circumference}");
}
static void CalculateCircle(double radius, out double area, out double circumference)
{
    area = Math.PI * radius * radius;
    circumference = 2 * Math.PI * radius;
}

#endregion

#region  Q4

static void Q4()
{
    int[] scores = new int[5];

    for (int i = 0; i < scores.Length; i++)
    {
        Console.Write($"Enter score for Student {i + 1}: ");
        scores[i] = int.Parse(Console.ReadLine());
    }

    Console.WriteLine("\nStudent Grades:");

    for (int i = 0; i < scores.Length; i++)
    {
        Grade grade = GetGrade(scores[i]);
        Console.WriteLine($"Student {i + 1}: Score = {scores[i]}, Grade = {grade}");
    }

    double average = CalculateAverage(scores);

    GetMinMax(scores, out int min, out int max);

    Console.WriteLine($"\nClass Average = {average}");
    Console.WriteLine($"Minimum Score = {min}");
    Console.WriteLine($"Maximum Score = {max}");
}

static Grade GetGrade(int score)
{
    if (score >= 90)
        return Grade.A;
    else if (score >= 80)
        return Grade.B;
    else if (score >= 70)
        return Grade.C;
    else if (score >= 60)
        return Grade.D;
    else
        return Grade.F;
}

static double CalculateAverage(int[] scores)
{
    int sum = 0;

    for (int i = 0; i < scores.Length; i++)
    {
        sum += scores[i];
    }

    return (double)sum / scores.Length;
}
static void GetMinMax(int[] scores, out int min, out int max)
{
    min = scores[0];
    max = scores[0];

    for (int i = 1; i < scores.Length; i++)
    {
        if (scores[i] < min)
            min = scores[i];

        if (scores[i] > max)
            max = scores[i];
    }
}

#endregion

enum Grade
{
    A,
    B,
    C,
    D,
    F
}
public enum DayOfWeek
{
    Saturday,
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
}

