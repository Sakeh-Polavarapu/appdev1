using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a sentence: ");
        string sentence = Console.ReadLine();

        int letterCount = 0;

        foreach (char c in sentence)
        {
            if (char.IsLetter(c))  // checks if character is a letter
            {
                letterCount++;
            }
        }

        Console.WriteLine("Number of letters: " + letterCount);
    }
}