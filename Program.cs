using System;

namespace Assignment_2
{
    class Program
    {
        static void Main(string[] args)
        {

        }

        #region Q1 - Casting double to int
        static void Q1()
        {
            Console.WriteLine("=== Q1 ===");

            double d = 9.99;
            int x = (int)d;
            Console.WriteLine(x); // prints 9

            // Explanation:
            // (int)d is an EXPLICIT numeric cast from double to int.
            // This cast TRUNCATES the fractional part, it does NOT round.
            // 9.99 -> the decimal part (.99) is simply cut off -> 9.

        }
        #endregion

        #region Q2 - Integer division vs double result
        static void Q2()
        {
            Console.WriteLine("\n=== Q2 ===");

            // NOTE: as written, "double d2 = n / 2;" actually DOES compile in C#,
            // because int -> double is an implicit conversion.
            // but there's a LOGIC error:
            // n / 2 is evaluated first as INTEGER division (5 / 2 = 2, the fractional part is dropped),
            //  and only THEN the int result (2)
            // is implicitly converted to double (2.0) before being stored.
            // So d2 ends up as 2, not the mathematically expected 2.5.

            // Smallest fix: cast ONE of the operands to double BEFORE the
            // division happens, so the division itself is done in floating point.
            int n = 5;
            double d2 = (double)n / 2; // cast n to double first
            Console.WriteLine(d2); // prints 2.5
        }
        #endregion

        #region Q3 - Reading an int from user input
        static void Q3_Explanation()
        {
            Console.WriteLine("\n=== Q3 ===");
            Console.WriteLine("Correct line: int age = int.Parse(Console.ReadLine());");

            // Console.ReadLine() always returns a string (or null).
            // int.Parse converts that string into an int.
            // Example (not actually reading input here, just demonstrating the line):
            // int age = int.Parse(Console.ReadLine());
            //
            // Safer alternative (won't crash on bad input):
            // if (int.TryParse(Console.ReadLine(), out int age)) { ... }
        }
        #endregion

        #region Q4 - int.Parse throws FormatException on invalid input
        static void Q4()
        {
            Console.WriteLine("\n=== Q4 ===");
            try
            {
                string s = "12a";
                int x = int.Parse(s);
                Console.WriteLine(x);
            }
            catch (FormatException ex)
            {
                // Explanation:
                // "12a" is not a valid whole-number string (it contains a letter).
                // int.Parse throws a FormatException at runtime because it cannot
                // convert the entire string into a valid integer.
                Console.WriteLine($"FormatException caught: {ex.Message}");
            }
        }
        #endregion

        #region Q5 - Use TryParse to avoid the exception, print Invalid on failure
        static void Q5()
        {
            Console.WriteLine("\n=== Q5 ===");

            string s = "12a";

            if (int.TryParse(s, out int x))
            {
                Console.WriteLine(x);
            }
            else
            {
                Console.WriteLine("Invalid"); //-> prints "Invalid"
            }

            // TryParse never throws; it returns true/false and gives the
            // parsed value via the "out" parameter (0 if parsing failed).
        }
        #endregion

        #region Q6 - Unboxing an object that holds the exact matching type
        static void Q6()
        {
            Console.WriteLine("\n=== Q6 ===");

            object o = 10;      // boxing: the int 10 is wrapped inside an object
            int a = (int)o;     // unboxing: unwrap it back to int
            Console.WriteLine(a + 1); // prints 11

            // Explanation:
            // Unboxing with (int)o works because the object o was boxed from
            // an int in the first place - the runtime type inside the box
            // matches the cast type exactly (int -> int).
        }
        #endregion

        #region Q7 - Unboxing to the WRONG type throws InvalidCastException
        static void Q7()
        {
            Console.WriteLine("\n=== Q7 ===");

            object o = 10; // boxed as System.Int32

            try
            {
                long x = (long)o; // throws at runtime!
                Console.WriteLine(x);
            }
            catch (InvalidCastException ex)
            {
                // Explanation:
                // Unboxing requires an EXACT type match with what was boxed.
                // o holds a boxed int (Int32), not a boxed long (Int64).
                // (long)o tries to unbox it directly as long and fails,
                // throwing an InvalidCastException, even though int->long
                // is normally a perfectly safe implicit conversion.
                Console.WriteLine($"InvalidCastException caught: {ex.Message}");

                // The fix / correct handling: unbox to the ORIGINAL type
                // first, then convert that value to long.
                long fixedX = (long)(int)o;
                Console.WriteLine($"Fixed result: {fixedX}");
            }
        }
        #endregion

        #region Q8 - Safe object -> long conversion without exceptions
        static void Q8()
        {
            Console.WriteLine("\n=== Q8 ===");

            // Original code "long x = o;" doesn't even compile, because
            // there's no implicit conversion from object to long.
            // Fix: use a pattern-matching check ("is") instead of a direct
            // cast, so a failed conversion just falls back to -1 instead
            // of throwing any exception.

            object o = 10;

            long x = (o is int oi) ? oi : -1;
            Console.WriteLine(x); // prints 10

            object o2 = "not a number";
            long x2 = (o2 is int oi2) ? oi2 : -1;
            Console.WriteLine(x2); // prints -1
        }
        #endregion

