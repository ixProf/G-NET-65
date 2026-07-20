// See https://aka.ms/new-console-template for more information

using System.Globalization;
using System.Diagnostics;
using System.Text;


Q1();
Console.WriteLine("-------------------");
Q2();
Q3();
Q3_V2();
Q4();
Q5();
Q6();

#region  Q1
static void Q1()
{
    // This code is inefficient
    /*
    string productList = "";
    for (int i = 1; i <= 5000; i++)
    {
        productList += i + " ";
    }
    */

    //because strings in C# are immutable (cannot be modified after they are created).
    /* every loop c# performs:
     * Creates a new string that contains the old value plus the new number.
     * Copies all characters from the old string into the new string.
     * Appends the new value.
     * Discards the old string, which later becomes garbage collected
     */

    // using stringBuilder
    /*
    StringBuilder productList2 = new StringBuilder();
    for (int i = 1; i <= 5000; i++)
    {
        productList2.Append(i + " ");
    }
    string Result = productList2.ToString();
    */

    // string builder using internal buffer
    // avoids creating thousands of temp strings
    // allocates memory only when the buffer needs to grow
    // fast for repeated concatenations

    // Comparing
    Stopwatch stopwatch = Stopwatch.StartNew();
    string productList = "";
    for (int i = 1; i <= 5000; i++)
    {
        productList += i + " ";
    }
    stopwatch.Stop();

    Stopwatch stopwatch2 = Stopwatch.StartNew();
    StringBuilder productList2 = new StringBuilder();
    for (int i = 1; i <= 5000; i++)
    {
        productList2.Append(i + " ");
    }
    string Result = productList2.ToString();

    stopwatch2.Stop();
    Console.WriteLine($"String Concatenation: {stopwatch.ElapsedMilliseconds} ms");
    Console.WriteLine($"StringBuilder:        {stopwatch2.ElapsedMilliseconds} ms");

    // OUTPUT
    //String Concatenation: 24 ms
    //StringBuilder:        0 ms

}
#endregion
#region Q2

static void Q2()
{
    Console.Write("Enter Age: ");
    int age = int.Parse(Console.ReadLine());

    Console.Write("Enter Day of Week (1-7) (6 = Friday, 7 = Saturday): ");
    int day = int.Parse(Console.ReadLine());

    Console.Write("Do you have a Student ID? (yes/no): ");
    string student = Console.ReadLine().ToLower();

    double price = 0;

    Console.WriteLine("\n----- Ticket Price -----");

    // Base Price
    if (age < 5)
    {
        price = 0;
        Console.WriteLine("Base Price: FREE");
    }
    else if (age >= 5 && age <= 12)
    {
        price = 30;
        Console.WriteLine("Base Price: 30 LE");
    }
    else if (age >= 13 && age <= 59)
    {
        price = 50;
        Console.WriteLine("Base Price: 50 LE");
    }
    else
    {
        price = 25;
        Console.WriteLine("Base Price: 25 LE");
    }

    if (price > 0 && (day == 6 || day == 7))
    {
        price += 10;
        Console.WriteLine("Weekend Price: +10 LE");
    }

    if (price > 0 && student == "yes")
    {
        double discount = price * 0.20;
        price -= discount;
        Console.WriteLine($"Student Discount (20%): -{discount:F2} LE");
    }

    Console.WriteLine("-------------------------------");
    Console.WriteLine($"Final Ticket Price: {price:F2} LE");
}

#endregion
#region  Q3 using Traditional Switch

static void Q3()
{
    string fileExtension = ".pdf";
    string filetype;

    switch (fileExtension)
    {
        case ".pdf":
            filetype = "PDF Document";
            break;
        case ".doc":
        case ".docx":
            filetype = "Word Document";
            break;
        case ".xls":
        case ".xlsx":
            filetype = "Excel File";
            break;
        case ".jpg":
        case ".png":
        case ".gif":
            filetype = "Image File";
            break;
        default:
            filetype = "Unknown File";
            break;
    }

    Console.WriteLine(filetype);
}
#endregion
#region Q3 using Modern Switch

