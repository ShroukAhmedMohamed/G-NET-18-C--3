using System;

namespace MySolution
{
    internal class Program   
    {
        static void Main(string[] args)   
        {

            #region Q1
            // Casting from double to int removes the decimal part (no rounding)
            double d = 9.99;
            int x = (int)d;
            Console.WriteLine(x);    // Output: 9
            #endregion


            #region Q2
            // The issue: n / 2 is integer division
            // Smallest fix: make one operand double
            int n = 5;
            double d2 = n / 2.0;
            Console.WriteLine(d2); // Output: 2.5
            #endregion


            #region Q3
            // Read age from user as int
            int age = int.Parse(Console.ReadLine()!);
            #endregion


            #region Q4
            // This throws FormatException because "12a" is not a valid number
            try
            {
                string X = "12a";
                int y = int.Parse(X);
                Console.WriteLine(y);
            }
            catch
            {
                Console.WriteLine("FormatException occurred");
            }
            #endregion


            #region Q5
            // Using TryParse to avoid exception
            string s2 = "12a";
            if (int.TryParse(s2, out int result))
                Console.WriteLine(result);
            else
                Console.WriteLine("Invalid");
            #endregion


            #region Q6
            // object contains boxed int → unboxing works
            object ob = 10;
            int A = (int)ob;
            Console.WriteLine(A+ 1); // Output: 11
            #endregion


            #region Q7
            // Problem: boxed value is int, cannot unbox directly to long
            object value = 10;
            try
            {
                long lx = (long)value; // InvalidCastException
                Console.WriteLine(lx);
            }
            catch
            {
                Console.WriteLine("Invalid cast from object to long");
            }
            #endregion


            #region Q8
            // Safe conversion using pattern matching
            object value2 = 10;
            long safeValue = value2 is int i ? i : -1;
            Console.WriteLine(safeValue); // Output: 10
            #endregion


            #region Q9
            // Null-conditional operator prevents exception
            string? name = null;
            Console.WriteLine(name?.Length); // Output: empty line (null)
            #endregion


            #region Q10
            // ?? operator provides default value
            string? name2 = null;
            int length = name2?.Length ?? 0;
            Console.WriteLine(length); // Output: 0
            #endregion


            #region Q11
            // Problem: Parse still throws if string is not numeric
            // Solution: use TryParse
            string? EXAM = null;
            if (int.TryParse(EXAM, out int num))
                Console.WriteLine(num);
            else
                Console.WriteLine(0);
            #endregion


            #region Q12
            // ! suppresses warning but NOT runtime exception
            try
            {
                string? RING = null;
                Console.WriteLine(RING!.Length); // NullReferenceException
            }
            catch
            {
                Console.WriteLine("NullReferenceException occurred");
            }
            #endregion


            #region Q13
            // Convert.ToInt32(null) returns 0
            string? X1 = null;
            int x2 = Convert.ToInt32(X1);
            Console.WriteLine(x2); // Output: 0
            #endregion


            #region Q14
            // Comparison:
            // A: int.Parse(null) → throws exception
            // B: Convert.ToInt32(null) → returns 0
            string? TREE = null;
            int b = Convert.ToInt32(TREE);
            Console.WriteLine(b); // Output: 0
            #endregion


            #region Q15
            // Null-coalescing + ToUpper
            string? user = null;
            Console.WriteLine((user ?? "Guest").ToUpper());
            #endregion



        }
    }
}



