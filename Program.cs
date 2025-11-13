using System;

class Program
{
    static void Main()
    {
        int[] num = new int[5];

        for (int i = 0; i < num.Length; i++)
        {
            Console.Write($"Digite o {i + 1}º número: ");
            num[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Os números digitados foram:");
        for (int i = 0; i < num.Length; i++)
        {
            Console.WriteLine(num[i]);
        }
    }
}

