using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LargestOfThreeNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter first number:  ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter third number: ");
            int num3 = Convert.ToInt32(Console.ReadLine());

            if (num1 >= num2 && num1 >= num3)
            {
                Console.WriteLine("Largest number is: " + num1);
            }
            else if (num2 >= num1 && num2 >= num3)
            {
                Console.WriteLine("Largest number is: " + num2);
            }
            else
            {
                Console.WriteLine("Largest number is: " + num3);
                Console.ReadKey();
            }
        }
    }
}
