using System;
using System.Collections.Generic;

namespace cau2
{
    class  Program
    {
        static bool IsTriangle(int a, int b, int c)
        {
            return a > 0 && b > 0 && c > 0 && (a + b > c) && (a + c > b) && (b + c > a);
        }
        
        static bool IsRightTriangle(int a, int b, int c)
        {
            return (a * a + b * b == c * c) || (a * a + c * c == b * b) || (b * b + c * c == a * a);
        }
        static void Main(string[] args)
        {
            Console.Write("nhap so nguyen a: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("nhap so nguyen b: ");
            int b = int.Parse(Console.ReadLine());
            Console.Write("nhap so nguyen c: ");
            int c = int.Parse(Console.ReadLine());
            
            bool isTriangle = IsTriangle(a, b, c);
            if (isTriangle)
            {
                Console.WriteLine($"3 canh {a}, {b}, {c} co the tao thanh 1 tam giac");
            }
            else
            {
                Console.WriteLine($"3 canh {a}, {b}, {c} khong the tao thanh 1 tam giac");
            }
            
            bool isRightTriangle = IsRightTriangle(a, b, c);
            if (isRightTriangle)
            {
                Console.WriteLine($"3 canh {a}, {b}, {c} tao thanh 1 tam giac vuong");
            }
            else
            {
                Console.WriteLine($"3 canh {a}, {b}, {c} tao thanh 1 tam giac nhung khong vuong");
            }

        }
        
    }
}