using CalculationlLib;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;




namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1 calc = new Class1();

            double sum = calc.Plus(10, 5);
            double diff = calc.Minus(10, 5);
            double div = calc.Divide(10, 5);
            double mult = calc.Multiply(10, 5);

            Console.WriteLine($"Сложение: {sum}");
            Console.WriteLine($"Вычитание: {diff}");
            Console.WriteLine($"Divide: {div}");
            Console.WriteLine($"Multiply: {mult}");
        }
    }
}