using System;
using static System.Console;
class TestsInteractive
{
    static void Main()
    {
        const int TESTS = 4;
        int test1, test2, test3, test4;
        double total, avg;
        Write("Enter test score 1 >> ");
        test1 = Convert.ToInt32(ReadLine());
        Write("Enter test score 2 >> ");
        test2 = Convert.ToInt32(ReadLine());
        Write("Enter test score 3 >> ");
        test3 = Convert.ToInt32(ReadLine());
        Write("Enter test score 4 >> ");
        test4 = Convert.ToInt32(ReadLine());

        total = test1 + test2 + test3 + test4;
        avg = total / TESTS;
        WriteLine("The average test score is {0}", avg.ToString("F2"));
    }
}