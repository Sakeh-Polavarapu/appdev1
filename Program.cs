using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter the side length of the square: ");
        
        double side = Convert.ToDouble(Console.ReadLine());
        
        double perimeter = 4 * side;
        
        Console.WriteLine("The perimeter of the square is: " + perimeter);
    }
}
