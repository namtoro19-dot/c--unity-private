using System;
using System.Collections.Generic;

namespace cau1
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = {4, 7, 2, 9, 5, 7, 1, 8, 3, 6};
            Console.Write("nhap mot so nguyen: ");
            int inputNumber = int.Parse(Console.ReadLine());

            bool found = false;
            foreach (int number in numbers)
            {
                if (number == inputNumber)
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                Console.WriteLine($"so {inputNumber} ton tai trong mang");
            }
            else
            {
                Console.WriteLine($"so {inputNumber} ko ton tai trong mang");
            }
        }
    }
}
