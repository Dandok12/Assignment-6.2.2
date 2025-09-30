//Asssignment 6.2.2

using System;
using System.Globalization;
using System.Linq;


class Assignment6_2_2
{
    static int[] Equaltoprod (int[]numbers)
    {
        int i = numbers.Length;
        int[] answers = new int[i];

        answers[0] = 1;
        for (int j = 1; j < i; j++)
            answers[j] = answers[j - 1] * numbers[j - 1];

        int right = 1;
        for (int j = i -1; j >= 0; j --)
        {
            answers[j] *= right;
            right *= numbers[j];
        }

        return answers;

        
    }

    static void Main()
    {
        Console.WriteLine("Enter integers separated by spaces: ");
        int[] numbers = Console.ReadLine()
            .Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();


        int[] result = Equaltoprod(numbers);
        Console.WriteLine("Result: [" + string.Join(",", result) + "]");
    }
}