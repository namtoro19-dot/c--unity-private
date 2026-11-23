using System;

namespace Bai_3
{
    public static class MatchSetup
    {
        public const int MaxPlayers = 4;

        public static void Swap(ref int first, ref int second)
        {
            int temp = first;
            first = second;
            second = temp;
        }
    }

    public class PlayerProfile
    {
        public string Name { get; }

        public PlayerProfile(string name)
        {
            Name = name;
        }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            // 1. Kiểm tra số người chơi hợp lệ
            string[] inputs = { "2", "4", "0", "5", "abc" };
            foreach (string text in inputs)
            {
                bool parsed = int.TryParse(text, out int count);
                bool isValid = parsed && count >= 1 && count <= MatchSetup.MaxPlayers;
                Console.WriteLine($"{text}: {isValid}, {count}");
            }

            // 2. Thử nghiệm Swap với ref
            int pos1 = 1;
            int pos2 = 2;
            MatchSetup.Swap(ref pos1, ref pos2);
            Console.WriteLine($"Sau Swap: {pos1}, {pos2}");

            // 3. Thử nghiệm toán tử ?. và ??
            PlayerProfile? host = null;
            Console.WriteLine($"Chu phong: {host?.Name ?? "Guest"}");

            host = new PlayerProfile("HIT");
            Console.WriteLine($"Chu phong: {host?.Name ?? "Guest"}");
        }
    }
}