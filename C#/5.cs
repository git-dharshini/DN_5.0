using System;

class 5
{
    static void Main()
    {
        Console.Write("Enter Score: ");
        int score = Convert.ToInt32(Console.ReadLine());

        if (score >= 90)
            Console.WriteLine("Grade A");
        else if (score >= 80)
            Console.WriteLine("Grade B");
        else if (score >= 70)
            Console.WriteLine("Grade C");
        else
            Console.WriteLine("Grade F");
    }
}