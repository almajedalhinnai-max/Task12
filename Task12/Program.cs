using System;
namespace Task12
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter region (A, B, C): ");
            char reg = char.Parse(Console.ReadLine().ToUpper());
            Console.Write("Enter weight (kg): ");
            double w = double.Parse(Console.ReadLine());
            double baseCost = 0;
            double extra = 0;
            bool valid = true;

            switch (reg)
            {
                case 'A':
                    baseCost = 1.000;
                    if (w > 10) { extra = 5.000; }
                    else if (w > 5) { extra = 2.000; }
                    break;
                case 'B':
                    baseCost = 3.000;
                    if (w > 10) { extra = 5.000; }
                    else if (w > 5) { extra = 2.000; }
                    break;
                case 'C':
                    baseCost = 7.000;
                    if (w > 10) { extra = 5.000; }
                    else if (w > 5) { extra = 2.000; }
                    break;
                default:
                    Console.WriteLine("Invalid region");
                    valid = false;
                    break;
            }
            if (valid)
            {
                double total = baseCost + extra;
                Console.WriteLine("Base Cost: " + baseCost + " OMR");
                Console.WriteLine("Extra Charge: " + extra + " OMR");
                Console.WriteLine("Total Cost: " + total + " OMR");
            }
            Console.ReadKey();
        }
    }
}