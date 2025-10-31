using System;

class Program
{
    static void showNumbers(int limit)
    {
        for (int i = 0; i <= limit; i++)
        {
            string messsage = (i % 2 == 0) ? "EVEN" : "ODD";
            Console.WriteLine($"{i} {messsage}");
        }
    }
    static void Main()
    {
        showNumbers(5);
        Console.WriteLine();
        showNumbers(10);
    }
}