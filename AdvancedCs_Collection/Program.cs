using System;
using System.Collections.Generic;
using System.Linq;


#region Exercise 1 : Student Grade Manager

// List is used because:
// It allows storing multiple grades and provides
// useful methods like Sort, First, RemoveAll and Any.

List<int> grades = new List<int>
{
    85, 92, 78, 95, 88, 70, 100, 65
};


// Print the collection

Console.WriteLine("Grades:");

foreach (int grade in grades)
{
    Console.Write($"{grade} ");
}

Console.WriteLine();


// Count, First and Last

Console.WriteLine($"Count: {grades.Count}");
Console.WriteLine($"First Grade: {grades.First()}");
Console.WriteLine($"Last Grade: {grades.Last()}");


// Sort ascending

grades.Sort();

Console.WriteLine("\nSorted Grades:");

foreach (int grade in grades)
{
    Console.Write($"{grade} ");
}

Console.WriteLine();


// Get the first grade above 90

int firstAbove90 = grades.First(grade => grade > 90);

Console.WriteLine($"First grade above 90: {firstAbove90}");


// Get all grades below 75

List<int> failingGrades = grades
    .Where(grade => grade < 75)
    .ToList();

Console.WriteLine("Failing Grades:");

foreach (int grade in failingGrades)
{
    Console.Write($"{grade} ");
}

Console.WriteLine();


// Remove all failing grades

grades.RemoveAll(grade => grade < 75);

Console.WriteLine("Grades after removing failing grades:");

foreach (int grade in grades)
{
    Console.Write($"{grade} ");
}

Console.WriteLine();


// Check if any grade equals 100

bool has100 = grades.Any(grade => grade == 100);

Console.WriteLine($"Any grade equals 100: {has100}");


// Create List<string> with "Grade: X"

List<string> gradeLabels = grades
    .Select(grade => $"Grade: {grade}")
    .ToList();

Console.WriteLine("Grade Labels:");

foreach (string label in gradeLabels)
{
    Console.WriteLine(label);
}

#endregion


#region Exercise 2 : Leaderboard

// SortedDictionary is used because:
// It automatically keeps the entries sorted by key.

SortedDictionary<int, string> leaderboard =
    new SortedDictionary<int, string>();

leaderboard.Add(500, "Ahmed");
leaderboard.Add(200, "Sara");
leaderboard.Add(800, "Ali");
leaderboard.Add(350, "Mona");


// Print all entries

Console.WriteLine("\nLeaderboard:");

foreach (KeyValuePair<int, string> player in leaderboard)
{
    Console.WriteLine($"{player.Key} = {player.Value}");
}


// Access the first key and first value

KeyValuePair<int, string> firstPlayer = leaderboard.First();

Console.WriteLine($"First Key: {firstPlayer.Key}");
Console.WriteLine($"First Value: {firstPlayer.Value}");


// Check if score 500 exists

bool scoreExists = leaderboard.ContainsKey(500);

Console.WriteLine($"Score 500 exists: {scoreExists}");


// Safely get player with score 999

if (leaderboard.TryGetValue(999, out string? playerName))
{
    Console.WriteLine($"Player with score 999: {playerName}");
}
else
{
    Console.WriteLine("Player with score 999: Not Found");
}


// Remove player with score 200

leaderboard.Remove(200);

Console.WriteLine("Leaderboard after removing score 200:");

foreach (KeyValuePair<int, string> player in leaderboard)
{
    Console.WriteLine($"{player.Key} = {player.Value}");
}

#endregion


#region Exercise 3 : Phone Book

// Dictionary is used because:
// It stores data as Key -> Value.
// Name is the Key and phone number is the Value.

Dictionary<string, string> phoneBook =
    new Dictionary<string, string>
    {
        { "Ahmed", "01011111111" },
        { "Sara", "01022222222" },
        { "Ali", "01033333333" },
        { "Mona", "01044444444" }
    };


// Add a new contact using [] syntax

phoneBook["Omar"] = "01055555555";


// Try adding a duplicate using Add()

try
{
    phoneBook.Add("Ahmed", "01111111111");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Add Error: {ex.Message}");
}


// Try adding a duplicate using TryAdd()

bool added = phoneBook.TryAdd("Ahmed", "01111111111");

Console.WriteLine($"TryAdd succeeded: {added}");


// Search for a contact that doesn't exist

bool contactExists = phoneBook.ContainsKey("Youssef");

Console.WriteLine($"Youssef exists: {contactExists}");