static void Q3_V2()
{
    string fileExtension = ".pdf";
    string filetype = fileExtension switch
    {
        ".pdf" => "PDF Document",
        ".docx" or ".doc" => "Word Document",
        ".xlsx" or ".xls" => "Excel File",
        ".png" or ".jpg" or ".gif" => "Image file",
        _ => "Unknown File"

    };

    Console.WriteLine(filetype);
}


#endregion
#region Q4

static void Q4()
{
    int temp = 35;
    string weatherAdvice;

    weatherAdvice = temp < 0 ? "Freezing!" :
        temp < 15 ? "Cold, Wear a Jacket" :
        temp < 25 ? "Good" :
        temp < 35 ? "Warm. Drink water alot" : "Hot!!!";
    Console.WriteLine(weatherAdvice);
    // not more readable, i choose ternary operator when:
/*
 * There are only two possible outcomes
 * The condition is simple
 * Assigning a value
 */
}

#endregion
#region  Q5

static void Q5()
{
    int attempts = 0;
    bool ValidPass = false;

    do
    {
        Console.WriteLine("Enter Your Password: ");
        string password = Console.ReadLine();

        bool hasUpper = false;
        bool hasSpace = false;
        bool hasDigit = false;

        foreach (char c in password)
        {
            if (char.IsDigit(c))
                hasDigit = true;
            if (char.IsUpper(c))
                hasUpper = true;
            if (char.IsWhiteSpace(c))
                hasSpace = true;
        }
        bool ValidLen = password.Length >= 8;
        if (ValidLen && hasUpper && hasDigit)
        {
            Console.WriteLine("\nPassword Accepted!");
            ValidPass = true;
        }
        else
        {
            Console.WriteLine("\nInvalid Password:");

            if (!ValidLen)
                Console.WriteLine("- Password must be at least 8 characters.");

            if (!hasUpper)
                Console.WriteLine("- Password must contain at least one uppercase letter.");

            if (!hasDigit)
                Console.WriteLine("- Password must contain at least one digit.");

            if (hasSpace)
                Console.WriteLine("- Password must not contain spaces.");

            attempts++;

            if (attempts == 5)
            {
                Console.WriteLine("\nAccount locked.");
                break;
            }

            Console.WriteLine($"Remaining Attempts: {5 - attempts}\n");
        }

    } while (!ValidPass);
}

#endregion
#region Q6
static void Q6()
{
    int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
    Console.WriteLine("Failing Scores:");
    foreach (int score in scores)
    {
        if (score < 50)
        {
            Console.WriteLine(score);
        }
    }
    Console.WriteLine("\nFirst Score Above 90:");
    foreach (int score in scores)
    {
        if (score > 90)
        {
            Console.WriteLine(score);
            break;
        }
    }
    int sum = 0;
    int count = 0;

    foreach (int score in scores)
    {
        if (score >= 40)
        {
            sum += score;
            count++;
        }
    }

    double average = (double)sum / count;
    Console.WriteLine($"\nClass Average: {average:F2}");
    int gradeA = 0;
    int gradeB = 0;
    int gradeC = 0;
    int gradeD = 0;
    int gradeF = 0;

    foreach (int score in scores)
    {
        if (score >= 90)
            gradeA++;
        else if (score >= 80)
            gradeB++;
        else if (score >= 70)
            gradeC++;
        else if (score >= 60)
            gradeD++;
        else
            gradeF++;
    }

    Console.WriteLine("\nGrade Distribution:");
    Console.WriteLine($"A (90-100): {gradeA}");
    Console.WriteLine($"B (80-89):  {gradeB}");
    Console.WriteLine($"C (70-79):  {gradeC}");
    Console.WriteLine($"D (60-69):  {gradeD}");
    Console.WriteLine($"F (Below 60): {gradeF}");

}

#endregion