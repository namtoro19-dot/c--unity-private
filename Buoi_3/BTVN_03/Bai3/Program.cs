using System;
using System.Collections.Generic;

namespace Bai_3
{
    // Khai báo struct bên ngoài Main
    struct GridPosition
    {
        public int X;
        public int Y;
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            // --- PHẦN A: THÀNH TỰU ---
            int n = int.Parse(Console.ReadLine());
            HashSet<string> achievements = new HashSet<string>();

            for (int i = 0; i < n; i++)
            {
                string code = Console.ReadLine();
                achievements.Add(code);
            }

            string checkCode = Console.ReadLine();
            bool isUnlocked = achievements.Contains(checkCode);

            Console.WriteLine($"Thanh tuu duy nhat: {achievements.Count}");
            Console.WriteLine($"Da mo khoa: {isUnlocked}");

            // --- PHẦN B: SAO CHÉP VỊ TRÍ ---
            GridPosition original;
            original.X = 2;
            original.Y = 3;

            GridPosition copy = original;
            copy.X = 99;

            Console.WriteLine($"Original: ({original.X}, {original.Y})");
            Console.WriteLine($"Copy: ({copy.X}, {copy.Y})");
        }
    }
}