// Get a contact with fallback

string phone = phoneBook.GetValueOrDefault("Youssef", "Not Found");

Console.WriteLine($"Youssef phone: {phone}");


// Print all Keys

Console.WriteLine("Keys:");

foreach (string name in phoneBook.Keys)
{
    Console.Write($"{name} ");
}

Console.WriteLine();


// Print all Values

Console.WriteLine("Values:");

foreach (string number in phoneBook.Values)
{
    Console.Write($"{number} ");
}

Console.WriteLine();

#endregion


#region Exercise 4 : Unique Email Validator

// HashSet is used because:
// It stores unique values and prevents duplicates.
// OrdinalIgnoreCase makes comparison case-insensitive.

HashSet<string> emails =
    new HashSet<string>(StringComparer.OrdinalIgnoreCase);

emails.Add("ahmed@test.com");
emails.Add("AHMED@test.com");
emails.Add("sara@test.com");
emails.Add("Sara@Test.Com");


// Print Count

Console.WriteLine($"\nEmail Count: {emails.Count}");


// Set A

HashSet<int> setA = new HashSet<int>
{
    1, 2, 3, 4, 5
};


// Set B

HashSet<int> setB = new HashSet<int>
{
    4, 5, 6, 7, 8
};


// UnionWith

HashSet<int> unionSet = new HashSet<int>(setA);

unionSet.UnionWith(setB);

Console.WriteLine("Union:");

foreach (int number in unionSet)
{
    Console.Write($"{number} ");
}

Console.WriteLine();


// IntersectWith

HashSet<int> intersectSet = new HashSet<int>(setA);

intersectSet.IntersectWith(setB);

Console.WriteLine("Intersection:");

foreach (int number in intersectSet)
{
    Console.Write($"{number} ");
}

Console.WriteLine();


// ExceptWith

HashSet<int> exceptSet = new HashSet<int>(setA);

exceptSet.ExceptWith(setB);

Console.WriteLine("Except:");

foreach (int number in exceptSet)
{
    Console.Write($"{number} ");
}

Console.WriteLine();


// IsSubsetOf

HashSet<int> smallSet = new HashSet<int>
{
    1, 2
};

bool isSubset = smallSet.IsSubsetOf(setA);

Console.WriteLine($"{{1, 2}} is subset of Set A: {isSubset}");

#endregion


#region Exercise 5 : Print Queue Simulator

// Queue is used because:
// It follows FIFO (First In, First Out).

Queue<string> printQueue = new Queue<string>();

printQueue.Enqueue("Report.pdf");
printQueue.Enqueue("Invoice.pdf");
printQueue.Enqueue("Letter.docx");
printQueue.Enqueue("Resume.pdf");
printQueue.Enqueue("Photo.jpg");


// Print queue contents

Console.WriteLine("\nPrint Queue:");

foreach (string document in printQueue)
{
    Console.WriteLine(document);
}

Console.WriteLine($"Count: {printQueue.Count}");


// Peek the next document

Console.WriteLine($"Next document: {printQueue.Peek()}");


// Process the queue

while (printQueue.Count > 0)
{
    string document = printQueue.Dequeue();

    Console.WriteLine($"Printing: {document}");
}


// TryDequeue on empty queue

bool dequeued = printQueue.TryDequeue(out string? nextDocument);

Console.WriteLine($"TryDequeue succeeded: {dequeued}");

#endregion


#region Exercise 6 : Browser History

// Stack is used because:
// It follows LIFO (Last In, First Out).

Stack<string> browserHistory = new Stack<string>();

browserHistory.Push("google.com");
browserHistory.Push("github.com");
browserHistory.Push("stackoverflow.com");
browserHistory.Push("youtube.com");
browserHistory.Push("claude.ai");


// Peek the current page

Console.WriteLine("\nCurrent Page:");

Console.WriteLine(browserHistory.Peek());


// Press Back 3 times

Console.WriteLine("\nGoing Back:");

for (int i = 0; i < 3; i++)
{
    string page = browserHistory.Pop();

    Console.WriteLine($"Leaving: {page}");
}


// Print current page

Console.WriteLine($"Current Page: {browserHistory.Peek()}");


// Empty the stack first

browserHistory.Pop();
browserHistory.Pop();


// TryPop on empty stack

bool popped = browserHistory.TryPop(out string? pageAfterEmpty);

Console.WriteLine($"TryPop succeeded: {popped}");

#endregion