        #region Q9 - Null-conditional operator on a null string
        static void Q9()
        {
            Console.WriteLine("\n=== Q9 ===");

            string? name = null;
            Console.WriteLine(name?.Length);
            // Explanation:
            // "?." is the null-conditional operator: if name is null, the
            // whole expression short-circuits to null WITHOUT throwing a
            // NullReferenceException, instead of trying to access .Length.
            // name?.Length has type int? (nullable int) and its value is null.
            // Console.WriteLine(null-int?) prints an empty line (nothing),
            // because a null nullable-value-type prints as an empty string.
        }
        #endregion

        #region Q10 - Null-conditional combined with null-coalescing
        static void Q10()
        {
            Console.WriteLine("\n=== Q10 ===");

            string? name2 = null;
            int length = name2?.Length ?? 0; // note: needs a semicolon here
            Console.WriteLine(length); // prints 0

            // Explanation of the process, step by step:
            // 1) name2?.Length -> name2 is null, so this evaluates to null
            //    (type int?), without throwing.
            // 2) The ?? (null-coalescing) operator then checks: is the left
            //    side null? Yes -> so it returns the right-hand value, 0.
            // 3) That 0 (a plain int) is stored in "length".
            // Result: 0 is printed.
        }
        #endregion

        #region Q11 - int.Parse(s ?? "0") only protects against null, not bad format
        static void Q11()
        {
            Console.WriteLine("\n=== Q11 ===");

            string? s = null;
            int x = int.Parse(s ?? "0");
            Console.WriteLine(x); // prints 0, this specific case "works"

            // What's actually wrong with calling this code "safe":
            // The ?? "0" only guards against s being NULL - it substitutes
            // "0" in that one case. But if s is a non-null, non-numeric
            // string (e.g. "abc" or ""), int.Parse will still throw a
            // FormatException, because ?? never even triggers (s isn't null).
            // So this pattern gives a false sense of safety.
            //
            // Better solution: use TryParse, which handles BOTH null and
            // invalid text safely, with no exceptions:
            if (int.TryParse(s, out int safeX))
                Console.WriteLine(safeX);
            else
                Console.WriteLine("Invalid (or null) input, defaulted safely");
        }
        #endregion

        #region Q12 - The null-forgiving operator (!) does NOT prevent runtime errors
        static void Q12()
        {
            Console.WriteLine("\n=== Q12 ===");

            string? s = null;

            try
            {
                Console.WriteLine(s!.Length);
            }
            catch (NullReferenceException ex)
            {
                // Explanation:
                // "!" is the null-forgiving operator. It only tells the
                // COMPILER "trust me, this isn't null" to silence nullable-
                // reference warnings at compile time. It has ZERO effect at
                // runtime. Since s really IS null here, accessing s.Length
                // still throws a NullReferenceException.
                Console.WriteLine($"NullReferenceException caught: {ex.Message}");

                // Correct handling: actually check for null (or use ?.):
                int len = s?.Length ?? 0;
                Console.WriteLine($"Safe length: {len}");
            }
        }
        #endregion

        #region Q13 - Convert.ToInt32(null) returns 0 instead of throwing
        static void Q13()
        {
            Console.WriteLine("\n=== Q13 ===");

            string? s = null;
            int x = Convert.ToInt32(s);
            Console.WriteLine(x); // prints 0

            // Explanation:
            // Unlike int.Parse, Convert.ToInt32 has special handling for a
            // null string argument: it treats null as 0 and returns 0
            // directly, instead of throwing an exception.
        }
        #endregion

        #region Q14 - int.Parse(null) vs Convert.ToInt32(null)
        static void Q14()
        {
            Console.WriteLine("\n=== Q14 ===");

            string? s = null;

            // A) int.Parse(s) with s == null:
            try
            {
                int a = int.Parse(s!);
                Console.WriteLine(a);
            }
            catch (ArgumentNullException ex)
            {
                // int.Parse throws ArgumentNullException when the string
                // argument itself is null (it needs an actual string to parse).
                Console.WriteLine($"A) int.Parse(null) -> ArgumentNullException: {ex.Message}");
            }

            // B) Convert.ToInt32(s) with s == null:
            int b = Convert.ToInt32(s);
            Console.WriteLine($"B) Convert.ToInt32(null) -> {b}"); // prints 0

            // Summary:
            // - int.Parse(null)      => throws ArgumentNullException
            // - Convert.ToInt32(null) => returns 0, no exception
            // Convert.ToInt32 is more forgiving; int.Parse is stricter and
            // expects a real, non-null, well-formatted numeric string.
        }
        #endregion

        #region Q15 - Print "Guest" for null user, otherwise uppercase name
        static void Q15()
        {
            Console.WriteLine("\n=== Q15 ===");

            string? user = null;
            Console.WriteLine(user?.ToUpper() ?? "Guest"); // prints "Guest"

            user = "mohamed";
            Console.WriteLine(user?.ToUpper() ?? "Guest"); // prints "MOHAMED"
        }
        #endregion
    }
}